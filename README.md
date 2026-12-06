# Satsuma Build Guide: українська версія

Українська локалізація мода **Satsuma Build Guide** для My Summer Car (MSCLoader).
Мод показує в правому верхньому куті наступний крок збірки Satsuma, розмір ключа та кількість болтів.

## Що змінено порівняно з оригіналом

- У налаштуваннях мода в MSCLoader (поле **Language**) з'явився третій варіант: **Ukrainian (Українська)**.
  Раніше були лише English і Persian (Farsi).
- Перекладено всі 120 кроків збірки, назви й описи розділів, підказки (Де / Порада / Інструмент),
  примітки до болтів, рядки інтерфейсу та підказки по клавішах (`StepsUkData.cs`, `LocUk.cs`).
- Назви деталей (Part) і ігрові терміни (wishbone, spindle, strut тощо) залишено англійською,
  бо в самій грі вони називаються саме так.
- Англійська та перська версії працюють як раніше.

## Автор оригіналу

Оригінальний мод: **Satsuma Build Guide 1.0**, автор **MSC Together**.
Цей репозиторій містить декомпільовану й змінену копію його коду (виключно для додавання української мови).
Усі права на оригінальний код і ідею належать автору. Ліцензія оригіналу не вказана,
тож за першою ж проханням автора цей репозиторій буде змінено або видалено.
Якщо ти автор і хочеш включити українську в офіційну версію, переклад лежить у `SatsumaBuildGuideMod/StepsUkData.cs` та `LocUk.cs`.

## Збірка (Linux)

Потрібен [.NET SDK](https://dotnet.microsoft.com/download) та встановлена гра з MSCLoader.

```bash
git clone https://github.com/Volod3/SatsumaBuildGuide_UA.git
cd SatsumaBuildGuide_UA
dotnet build -c Release -p:MSCDir="$HOME/.steam/steam/steamapps/common/My Summer Car"
cp bin/Release/net35/SatsumaBuildGuide.dll "$HOME/.steam/steam/steamapps/common/My Summer Car/Mods/"
```

Збірці потрібні `UnityEngine.dll`, `PlayMaker.dll` і `MSCLoader.dll` із папки `mysummercar_Data/Managed` гри.

## Встановлення

1. Заміни `Mods/SatsumaBuildGuide.dll` зібраним файлом.
2. У грі: Mod Settings (MSCLoader) → Satsuma Build Guide → Language → **Ukrainian (Українська)**.

---

## English

Ukrainian localisation of **Satsuma Build Guide** (My Summer Car / MSCLoader) by **MSC Together**.
Adds a third entry, *Ukrainian (Українська)*, to the mod's Language setting and translates all 120 steps and UI strings.
This repository contains a decompiled and modified copy of the original mod; all rights to the original belong to its author.
