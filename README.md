# 🎮 NexusKeys — Nền tảng Phân phối Game Bản quyền & License Key Trực tuyến

<p align="center">
  <img src="https://images.unsplash.com/photo-1542751371-adc38448a05e?w=1200&auto=format&fit=crop&q=80" alt="NexusKeys Hero Banner" width="100%" style="border-radius: 16px; max-height: 380px; object-fit: cover;" />
</p>

<p align="center">
  <strong>Đồ án Tốt nghiệp (Graduation Thesis) — Hệ thống Thương Mại Điện Tử Phân Phối Game Kỹ Thuật Số & License Key Tự Động</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/C%23-13.0-239120?style=for-the-badge&logo=csharp&logoColor=white" alt="C# 13" />
  <img src="https://img.shields.io/badge/Blazor-Server-512BD4?style=for-the-badge&logo=blazor&logoColor=white" alt="Blazor Server" />
  <img src="https://img.shields.io/badge/ASP.NET_Core-MVC-0078D7?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core MVC" />
  <img src="https://img.shields.io/badge/PostgreSQL-16+-4169E1?style=for-the-badge&logo=postgresql&logoColor=white" alt="PostgreSQL" />
  <img src="https://img.shields.io/badge/Entity_Framework_Core-10.0-6C257E?style=for-the-badge&logo=nuget&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/Tailwind_CSS-3.4+-06B6D4?style=for-the-badge&logo=tailwindcss&logoColor=white" alt="Tailwind CSS" />
  <img src="https://img.shields.io/badge/Docker-Multi--stage-2496ED?style=for-the-badge&logo=docker&logoColor=white" alt="Docker" />
  <img src="https://img.shields.io/badge/Tests-72%2F72%20Passed%20(100%25)-brightgreen?style=for-the-badge&logo=checkmarx&logoColor=white" alt="Tests Passed" />
  <img src="https://img.shields.io/badge/Railway-Deployed%20Live-0B0D0E?style=for-the-badge&logo=railway&logoColor=white" alt="Railway Deployed" />
  <img src="https://img.shields.io/badge/Supabase-PostgreSQL%2017-3ECF8E?style=for-the-badge&logo=supabase&logoColor=white" alt="Supabase PostgreSQL" />
</p>

---

## 🌐 TRẢI NGHIỆM TRỰC TUYẾN (LIVE WEB DEMO)

Hệ thống đã được **triển khai hoàn chỉnh trên môi trường Cloud Railway kết hợp CSDL Supabase PostgreSQL**, bạn có thể trải nghiệm trực tiếp ngay trên trình duyệt mà không cần cài đặt bất kỳ công cụ nào:

