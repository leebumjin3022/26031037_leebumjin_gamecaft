# 더 다이스 파이트 — glc2d 적용 수정본

## 실행

`src/dicefight/dicefight.sln`을 Visual Studio에서 열고 Release 구성으로 실행합니다. .NET 9 SDK 및 Windows 데스크톱 개발 구성 요소가 필요합니다. 기존 NuGet 패키지를 복원해서 사용합니다.

## 평가 지적 사항 수정

기존 자체 GameForm/OnPaint/GDI+ 렌더링과 WinForms Timer 루프를 제거했습니다. 실행은 `AppMain → GameMain.Run → G2AppBase.Initialize/Update/Render`를 사용합니다.

| 기능 | 실제 사용 경로 |
|---|---|
| 게임 루프 | `GameMain : G2AppBase` |
| 이미지 | `GameAssets → G2Texture → G2TextureLoader → Direct2D` |
| 문자 | `GlcCanvas.Text → G2Font → DirectWrite` |
| 키보드/마우스 | `GameMain.Update → G2InputContext`, 스캔 코드 보완 포함 |
| 음악 | `GameAssets.StartMusic → G2Audio → G2AudioMp3 → XAudio2` |
| 도형/반전/배율 | glc2d가 생성한 `RenderTarget`에 직접 그리기 |

`UseWindowsForms`는 glc2d 자체의 `RenderForm`과 입력 창을 위해 필요합니다. 게임이 별도 WinForms Form이나 GDI+ 화면을 사용하는 것은 아닙니다.

## 리소스 정리

기존 glc2d 정리본의 437개에 새 효과 60프레임을 추가하여 현재 497개(이미지 496개, 음악 1개), 99.92MiB입니다. 미리보기, 프롬프트, 검증 메타데이터, sheet.png는 제출본에서 제외하고 별도 백업합니다.

`src/dicefight/assets.txt`가 파일 목록이며 `GameAssets.props`는 이 파일들만 빌드/배포 폴더로 복사합니다. `AssetAudit.Verify`로 누락·불필요 파일을 확인합니다. 새 리소스를 연결하면 이 두 목록도 함께 갱신합니다.

## 조작

- 1P: A/D 이동, Space 점프, S 웅크림, J 공격, W+J 상단, S+J 하단.
- 2P: 좌우 화살표 이동, 숫자패드0 점프, 아래 화살표 웅크림, 숫자패드. 공격, 위+. 상단, 아래+. 하단.
- 강공격: 상대 반대 방향+공격키를 0.5초 이상 누르고 공격키를 놓습니다.
- 점프 공격: 상승 중 공격키를 누르면 최고점에서 발동합니다. 최고점에서 누르면 바로 발동하며, 하강 중 누르면 착지 직후 일반 공격이 발동합니다. 예약한 공격은 키를 놓아도 유지되며 피격·창 포커스 해제·경기 초기화 시 취소됩니다. 착지 공격은 입력 당시의 상단/중단/하단을 따릅니다.
- 장풍: 지상에서 공격키를 0.2초 이내 두 번 누릅니다. 일반 단타에는 구분용 최대 0.2초 대기가 있습니다.
- Alt+Enter: glc2d 전체 화면 전환. Escape: 종료. 창 포커스를 잃으면 일시 정지합니다.

## 검증

`dicefight.exe --self-test`: 전투/입력/진행/리소스 79개 자동 검사.

`dicefight.exe --smoke`: 실제 glc2d 창에서 24개 장면을 렌더링하고 496개 텍스처를 로드하며 음악을 재생한 뒤 정상 종료합니다. 결과는 실행 폴더의 `glc2d-smoke.json`에 기록됩니다.

교수님이 코드를 확인할 때는 `AppMain.cs`, `GameMain.cs`, `GlcCanvas.cs`, `GameAssets.cs` 순서로 보면 실제 라이브러리 사용을 확인할 수 있습니다.

## 2026-11-15 히트스톱 및 효과 추가

- 일반·강공격·점프 공격·장풍 적중 시 공격자 0.05초, 피격자 0.12초 정지.
- 정지 중 이동·중력·넉백·동작 재생·차징 진행이 멈추며 피격자 그림만 잠깐 떨립니다. 실제 충돌 상자는 흔들리지 않습니다.
- 동시 적중 시 두 캐릭터 모두 피격자 기준 0.12초 적용. 헛치기·회피·상쇄에는 히트스톱 미적용.
- 정지 시간은 기존 피격 경직과 별도입니다. 정지가 끝난 뒤 넉백과 피격 동작이 이어집니다. 장풍과 충격파 자체는 계속 재생됩니다.
- 장풍 적중: 발사자 팀 색상의 전용 12프레임 충격파.
- 상쇄: 일반 공격끼리, 공격과 장풍, 장풍끼리의 접촉 지점에 전용 12프레임 효과. 기존 상쇄 로고 유지.
- 강공격 차징: 팀별 효과를 차징 중 반복 재생하며 발동·취소·피격 시 종료.

핵심 변경 파일: Combat.cs, GameRenderer.cs, ResourceMap.cs, HitStopTests.cs.
