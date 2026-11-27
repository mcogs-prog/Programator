using System.Collections.Generic;

namespace Programator.Engine;

public static class SampleGames
{
    public static readonly Dictionary<string, string> Games = new()
    {
        ["1. Fiszki: Angielski (Klik)"] = @"# PROGRAMATOR 3.0.0 – Gra 1: Fiszki na Kliknięcie Myszą
# Wykorzystuje: LISTY, WCZYTYWANIE FISZEK (.txt) i KLIKNIĘCIA MYSZĄ!
# Kliknij przycisk 'Fiszki' na górze, aby załadować własny plik

scena Quiz (800, 560):
    tło = ""kosmos""
    punkty: liczba = 0
    seria: liczba = 0
    pytania: lista = []
    odpowiedzi: lista = []
    pytanie: tekst = """"
    poprawna: tekst = """"
    komunikat: tekst = ""Kliknij poprawną kartę myszą!""

duszek Karta1:
    obraz = ""karta""
    kolor = ""#2563EB""
    x = 160
    y = 330
    szerokość = 210
    wysokość = 110
    wartość: tekst = ""A""

duszek Karta2:
    obraz = ""karta""
    kolor = ""#7C3AED""
    x = 400
    y = 330
    szerokość = 210
    wysokość = 110
    wartość: tekst = ""B""

duszek Karta3:
    obraz = ""karta""
    kolor = ""#0891B2""
    x = 640
    y = 330
    szerokość = 210
    wysokość = 110
    wartość: tekst = ""C""

funkcja losuj_fiszke():
    ile = długość(Quiz.pytania)
    nr = losuj(0, ile - 1)
    Quiz.pytanie = Quiz.pytania[nr]
    Quiz.poprawna = Quiz.odpowiedzi[nr]

    b1 = losuj_z(Quiz.odpowiedzi)
    b2 = losuj_z(Quiz.odpowiedzi)
    jeśli b1 == Quiz.poprawna:
        b1 = Quiz.odpowiedzi[(nr + 1) % ile]
    jeśli b2 == Quiz.poprawna lub b2 == b1:
        b2 = Quiz.odpowiedzi[(nr + 2) % ile]

    slot = losuj(1, 3)
    jeśli slot == 1:
        Karta1.wartość = Quiz.poprawna
        Karta2.wartość = b1
        Karta3.wartość = b2
    jeśli slot == 2:
        Karta1.wartość = b1
        Karta2.wartość = Quiz.poprawna
        Karta3.wartość = b2
    jeśli slot == 3:
        Karta1.wartość = b1
        Karta2.wartość = b2
        Karta3.wartość = Quiz.poprawna

start:
    wczytaj_fiszki(""angielski.txt"")
    Quiz.pytania = fiszki_pytania()
    Quiz.odpowiedzi = fiszki_odpowiedzi()
    zagraj(""start.wav"")
    losuj_fiszke()

klatka:
    rysuj_tekst(""FISZKI QUIZ — kliknij myszą właściwą odpowiedź"", 24, 22, rozmiar=20, kolor=""#94A3B8"")
    rysuj_tekst(""Punkty: "" + Quiz.punkty + ""   |   Seria: "" + Quiz.seria, 500, 22, rozmiar=20, kolor=""#FBBF24"")
    rysuj_tekst(Quiz.pytanie, 260, 125, rozmiar=44, kolor=""#F8FAFC"")
    rysuj_tekst(Quiz.komunikat, 200, 475, rozmiar=22, kolor=""#38BDF8"")

gdy kliknięto Karta1:
    jeśli Karta1.wartość == Quiz.poprawna:
        Quiz.punkty += 10
        Quiz.seria += 1
        Quiz.komunikat = ""Brawo! Poprawna odpowiedź!""
        zagraj(""sukces.wav"")
    inaczej:
        Quiz.punkty -= 5
        Quiz.seria = 0
        Quiz.komunikat = ""Pudło! Poprawna to: "" + Quiz.poprawna
        zagraj(""błąd.wav"")
    losuj_fiszke()

gdy kliknięto Karta2:
    jeśli Karta2.wartość == Quiz.poprawna:
        Quiz.punkty += 10
        Quiz.seria += 1
        Quiz.komunikat = ""Brawo! Poprawna odpowiedź!""
        zagraj(""sukces.wav"")
    inaczej:
        Quiz.punkty -= 5
        Quiz.seria = 0
        Quiz.komunikat = ""Pudło! Poprawna to: "" + Quiz.poprawna
        zagraj(""błąd.wav"")
    losuj_fiszke()

gdy kliknięto Karta3:
    jeśli Karta3.wartość == Quiz.poprawna:
        Quiz.punkty += 10
        Quiz.seria += 1
        Quiz.komunikat = ""Brawo! Poprawna odpowiedź!""
        zagraj(""sukces.wav"")
    inaczej:
        Quiz.punkty -= 5
        Quiz.seria = 0
        Quiz.komunikat = ""Pudło! Poprawna to: "" + Quiz.poprawna
        zagraj(""błąd.wav"")
    losuj_fiszke()
",

        ["2. Matematyczny Deszcz"] = @"# PROGRAMATOR 3.0.0 – Gra 2: Matematyczny Deszcz
# Sterowanie: strzałki LEWO / PRAWO

scena Gra (800, 560):
    tło = ""niebo""
    punkty: liczba = 0
    cel: liczba = 0
    pytanie: tekst = """"

duszek Koszyk:
    obraz = ""koszyk""
    x = 400
    y = 490
    rozmiar = 64
    prędkość = 9

duszek Liczba:
    obraz = ""liczba""
    x = 400
    y = 40
    rozmiar = 54
    wartość: liczba = 0
    prędkość = 3.5

funkcja nowe_zadanie():
    a = losuj(2, 9)
    b = losuj(2, 9)
    Gra.cel = a * b
    Gra.pytanie = tekst(""Ile to "" + a + "" × "" + b + ""?"")
    Liczba.y = 40
    Liczba.x = losuj(70, 730)
    jeśli losuj(0, 1) == 1:
        Liczba.wartość = Gra.cel
    inaczej:
        Liczba.wartość = Gra.cel + losuj(1, 6)

start:
    zagraj(""start.wav"")
    nowe_zadanie()

klatka:
    Liczba.y += Liczba.prędkość

    jeśli klawisz_wciśnięty(LEWO) oraz Koszyk.x > 45:
        Koszyk.x -= Koszyk.prędkość
    jeśli klawisz_wciśnięty(PRAWO) oraz Koszyk.x < 755:
        Koszyk.x += Koszyk.prędkość

    jeśli Liczba.y > 560:
        nowe_zadanie()

    rysuj_tekst(Gra.pytanie, 24, 20, rozmiar=28, kolor=""#F8FAFC"")
    rysuj_tekst(""Punkty: "" + Gra.punkty, 630, 22, rozmiar=24, kolor=""#FBBF24"")

gdy Koszyk dotknie Liczba:
    jeśli Liczba.wartość == Gra.cel:
        Gra.punkty += 10
        zagraj(""sukces.wav"")
    inaczej:
        Gra.punkty -= 5
        zagraj(""błąd.wav"")
    nowe_zadanie()
",

        ["3. Łowca Gwiazd (Mysz + Klawiatura)"] = @"# PROGRAMATOR 3.0.0 – Gra 3: Łowca Gwiazd
# Zbieraj gwiazdy strzałkami LUB klikaj je bezpośrednio myszą!

scena Łąka (800, 560):
    tło = ""łąka""
    punkty: liczba = 0

duszek Gracz:
    obraz = ""gracz""
    x = 400
    y = 280
    rozmiar = 56
    prędkość = 7

duszek Gwiazda:
    obraz = ""gwiazda""
    x = 200
    y = 180
    rozmiar = 54

start:
    zagraj(""start.wav"")

klatka:
    jeśli klawisz_wciśnięty(LEWO) oraz Gracz.x > 35:
        Gracz.x -= Gracz.prędkość
    jeśli klawisz_wciśnięty(PRAWO) oraz Gracz.x < 765:
        Gracz.x += Gracz.prędkość
    jeśli klawisz_wciśnięty(GÓRA) oraz Gracz.y > 60:
        Gracz.y -= Gracz.prędkość
    jeśli klawisz_wciśnięty(DÓŁ) oraz Gracz.y < 525:
        Gracz.y += Gracz.prędkość

    rysuj_tekst(""Łowca Gwiazd (strzałki lub klik myszą!)"", 24, 18, rozmiar=24, kolor=""#FFFFFF"")
    rysuj_tekst(""Gwiazdy: "" + Łąka.punkty, 630, 18, rozmiar=24, kolor=""#FDE047"")

gdy Gracz dotknie Gwiazda:
    Łąka.punkty += 1
    zagraj(""moneta.wav"")
    Gwiazda.x = losuj(60, 740)
    Gwiazda.y = losuj(80, 500)

gdy kliknięto Gwiazda:
    Łąka.punkty += 2
    zagraj(""sukces.wav"")
    Gwiazda.x = losuj(60, 740)
    Gwiazda.y = losuj(80, 500)
",

        ["4. Historia Polski: Daty (Fiszki)"] = @"# PROGRAMATOR 3.0.0 – Gra 4: Historia Polski (Fiszki)
# Wczytuje plik Fiszki\historia.txt — dopasuj rok do wydarzenia!

scena Historia (800, 560):
    tło = ""#1E1B4B""
    punkty: liczba = 0
    wydarzenia: lista = []
    daty: lista = []
    pytanie: tekst = """"
    poprawna: tekst = """"
    komunikat: tekst = ""Wybierz właściwy rok wydarzenia!""

duszek Rok1:
    obraz = ""karta""
    kolor = ""#B45309""
    x = 160
    y = 330
    szerokość = 200
    wysokość = 105
    wartość: tekst = ""966""

duszek Rok2:
    obraz = ""karta""
    kolor = ""#9A3412""
    x = 400
    y = 330
    szerokość = 200
    wysokość = 105
    wartość: tekst = ""1410""

duszek Rok3:
    obraz = ""karta""
    kolor = ""#7C2D12""
    x = 640
    y = 330
    szerokość = 200
    wysokość = 105
    wartość: tekst = ""1918""

funkcja nastepna_data():
    ile = długość(Historia.wydarzenia)
    nr = losuj(0, ile - 1)
    Historia.pytanie = Historia.wydarzenia[nr]
    Historia.poprawna = Historia.daty[nr]

    b1 = Historia.daty[(nr + 1) % ile]
    b2 = Historia.daty[(nr + 2) % ile]

    slot = losuj(1, 3)
    jeśli slot == 1:
        Rok1.wartość = Historia.poprawna
        Rok2.wartość = b1
        Rok3.wartość = b2
    jeśli slot == 2:
        Rok1.wartość = b1
        Rok2.wartość = Historia.poprawna
        Rok3.wartość = b2
    jeśli slot == 3:
        Rok1.wartość = b1
        Rok2.wartość = b2
        Rok3.wartość = Historia.poprawna

start:
    wczytaj_fiszki(""historia.txt"")
    Historia.wydarzenia = fiszki_pytania()
    Historia.daty = fiszki_odpowiedzi()
    zagraj(""start.wav"")
    nastepna_data()

klatka:
    rysuj_tekst(""HISTORIA POLSKI — KIEDY TO BYŁO?"", 24, 22, rozmiar=22, kolor=""#FCD34D"")
    rysuj_tekst(""Punkty: "" + Historia.punkty, 640, 22, rozmiar=22, kolor=""#4ADE80"")
    rysuj_tekst(Historia.pytanie, 110, 140, rozmiar=36, kolor=""#FFFFFF"")
    rysuj_tekst(Historia.komunikat, 180, 475, rozmiar=22, kolor=""#FDE68A"")

gdy kliknięto Rok1:
    jeśli Rok1.wartość == Historia.poprawna:
        Historia.punkty += 10
        Historia.komunikat = ""Świetnie! Dokładnie w "" + Historia.poprawna + "" r.""
        zagraj(""sukces.wav"")
    inaczej:
        Historia.punkty -= 5
        Historia.komunikat = ""Błąd! Poprawny rok to "" + Historia.poprawna
        zagraj(""błąd.wav"")
    nastepna_data()

gdy kliknięto Rok2:
    jeśli Rok2.wartość == Historia.poprawna:
        Historia.punkty += 10
        Historia.komunikat = ""Świetnie! Dokładnie w "" + Historia.poprawna + "" r.""
        zagraj(""sukces.wav"")
    inaczej:
        Historia.punkty -= 5
        Historia.komunikat = ""Błąd! Poprawny rok to "" + Historia.poprawna
        zagraj(""błąd.wav"")
    nastepna_data()

gdy kliknięto Rok3:
    jeśli Rok3.wartość == Historia.poprawna:
        Historia.punkty += 10
        Historia.komunikat = ""Świetnie! Dokładnie w "" + Historia.poprawna + "" r.""
        zagraj(""sukces.wav"")
    inaczej:
        Historia.punkty -= 5
        Historia.komunikat = ""Błąd! Poprawny rok to "" + Historia.poprawna
        zagraj(""błąd.wav"")
    nastepna_data()
",

        ["5. Tabliczka Mnożenia (Klik)"] = @"# PROGRAMATOR 3.0.0 – Gra 5: Szybka Tabliczka Mnożenia
# Klikaj myszą poprawny wynik działania!

scena Matma (800, 560):
    tło = ""niebo""
    punkty: liczba = 0
    seria: liczba = 0
    wynik: liczba = 0
    dzialanie: tekst = """"
    info: tekst = ""Kliknij poprawny wynik!""

duszek WynikA:
    obraz = ""karta""
    kolor = ""#0284C7""
    x = 160
    y = 330
    szerokość = 190
    wysokość = 110
    wartość: liczba = 0

duszek WynikB:
    obraz = ""karta""
    kolor = ""#0369A1""
    x = 400
    y = 330
    szerokość = 190
    wysokość = 110
    wartość: liczba = 0

duszek WynikC:
    obraz = ""karta""
    kolor = ""#075985""
    x = 640
    y = 330
    szerokość = 190
    wysokość = 110
    wartość: liczba = 0

funkcja nowe_mnozenie():
    a = losuj(2, 10)
    b = losuj(2, 10)
    Matma.wynik = a * b
    Matma.dzialanie = tekst(a + "" × "" + b + "" = ?"")

    z1 = Matma.wynik + losuj(1, 5)
    z2 = Matma.wynik - losuj(1, 4)
    jeśli z2 < 2:
        z2 = Matma.wynik + 7

    slot = losuj(1, 3)
    jeśli slot == 1:
        WynikA.wartość = Matma.wynik
        WynikB.wartość = z1
        WynikC.wartość = z2
    jeśli slot == 2:
        WynikA.wartość = z1
        WynikB.wartość = Matma.wynik
        WynikC.wartość = z2
    jeśli slot == 3:
        WynikA.wartość = z1
        WynikB.wartość = z2
        WynikC.wartość = Matma.wynik

start:
    zagraj(""start.wav"")
    nowe_mnozenie()

klatka:
    rysuj_tekst(""TABLICZKA MNOŻENIA"", 24, 22, rozmiar=22, kolor=""#E0F2FE"")
    rysuj_tekst(""Punkty: "" + Matma.punkty + ""  |  Seria: "" + Matma.seria, 500, 22, rozmiar=22, kolor=""#FDE047"")
    rysuj_tekst(Matma.dzialanie, 290, 125, rozmiar=52, kolor=""#FFFFFF"")
    rysuj_tekst(Matma.info, 250, 475, rozmiar=24, kolor=""#BAE6FD"")

gdy kliknięto WynikA:
    jeśli WynikA.wartość == Matma.wynik:
        Matma.punkty += 10
        Matma.seria += 1
        Matma.info = ""Dobrze! +10 pkt""
        zagraj(""sukces.wav"")
    inaczej:
        Matma.punkty -= 5
        Matma.seria = 0
        Matma.info = ""Pudło! Wynik to "" + Matma.wynik
        zagraj(""błąd.wav"")
    nowe_mnozenie()

gdy kliknięto WynikB:
    jeśli WynikB.wartość == Matma.wynik:
        Matma.punkty += 10
        Matma.seria += 1
        Matma.info = ""Dobrze! +10 pkt""
        zagraj(""sukces.wav"")
    inaczej:
        Matma.punkty -= 5
        Matma.seria = 0
        Matma.info = ""Pudło! Wynik to "" + Matma.wynik
        zagraj(""błąd.wav"")
    nowe_mnozenie()

gdy kliknięto WynikC:
    jeśli WynikC.wartość == Matma.wynik:
        Matma.punkty += 10
        Matma.seria += 1
        Matma.info = ""Dobrze! +10 pkt""
        zagraj(""sukces.wav"")
    inaczej:
        Matma.punkty -= 5
        Matma.seria = 0
        Matma.info = ""Pudło! Wynik to "" + Matma.wynik
        zagraj(""błąd.wav"")
    nowe_mnozenie()
",

        ["6. Ortografia: Ó czy U?"] = @"# PROGRAMATOR 3.0.0 – Gra 6: Ortografia (Ó czy U?)
# Wykorzystuje listy i kliknięcia myszą — wybierz właściwą literę!

scena Orto (800, 560):
    tło = ""#064E3B""
    punkty: liczba = 0
    slowa: lista = [""G_RA"", ""K_RKA"", ""R_ŻA"", ""B_T"", ""ST_Ł"", ""CHM_RA"", ""KR_L"", ""M_CHA"", ""Ż_ŁW"", ""K_B_EK""]
    litery: lista = [""Ó"", ""U"", ""Ó"", ""U"", ""Ó"", ""U"", ""Ó"", ""U"", ""Ó"", ""U""]
    haslo: tekst = """"
    poprawna: tekst = """"
    komunikat: tekst = ""Kliknij Ó lub U, aby uzupełnić wyraz!""

duszek PrzyciskO:
    obraz = ""karta""
    kolor = ""#059669""
    x = 260
    y = 330
    szerokość = 210
    wysokość = 120
    wartość: tekst = ""Ó""

duszek PrzyciskU:
    obraz = ""karta""
    kolor = ""#0D9488""
    x = 540
    y = 330
    szerokość = 210
    wysokość = 120
    wartość: tekst = ""U""

funkcja nowe_slowo():
    nr = losuj(0, długość(Orto.slowa) - 1)
    Orto.haslo = Orto.slowa[nr]
    Orto.poprawna = Orto.litery[nr]

start:
    zagraj(""start.wav"")
    nowe_slowo()

klatka:
    rysuj_tekst(""MISTRZ ORTOGRAFII: Ó czy U?"", 24, 22, rozmiar=22, kolor=""#A7F3D0"")
    rysuj_tekst(""Punkty: "" + Orto.punkty, 640, 22, rozmiar=22, kolor=""#FDE047"")
    rysuj_tekst(Orto.haslo, 300, 125, rozmiar=54, kolor=""#FFFFFF"")
    rysuj_tekst(Orto.komunikat, 190, 475, rozmiar=22, kolor=""#6EE7B7"")

gdy kliknięto PrzyciskO:
    jeśli Orto.poprawna == ""Ó"":
        Orto.punkty += 10
        Orto.komunikat = ""Brawo! Poprawna litera to Ó.""
        zagraj(""sukces.wav"")
    inaczej:
        Orto.punkty -= 5
        Orto.komunikat = ""Błąd! Tu piszemy U.""
        zagraj(""błąd.wav"")
    nowe_slowo()

gdy kliknięto PrzyciskU:
    jeśli Orto.poprawna == ""U"":
        Orto.punkty += 10
        Orto.komunikat = ""Brawo! Poprawna litera to U.""
        zagraj(""sukces.wav"")
    inaczej:
        Orto.punkty -= 5
        Orto.komunikat = ""Błąd! Tu piszemy Ó.""
        zagraj(""błąd.wav"")
    nowe_slowo()
",

        ["7. Stolice Europy (Geografia)"] = @"# PROGRAMATOR 3.0.0 – Gra 7: Stolice Europy
# Dopasuj stolicę do wylosowanego państwa!

scena Europa (800, 560):
    tło = ""#172554""
    punkty: liczba = 0
    kraje: lista = [""Polska"", ""Niemcy"", ""Francja"", ""Włochy"", ""Hiszpania"", ""Czechy"", ""Litwa"", ""Norwegia"", ""Grecja"", ""Austria""]
    stolice: lista = [""Warszawa"", ""Berlin"", ""Paryż"", ""Rzym"", ""Madryt"", ""Praga"", ""Wilno"", ""Oslo"", ""Ateny"", ""Wiedeń""]
    kraj: tekst = """"
    poprawna: tekst = """"
    info: tekst = ""Kliknij stolicę tego kraju!""

duszek Miasto1:
    obraz = ""karta""
    kolor = ""#1D4ED8""
    x = 160
    y = 330
    szerokość = 205
    wysokość = 105
    wartość: tekst = ""A""

duszek Miasto2:
    obraz = ""karta""
    kolor = ""#4338CA""
    x = 400
    y = 330
    szerokość = 205
    wysokość = 105
    wartość: tekst = ""B""

duszek Miasto3:
    obraz = ""karta""
    kolor = ""#0369A1""
    x = 640
    y = 330
    szerokość = 205
    wysokość = 105
    wartość: tekst = ""C""

funkcja nowy_kraj():
    ile = długość(Europa.kraje)
    nr = losuj(0, ile - 1)
    Europa.kraj = Europa.kraje[nr]
    Europa.poprawna = Europa.stolice[nr]

    b1 = Europa.stolice[(nr + 1) % ile]
    b2 = Europa.stolice[(nr + 3) % ile]

    slot = losuj(1, 3)
    jeśli slot == 1:
        Miasto1.wartość = Europa.poprawna
        Miasto2.wartość = b1
        Miasto3.wartość = b2
    jeśli slot == 2:
        Miasto1.wartość = b1
        Miasto2.wartość = Europa.poprawna
        Miasto3.wartość = b2
    jeśli slot == 3:
        Miasto1.wartość = b1
        Miasto2.wartość = b2
        Miasto3.wartość = Europa.poprawna

start:
    zagraj(""start.wav"")
    nowy_kraj()

klatka:
    rysuj_tekst(""GEOGRAFIA — STOLICE EUROPY"", 24, 22, rozmiar=22, kolor=""#93C5FD"")
    rysuj_tekst(""Punkty: "" + Europa.punkty, 640, 22, rozmiar=22, kolor=""#FBBF24"")
    rysuj_tekst(""Stolica kraju: "" + Europa.kraj, 160, 130, rozmiar=38, kolor=""#FFFFFF"")
    rysuj_tekst(Europa.info, 210, 475, rozmiar=22, kolor=""#7DD3FC"")

gdy kliknięto Miasto1:
    jeśli Miasto1.wartość == Europa.poprawna:
        Europa.punkty += 10
        Europa.info = ""Dobrze! Stolica to "" + Europa.poprawna
        zagraj(""sukces.wav"")
    inaczej:
        Europa.punkty -= 5
        Europa.info = ""Błąd! Poprawna stolica: "" + Europa.poprawna
        zagraj(""błąd.wav"")
    nowy_kraj()

gdy kliknięto Miasto2:
    jeśli Miasto2.wartość == Europa.poprawna:
        Europa.punkty += 10
        Europa.info = ""Dobrze! Stolica to "" + Europa.poprawna
        zagraj(""sukces.wav"")
    inaczej:
        Europa.punkty -= 5
        Europa.info = ""Błąd! Poprawna stolica: "" + Europa.poprawna
        zagraj(""błąd.wav"")
    nowy_kraj()

gdy kliknięto Miasto3:
    jeśli Miasto3.wartość == Europa.poprawna:
        Europa.punkty += 10
        Europa.info = ""Dobrze! Stolica to "" + Europa.poprawna
        zagraj(""sukces.wav"")
    inaczej:
        Europa.punkty -= 5
        Europa.info = ""Błąd! Poprawna stolica: "" + Europa.poprawna
        zagraj(""błąd.wav"")
    nowy_kraj()
",

        ["8. Parzyste czy Nieparzyste? (Modulo)"] = @"# PROGRAMATOR 3.0.0 – Gra 8: Parzyste czy Nieparzyste?
# Uczy operatora modulo (%) — złap koszykiem TYLKO liczby PARZYSTE!
# Sterowanie: strzałki LEWO / PRAWO

scena Modulo (800, 560):
    tło = ""niebo""
    punkty: liczba = 0
    komunikat: tekst = ""Łap liczby PARZYSTE (podzielne przez 2)!""

duszek Koszyk:
    obraz = ""koszyk""
    x = 400
    y = 485
    rozmiar = 64
    prędkość = 10

duszek Kula:
    obraz = ""liczba""
    x = 400
    y = 50
    rozmiar = 56
    wartość: liczba = 2
    prędkość = 4

funkcja nowa_kula():
    Kula.y = 50
    Kula.x = losuj(70, 730)
    Kula.wartość = losuj(1, 99)

start:
    zagraj(""start.wav"")
    nowa_kula()

klatka:
    Kula.y += Kula.prędkość

    jeśli klawisz_wciśnięty(LEWO) oraz Koszyk.x > 45:
        Koszyk.x -= Koszyk.prędkość
    jeśli klawisz_wciśnięty(PRAWO) oraz Koszyk.x < 755:
        Koszyk.x += Koszyk.prędkość

    jeśli Kula.y > 560:
        nowa_kula()

    rysuj_tekst(Modulo.komunikat, 24, 20, rozmiar=22, kolor=""#FFFFFF"")
    rysuj_tekst(""Punkty: "" + Modulo.punkty, 640, 20, rozmiar=24, kolor=""#FDE047"")

gdy Koszyk dotknie Kula:
    jeśli Kula.wartość % 2 == 0:
        Modulo.punkty += 10
        Modulo.komunikat = ""Super! "" + Kula.wartość + "" jest PARZYSTA!""
        zagraj(""sukces.wav"")
    inaczej:
        Modulo.punkty -= 5
        Modulo.komunikat = ""Ups! "" + Kula.wartość + "" jest NIEPARZYSTA!""
        zagraj(""błąd.wav"")
    nowa_kula()
",

        ["9. Kosmiczny Lot: Angielski"] = @"# PROGRAMATOR 3.0.0 – Gra 9: Kosmiczny Lot (Angielski)
# Steruj rakietą (LEWO / PRAWO) i wleć w planetę z dobrym tłumaczeniem!

scena Kosmos (800, 560):
    tło = ""kosmos""
    punkty: liczba = 0
    polskie: lista = [""SŁOŃCE"", ""KSIĄŻKA"", ""WODA"", ""GWIAZDA"", ""DRZEWO"", ""SZKOŁA""]
    angielskie: lista = [""SUN"", ""BOOK"", ""WATER"", ""STAR"", ""TREE"", ""SCHOOL""]
    haslo: tekst = """"
    poprawna: liczba = 1

duszek Rakieta:
    obraz = ""rakieta""
    x = 400
    y = 480
    rozmiar = 60
    prędkość = 9

duszek PlanetaA:
    obraz = ""planeta""
    x = 220
    y = 75
    rozmiar = 74
    wartość: tekst = ""SUN""
    prędkość = 2.6

duszek PlanetaB:
    obraz = ""planeta""
    x = 580
    y = 75
    rozmiar = 74
    wartość: tekst = ""MOON""
    prędkość = 2.6

funkcja nastepne_slowko():
    PlanetaA.y = 75
    PlanetaB.y = 75
    ile = długość(Kosmos.polskie)
    nr = losuj(0, ile - 1)
    Kosmos.haslo = Kosmos.polskie[nr]
    dobra = Kosmos.angielskie[nr]
    zla = Kosmos.angielskie[(nr + 1) % ile]

    jeśli losuj(1, 2) == 1:
        PlanetaA.wartość = dobra
        PlanetaB.wartość = zla
        Kosmos.poprawna = 1
    inaczej:
        PlanetaA.wartość = zla
        PlanetaB.wartość = dobra
        Kosmos.poprawna = 2

start:
    zagraj(""start.wav"")
    nastepne_slowko()

klatka:
    PlanetaA.y += PlanetaA.prędkość
    PlanetaB.y += PlanetaB.prędkość

    jeśli klawisz_wciśnięty(LEWO) oraz Rakieta.x > 45:
        Rakieta.x -= Rakieta.prędkość
    jeśli klawisz_wciśnięty(PRAWO) oraz Rakieta.x < 755:
        Rakieta.x += Rakieta.prędkość

    jeśli PlanetaA.y > 560:
        nastepne_slowko()

    rysuj_tekst(""Przetłumacz: "" + Kosmos.haslo, 24, 20, rozmiar=26, kolor=""#38BDF8"")
    rysuj_tekst(""Punkty: "" + Kosmos.punkty, 635, 22, rozmiar=24, kolor=""#4ADE80"")

gdy Rakieta dotknie PlanetaA:
    jeśli Kosmos.poprawna == 1:
        Kosmos.punkty += 10
        zagraj(""sukces.wav"")
    inaczej:
        Kosmos.punkty -= 5
        zagraj(""błąd.wav"")
    nastepne_slowko()

gdy Rakieta dotknie PlanetaB:
    jeśli Kosmos.poprawna == 2:
        Kosmos.punkty += 10
        zagraj(""sukces.wav"")
    inaczej:
        Kosmos.punkty -= 5
        zagraj(""błąd.wav"")
    nastepne_slowko()
",

        ["10. Prawda czy Fałsz: Przyroda"] = @"# PROGRAMATOR 3.0.0 – Gra 10: Prawda czy Fałsz (Przyroda i Nauka)
# Oceń zdanie i kliknij zieloną kartę PRAWDA lub czerwoną FAŁSZ!

scena Nauka (800, 560):
    tło = ""#0F172A""
    punkty: liczba = 0
    zdania: lista = [""Ziemia krąży wokół Słońca."", ""Woda wrze w temperaturze 50°C."", ""Wieloryb jest ssakiem."", ""Pająki mają 6 odnóży."", ""Rośliny produkują tlen."", ""Księżyc świeci własnym światłem."", ""Wisła to najdłuższa rzeka Polski."", ""Dźwięk rozchodzi się w próżni.""]
    odp: lista = [""PRAWDA"", ""FAŁSZ"", ""PRAWDA"", ""FAŁSZ"", ""PRAWDA"", ""FAŁSZ"", ""PRAWDA"", ""FAŁSZ""]
    aktualne: tekst = """"
    poprawna: tekst = """"
    komunikat: tekst = ""Kliknij PRAWDA lub FAŁSZ!""

duszek KartaPrawda:
    obraz = ""karta""
    kolor = ""#16A34A""
    x = 240
    y = 340
    szerokość = 230
    wysokość = 110
    wartość: tekst = ""PRAWDA""

duszek KartaFalsz:
    obraz = ""karta""
    kolor = ""#DC2626""
    x = 560
    y = 340
    szerokość = 230
    wysokość = 110
    wartość: tekst = ""FAŁSZ""

funkcja nowe_zdanie():
    nr = losuj(0, długość(Nauka.zdania) - 1)
    Nauka.aktualne = Nauka.zdania[nr]
    Nauka.poprawna = Nauka.odp[nr]

start:
    zagraj(""start.wav"")
    nowe_zdanie()

klatka:
    rysuj_tekst(""PRZYRODA I NAUKA — PRAWDA CZY FAŁSZ?"", 24, 22, rozmiar=22, kolor=""#38BDF8"")
    rysuj_tekst(""Punkty: "" + Nauka.punkty, 640, 22, rozmiar=22, kolor=""#FDE047"")
    rysuj_tekst(Nauka.aktualne, 70, 150, rozmiar=30, kolor=""#F8FAFC"")
    rysuj_tekst(Nauka.komunikat, 220, 480, rozmiar=22, kolor=""#94A3B8"")

gdy kliknięto KartaPrawda:
    jeśli Nauka.poprawna == ""PRAWDA"":
        Nauka.punkty += 10
        Nauka.komunikat = ""Brawo! To jest PRAWDA!""
        zagraj(""sukces.wav"")
    inaczej:
        Nauka.punkty -= 5
        Nauka.komunikat = ""Niestety! To zdanie było FAŁSZYWE.""
        zagraj(""błąd.wav"")
    nowe_zdanie()

gdy kliknięto KartaFalsz:
    jeśli Nauka.poprawna == ""FAŁSZ"":
        Nauka.punkty += 10
        Nauka.komunikat = ""Brawo! Wyłapałeś FAŁSZ!""
        zagraj(""sukces.wav"")
    inaczej:
        Nauka.punkty -= 5
        Nauka.komunikat = ""Niestety! To zdanie było PRAWDZIWE.""
        zagraj(""błąd.wav"")
    nowe_zdanie()
",

        ["11. Labirynt: Ucieczka z Zamku"] = @"# PROGRAMATOR 3.0.0 – Gra 11: Labirynt (Ucieczka z Zamku)
# Sterowanie: strzałki (lub W, A, S, D). Omijaj ściany i dotrzyj do mety!

scena Zamek (800, 560):
    tło = ""zamek""
    punkty: liczba = 0
    bledy: liczba = 0
    info: tekst = ""Dotrzyj do mety 🏁 bez dotykania ścian!""

duszek Gracz:
    obraz = ""gracz""
    x = 70
    y = 490
    rozmiar = 40
    prędkość = 5

duszek Meta:
    obraz = ""meta""
    x = 730
    y = 95
    rozmiar = 48

duszek Sciana1:
    obraz = ""sciana""
    kolor = ""#475569""
    x = 260
    y = 410
    szerokość = 460
    wysokość = 26

duszek Sciana2:
    obraz = ""sciana""
    kolor = ""#475569""
    x = 540
    y = 285
    szerokość = 460
    wysokość = 26

duszek Sciana3:
    obraz = ""sciana""
    kolor = ""#475569""
    x = 260
    y = 165
    szerokość = 460
    wysokość = 26

funkcja na_start():
    Gracz.x = 70
    Gracz.y = 490

start:
    zagraj(""start.wav"")
    na_start()

klatka:
    jeśli klawisz_wciśnięty(LEWO) oraz Gracz.x > 30:
        Gracz.x -= Gracz.prędkość
    jeśli klawisz_wciśnięty(PRAWO) oraz Gracz.x < 770:
        Gracz.x += Gracz.prędkość
    jeśli klawisz_wciśnięty(GÓRA) oraz Gracz.y > 55:
        Gracz.y -= Gracz.prędkość
    jeśli klawisz_wciśnięty(DÓŁ) oraz Gracz.y < 530:
        Gracz.y += Gracz.prędkość

    rysuj_tekst(Zamek.info, 24, 16, rozmiar=20, kolor=""#E2E8F0"")
    rysuj_tekst(""Wygrane: "" + Zamek.punkty + ""  |  Skuchy: "" + Zamek.bledy, 500, 16, rozmiar=20, kolor=""#FBBF24"")

gdy Gracz dotknie Sciana1:
    Zamek.bledy += 1
    Zamek.info = ""Ała! Dotknąłeś ściany — wracasz na start!""
    zagraj(""błąd.wav"")
    na_start()

gdy Gracz dotknie Sciana2:
    Zamek.bledy += 1
    Zamek.info = ""Ała! Dotknąłeś ściany — wracasz na start!""
    zagraj(""błąd.wav"")
    na_start()

gdy Gracz dotknie Sciana3:
    Zamek.bledy += 1
    Zamek.info = ""Ała! Dotknąłeś ściany — wracasz na start!""
    zagraj(""błąd.wav"")
    na_start()

gdy Gracz dotknie Meta:
    Zamek.punkty += 1
    Zamek.info = ""BRAWO! Przeszedłeś labirynt! Spróbuj jeszcze szybciej!""
    zagraj(""sukces.wav"")
    na_start()
",

        ["12. Labirynt: Klucz i Skarb"] = @"# PROGRAMATOR 3.0.0 – Gra 12: Labirynt (Klucz i Skarb)
# Najpierw zdobądź klucz 🔑, a potem otwórz skarb 💎!

scena Skarbiec (800, 560):
    tło = ""#1E1B4B""
    ma_klucz: logiczna = fałsz
    skarby: liczba = 0
    info: tekst = ""Zdobądź klucz 🔑, omijając mury!""

duszek Gracz:
    obraz = ""gracz""
    x = 70
    y = 490
    rozmiar = 40
    prędkość = 5

duszek Klucz:
    obraz = ""klucz""
    x = 720
    y = 480
    rozmiar = 44

duszek Skarb:
    obraz = ""skarb""
    x = 720
    y = 100
    rozmiar = 48

duszek Mur1:
    obraz = ""sciana""
    kolor = ""#6366F1""
    x = 340
    y = 330
    szerokość = 26
    wysokość = 330

duszek Mur2:
    obraz = ""sciana""
    kolor = ""#6366F1""
    x = 560
    y = 220
    szerokość = 420
    wysokość = 26

funkcja reset_rundy():
    Gracz.x = 70
    Gracz.y = 490
    Klucz.x = 720
    Klucz.y = 480
    Skarbiec.ma_klucz = fałsz

start:
    zagraj(""start.wav"")
    reset_rundy()

klatka:
    jeśli klawisz_wciśnięty(LEWO) oraz Gracz.x > 30:
        Gracz.x -= Gracz.prędkość
    jeśli klawisz_wciśnięty(PRAWO) oraz Gracz.x < 770:
        Gracz.x += Gracz.prędkość
    jeśli klawisz_wciśnięty(GÓRA) oraz Gracz.y > 55:
        Gracz.y -= Gracz.prędkość
    jeśli klawisz_wciśnięty(DÓŁ) oraz Gracz.y < 530:
        Gracz.y += Gracz.prędkość

    rysuj_tekst(Skarbiec.info, 24, 16, rozmiar=20, kolor=""#C7D2FE"")
    rysuj_tekst(""Skarby: "" + Skarbiec.skarby, 650, 16, rozmiar=22, kolor=""#FDE047"")

gdy Gracz dotknie Klucz:
    Skarbiec.ma_klucz = prawda
    Klucz.x = -100
    Skarbiec.info = ""Masz klucz! Teraz leć po skarb 💎!""
    zagraj(""moneta.wav"")

gdy Gracz dotknie Skarb:
    jeśli Skarbiec.ma_klucz == prawda:
        Skarbiec.skarby += 1
        Skarbiec.info = ""SKARB ZDOBYTY! +1 do kolekcji!""
        zagraj(""sukces.wav"")
        reset_rundy()
    inaczej:
        Skarbiec.info = ""Zamknięte! Najpierw znajdź klucz 🔑!""
        zagraj(""błąd.wav"")

gdy Gracz dotknie Mur1:
    zagraj(""błąd.wav"")
    reset_rundy()

gdy Gracz dotknie Mur2:
    zagraj(""błąd.wav"")
    reset_rundy()
",

        ["13. Labirynt: Ucieczka przed Duchem"] = @"# PROGRAMATOR 3.0.0 – Gra 13: Labirynt (Patrol Ducha)
# Duch 👻 pilnuje korytarza! Przemknij obok niego do mety 🏁.

scena Lochy (800, 560):
    tło = ""#0F172A""
    punkty: liczba = 0
    zycia: liczba = 3
    info: tekst = ""Uważaj na ducha 👻 i ściany!""

duszek Gracz:
    obraz = ""gracz""
    x = 70
    y = 280
    rozmiar = 40
    prędkość = 5

duszek Duch:
    obraz = ""duch""
    x = 400
    y = 120
    rozmiar = 46
    prędkość = 4

duszek Meta:
    obraz = ""meta""
    x = 730
    y = 280
    rozmiar = 48

duszek ScianaGora:
    obraz = ""sciana""
    kolor = ""#334155""
    x = 240
    y = 170
    szerokość = 26
    wysokość = 200

duszek ScianaDol:
    obraz = ""sciana""
    kolor = ""#334155""
    x = 560
    y = 390
    szerokość = 26
    wysokość = 200

funkcja start_gracza():
    Gracz.x = 70
    Gracz.y = 280

start:
    zagraj(""start.wav"")
    start_gracza()

klatka:
    # Ruch patrolującego ducha góra-dół
    Duch.y += Duch.prędkość
    jeśli Duch.y > 490 lub Duch.y < 90:
        Duch.prędkość = -Duch.prędkość

    jeśli klawisz_wciśnięty(LEWO) oraz Gracz.x > 30:
        Gracz.x -= Gracz.prędkość
    jeśli klawisz_wciśnięty(PRAWO) oraz Gracz.x < 770:
        Gracz.x += Gracz.prędkość
    jeśli klawisz_wciśnięty(GÓRA) oraz Gracz.y > 55:
        Gracz.y -= Gracz.prędkość
    jeśli klawisz_wciśnięty(DÓŁ) oraz Gracz.y < 530:
        Gracz.y += Gracz.prędkość

    rysuj_tekst(Lochy.info, 24, 16, rozmiar=20, kolor=""#E2E8F0"")
    rysuj_tekst(""Punkty: "" + Lochy.punkty + ""  |  Życia: "" + Lochy.zycia, 530, 16, rozmiar=20, kolor=""#F87171"")

gdy Gracz dotknie Duch:
    Lochy.zycia -= 1
    Lochy.info = ""Złapał Cię duch!""
    zagraj(""błąd.wav"")
    jeśli Lochy.zycia <= 0:
        Lochy.zycia = 3
        Lochy.punkty = 0
        Lochy.info = ""Koniec żyć — zaczynamy od nowa!""
    start_gracza()

gdy Gracz dotknie ScianaGora:
    zagraj(""błąd.wav"")
    start_gracza()

gdy Gracz dotknie ScianaDol:
    zagraj(""błąd.wav"")
    start_gracza()

gdy Gracz dotknie Meta:
    Lochy.punkty += 10
    Lochy.info = ""Udało się! +10 pkt!""
    zagraj(""sukces.wav"")
    start_gracza()
",

        ["14. Labirynt: Matematyczne Drzwi"] = @"# PROGRAMATOR 3.0.0 – Gra 14: Labirynt z Matematycznymi Drzwiami
# Przejdź korytarzem i wejdź w drzwi z POPRAWNYM wynikiem działania!

scena Zagadka (800, 560):
    tło = ""niebo""
    punkty: liczba = 0
    cel: liczba = 0
    pytanie: tekst = """"

duszek Gracz:
    obraz = ""gracz""
    x = 70
    y = 290
    rozmiar = 40
    prędkość = 6

duszek MurSrodek:
    obraz = ""sciana""
    kolor = ""#1E293B""
    x = 390
    y = 290
    szerokość = 260
    wysokość = 26

duszek DrzwiGora:
    obraz = ""karta""
    kolor = ""#2563EB""
    x = 690
    y = 145
    szerokość = 130
    wysokość = 80
    wartość: liczba = 0

duszek DrzwiDol:
    obraz = ""karta""
    kolor = ""#7C3AED""
    x = 690
    y = 435
    szerokość = 130
    wysokość = 80
    wartość: liczba = 0

funkcja nowa_zagadka():
    Gracz.x = 70
    Gracz.y = 290
    a = losuj(3, 9)
    b = losuj(3, 9)
    Zagadka.cel = a * b
    Zagadka.pytanie = tekst(""Wejdź w drzwi z wynikiem: "" + a + "" × "" + b)
    zly = Zagadka.cel + losuj(1, 5)
    jeśli losuj(1, 2) == 1:
        DrzwiGora.wartość = Zagadka.cel
        DrzwiDol.wartość = zly
    inaczej:
        DrzwiGora.wartość = zly
        DrzwiDol.wartość = Zagadka.cel

start:
    zagraj(""start.wav"")
    nowa_zagadka()

klatka:
    jeśli klawisz_wciśnięty(LEWO) oraz Gracz.x > 30:
        Gracz.x -= Gracz.prędkość
    jeśli klawisz_wciśnięty(PRAWO) oraz Gracz.x < 770:
        Gracz.x += Gracz.prędkość
    jeśli klawisz_wciśnięty(GÓRA) oraz Gracz.y > 60:
        Gracz.y -= Gracz.prędkość
    jeśli klawisz_wciśnięty(DÓŁ) oraz Gracz.y < 525:
        Gracz.y += Gracz.prędkość

    rysuj_tekst(Zagadka.pytanie, 24, 18, rozmiar=24, kolor=""#FFFFFF"")
    rysuj_tekst(""Punkty: "" + Zagadka.punkty, 640, 18, rozmiar=24, kolor=""#FDE047"")

gdy Gracz dotknie MurSrodek:
    zagraj(""błąd.wav"")
    Gracz.x = 70
    Gracz.y = 290

gdy Gracz dotknie DrzwiGora:
    jeśli DrzwiGora.wartość == Zagadka.cel:
        Zagadka.punkty += 10
        zagraj(""sukces.wav"")
    inaczej:
        Zagadka.punkty -= 5
        zagraj(""błąd.wav"")
    nowa_zagadka()

gdy Gracz dotknie DrzwiDol:
    jeśli DrzwiDol.wartość == Zagadka.cel:
        Zagadka.punkty += 10
        zagraj(""sukces.wav"")
    inaczej:
        Zagadka.punkty -= 5
        zagraj(""błąd.wav"")
    nowa_zagadka()
",

        ["15. Labirynt: Teleporter (Portale)"] = @"# PROGRAMATOR 3.0.0 – Gra 15: Labirynt z Teleporterem
# Mur odcina drogę do skarbu! Wejdź w Portal A 🌀, by przenieść się za ścianę!

scena Teleporter (800, 560):
    tło = ""kosmos""
    punkty: liczba = 0
    info: tekst = ""Wejdź w Portal 🌀, aby przeskoczyć za mur po skarb 💎!""

duszek Gracz:
    obraz = ""gracz""
    x = 90
    y = 470
    rozmiar = 42
    prędkość = 6

duszek MurBariera:
    obraz = ""sciana""
    kolor = ""#EC4899""
    x = 400
    y = 295
    szerokość = 28
    wysokość = 470

duszek PortalA:
    obraz = ""portal""
    x = 150
    y = 120
    rozmiar = 54

duszek PortalB:
    obraz = ""portal""
    x = 500
    y = 460
    rozmiar = 54

duszek Skarb:
    obraz = ""skarb""
    x = 700
    y = 120
    rozmiar = 50

funkcja start_pozycja():
    Gracz.x = 90
    Gracz.y = 470

start:
    zagraj(""start.wav"")
    start_pozycja()

klatka:
    jeśli klawisz_wciśnięty(LEWO) oraz Gracz.x > 30:
        Gracz.x -= Gracz.prędkość
    jeśli klawisz_wciśnięty(PRAWO) oraz Gracz.x < 770:
        Gracz.x += Gracz.prędkość
    jeśli klawisz_wciśnięty(GÓRA) oraz Gracz.y > 55:
        Gracz.y -= Gracz.prędkość
    jeśli klawisz_wciśnięty(DÓŁ) oraz Gracz.y < 530:
        Gracz.y += Gracz.prędkość

    rysuj_tekst(Teleporter.info, 24, 16, rozmiar=20, kolor=""#F472B6"")
    rysuj_tekst(""Skarby: "" + Teleporter.punkty, 650, 16, rozmiar=22, kolor=""#4ADE80"")

gdy Gracz dotknie MurBariera:
    zagraj(""błąd.wav"")
    start_pozycja()

gdy Gracz dotknie PortalA:
    Gracz.x = 580
    Gracz.y = 460
    Teleporter.info = ""Teleportacja udana! Zbierz skarb 💎!""
    zagraj(""moneta.wav"")

gdy Gracz dotknie Skarb:
    Teleporter.punkty += 1
    Teleporter.info = ""Brawo! Zdobyłeś skarb!""
    zagraj(""sukces.wav"")
    start_pozycja()
"
    };
}