| Dịch vụ | Địa chỉ Trực tuyến (Live URL) | Trạng thái | Ghi chú Trải nghiệm |
| :--- | :--- | :---: | :--- |
| 🛒 **Web Khách Hàng (Storefront)** | [**nexuskeys-storefront-production.up.railway.app**](https://nexuskeys-storefront-production.up.railway.app) | 🟢 **Hoạt động** | Khám phá 29 game bom tấn, giỏ hàng, mua key, ví tiền |
| 🔑 **Trang Đăng Nhập Storefront** | [**nexuskeys-storefront-production.up.railway.app/login**](https://nexuskeys-storefront-production.up.railway.app/login) | 🟢 **Hoạt động** | Tích hợp nút **1-Click Demo Admin** & Google OAuth |
| 🛡️ **Cổng Quản Trị (Admin Portal)** | [**nexuskeys-admin-production.up.railway.app**](https://nexuskeys-admin-production.up.railway.app) | 🟢 **Hoạt động** | Dashboard doanh thu, kho key, đơn hàng, người dùng |
| ⚡ **Backend REST API v1** | [**nexuskeys-api-production.up.railway.app/api/v1/products**](https://nexuskeys-api-production.up.railway.app/api/v1/products) | 🟢 **Hoạt động** | API dữ liệu trả về 29 tựa game mẫu theo chuẩn REST |

> [!NOTE]
> **Hạ tầng Cloud Railway & Supabase PostgreSQL:**  
> Hệ thống được triển khai trên nền tảng Cloud **Railway** kết nối trực tiếp đến hệ quản trị cơ sở dữ liệu **Supabase PostgreSQL**. Toàn bộ dịch vụ chạy 24/7 với phản hồi tức thì.

---

### ⚡ Hướng dẫn Đánh giá & Chấm điểm Nhanh (Live Demo Walkthrough)

#### 1. Đăng nhập Quyền Quản trị viên (Admin) chỉ với 1 Cú Click:
- **Cách 1 (Từ Web Storefront):** Vào [nexuskeys-storefront-production.up.railway.app/login](https://nexuskeys-storefront-production.up.railway.app/login) $\rightarrow$ Tại khung tím **"Tài khoản Demo Admin"**, bấm nút **"👑 Đăng nhập Admin"** để vào Storefront với vai trò Administrator (Ví có sẵn **50.000.000 đ**), hoặc bấm **"⚡ Vào Admin Portal"** để chuyển thẳng sang Cổng Quản trị.
- **Cách 2 (Từ Admin Portal):** Vào [nexuskeys-admin-production.up.railway.app](https://nexuskeys-admin-production.up.railway.app) $\rightarrow$ Bấm nút **"⚡ Đăng nhập Demo Admin (1-Click)"** để vào thẳng Dashboard quản trị.

#### 2. Thử nghiệm Luồng Mua Hàng & Nhận License Key Bản Quyền Tự Động:
1. Mở trang chủ [Storefront](https://nexuskeys-storefront-production.up.railway.app), chọn một tựa game (ví dụ: *God of War Ragnarök*, *Elden Ring*, *Cyberpunk 2077*...).
2. Bấm **"Thêm vào giỏ"** $\rightarrow$ Vào **Giỏ hàng** $\rightarrow$ Bấm **"Tiến hành thanh toán"**.
3. Chọn phương thức **"Ví điện tử NexusPay"** (được trừ trực tiếp từ số dư tài khoản demo) hoặc chọn **VNPay / MoMo Sandbox**.
4. Bấm **"Xác nhận thanh toán"**: Hệ thống xử lý giao dịch và tự động cấp phát mã License Key từ kho.
5. Vào **"Tài khoản -> Quản lý License Key"** ([Library](https://nexuskeys-storefront-production.up.railway.app/profile/library)) để xem key vừa mua: Hệ thống hỗ trợ **Ẩn/Hiện mã bản quyền (Mask/Reveal)** và nút **Copy 1-Click**.

#### 3. Thử nghiệm Cổng Quản Trị (Admin Portal):
1. Đăng nhập vào [Admin Portal](https://nexuskeys-admin-production.up.railway.app).
2. Xem **Dashboard thống kê**: Doanh thu, số lượng đơn hàng, người dùng, biểu đồ trực quan, cảnh báo key sắp hết (*Low-stock alerts*).
3. Thử các phân hệ:
   - **Kho License Key:** Xem danh sách mã bản quyền, trạng thái (`Available`, `Sold`), thử tính năng nhập thêm key theo lô.
   - **Sản phẩm:** Quản lý danh mục game, cấu hình thông số phần cứng tối thiểu / đề nghị.
   - **Đơn hàng:** Tra soát lịch sử hóa đơn và mã key đã phát hành cho từng khách.
   - **Mã giảm giá & Khuyến mãi:** Tạo voucher giảm giá %, số tiền cố định.
   - **Người dùng & Phân quyền:** Quản lý quyền hạn `Administrator`, `Developer`, `Staff`, `Customer`.

#### 4. Thử nghiệm Trợ lý Trí tuệ Nhân tạo (Gemini AI Copilot):
- Bấm vào biểu tượng **Chatbot AI** ở góc dưới màn hình Storefront để hỏi đáp về cấu hình máy tính, yêu cầu tư vấn game hoặc hỏi cách kích hoạt mã bản quyền.

---

## 👑 Bảng Tài khoản Demo Trải Nghiệm (Demo Accounts)

Hệ thống đã nạp sẵn dữ liệu mẫu (Seeded Data) với 29 tựa game bom tấn và các tài khoản phân quyền đầy đủ số dư:

| Vai trò | Email đăng nhập | Mật khẩu | Số dư ví | Quyền hạn & Mục đích kiểm thử |
| :--- | :--- | :---: | :---: | :--- |
| 👑 **Administrator** | `admin@nexuskeys.com` | `Admin123!` | **50.000.000 đ** | Toàn quyền Storefront & Admin Portal, kho key, đơn hàng, doanh thu |
| 🛡️ **Staff** | `staff@nexuskeys.com` | `Staff123!` | **20.000.000 đ** | Vận hành đơn hàng, duyệt kho key, hỗ trợ xử lý vé khiếu nại |
| 💻 **Developer** | `dev@cdprojekt.com` | `Dev123!` | **12.000.000 đ** | Quản lý danh mục game phát hành và theo dõi báo cáo doanh số |
| 🎮 **Customer** | `gamer99@gmail.com` | `User123!` | **2.500.000 đ** | Mua sắm game, nạp tiền ví, nhận key, đánh giá và bình luận |

---

## 📖 1. Giới thiệu Đề tài (Project Overview)

**NexusKeys** là đồ án tốt nghiệp hệ thống thương mại điện tử chuyên biệt phục vụ phân phối bản quyền trò chơi điện tử và phần mềm kỹ thuật số trực tuyến. Hệ thống giải quyết trọn vẹn bài toán từ khâu khám phá sản phẩm, giao dịch thanh toán đa kênh tự động, kích hoạt và bàn giao License Key tức thì theo thời gian thực (Zero Key-Collision), cho đến quản lý hậu mãi và tích hợp trợ lý trí tuệ nhân tạo (AI Copilot) hỗ trợ người mua.

### 🎯 Các trụ cột kỹ thuật nổi bật:
- **Kiến trúc Clean Architecture đa tầng:** Phân tách rõ ràng giữa Core Business Rules, Infrastructure, API Contract và Presentation Layers.
- **Giao License Key tức thì & Chống bán trùng:** Cơ chế giữ chỗ (reserve), khóa bi quan/lạc quan (concurrency control) đảm bảo không bao giờ phát hành trùng lặp mã kích hoạt khi nhiều người mua cùng lúc.
- **Tự động hóa hoàn tiền / hủy đơn hết hạn:** `OrderCleanupService` chạy ngầm giải phóng key và hủy đơn hàng quá hạn 15 phút chưa thanh toán.
- **Thanh toán đa cổng tích hợp:** Hỗ trợ **VNPay** (Sandbox VNPAY-QR, Thẻ nội địa ATM, Thẻ quốc tế), **MoMo Gateway**, và **Ví điện tử nội bộ NexusPay**.
- **Trợ lý ảo AI Copilot:** Tích hợp **Google Gemini AI** hỗ trợ tra cứu thông số game, tư vấn cấu hình phần cứng phù hợp và giải đáp thắc mắc khách hàng.
- **Trải nghiệm Single Sign-On (SSO Bridge):** Đồng bộ phiên đăng nhập liền mạch giữa Web Khách hàng (Storefront) và Cổng Quản trị (Admin Portal).
- **Hệ thống Kiểm thử vững chắc:** Bộ 72 bài kiểm thử tự động (Contract Tests, Unit Tests, Integration Tests) đảm bảo chất lượng vận hành 100%.

---

## 🏗️ 2. Kiến trúc Hệ thống (System Architecture)

Dự án được xây dựng theo chuẩn **Clean Architecture** kết hợp mô hình phân tán dịch vụ (Modular Monolith / Service-Oriented):

```mermaid
flowchart TD
    ClientBrowser["🌐 Trình duyệt Người dùng & Quản trị viên"]

    subgraph PresentationLayer ["Tầng Giao Diện (Presentation Layer)"]
        Storefront["🎮 NexusKeys.Storefront<br/>(Blazor Server Interactive - Port 5205)"]
        AdminPortal["🛡️ NexusKeys.Admin<br/>(ASP.NET Core MVC + Tailwind - Port 3001)"]
    end

    subgraph ApplicationLayer ["Tầng Ứng Dụng & Điều Phối (Application & API Layer)"]
        ApiGateway["⚡ NexusKeys.Api<br/>(REST API v1 + SignalR Hubs - Port 5021)"]
        SignalR["🔔 SignalR Hub (/hubs/nexus)<br/>Đồng bộ Realtime Giỏ hàng & Số dư ví"]
        BackgroundWorker["⏱️ OrderCleanupService<br/>Thu hồi Key & Hủy đơn quá hạn"]
    end

    subgraph InfrastructureLayer ["Tầng Hạ Tầng (Infrastructure Layer)"]
        DbAccess["📦 NexusKeys.Infrastructure<br/>(EF Core + Npgsql DataSource)"]
        VNPayModule["💳 VNPay Integration (SHA512)"]
        MoMoModule["📱 MoMo Gateway (HMAC-SHA256)"]
        GeminiModule["🤖 Google Gemini AI Service"]
    end

    subgraph DomainLayer ["Tầng Nghiệp Vụ Cốt Lõi (Domain Layer)"]
        DomainEntities["💎 NexusKeys.Domain<br/>(Entities, Enums, Business Rules)"]
    end

    subgraph PersistenceLayer ["Tầng Lưu Trữ & Dịch Vụ Ngoài"]
        PostgresDB[("🐘 PostgreSQL Database<br/>(Supabase Cloud / Local)")]
        ExternalAPIs["☁️ VNPay Sandbox / MoMo API / Google AI Studio"]
    end

    ClientBrowser -->|"HTTPS"| Storefront
    ClientBrowser -->|"HTTPS"| AdminPortal
    Storefront -->|"REST v1 / SignalR"| ApiGateway
    AdminPortal -->|"REST v1 / SSO Bridge"| ApiGateway
    AdminPortal <-->|"SSO Token Bridge"| Storefront

    ApiGateway --> SignalR
    ApiGateway --> BackgroundWorker
    ApiGateway --> DbAccess
    DbAccess --> DomainEntities

    DbAccess --> VNPayModule
    DbAccess --> MoMoModule
    DbAccess --> GeminiModule

    DbAccess -->|"Connection Pooling"| PostgresDB
    VNPayModule & MoMoModule & GeminiModule --> ExternalAPIs
```

### 📂 Cấu trúc Thư mục Solution:

```text
datn/
├── src/
│   ├── NexusKeys.Domain/            # Thực thể lõi (User, Product, Order, ProductKey, Review, Coupon...)
│   │   ├── Entities/                # Domain Entities có quan hệ chặt chẽ
│   │   └── Enums/                   # Trạng thái đơn hàng, phân quyền, trạng thái key
│   ├── NexusKeys.Infrastructure/    # Cài đặt công nghệ & Dịch vụ ngoài
│   │   ├── Data/                    # GameStoreDbContext, DbInitializer (Seed 29 games & accounts)
│   │   ├── BackgroundTasks/         # OrderCleanupService (Worker tự động thu hồi key sau 15p)
│   │   └── Services/                # Tích hợp VNPay, MoMo, Gemini AI, Email SMTP
│   ├── NexusKeys.Api/               # REST API Endpoint v1 theo chuẩn RFC 7807
│   │   ├── Endpoints/               # Identity, Products, Orders, Checkout, Wishlist, Reviews...
│   │   ├── Hubs/                    # SignalR Hubs phục vụ thông báo trực tiếp
│   │   └── Middleware/              # ErrorHandlingMiddleware, RateLimiting, BearerAuth
│   ├── NexusKeys.Storefront/        # Web Bán Hàng Khách Hàng (Blazor Server .NET 10)
│   │   ├── Components/Pages/        # Home, Products, ProductDetail, Cart, Checkout, Profile, Library
│   │   ├── ViewModels/              # MVVM State Management (Auth, Cart, Wishlist, Product)
│   │   └── wwwroot/                 # Stylesheet Dark theme, Google SSO Interop, Admin Bridge
│   └── NexusKeys.Admin/             # Cổng Quản Trị Hệ Thống (ASP.NET Core MVC)
│       ├── Controllers/             # Dashboard, Products, Orders, Keys, Users, Coupons, Support
│       ├── Views/                   # Giao diện quản trị hiện đại (Tailwind CSS, FontAwesome 6)
│       └── Middleware/              # AdminAuthMiddleware, RBAC Access Verification
├── tests/
│   └── GameStore.API.ProductKeyTests/ # 72 Unit, Contract & Integration Tests tự động
├── docs/
│   ├── REST_API_V1.md               # Đặc tả chi tiết chuẩn hợp đồng RESTful API v1
│   ├── NEXUS_UI.md                  # Hướng dẫn Design System & Tokens giao diện
│   └── UI_UX_MASTER_PLAN.md         # Báo cáo đánh giá và kế hoạch tối ưu trải nghiệm người dùng
├── Dockerfile.api                   # Multi-stage Dockerfile cho Backend REST API
├── Dockerfile.frontend              # Multi-stage Dockerfile cho Storefront Blazor
├── Dockerfile.backend               # Multi-stage Dockerfile cho Admin Management Portal
├── render.yaml                      # Render Infrastructure as Code (Blueprint)
└── GameStore.slnx                   # File Solution điều phối toàn bộ dự án
```

---

## ✨ 3. Các Phân hệ & Tính năng Chi tiết (Core Modules)

### 3.1. Phân hệ Web Khách hàng (Customer Storefront)
- **Giao diện Gaming Dark-Theme cao cấp:** Thiết kế tối ưu theo ngôn ngữ Epic Games Store / Steam, hỗ trợ chuẩn WCAG 2.1 AA.
- **Khám phá Danh mục Sản phẩm:**
  - Hero Carousel tự động chuyển slide các tựa game bom tấn.
  - Bộ sưu tập Flash Sale, Top Bán Chạy, Game Mới Phát Hành, Trò chơi Miễn phí.
  - Bộ lọc đa chiều: Tìm kiếm tức thời (Debounced Search), lọc theo thể loại (Action, RPG, Strategy...), khoảng giá và hệ điều hành (Windows, macOS, Linux).
- **Trang Chi tiết Trò chơi (Product Details):**
  - Gallery truyền thông: Trailer video YouTube nhúng, ảnh chụp màn hình độ phân giải cao.
  - Bảng cấu hình phần cứng chi tiết: Tối thiểu (Minimum) & Đề nghị (Recommended) bao gồm CPU, GPU, RAM, DirectX, dung lượng ổ cứng.
  - Đánh giá sao (1-5 sao) và mục bình luận trao đổi giữa các game thủ.
- **Quy trình Mua hàng & Thanh toán (Cart & Checkout):**
  - Giỏ hàng thời gian thực: Áp dụng mã Voucher / Coupon giảm giá theo % hoặc tiền mặt cố định.
  - Đa kênh thanh toán tự động:
    - **VNPay Sandbox:** Quét mã VNPAY-QR, thẻ ATM nội địa tất cả ngân hàng, thẻ quốc tế.
    - **MoMo Gateway:** Cổng ví MoMo với chữ ký số HMAC-SHA256 bảo mật.
    - **Ví nội bộ NexusPay:** Thanh toán tức thời trừ trực tiếp từ số dư tài khoản người dùng.
- **Kho Game Cá Nhân & Quản lý Bản Quyền (My Library):**
  - Lưu trữ vĩnh viễn các tựa game đã mua kèm mã Serial / License Key.
  - Tính năng **Ẩn/Hiện License Key (Mask/Reveal)** và nút **Copy 1-Click** tiện lợi, bảo mật.
- **Trung tâm Tài khoản (User Dashboard):**
  - Xem và cập nhật thông tin cá nhân, thay đổi mật khẩu, theo dõi lịch sử đơn hàng và biến động số dư ví.
  - Chức năng nạp tiền ví NexusPay trực tuyến.
- **Trợ lý AI Trò chơi (Gemini AI Assistant):**
  - Tích hợp mô hình Gemini AI giúp người chơi kiểm tra xem cấu hình máy của mình có chơi mượt tựa game mong muốn hay không, gợi ý game tương đồng theo sở thích.

---

### 3.2. Phân hệ Quản trị Hệ thống (Admin Management Portal)
- **Bảng điều khiển Thống kê (Dashboard Analytics):**
  - Biểu đồ tổng doanh thu theo chu kỳ, số đơn hàng thành công, số người dùng mới đăng ký.
  - Cảnh báo tự động lượng License Key sắp hết trong kho (Low-Stock Alerts).
- **Quản lý Sản phẩm (Catalog Management):**
  - Thêm mới, chỉnh sửa, ẩn/hiện sản phẩm game và phần mềm.
  - Quản lý media, ảnh bìa capsule, ảnh hero, thông số cấu hình phần cứng chi tiết.
- **Quản lý Kho License Key (Digital Key Vault):**
  - Nhập key hàng loạt (Batch Import), phân loại theo từng game.
  - Quản lý trạng thái key: `Available` (sẵn sàng), `Sold` (đã bàn giao), `Revoked` (thu hồi).
  - Tự động gán mã bản quyền cho khách hàng ngay khi cổng thanh toán xác nhận thành công (IPN).
- **Quản lý Đơn hàng (Orders Management):**
  - Theo dõi danh sách đơn hàng toàn hệ thống (`Pending`, `Completed`, `Failed`, `Cancelled`).
  - Xem chi tiết từng hóa đơn, mã giao dịch cổng thanh toán và danh sách License Key đã xuất.
- **Quản lý Người dùng & Phân quyền (RBAC):**
  - Phân cấp 4 vai trò: `Administrator` (toàn quyền), `Developer` (quản lý game phát hành), `Staff` (vận hành đơn & hỗ trợ), `Customer` (khách mua hàng).
  - Khóa (Lock) hoặc mở khóa tài khoản người dùng vi phạm chính sách.
- **Khuyến mãi & Mã giảm giá (Coupons & Promotions):**
  - Thiết lập chiến dịch giảm giá, tạo mã voucher theo % hoặc số tiền cố định, cấu hình số lượt sử dụng tối đa và thời gian hiệu lực.
- **Trung tâm Hỗ trợ Khách hàng (Support Ticket System):**
  - Tiếp nhận khiếu nại, sự cố kích hoạt key từ khách hàng.
  - Nhân viên quản trị phản hồi và cập nhật trạng thái phiếu hỗ trợ trực tiếp.
- **Nhật ký Kiểm toán (Audit Logs):**
  - Ghi nhận lịch sử mọi thao tác nhạy cảm: thay đổi giá, xuất key thủ công, sửa thông tin người dùng, điều chỉnh cấu hình hệ thống.
- **Đăng nhập Độc lập & 1-Click Demo:**
  - Trang đăng nhập riêng biệt tại `/Auth/Login` có sẵn tính năng **👑 1-Click Demo Admin** để kiểm tra nhanh hệ thống.

---

### 3.3. Phân hệ Backend RESTful API & Dịch vụ Nền tảng (NexusKeys.Api)
- **RESTful API v1 Chuẩn mực:**
  - Toàn bộ endpoint được định tuyến tường minh qua tiền tố `/api/v1/...`.
  - Phản hồi lỗi chuẩn định dạng RFC 7807 `application/problem+json` kèm `traceId` hỗ trợ gỡ lỗi.
- **Bảo mật & Xác thực:**
  - Cơ chế JSON Web Token (JWT) Bearer kết hợp Refresh Token lưu trữ bảo mật.
  - Tích hợp Google Identity Services (OAuth 2.0 Google SSO).
  - Băm mật khẩu bằng thuật toán công nghiệp **BCrypt**.
- **Xử lý Đơn hàng Ngầm (Background Order Cleanup Service):**
  - Background Service chạy định kỳ quét các đơn hàng ở trạng thái `Pending` quá hạn 15 phút.
  - Tự động thu hồi các License Key đã tạm khóa (reservation) trở về kho chung và đánh dấu đơn hàng `Failed`.
- **Kênh Truyền Thông Thời Gian Thực (SignalR):**
  - Endpoint WebSocket `/hubs/nexus` truyền dữ liệu biến động tức thì tới giao diện người dùng.

---

## 🚀 4. Hướng dẫn Khởi chạy ở Môi trường Local (Local Development)

### 4.1. Yêu cầu Tiên quyết (Prerequisites)
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL 16+](https://www.postgresql.org/download/) (hoặc sử dụng dịch vụ PostgreSQL Cloud như Supabase/Railway)
- [Git](https://git-scm.com/)

### 4.2. Các bước Cài đặt & Khởi chạy

#### Bước 1: Clone kho mã nguồn
```bash
git clone https://github.com/kynhungvanlaky-max/StoreApp.git
cd StoreApp
```

#### Bước 2: Cấu hình Chuỗi kết nối Cơ sở dữ liệu
Bạn có thể cấu hình thông qua biến môi trường `DATABASE_URL` hoặc `ConnectionStrings:DefaultConnection`:
```powershell
# Ví dụ cấu hình biến môi trường PostgreSQL trong PowerShell:
$env:DATABASE_URL = "Host=localhost;Port=5432;Database=gamestore_db;Username=postgres;Password=YourPassword;SSL Mode=Prefer;"
```

#### Bước 3: Biên dịch toàn bộ Solution & Kiểm thử
```powershell
# Build toàn bộ các project
dotnet build GameStore.slnx

# Chạy toàn bộ 72 Unit & Integration Tests
dotnet test tests/GameStore.API.ProductKeyTests/GameStore.API.ProductKeyTests.csproj
```

#### Bước 4: Khởi chạy đồng thời 3 dịch vụ

Mở 3 cửa sổ terminal riêng biệt và thực thi các lệnh sau:

* **Terminal 1 — Backend REST API (Port 5021):**
  ```powershell
  dotnet run --project src/NexusKeys.Api/NexusKeys.Api.csproj --urls "http://localhost:5021"
  ```
  *(Khi khởi động lần đầu, hệ thống sẽ tự động khởi tạo bảng và seed 29 game mẫu cùng các tài khoản demo)*

* **Terminal 2 — Customer Storefront (Port 5205):**
  ```powershell
  $env:ApiSettings__BaseUrl = "http://localhost:5021/"
  dotnet run --project src/NexusKeys.Storefront/NexusKeys.Storefront.csproj --urls "http://localhost:5205"
  ```

* **Terminal 3 — Admin Management Portal (Port 3001):**
  ```powershell
  $env:ApiSettings__BaseUrl = "http://localhost:5021/"
  $env:AppSettings__FrontendBaseUrl = "http://localhost:5205"
  dotnet run --project src/NexusKeys.Admin/NexusKeys.Admin.csproj --urls "http://localhost:3001"
  ```

Sau khi chạy, truy cập trình duyệt tại:
- **Web Mua Hàng Local:** [http://localhost:5205](http://localhost:5205)
- **Trang Đăng Nhập Local:** [http://localhost:5205/login](http://localhost:5205/login)
- **Cổng Quản Trị Local:** [http://localhost:3001](http://localhost:3001)
- **API Swagger / Endpoint Local:** [http://localhost:5021/api/v1/products](http://localhost:5021/api/v1/products)

---

## ☁️ 5. Hướng dẫn Triển khai Cloud (Cloud Deployment Guide)

Hệ thống được thiết kế theo chuẩn microservices container hóa (Docker Multi-stage), vận hành thực tế 24/7 trên nền tảng **Railway** kết hợp cơ sở dữ liệu **Supabase PostgreSQL 17**.

### 5.1. Kiến trúc Triển khai trên Railway & Supabase:
1. **Database:** CSDL đám mây **Supabase PostgreSQL 17** với khả năng mở rộng cao, kết nối trực tiếp hoặc qua Connection Pooler.
2. **API Service (`nexuskeys-api`):** Web Service Docker xây dựng từ `Dockerfile.api`, lắng nghe cổng `5021`, tích hợp EF Core tự động khởi tạo bảng (`CreateTables`) và nạp dữ liệu mẫu (`Seed`).
3. **Storefront Service (`nexuskeys-storefront`):** Web Service Docker xây dựng từ `Dockerfile.frontend`, lắng nghe cổng `5205`, giao tiếp REST API v1 và SignalR với Backend API.
4. **Admin Portal Service (`nexuskeys-admin`):** Web Service Docker xây dựng từ `Dockerfile.backend`, lắng nghe cổng `3001`, tích hợp SSO Token Bridge chuyển hướng xác thực an toàn.

### 5.2. Các biến môi trường cần lưu ý trên Railway:

| Service | Tên Biến Môi Trường | Giá trị chuẩn | Mục đích |
| :--- | :--- | :--- | :--- |
| **`nexuskeys-api`** | `DATABASE_URL` | `Host=db.<ref>.supabase.co;Port=5432;...;SSL Mode=Require;Trust Server Certificate=true;` | Kết nối CSDL PostgreSQL Supabase |
| **`nexuskeys-api`** | `Jwt__Key` | Chuỗi bí mật >= 32 ký tự | Ký mã hóa JWT Bearer Token |
| **`nexuskeys-api`** | `PORT` | `5021` | Cổng HTTP lắng nghe của container API |
| **`nexuskeys-api`** | `AdminPortal__BaseUrl` | `https://nexuskeys-admin-production.up.railway.app` | URL Cổng Quản trị phục vụ CORS và chuyển hướng |
| **`nexuskeys-api`** | `Storefront__BaseUrl` | `https://nexuskeys-storefront-production.up.railway.app` | URL Web Khách hàng phục vụ CORS |
| **`nexuskeys-storefront`** | `PORT` | `5205` | Cổng HTTP lắng nghe của Storefront |
| **`nexuskeys-storefront`** | `ApiSettings__BaseUrl` | `https://nexuskeys-api-production.up.railway.app/` | Gọi Backend REST API v1 |
| **`nexuskeys-storefront`** | `AdminPortal__BaseUrl` | `https://nexuskeys-admin-production.up.railway.app/` | Chuyển tiếp người dùng qua SSO Bridge vào Admin |
| **`nexuskeys-admin`** | `PORT` | `3001` | Cổng HTTP lắng nghe của Admin Portal |
| **`nexuskeys-admin`** | `ApiSettings__BaseUrl` | `https://nexuskeys-api-production.up.railway.app/` | Admin xác thực & truy xuất dữ liệu |
| **`nexuskeys-admin`** | `AppSettings__FrontendBaseUrl` | `https://nexuskeys-storefront-production.up.railway.app/` | Liên kết quay lại trang chủ Cửa hàng |

### 5.3. Quy trình Triển khai Tự động (CI/CD):
- Mỗi khi có commit mới được đẩy (push) lên nhánh `main` của kho mã nguồn GitHub [kynhungvanlaky-max/StoreApp](https://github.com/kynhungvanlaky-max/StoreApp), Railway sẽ tự động kích hoạt tiến trình build Dockerfile đa tầng và deploy không gián đoạn (Zero-Downtime Deployment).
- Hệ thống hỗ trợ Blueprint `render.yaml` dự phòng cho các môi trường triển khai container khác.

---

## 🧪 6. Kiểm thử & Đảm bảo Chất lượng (Testing & QA)

Dự án áp dụng quy trình kiểm thử tự động nghiêm ngặt với **72 bài test** được cấu hình trong `tests/GameStore.API.ProductKeyTests`:

```text
Passed!  - Failed: 0, Passed: 72, Skipped: 0, Total: 72 (100% Passed)
```

### Các nhóm kiểm thử chính:
- **Contract Tests (Đặc tả Hợp đồng REST API v1):** Xác thực định dạng route `/api/v1/...`, cấu trúc ProblemDetails RFC 7807, mã trạng thái HTTP (200, 201, 204, 400, 401, 403, 404, 409).
- **Concurrency & Key-Reservation Tests:** Kiểm thử khả năng chịu tải khi nhiều người dùng cùng bấm mua chiếc key cuối cùng của một tựa game (ngăn chặn Race Condition và Double-Spending).
- **Payment Lifecycle Tests:** Kiểm thử toàn bộ vòng đời đơn hàng: Tạo đơn $\rightarrow$ Chờ thanh toán $\rightarrow$ Xác nhận IPN $\rightarrow$ Bàn giao License Key $\rightarrow$ Hủy đơn khi quá hạn.
- **Role-Based Access Control (RBAC) Tests:** Đảm bảo khách hàng không thể can thiệp vào các tài nguyên quản trị, kho key hoặc đơn hàng của người khác.

---

## 📚 7. Tài liệu Kỹ thuật Tham khảo

- [Đặc tả Hợp đồng REST API v1 (docs/REST_API_V1.md)](docs/REST_API_V1.md): Chi tiết từng Endpoint, Request/Response payload mẫu.
- [Hệ thống Thiết kế Nexus UI (docs/NEXUS_UI.md)](docs/NEXUS_UI.md): Bảng mã màu, kiểu chữ, Design Tokens.
- [Kế hoạch Điều phối UI/UX Toàn diện (docs/UI_UX_MASTER_PLAN.md)](docs/UI_UX_MASTER_PLAN.md): Báo cáo tiêu chuẩn tiếp cận WCAG 2.1 AA.

---

## 👥 8. Thông tin Đồ án & Tác giả (Thesis Information)

- **Đề tài:** Xây dựng hệ thống thương mại điện tử phân phối game bản quyền và license key trực tuyến NexusKeys.
- **Hệ thống:** Clean Architecture, .NET 10, Blazor Server, ASP.NET Core MVC, PostgreSQL, Docker.
- **Mã nguồn:** [GitHub Repository](https://github.com/kynhungvanlaky-max/StoreApp)
- **Bản quyền:** © 2026 NexusKeys. Mọi quyền được bảo lưu.
