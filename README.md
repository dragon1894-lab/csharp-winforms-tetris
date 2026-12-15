# 🧱 C# WinForms 테트리스

<p align="center">
  <img src="https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white"/>
  <img src="https://img.shields.io/badge/.NET%206-512BD4?style=flat&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/WinForms-0078D4?style=flat&logo=windows&logoColor=white"/>
</p>

<p align="center">
  이름 입력 → 게임 → 순위로 이어지는 3화면 테트리스를<br/>
  <b>이틀 동안 혼자 기획하고 구현</b>했습니다.
</p>

<p align="center">
  모블평생교육원 C# 개인 미션 · 2026.07.30 ~ 07.31 · 1명
</p>

---

## 📌 프로젝트 개요

C# WinForms로 만든 테트리스입니다. 20×10 게임판에 7종 블록, NEXT 2칸, HOLD, 고스트 블록, 벽 차기 회전, 고정 대기(Lock Delay)를 넣었고, 점수는 파일에 저장해 순위 화면에서 보여 줍니다.

| 시작 화면 | 게임 화면 | 순위 화면 |
|---|---|---|
| ![시작 화면](docs/images/start.png) | ![게임 화면](docs/images/game.png) | ![순위 화면](docs/images/rank.png) |

> 화면 배율 100% 기준 모습입니다. 배율이 높은 노트북(175%)에서는 배경이 반복되고 글자가 잘려 보일 수 있습니다.

> 화면 배율 100% 기준 모습입니다. 배율이 높은 노트북(175%)에서는 배경이 반복되고 글자가 잘려 보일 수 있습니다.

---

## ⚙️ 주요 기능

### 화면 구성

| 화면 | 설명 |
|------|------|
| **Form1 (시작)** | 이름을 입력해야 START 버튼이 켜짐, RANK로 순위 화면 이동 |
| **Form2 (게임)** | 20×10 게임판, NEXT 2칸, HOLD, 레벨, 점수 |
| **Form3 (순위)** | 저장된 이름 · 점수를 높은 점수 순으로 표시 |
| **RankManager** | `rank.txt`에 이름과 점수를 탭으로 구분해 저장하고 읽어 옴 |

### 게임 구현

| 기능 | 설명 |
|------|------|
| **게임판** | `int[20,10]` 2차원 배열, 7종 블록, 블록 번호로 색 구분 |
| **충돌 검사** | `CanPlace` 하나로 이동·회전·하강 가능 여부 판단 |
| **회전 (벽 차기)** | 회전한 모양이 막히면 좌우로 0, -1, +1, -2, +2, -3, +3칸 옮겨 다시 검사 |
| **고정 대기 (Lock Delay)** | 바닥에 닿아도 바로 고정하지 않고 Stopwatch로 3초를 잰 뒤 고정, 다시 떨어질 수 있게 되면 취소 |
| **고스트 블록** | 지금 블록이 떨어질 위치를 흰 테두리로 표시 |
| **HOLD** | C 키로 블록 보관·교환, 블록 하나당 한 번만 사용 |
| **줄 삭제** | 아래 줄부터 검사, 지운 자리를 다시 검사해 여러 줄 동시 삭제 처리 |
| **점수·레벨** | 블록 고정 38점, 줄 삭제 1~4줄 130·265·450·700점, 10줄마다 레벨 +1, 낙하 간격은 레벨마다 130ms씩 줄어 최소 100ms |
| **깜빡임 방지** | Panel의 DoubleBuffered 속성을 켬 |

---

## 🎮 조작

| 키 | 동작 |
|---|---|
| ← → | 좌우 이동 |
| ↑ | 회전 |
| ↓ | 소프트 드롭 (누르는 동안 빠르게) |
| Space | 하드 드롭 |
| C | HOLD |
| Esc | 일시정지 |

---

## 🔄 구조

```
Form1 (이름 입력) ──START──→ Form2 (게임) ──게임 오버──→ Form3 (순위)
      └──────────RANK──────────────────────────────────→     ↑
                                       RankManager ── rank.txt (이름 \t 점수)
```

---

## 📁 프로젝트 구조

```
csharp-winforms-tetris/
├── src/
│   ├── Form1.cs        # 시작 화면 (이름 입력)
│   ├── Form2.cs        # 게임 화면 (게임판 · 블록 · 점수)
│   ├── Form3.cs        # 순위 화면
│   ├── RankManager.cs  # rank.txt 저장 · 읽기
│   ├── Program.cs
│   └── tetris.sln
└── docs/images/        # 화면 캡처
```

---

## 🛠️ 기술 스택

| 분류 | 기술 |
|------|------|
| **언어 · 화면** | C#, WinForms (.NET 6) |
| **그리기** | GDI+, Panel DoubleBuffered |
| **시간** | Timer (낙하), Stopwatch (고정 대기) |

---

## 🔧 실행 방법

Visual Studio 2022에서 `src/tetris.sln`을 열고 실행합니다. (.NET 6 Windows Desktop 런타임 필요)

---

## 👥 팀 구성

| 이름 | 역할 | 담당 |
|------|------|------|
| **김하균** | **개인 미션** | **기획 · 구현 전체** |
