
# **JUGA Layered Architecture Solution Template 💪**

![Clean Architecture](https://www.baeldung.com/wp-content/uploads/sites/4/2021/11/layered_common.drawio.svg)


# Katmanlı Mimari (Layered Architecture)

## 📌 Kullanım Durumları

Katmanlı mimari, yazılım projelerinde sıkça tercih edilen bir mimari desendir. İşte bu mimarinin bazı kullanım durumları:

- **Kurumsal Uygulamalar:** Büyük ölçekli ve kompleks kurumsal uygulamalarda yaygın olarak kullanılır.
- **Bakım Gereksinimleri:** Uygulamanın bakım ve yönetiminin kolaylaştırılması amacıyla tercih edilir.
- **Ekip Çalışması:** Farklı ekiplerin aynı projede çalışmasını kolaylaştırır. Ekipler belirli katmanlar üzerinde uzmanlaşabilir.
- **Test Edilebilirlik:** Birim testlerinin ve entegrasyon testlerinin daha kolay yazılabilmesi için uygun bir yapı sağlar.
- **Modülerlik:** Farklı işlevlerin ayrı katmanlarda toplanarak modüler bir yapı oluşturulmasına olanak tanır.

## 🎯 Faydaları

- **Modülerlik:** Kodun farklı katmanlara ayrılması, her bir katmanın sorumluluklarının net bir şekilde belirlenmesini sağlar. Bu, kodun daha anlaşılır ve yönetilebilir olmasını sağlar.
- **Bakım Kolaylığı:** Katmanlar arasındaki bağımlılıkların minimumda tutulması, kodun bakımını ve yönetimini kolaylaştırır. Yeni özellikler eklemek veya mevcut özellikleri güncellemek daha az zaman alır.
- **Tekrar Kullanılabilirlik:** Belirli işlevlerin birden fazla yerde kullanılmasını kolaylaştırır. Örneğin, veri erişim katmanı birden fazla iş mantığı katmanı tarafından kullanılabilir.
- **Test Edilebilirlik:** Her bir katmanın bağımsız olarak test edilmesi kolaydır. Bu, birim testleri ve entegrasyon testleri yazmayı basitleştirir.

## ⚠️ Mahzurları

- **Katmanlar Arası Bağımlılık:** Katmanlar arasındaki bağımlılıkların yönetimi zor olabilir. Özellikle iş mantığı katmanının veri erişim katmanına sıkı bir şekilde bağlı olması sorun yaratabilir.
- **Performans:** Her bir katman arasında yapılan çağrılar ek performans yükü getirebilir. Bu, özellikle büyük ve karmaşık projelerde performans sorunlarına yol açabilir.
- **Esneklik:** Katmanlı mimarinin katı yapısı, bazı durumlarda esneklik gerektiren projelerde sınırlayıcı olabilir. Hızlı değişikliklerin gerektiği projelerde uygun olmayabilir.
- **Karmaşıklık:** Katmanlı mimarinin doğru uygulanmaması durumunda proje karmaşıklığı artabilir. Özellikle büyük ekiplerin çalıştığı projelerde bu durum sıkça görülür.

## 🏢 Kurumsal Mimarilerde Kullanım Durumu

Katmanlı mimari, kurumsal projelerde yaygın olarak kullanılır. Bunun başlıca sebepleri şunlardır:

- **Standardizasyon:** Kurumsal projelerde belirli standartların ve prosedürlerin uygulanmasını kolaylaştırır.
- **Ekip Yönetimi:** Farklı ekiplerin farklı katmanlar üzerinde çalışmasını mümkün kılar. Bu, projelerin yönetimini ve koordinasyonunu kolaylaştırır.
- **Sürdürülebilirlik:** Uzun vadede sürdürülebilir ve yönetilebilir bir yapı sağlar.

## 🆚 Clean Architecture ile Kıyaslama

### Clean Architecture

- **Merkezi İş Mantığı:** Clean Architecture, iş mantığını merkeze alır ve diğer katmanları iş mantığı etrafında düzenler.
- **Bağımsız Katmanlar:** Her bir katmanın bağımsız olması sağlanır. İş mantığı, veri erişimi ve kullanıcı arayüzü gibi bileşenler birbirinden tamamen ayrıdır.
- **Test Edilebilirlik:** İş mantığı ve diğer katmanlar arasındaki bağımlılıkların minimumda tutulması, test edilebilirliği artırır.
- **Esneklik:** Gereksinimlerin değişmesi durumunda, katmanlar arasında yapılan değişiklikler minimumda tutulabilir. Bu, projeyi daha esnek ve değişikliklere karşı dayanıklı hale getirir.

### Katmanlı Mimari

- **Katmanlar Arası Bağımlılık:** Katmanlı mimaride katmanlar arasındaki bağımlılıkların yönetimi zor olabilir. Özellikle iş mantığı katmanının veri erişim katmanına sıkı bağlılığı, esnekliği azaltabilir.
- **Modülerlik:** Katmanlı mimari, belirli bir modülerlik sağlar ancak Clean Architecture kadar esnek değildir.
- **Performans:** Her bir katman arasında yapılan çağrılar ek performans yükü getirebilir. Clean Architecture, bu konuda daha optimize bir yapı sunabilir.
- **Uygulama Kolaylığı:** Katmanlı mimari, belirli standartlara uygun olarak uygulandığında daha basit ve anlaşılır olabilir. Ancak bu, projeden projeye değişiklik gösterebilir.

## Sonuç

Katmanlı mimari, kurumsal projelerde yaygın olarak tercih edilen bir mimari desendir. Ancak, esneklik ve bağımsızlık gereksinimleri olan projelerde Clean Architecture daha uygun olabilir. Her iki mimari desenin de avantajları ve dezavantajları bulunmaktadır. Projenizin gereksinimlerine göre en uygun mimari deseni seçmek önemlidir.


## Başlarken 🏃

### Adım 1: Projeyi Klonla

Komut:
```bash
git clone https://tfs.jandarma.gov.tr/tfs/IBS_Yazilim_Surec_Yonetimi/JugaLayeredSolutionTemplate/_git/JugaLayeredSolutionTemplate

```

⚠️ NOT: Projeyi indirdikten sonra ana klasör ismini **Layered** yapmayı unutmayın.
### Adım 2:  Şablonu Yükle
Kök dosyada aşağıdaki komutu çalıştırın:
```bash
dotnet new install . --force

```
Artık dotnet new juga-clean-arch komutunu tanımladınız.🙏

### Adım 3:  Proje Oluşturma
Projeyi oluşturmak istediğiniz dizinde aşağıdaki komutu yazın:
```bash
dotnet new juga-layered -o Projeİsmi --force

```
Projeniz bu komutla birlikte oluştu. Örnek projeyi ayağa kaldırıp swagger üzerinden test edebilirsiniz. 💪
### Adım 4:  Ayarları Yapılandırma
⚠️ appsettings.json dosyasında;

 - Keycloak,
 - Cache (Redis,InMemory),
 - Connectionstring,
 - Logs,
 - Audit Logs,
 - Secret,
 - Zamanlanmış Görevler,
 - Telemetrik Verilerin Yönetimi,
 - Masstransit ve RabbitMQ ile kuyruk yönetimi,
 - Swagger,
 - Backend,
 - Authorization,
 - Elastic Search,
 - Open Telemetry,
 - Health Check,
 - Rate Limiting,
 - Veri tabanı  (Sql Server, Postgres, Mongo Elastic)
 - ve diğer ayarlamaları yapın.

### Adım 5:  Entity ve DbContext Ayarları
Entity ve DbContext ayarlarını tamamlayın.

Veri şeması src/RentACar.sql dosyasında bulunmaktadır. Migration oluşturabilir ya da EF Core Power Tools ile entity ve DbContext oluşturabilirsiniz. 

ConnectionString bilginizi veriyi oluşturduğunuz veri tabanına göre ayarlayınız. 

### Adım 6:  Katkıda Bulunma
Her türlü katkıya açığız!

"# layered" 
