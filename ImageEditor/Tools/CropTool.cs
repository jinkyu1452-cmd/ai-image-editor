using ImageEditor.Controls;
using ImageEditor.Core;
using ImageEditor.ImageProcessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImageEditor.Tools
{
    public class CropTool : IDisposable
    {
        private readonly PictureBox pictureBox;

        private readonly EditorState state;

        private readonly CropControl cropControl;

        // 방금 적용한 자르기만 전용 버튼으로 되돌릴 수 있도록 상태를 보관한다.
        private bool canUndoAppliedCrop;

        // 현재 Crop 기능 사용 중인지
        private bool isActive;

        // 현재 드래그 중인지
        private bool isDragging;

        // 마우스를 처음 누른 위치
        private Point startPoint;

        // PictureBox 기준 선택 영역
        private Rectangle selectionArea = Rectangle.Empty;

        // Crop이 적용되었음을 MainForm에 알림
        public event Action? CropApplied;
        public event Action? CropApplying;
        public event Action? CropUndoRequested;

        public CropTool(PictureBox pictureBox, EditorState state, CropControl cropControl)
        {
            this.pictureBox = pictureBox;

            this.state = state;

            this.cropControl = cropControl;

            ConnectEvents();
        }
        // 필요한 이벤트 연결
        private void ConnectEvents()
        {
            pictureBox.MouseDown += PictureBox_MouseDown;

            pictureBox.MouseMove += PictureBox_MouseMove;

            pictureBox.MouseUp += PictureBox_MouseUp;

            pictureBox.Paint += PictureBox_Paint;

            cropControl.ApplyRequested += ApplyCrop;

            cropControl.ResetRequested += ResetSelection;

            cropControl.UndoRequested += UndoCrop;

        }

        private void UndoCrop()
        {
            if (!canUndoAppliedCrop)
            {
                MessageBox.Show( "되돌릴 자르기 작업이 없습니다.");

                return;
            }

            canUndoAppliedCrop = false;

            // 선택 영역 초기화
            selectionArea =Rectangle.Empty;

            isDragging = false;

            cropControl.SetSelectionBounds(Rectangle.Empty);

            // 공통 Undo를 사용해 이미지, 레이어와 Redo 기록을 함께 복원한다.
            CropUndoRequested?.Invoke();

            pictureBox.Invalidate();
        }

        // 선택 영역을 실제 이미지 크기로 변환해 자르기 적용
        private void ApplyCrop()
        {
            if (!isActive)
                return;

            if (state.CurrentImage == null)
                return;

            if (selectionArea.Width <= 0 ||selectionArea.Height <= 0)
            {
                MessageBox.Show( "자를 영역을 먼저 선택해주세요.");
                return;
            }

            Rectangle imageArea = ConvertToImageArea();


            // 실제 자르기
            Bitmap? result = BasicImageProcessor.Crop(state.CurrentImage, imageArea);

            if (result == null)
                return;

            // Undo 스냅샷은 패널을 열 때가 아니라 실제 적용 직전에만 남긴다.
            CropApplying?.Invoke();
            state.ReplaceCurrentImage( result);
            canUndoAppliedCrop = true;

            // MainForm에 이미지 변경 알림
            CropApplied?.Invoke();

            Stop(preserveAppliedCropUndo: true);
        }

        private void PictureBox_Paint(object? sender, PaintEventArgs e)
        {
            if (!isActive)
                return;

            if (selectionArea.Width <= 0 ||
                selectionArea.Height <= 0)
                return;


            using (Pen pen = new Pen(Color.Red, 2))
            {
                e.Graphics.DrawRectangle(pen,selectionArea);
            }
        }

        private void PictureBox_MouseUp(object? sender, MouseEventArgs e)
        {
            if (!isActive)
                return;

            if (!isDragging)
                return;

            isDragging = false;

            Rectangle imageArea = ConvertToImageArea();

            cropControl.SetSelectionBounds(imageArea);
        }

        private void PictureBox_MouseMove(object? sender, MouseEventArgs e)
        {
            if (!isActive)
                return;

            if (!isDragging)
                return;


            int x =Math.Min(startPoint.X,e.X);

            int y =Math.Min(startPoint.Y, e.Y);

            int width = Math.Abs( e.X - startPoint.X);

            int height =Math.Abs( e.Y - startPoint.Y);


            selectionArea = new Rectangle( x, y, width,height);

            // 선택 사각형 다시 그리기
            pictureBox.Invalidate();
        }

        private void PictureBox_MouseDown(object? sender, MouseEventArgs e)
        {
            if (!isActive)
                return;

            if (state.CurrentImage == null)
                return;

            if (e.Button != MouseButtons.Left)
                return;

            isDragging = true;

            startPoint = e.Location;

            selectionArea =Rectangle.Empty;
        }

        // 자르기 도구 시작
        public void Start()
        {
            if (state.CurrentImage == null)
                return;

            isActive = true;

            isDragging = false;

            selectionArea = Rectangle.Empty;

            pictureBox.Cursor = Cursors.Cross;

            cropControl.SetSelectionBounds(Rectangle.Empty);

            pictureBox.Invalidate();
        }
        // 자르기 도구 종료
        public void Stop(bool preserveAppliedCropUndo = false)
        {
            isActive = false;

            isDragging = false;

            selectionArea =Rectangle.Empty;

            pictureBox.Cursor =Cursors.Default;

            if (!preserveAppliedCropUndo)
                canUndoAppliedCrop = false;

            pictureBox.Invalidate();
        }

        // 화면 좌표를 실제 이미지 좌표로 변환
        private Rectangle ConvertToImageArea()
        {
            if (state.CurrentImage == null)
                return Rectangle.Empty;

            if (pictureBox.Width <= 0 || pictureBox.Height <= 0)
                return Rectangle.Empty;

            // 화면과 실제 이미지의 크기 비율 계산
            float scaleX = (float)state.CurrentImage.Width /pictureBox.Width;

            float scaleY =(float)state.CurrentImage.Height / pictureBox.Height;

            // 선택 영역을 실제 이미지 좌표로 변환
            int x =(int)( selectionArea.X *scaleX);

            int y =(int)(selectionArea.Y * scaleY);

            int width = (int)(selectionArea.Width * scaleX);

            int height = (int)( selectionArea.Height * scaleY );

            Rectangle imageArea = new Rectangle(x, y, width, height);
            Rectangle imageBounds = new Rectangle(
                0,
                0,
                state.CurrentImage.Width,
                state.CurrentImage.Height);

            // 이미지 범위 안의 영역만 반환
            return Rectangle.Intersect(imageArea, imageBounds);
        }

        // 선택 영역 초기화
        private void ResetSelection()
        {
            // 기존 선택 영역 제거
            selectionArea = Rectangle.Empty;

            // 드래그 상태도 해제
            isDragging = false;

            // 오른쪽 선택 영역 표시 초기화
            cropControl.SetSelectionBounds(Rectangle.Empty);

            // 다시 자를 수 있도록 Crop 모드는 유지
            isActive = true;

            // 마우스 모양도 계속 자르기 상태
            pictureBox.Cursor =
                Cursors.Cross;

            // 선택 사각형 다시 그리기
            pictureBox.Invalidate();
        }

        public void ClearPreviousCrop()
        {
            canUndoAppliedCrop = false;
        }

        public void Dispose()
        {
            Stop();
            ClearPreviousCrop();

            pictureBox.MouseDown -= PictureBox_MouseDown;
            pictureBox.MouseMove -= PictureBox_MouseMove;
            pictureBox.MouseUp -= PictureBox_MouseUp;
            pictureBox.Paint -= PictureBox_Paint;

            cropControl.ApplyRequested -= ApplyCrop;
            cropControl.ResetRequested -= ResetSelection;
            cropControl.UndoRequested -= UndoCrop;
        }
    }
}
