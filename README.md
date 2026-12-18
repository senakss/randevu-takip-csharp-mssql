# Randevu Takip Sistemi (C# Windows Forms & MSSQL)

Danışan kayıtlarını ve randevu zamanlarını takip etmek, yeni randevu oluşturmak ve iptal durumlarını yönetmek için geliştirilmiş masaüstü uygulamasıdır.

## Özellikler
- İlişkisel tablo yapısı (`Danisanlar` ve `Randevular`, `FOREIGN KEY` ile `ON DELETE CASCADE`)
- `SqlCommand` parametreli sorguları ile SQL Injection koruması
- `DataGridView` üzerinden kronolojik randevu listeleme ve tek tıkla iptal güncelleme

## Kullanılan Teknolojiler
- C# (.NET Windows Forms)
- Microsoft SQL Server (MSSQL) & SSMS
- ADO.NET

## Kurulum
1. `sql/schema.sql` dosyasını SQL Server Management Studio (SSMS) üzerinden çalıştırın.
2. `src/RandevuForm.cs` içindeki `connectionString` bilgisini kendi SQL Server örneğinize göre güncelleyin.
3. Projeyi Visual Studio'da açıp `F5` ile çalıştırın.
