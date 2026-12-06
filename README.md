# Satsuma Build Guide: українська версія

[English below](#english)

Мод для **My Summer Car** (MSCLoader), який веде тебе крок за кроком через збірку Satsuma.
У правому верхньому куті екрана він показує поточний крок, потрібний розмір ключа та кількість болтів,
а також може підсвічувати болти, які треба закрутити на цьому кроці.

> **Оригінальний мод: Satsuma Build Guide 1.0, автор: MSC Together.**
> Ідея, структура мода та англійська й перська версії належать йому.
> Цей репозиторій лише додає **українську мову**.

## Що додано в цій версії

- У налаштуваннях мода (MSCLoader → Satsuma Build Guide → **Language**) з'явився третій варіант:
  **Ukrainian (Українська)**. В оригіналі були лише English і Persian (Farsi).
- Повністю перекладено українською:
  - усі 120 кроків збірки;
  - назви й описи розділів;
  - підказки до кроків (**Де** / **Порада** / **Інструмент**);
  - примітки до болтів;
  - рядки інтерфейсу та підказки по клавішах.
- Назви деталей (Part) та ігрові терміни (wishbone, spindle, strut тощо) залишено англійською,
  бо в самій грі вони називаються саме так, і так їх легше знайти.
- Англійська та перська версії працюють як раніше.

Переклад лежить у файлах `SatsumaBuildGuideMod/StepsUkData.cs` та `SatsumaBuildGuideMod/LocUk.cs`.

## Можливості мода

- Показує наступний крок збірки, розмір ключа й кількість болтів.
- Розбиває збірку на розділи, між якими можна перескакувати.
- Підсвічує болти: вимкнено / лише поточного кроку / усі.
- Клавіші можна змінити в налаштуваннях мода.

### Клавіші за замовчуванням

| Клавіша | Дія |
|---|---|
| F8 | Крок виконано, показати наступний |
| F7 | Повернутися на крок назад |
| F6 | Сховати / показати підказку |
| Page Down / Page Up | Наступний / попередній розділ |
| Home | Підсвічування болтів: вимк. / цей крок / усі |
| Insert | Записати файл дампу болтів для налагодження |

## Встановлення

1. Потрібна гра **My Summer Car** з встановленим [MSCLoader](https://www.nexusmods.com/mysummercar/mods/307).
2. Збери мод (див. нижче) або візьми готовий `SatsumaBuildGuide.dll` зі сторінки [Releases](../../releases).
3. Заміни ним `Mods/SatsumaBuildGuide.dll` у папці гри.
4. У грі: Mod Settings → Satsuma Build Guide → Language → **Ukrainian (Українська)**.

## Збірка (Linux)

Потрібен [.NET SDK](https://dotnet.microsoft.com/download) та встановлена гра з MSCLoader.

```bash
git clone https://github.com/Volod3/SatsumaBuildGuide_UA.git
cd SatsumaBuildGuide_UA
dotnet build -c Release -p:MSCDir="$HOME/.steam/steam/steamapps/common/My Summer Car"
cp bin/Release/net35/SatsumaBuildGuide.dll "$HOME/.steam/steam/steamapps/common/My Summer Car/Mods/"
```

Збірці потрібні `UnityEngine.dll`, `PlayMaker.dll` і `MSCLoader.dll` із папки `mysummercar_Data/Managed` гри.

## Авторство та права

- Оригінальний мод і весь його код: © **MSC Together**. Усі права належать автору.
- Цей репозиторій містить декомпільовану копію оригіналу з єдиною зміною: додано українську мову.
- Ліцензія оригіналу не вказана. На першу ж вимогу автора репозиторій буде змінено або видалено.
- Якщо ти автор і хочеш додати українську в офіційну версію, бери готові файли `StepsUkData.cs` і `LocUk.cs`.

---

## English

Ukrainian localisation of **Satsuma Build Guide** for My Summer Car (MSCLoader).

**Original mod: Satsuma Build Guide 1.0 by MSC Together.** All credit for the mod itself goes to the original author.

The mod shows the next Satsuma assembly step, wrench size and bolt count in the top-right corner of the screen,
and can highlight the bolts for the current step.

**What this fork adds:** a third option, *Ukrainian (Українська)*, in the mod's Language setting,
with all 120 steps, section names, tips, bolt notes and UI strings translated.
Part names and in-game terms are intentionally kept in English, as they appear in the game.
English and Persian work as before.

**Install:** put `SatsumaBuildGuide.dll` into the game's `Mods` folder (replace the original),
then choose the language in Mod Settings. **Build:** see the Linux instructions above.

This repository contains a decompiled and modified copy of the original mod; all rights to the original belong to its author.
No license was specified by the original author, and the repository will be changed or removed on request.
