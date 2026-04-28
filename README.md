# İzin Takip Paneli - Veritabanı

Çalışan izin takip sistemi için SQL Server veritabanı şeması ve stored procedure'leri.

## Veritabanı Yapısı

| Tablo | Açıklama |
|-------|----------|
| `Departments` | Departman tanımları |
| `Employees` | Çalışan bilgileri |
| `LeaveTypes` | İzin türleri (Yıllık, Mazeret, Hastalık vb.) |
| `Leaves` | İzin kayıtları |
| `Settings` | Sistem parametreleri (max yıllık izin günü vb.) |
| `Users` | Giriş yapan kullanıcılar ve yetkilendirme |

## Stored Procedure'ler

| Prosedür | Açıklama |
|----------|----------|
| `SP_AdminInsert` | Departman / izin türü ekleme, listeleme ve max izin güncelleme |
| `SP_InsertLeave` | Yeni izin kaydı ekleme (yıllık izin limit kontrolü dahil) |
| `SP_GetLeaves` | İzin kayıtlarını filtreleme (çalışan, tarih, departman bazlı) |
| `SP_GetComboBoxData` | UI combo box verileri (Employee / Department / LeaveType) |
| `SP_CheckYillikIzinLimit` | Yıllık izin limitini aşan çalışanları listeleme |

## Kurulum

1. SQL Server 2019 veya üzeri gereklidir.
2. `IzinPaneli_Database.sql` dosyasını SSMS veya sqlcmd ile çalıştırın:

```sql
sqlcmd -S <server> -i IzinPaneli_Database.sql
```

## Gereksinimler

- SQL Server 2019+ (Compatibility Level 150)
- Varsayılan yıllık izin limiti: **20 gün** (`Settings` tablosundan değiştirilebilir)
