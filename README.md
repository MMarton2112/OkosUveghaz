# Okos Üvegház – Szenzorhálózat Szimulátor

Csoportos C# projektfeladat (Óbudai Egyetem – Alba Regia Műszaki Kar, Mérnökinformatikus BSc).

## Készítők
- **Móricz Márton** – DLL modellek, szimulációs motor, delegált/esemény, konzol UI
- **Köllő Dorina** – SQLite adatbázis-kezelés, JSON export/import, riasztásnaplózó, LINQ elemző

## Projekt felépítése
- **`OkosUveghaz.Motor` (DLL):** `SzenzorTipus`, `Szenzor`, `MeresiAdat`, `SzimulaciosMotor` (véletlen bolyongás, `Func` alapú keresés, saját delegált és kritikus riasztási esemény).
- **`OkosUveghaz.Konzol` (.exe):** `Program` (0–6 főmenü), `AdatbazisKezelo`, `JsonKezelo`, `RiasztasNaplozo`, `AdatElemzo` (4 db LINQ lekérdezés).

## Technológiák és függőségek
- **.NET Framework 4.7.2** (C# 7.3, Visual Studio 2026)
- **`System.Data.SQLite` (v1.0.119.0)** – helyi SQLite 3 adattárolás (`uveghaz_meresek.db`)
- **`Newtonsoft.Json` (v13.0.4)** – formázott JSON export és visszaolvasás (`uveghaz_adatok.json`)

## Futtatás
1. Nyisd meg az `OkosUveghaz.slnx` megoldást Visual Studióban.
2. Állítsd vissza a NuGet csomagokat (**Restore NuGet Packages**), majd fordítsd le a megoldást (**Rebuild Solution**).
3. Indítsd el az `OkosUveghaz.Konzol` projektet (`F5`) — az `uveghaz_meresek.db` adatbázisfájl az első futtatáskor automatikusan létrejön.
