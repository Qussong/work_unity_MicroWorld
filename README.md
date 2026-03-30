# MicroWorld

> 인천학생과학관 미시세계 전시 인터랙티브 콘텐츠 — RFID 태그 인식으로 동물/식물 세포 영상을 재생하는 키오스크 애플리케이션

`[📷 이미지 배치 예정 - 앱 메인 대기화면 스크린샷]`

| 항목 | 내용 |
|------|------|
| 클라이언트 | 인천학생과학관 |
| 플랫폼 | Windows (키오스크) |
| 엔진 | Unity 6000.0.62f1 (URP 2D) |
| 언어 | C# |
| 설계 패턴 | FSM (유한 상태 머신) + MonoSingleton |

---

## 화면 구성

| 대기 화면 (Start) | 콘텐츠 화면 (Content) | 결과 화면 (Result) |
|:---:|:---:|:---:|
| `[📷 이미지 배치 예정]` | `[📷 이미지 배치 예정]` | `[📷 이미지 배치 예정]` |

```
┌─────────┐   RFID 태그 인식   ┌───────────┐   영상 재생 완료   ┌─────────┐
│  Start  │ ────────────────▶ │  Content  │ ────────────────▶ │  Start  │
│ (대기)  │                    │ (영상재생) │                    │ (대기)   │
└─────────┘                    └───────────┘                    └─────────┘
     ▲                                                              │
     └──────────────────── 타임아웃 / 영상 종료 ────────────────────┘
```

| 화면 | 설명 |
|------|------|
| Start | 대기 영상(home.mp4) 루프 재생, RFID 태그 인식 대기 |
| Content | RFID UID에 매핑된 동물/식물 세포 영상 재생 |
| Result | 결과 표시 후 Space 키로 대기 화면 복귀 |

- 60초 무입력 시 `IdleManager`가 자동으로 대기 화면(Start)으로 복귀
- 영상 재생 완료 시 자동으로 대기 화면 복귀
- 콘텐츠 영상 재생 중 다른 RFID 태그 인식 시 영상 즉시 교체

---

## 핵심 기능

| 기능 | 설명 |
|------|------|
| RFID 태그 인식 | TCP 서버로 RFID 리더기 연결, UID별 8종 콘텐츠 매핑 |
| 영상 재생 | StreamingAssets 폴더의 mp4 파일을 VideoPlayer + RenderTexture로 재생 |
| 영상 교체 | 재생 중 다른 RFID 태그 인식 시 현재 영상을 멈추고 새 영상으로 즉시 전환 |
| 자동 복귀 | 60초 무입력 타임아웃 시 대기 화면으로 자동 전환 |
| 페이드 전환 | CanvasGroup 확장 메서드로 UI 페이드 인/아웃 지원 |

---

## 아키텍처

FSM(유한 상태 머신) 패턴으로 화면 전환을 관리하며, MonoSingleton 기반 매니저가 각 기능을 담당한다.

| 레이어 | 역할 | 주요 클래스 |
|--------|------|-------------|
| State (FSM) | 화면별 진입/종료 로직, 상태 전환 제어 | `StateMachine`, `BaseState<TState,TView>`, `StartState`, `ContentState`, `ResultState` |
| View | UI 표시/숨김, 화면별 UI 요소 관리 | `BaseView`, `StartView`, `ContentView`, `ResultView` |
| Manager | 싱글톤 서비스 — 네비게이션, 영상, RFID, 유휴 감지 | `NavigationManager`, `VideoManager`, `RFIDManager`, `IdleManager` |
| Util | 공통 유틸리티 | `MonoSingleton<T>`, `CanvasGroupExtensions` |

---

## 디렉토리 구조

```
Assets/
├── Scenes/
│   └── MicroWorld.unity          # 메인 씬
├── Scripts/
│   ├── FSM/
│   │   ├── IState.cs             # 상태 인터페이스
│   │   ├── BaseState.cs          # 상태 베이스 클래스 (제네릭)
│   │   ├── StateMachine.cs       # 상태 머신 (Dictionary 기반)
│   │   └── States/               # 구체 상태 (Start, Content, Result)
│   ├── View/
│   │   ├── BaseView.cs           # 뷰 베이스 (Show/Hide/Toggle)
│   │   └── ...                   # StartView, ContentView, ResultView
│   ├── Util/
│   │   └── MonoSingleton.cs      # 싱글톤 베이스 (스레드 안전)
│   ├── NavigationManager.cs      # 상태 등록 및 전환 관리
│   ├── VideoManager.cs           # 영상 재생 제어
│   ├── RFIDManager.cs            # RFID TCP 서버 및 UID 매핑
│   ├── IdleManager.cs            # 무입력 타임아웃 감지
│   └── CanvasGroupExtensions.cs  # UI 페이드 확장 메서드
├── StreamingAssets/               # 영상 파일 (git 제외)
│   ├── home.mp4                  # 대기 화면 영상
│   └── ...                       # 콘텐츠 영상 (8종)
├── Sprites/                       # UI 이미지 리소스
└── Fonts/                         # 폰트 리소스
```

---

## 데이터 흐름

```
RFID 리더기 (TCP)
  └▶ RFIDManager (UID 수신 → 인덱스 매핑)
      ├▶ [대기 중] NavigationManager (ContentState 전환) → VideoManager.PlayVideo()
      └▶ [재생 중] VideoManager.SwitchVideo() → 현재 영상 정지 → 새 영상 재생
          └▶ 재생 완료 → StartState 복귀
```

**RFID UID → 콘텐츠 매핑 (8종)**

| 인덱스 | RFID UID | 영상 파일 |
|:---:|------|------|
| 0 | `9DC3B709530104E0` | 전시_대뇌피질 |
| 1 | `5B2DB809530104E0` | 전시_해마 |
| 2 | `312BB809530104E0` | 전시_측두엽 |
| 3 | `2D01B809530104E0` | 전시_뇌 |
| 4 | `EE00B809530104E0` | 체험_표본미생물 |
| 5 | `6C01B809530104E0` | 체험_표본미세먼지 |
| 6 | `DDC3B709530104E0` | 체험_표본현미경 |
| 7 | `5DC3B709530104E0` | 체험_뇌 |

---

## 변경 이력

| 날짜 | 내용 |
|------|------|
| 2026-03-30 | 프로젝트 초기 구조 구성 (FSM + View + Manager 아키텍처) |
| 2026-03-30 | VideoManager에 영상 교체(SwitchVideo) 기능 추가, 재생 중 RFID 입력 시 영상 전환 지원 |
