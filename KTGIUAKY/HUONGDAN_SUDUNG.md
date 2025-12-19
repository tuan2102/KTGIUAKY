# H??NG D?N S? D?NG ?NG D?NG QU?N LÝ TÌNH HÌNH D?CH COVID-19

## ?? M?C L?C
1. [Yêu c?u h? th?ng](#1-yêu-c?u-h?-th?ng)
2. [Cài ??t Database](#2-cài-??t-database)
3. [C?u hình Connection String](#3-c?u-hình-connection-string)
4. [Các ch?c n?ng ?ã hoàn thành](#4-các-ch?c-n?ng-?ã-hoàn-thành)
5. [Phím t?t](#5-phím-t?t)
6. [Demo các tính n?ng](#6-demo-các-tính-n?ng)

---

## 1. Yêu c?u h? th?ng
- Visual Studio 2019 ho?c m?i h?n
- .NET Framework 4.8
- SQL Server 2019 Express ho?c m?i h?n
- Entity Framework 6

---

## 2. Cài ??t Database

### B??c 1: Ch?y Script SQL
1. M? SQL Server Management Studio (SSMS)
2. K?t n?i: `LAPTOP-BQ356RG3\SQLEXPRESS03` (ho?c SQL Server c?a b?n)
3. M? file `KTGIUAKY\Database\CreateDatabase.sql`
4. Execute (F5)

### B??c 2: Ki?m tra
- Database: `QUANLYTINHHINHDICHBENH`
- B?ng `TrangThai`: 4 b?n ghi
- B?ng `DiaPhuong`: 5 b?n ghi

---

## 3. C?u hình Connection String

File: `KTGIUAKY\App.config`

N?u SQL Server khác, s?a:
```xml
<add name="Model1" 
     connectionString="data source=TÊN_SERVER_C?A_B?N;..." />
```

Ví d?: `localhost\SQLEXPRESS`, `.`, `(local)\SQLEXPRESS`

---

## 4. Các ch?c n?ng ?ã hoàn thành

### ? **4.1. Nút "Thêm" (1.5?)**

**Các ki?m tra:**
- ? B?t bu?c nh?p ??y ??: Mã ?P, Tên ?P, S? ca nhi?m (0.25?)
- ? Mã ?P ph?i là **3 ký t?** (0.25?)
- ? S? ca nhi?m ph?i **? 0** (0.25?)
- ? Thêm vào CSDL và thông báo "Thêm m?i thành công!" (0.5?)
- ? C?p nh?t DataGridView (0.25?)
- ? Reset form v? m?c ??nh (0.25?)

---

### ? **4.2. Nút "C?p nh?t" (1.5?)**

**Các ki?m tra:**
- ? Ki?m tra mã ?P t?n t?i (0.25?)
  - Không t?n t?i ? "Không tìm th?y thông tin ??a ph??ng"
  
- ? **C?nh báo YES/NO khi thay ??i tr?ng thái** (0.5?)
  - Ch? hi?n th? khi **CÓ** thay ??i tr?ng thái
  - N?i dung: "??a ph??ng có s? thay ??i t? {c?} -> {m?i}?"
  - Ví d?: "...t? Bình th??ng -> Bình th??ng M?i?"
  - Click NO ? Không c?p nh?t

- ? C?p nh?t CSDL và thông báo "C?p nh?t thành công!" (0.5?)
- ? C?p nh?t DataGridView (0.25?)
- ? Reset form (0.25?)

---

### ? **4.3. Menu "S?p x?p theo s? ca nhi?m" (F1) - 0.5?**

**Cách ho?t ??ng:**
- ? L?n 1: S?p x?p **GI?M D?N** (cao ? th?p) (0.25?)
- ? L?n 2: S?p x?p **T?NG D?N** (th?p ? cao) (0.25?)
- ? Ti?p t?c: Xen k? gi?a t?ng/gi?m

**Ví d?:**
```
L?n 1 (F1): SGN(1140) ? BDU(521) ? DON(499) ? DAK(254) ? HNO(0)
L?n 2 (F1): HNO(0) ? DAK(254) ? DON(499) ? BDU(521) ? SGN(1140)
L?n 3 (F1): L?i gi?m d?n...
```

---

### ? **4.4. Menu "Các ??a ph??ng nhóm nguy c?" (F2) - 0.5?**

**Ch?c n?ng:**
- ? Hi?n th? các ??a ph??ng **KHÔNG** ? tr?ng thái "Bình th??ng"
- ? Bao g?m: "Bình th??ng M?i", "Cách ly xã h?i", "Phong t?a ch?t ch?"
- ? Popup thông báo s? l??ng

**Ví d? v?i d? li?u m?u:**
- Hi?n th?: BDU, DAK, DON, SGN (4 ??a ph??ng)
- Không hi?n th?: HNO (vì tr?ng thái "Bình th??ng")
- Popup: "Có 4 ??a ph??ng nhóm nguy c?"

---

### ? **4.5. Menu "Xu?t Báo cáo" (Ctrl+R)**

**N?i dung báo cáo:**
1. Th?ng kê t?ng quan
   - T?ng s? ??a ph??ng
   - T?ng s? ca nhi?m m?i

2. Th?ng kê theo tr?ng thái
   - M?i tr?ng thái: S? l??ng ??a ph??ng, T?ng ca

3. Chi ti?t t?ng ??a ph??ng
   - S?p x?p theo s? ca nhi?m gi?m d?n
   - Format b?ng ??p

**File xu?t:**
- Tên: `BaoCao_Covid19_YYYYMMDD_HHMMSS.txt`
- Encoding: UTF-8
- T? ??ng m? sau khi l?u

---

## 5. Phím t?t

| Phím | Ch?c n?ng |
|------|-----------|
| **F1** | S?p x?p theo s? ca nhi?m (xen k? t?ng/gi?m) |
| **F2** | Hi?n th? ??a ph??ng nguy c? |
| **Ctrl+R** | Xu?t báo cáo |

---

## 6. Demo các tính n?ng

### ?? **Demo 1: Thêm ??a ph??ng m?i**

```
B??c 1: Nh?p thông tin
  - Mã ?P: DNA (3 ký t?)
  - Tên ?P: ?à N?ng
  - S? ca nhi?m: 150
  - Tr?ng Thái: Cách ly xã h?i

B??c 2: Click "Thêm"

K?t qu?:
  ? Popup: "Thêm m?i thành công!"
  ? DataGridView c?p nh?t, có thêm dòng "DNA - ?à N?ng"
  ? Form reset v? tr?ng
```

---

### ?? **Demo 2: C?p nh?t v?i thay ??i tr?ng thái**

```
B??c 1: Click vào dòng "HNO - Hà N?i" trong DataGridView
  ? Thông tin t? ??ng load lên form

B??c 2: Thay ??i
  - S? ca nhi?m: 50
  - Tr?ng Thái: "Bình th??ng M?i" (thay ??i t? "Bình th??ng")

B??c 3: Click "C?p nh?t"

K?t qu?:
  ? Popup YES/NO: "??a ph??ng có s? thay ??i t? Bình th??ng -> Bình th??ng M?i?"
  ? Click YES
  ? Popup: "C?p nh?t thành công!"
  ? DataGridView c?p nh?t
  ? Form reset
```

---

### ?? **Demo 3: C?p nh?t KHÔNG thay ??i tr?ng thái**

```
B??c 1: Click "BDU - Bình D??ng"
B??c 2: ??i s? ca: 521 ? 600
B??c 3: Gi? nguyên tr?ng thái: "Bình th??ng M?i"
B??c 4: Click "C?p nh?t"

K?t qu?:
  ? KHÔNG có popup YES/NO (vì không ??i tr?ng thái)
  ? C?p nh?t tr?c ti?p
  ? Popup: "C?p nh?t thành công!"
```

---

### ?? **Demo 4: S?p x?p F1**

```
Nh?n F1 l?n 1:
  SGN (1140)
  BDU (521)
  DON (499)
  DAK (254)
  HNO (0)

Nh?n F1 l?n 2:
  HNO (0)
  DAK (254)
  DON (499)
  BDU (521)
  SGN (1140)

Nh?n F1 l?n 3:
  ? L?i gi?m d?n nh? l?n 1
```

---

### ?? **Demo 5: ??a ph??ng nguy c? F2**

```
Nh?n F2:

DataGridView ch? hi?n th?:
  1. BDU - Bình D??ng - 521 - Bình th??ng M?i
  2. DAK - ??k L?k - 254 - Cách ly xã h?i
  3. DON - ??ng Nai - 499 - Phong t?a ch?t ch?
  4. SGN - Tp. HCM - 1140 - Bình th??ng M?i

Popup: "Có 4 ??a ph??ng nhóm nguy c?"

(Không hi?n th? HNO vì tr?ng thái "Bình th??ng")
```

---

### ?? **Demo 6: Xu?t báo cáo Ctrl+R**

```
B??c 1: Nh?n Ctrl+R

B??c 2: Ch?n Desktop ?? l?u

B??c 3: File t? ??ng m?

N?i dung file:
========================================
    BÁO CÁO TÌNH HÌNH D?CH COVID-19
========================================
Ngày xu?t báo cáo: 15/12/2024 14:30:25

TH?NG KÊ T?NG QUAN:
- T?ng s? ??a ph??ng: 5
- T?ng s? ca nhi?m m?i: 2414

TH?NG KÊ THEO TR?NG THÁI:
- Bình th??ng: 1 ??a ph??ng, 0 ca
- Bình th??ng M?i: 2 ??a ph??ng, 1661 ca
- Cách ly xã h?i: 1 ??a ph??ng, 254 ca
- Phong t?a ch?t ch?: 1 ??a ph??ng, 499 ca

CHI TI?T CÁC ??A PH??NG:
----------------------------------------------------------------
Mã ?P    Tên ??a Ph??ng        Ca nhi?m    Tr?ng Thái
----------------------------------------------------------------
SGN       Tp. HCM                   1140    Bình th??ng M?i
BDU       Bình D??ng                 521    Bình th??ng M?i
DON       ??ng Nai                   499    Phong t?a ch?t ch?
DAK       ??k L?k                    254    Cách ly xã h?i
HNO       Hà N?i                       0    Bình th??ng
----------------------------------------------------------------
```

---

## 7. D? li?u m?u trong Database

### B?ng TrangThai (4 b?n ghi)
| MaTT | TenTT | GhiChu |
|------|-------|--------|
| 1 | Bình th??ng | Tình hình bình th??ng |
| 2 | Bình th??ng M?i | Bình th??ng theo quy ??nh m?i |
| 3 | Cách ly xã h?i | Th?c hi?n cách ly xã h?i |
| 4 | Phong t?a ch?t ch? | Th?c hi?n phong t?a nghiêm ng?t |

### B?ng DiaPhuong (5 b?n ghi)
| MaDP | TenDP | SoCaNhiemMoi | MaTT | TrangThai |
|------|-------|--------------|------|-----------|
| BDU | Bình D??ng | 521 | 2 | Bình th??ng M?i |
| DAK | ??k L?k | 254 | 3 | Cách ly xã h?i |
| DON | ??ng Nai | 499 | 4 | Phong t?a ch?t ch? |
| HNO | Hà N?i | 0 | 1 | Bình th??ng |
| SGN | Tp. HCM | 1140 | 2 | Bình th??ng M?i |

---

## 8. Troubleshooting

### ? L?i: "Cannot open database"
**Nguyên nhân:** SQL Server không ch?y ho?c sai tên server

**Gi?i pháp:**
1. Ki?m tra SQL Server ?ang ch?y
2. S?a connection string trong `App.config`
3. Ch?y l?i script `CreateDatabase.sql`

---

### ? L?i: "Login failed for user"
**Nguyên nhân:** Không có quy?n truy c?p

**Gi?i pháp:**
- S? d?ng Windows Authentication
- Ki?m tra quy?n trong SQL Server

---

### ? Form không load d? li?u
**Nguyên nhân:** Database tr?ng ho?c connection string sai

**Gi?i pháp:**
1. Ki?m tra connection string
2. Ch?y script SQL ?? t?o d? li?u m?u
3. Restart ?ng d?ng

---

## 9. Tóm t?t ?i?m s?

| STT | Ch?c n?ng | ?i?m | Tr?ng thái |
|-----|-----------|------|------------|
| 3 | Nút Thêm | 1.5? | ? Hoàn thành |
| 4 | Nút C?p nh?t | 1.5? | ? Hoàn thành |
| 5.1 | S?p x?p F1 | 0.5? | ? Hoàn thành |
| 5.2 | ??a ph??ng nguy c? F2 | 0.5? | ? Hoàn thành |
| 5.3 | Xu?t báo cáo Ctrl+R | - | ? B? sung |
| | **T?NG** | **4.0?** | ? |

---

**Phát tri?n b?i:** KTGIUAKY Team  
**Ngày:** 15/12/2024  
**Framework:** .NET Framework 4.8, Entity Framework 6
