# AI 이미지 편집 프로그램

C# 편집 화면과 Python FastAPI 서버를 연결해 이미지 편집과 AI 기능을 함께 제공하는 6인 팀 프로젝트입니다.

| 구분 | 내용 |
| --- | --- |
| 기간 | 2026.08.10 ~ 08.21 |
| 내 역할 | **AI 물체 제거·음악 추천·마스크/스티커·FastAPI 초기 환경 구성** |
| 기술 | C#, .NET 8 WinForms, Python 3.11, FastAPI, OpenCV, AI 모델/API 연동 |
| 시연 | [시연영상 보기·다운로드](https://github.com/jinkyu1452-cmd/ai-image-editor/releases/download/demo-v1/demo.mp4) |
| 발표 | [발표자료](https://github.com/jinkyu1452-cmd/ai-image-editor/releases/download/demo-v1/presentation.pptx) |

## 내가 구현한 부분

| 담당 업무 | 구현 내용·코드 |
| --- | --- |
| AI 물체 제거 | 제거할 영역을 선택하고 마스크를 전달해 결과를 편집 화면에 반영 — [AIObjectRemovalTool.cs](ImageEditor/Tools/AIObjectRemovalTool.cs), [MainForm.AI.cs](ImageEditor/Forms/MainForm.AI.cs) |
| 음악 추천 | 이미지 분석 결과와 추천 음악 표시 흐름 — [MainForm.AI.cs](ImageEditor/Forms/MainForm.AI.cs) |
| 마스크·스티커 | 선택 영역과 오버레이 편집 기능 — [MainForm.Mask.cs](ImageEditor/Forms/MainForm.Mask.cs) |
| 백엔드 초기 환경 | Python FastAPI 초기 실행 환경과 프런트 연결 기반 — [AIIntegratedServer](AIIntegratedServer/), [server.py](AIIntegratedServer/server.py) |

담당 범위는 [발표자료의 역할 분담표](docs/role-assignment.png)로 확인할 수 있습니다. 통합 서버와 화면 파일에는 다른 팀원 기능도 함께 들어 있으므로 파일 전체를 단독 작성한 것으로 보지 않습니다.

## 팀 전체 기능

크기 조절·자르기·회전, 보정·필터, 레이어·그리기, 배경 제거, 텍스트·AI 문구 추천, 로그인·스타일 저장·타임라인 등의 공동 결과물을 포함합니다.

## 문제 해결 경험

좋은 모델만으로 제거 결과가 완성되지 않아 오인식과 경계 잔여물을 확인했습니다. 이미지 확대와 마스크 팽창 등 보완 로직을 적용해 결과를 개선한 경험을 발표자료에 기록했습니다. 처리 결과는 선택 영역과 모델 준비 상태에 영향을 받습니다.

## 실행 방법

1. Windows에서 Visual Studio와 .NET 8 데스크톱 개발 환경을 준비하고 [ImageEditor.sln](ImageEditor.sln)을 엽니다.
2. [Python 환경 안내](0_Python311_먼저읽기.txt)와 [AI 실행 방법](로컬_AI_실행방법.txt)을 따라 Python 3.11 환경을 구성합니다.
3. [AIIntegratedServer/requirements.txt](AIIntegratedServer/requirements.txt)의 의존성을 설치하고, 제공된 서버 준비·실행 스크립트를 확인합니다. 서버 진입점은 `AIIntegratedServer/server.py`입니다.
4. 모델은 별도로 준비합니다. Gemini·Replicate 기능을 사용한다면 본인 키를 로컬에서 설정합니다.
5. MySQL 사용자 기능의 연결 환경을 준비한 후 WinForms 프로젝트를 실행합니다.

## 공개본과 검증 범위

Python 실행환경·모델 가중치·로그·실제 DB·개인 키는 포함하지 않았습니다. [제3자 모델 고지](AIIntegratedServer/THIRD_PARTY_NOTICES.md)를 유지했습니다. 소스와 담당 근거를 확인했으며, 전체 AI 모델 다운로드·API 호출·GUI 시연을 이번에 재실행하지 않았습니다.

## 다른 프로젝트

[C# 굿즈샵 키오스크](https://github.com/jinkyu1452-cmd/csharp-goods-kiosk) · [PIRATE DEFENSE — 실시간 협동 디펜스](https://github.com/jinkyu1452-cmd/pirate-defense) · [원격근무 업무처리 시스템](https://github.com/jinkyu1452-cmd/remote-work-management) · [라즈베리파이 무인 주차 정산·차단기 제어](https://github.com/jinkyu1452-cmd/raspberrypi-parking-system) · [웨이퍼 모형 검사·분류 자동화 라인](https://github.com/jinkyu1452-cmd/wafer-inspection-automation)

[소스·기여 안내](SOURCE_NOTICE.md)
