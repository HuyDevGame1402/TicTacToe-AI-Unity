# ❌ Tic-Tac-Toe AI & Local Multiplayer Game ⭕

![Unity Version](https://img.shields.io/badge/Unity-2022.3.40f1-blue.svg)
![Language](https://img.shields.io/badge/Language-C%23-green.svg)
![Platform](https://img.shields.io/badge/Platform-PC%20%2F%20Android%20%2F%20WebGL-orange.svg)

Một dự án game cờ ca-rô (Tic-Tac-Toe) kích thước [3x3 hoặc NxN] được phát triển bằng **Unity Engine**. Dự án không chỉ dừng lại ở một tựa game giải trí cơ bản, mà là một sản phẩm thực nghiệm áp dụng các thuật toán Trí tuệ nhân tạo (AI) cổ điển trong lý thuyết trò chơi (Game Theory), bao gồm **Minimax** và **Cắt tỉa Alpha-Beta (Alpha-Beta Pruning)**.

Dự án hỗ trợ đầy đủ chế độ chơi ngoại tuyến (Offline) mượt mà cho 2 người trên cùng một thiết bị hoặc thử thách trí tuệ với các cấp độ AI khác nhau.

---

## 📌 Các Tính Năng Chính (Features)

- **Chế độ Chơi phong phú:**
  - `Player vs Player (Local)`: Hai người chơi thay phiên nhau đặt quân cờ (X và O) trên cùng một màn hình/thiết bị.
  - `Player vs AI`: Người chơi đấu với máy tính với quyền chọn đi trước (X) hoặc đi sau (O).
- **Tích hợp 2 Mô hình Thuật toán AI:**
  - **Minimax Algorithm:** Duyệt toàn bộ cây quyết định để tìm nước đi tối ưu nhất (bất bại ở bàn cờ 3x3).
  - **Alpha-Beta Pruning:** Tối ưu hóa thuật toán Minimax bằng cách cắt bỏ các nhánh không cần thiết, giảm tài nguyên tính toán và tăng tốc độ phản hồi của AI.
- **Tùy chỉnh Cấp độ AI (Difficulty Levels):**
  - `Easy`: AI chọn nước đi ngẫu nhiên hoặc có tỷ lệ tính toán sai.
  - `Medium`: AI sử dụng Minimax/Alpha-Beta bị giới hạn độ sâu cây quyết định (Depth Limit).
  - `Hard / Impossible`: AI tính toán toàn bộ các nước đi, đạt trạng thái "bất bại" (chỉ có thể hòa hoặc AI thắng).
- **Giao diện & Trải nghiệm (UI/UX):**
  - Hiệu ứng hình ảnh khi thắng/thua/hòa.
  - Menu tùy chọn trực quan để chuyển đổi giữa các chế độ chơi và mô hình AI.
  - Tối ưu hóa hiệu năng, không gây giật lag khi AI tính toán nước đi.

---
## 🛠️ Kiến Trúc Hệ Thống & Mã Nguồn (Architecture & Code Structure)
```text
[Trạng thái bàn cờ hiện tại]
│
▼
[Chọn Thuật toán AI] ────► Minimax (Duyệt toàn bộ)
│             ────► Alpha-Beta (Cắt tỉa nhánh thừa)
▼
[Đánh giá điểm số (Evaluation Function)]
│
▼
[Trả về Nước đi có điểm số tối ưu nhất] ──► Thực hiện nước đi trên UI
```
## Quản lý Cấu trúc Thư mục trong `Assets/`
```text
Assets/
 ├── _Project/               # Thư mục chính của dự án
 │    ├── Scenes/            # Chứa các màn chơi (MainMenu, Gameplay)
 │    ├── Scripts/           # Toàn bộ mã nguồn C#
 │    │    ├── Core/         # Quản lý Logic Game (GameManager, BoardController)
 │    │    ├── AI/           # Các mô hình thuật toán AI  
 │    │    │    ├── MinimaxAI.cs         # Thuật toán Minimax thuần túy
 │    │    │    └── AlphaBetaAI.cs       # Thuật toán Cắt tỉa Alpha-Beta
 │    │    └── UI/           # Quản lý giao diện, menu, thông báo
 │    ├── Prefabs/           # Các đối tượng tái sử dụng (Ô cờ, Hiệu ứng)
 │    └── Sprites/           # Hình ảnh, icon X, O và UI elements
```
## 🔬 Chi Tiết Kỹ Thuật Về AI (Technical AI Details)

### 🧠 Thuật Toán Minimax
- AI giả lập tất cả các kịch bản có thể từ trạng thái bàn cờ hiện tại cho đến khi kết thúc (Thắng / Thua / Hòa)
- **Lượt của AI (Max):** Tìm nước đi để tối đa hóa điểm số (`+10`)
- **Lượt của Người chơi (Min):** Giả định người chơi sẽ đi nước tối ưu nhất để giảm tối đa điểm số của AI (`-10`)

### ✂️ Thuật Toán Cắt Tỉa Alpha-Beta (Alpha-Beta Pruning)
- Nhược điểm của Minimax là độ phức tạp thời gian lớn $O(b^d)$ với $b$ là hệ số nhánh và $d$ là độ sâu
- Alpha-Beta cải tiến bằng cách duy trì hai giá trị:
  - $\alpha$ **(Alpha):** Giá trị tối thiểu mà người chơi **Max** chắc chắn đạt được
  - $\beta$ **(Beta):** Giá trị tối đa mà người chơi **Min** chắc chắn đạt được
- Nếu một nhánh con cho kết quả tệ hơn $\alpha$ hoặc $\beta$ hiện tại → nhánh đó bị **cắt bỏ ngay (Pruned)**, tiết kiệm đến **50% thời gian duyệt** ở các trạng thái phức tạp

---

## 🚀 Hướng Dẫn Cài Đặt & Chạy Dự Án (Installation & Setup)

### 🖥️ Yêu Cầu Hệ Thống (Prerequisites)
- **Unity Editor:** Phiên bản `2022.3.40f1` (hoặc các phiên bản 2022.3 LTS trở lên)
- **IDE:** Visual Studio 2022 / JetBrains Rider / VS Code

### 📋 Các Bước Thực Hiện

**1. Clone mã nguồn từ GitHub**
```bash
git clone https://github.com/HuyDevGame1402/TicTacToe-AI-Unity.git
```

**2. Mở dự án bằng Unity**
- Mở ứng dụng **Unity Hub**
- Chọn **Add → Add project from disk**
- Trỏ đường dẫn đến thư mục vừa clone về
- Chọn phiên bản `2022.3.40f1` và mở dự án

**3. Chạy Game**
- Trong cửa sổ **Project**, tìm đến `Assets/_Project/Scenes/`
- Mở scene `MainMenu` (hoặc `Gameplay`)
- Nhấn nút **▶ Play** trên Unity Editor để trải nghiệm

> 💡 Dự án được thiết kế theo hướng **module hóa (Modular Programming)**, giúp dễ dàng mở rộng — ví dụ: thay đổi kích thước bàn cờ hoặc tích hợp thuật toán AI mới.

---

## 👤 Tác Giả (Author)

| | |
|---|---|
| **Họ và Tên** | Nguyễn Đức Huy |
| **Email** | [huyco14022004@gmail.com](mailto:huyco14022004@gmail.com) |
| **LinkedIn** | [nguyễn-đức-huy](https://www.linkedin.com/in/nguy%E1%BB%85n-%C4%91%E1%BB%A9c-huy-081a73411/) |
