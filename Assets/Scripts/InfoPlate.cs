using UnityEngine;
using System.Collections.Generic;

public class InfoPlate
{
    public class Sculpture
    {
        public string NameFin { get; }
        public string Artist { get; }
        public string ArtistFin { get; }
        public string Time { get; }
        public string TimeFin { get; }
        public decimal Height { get; }
        public string Description { get; }
        public string DescriptionFin { get; }
        public string Material { get; }

        public Sculpture(
            string nameFin,
            string artist,
            string artistFin,
            string time,
            string timeFin,
            decimal height,
            string description,
            string descriptionFin,
            string material)
        {
            NameFin = nameFin;
            Artist = artist;
            ArtistFin = artistFin;
            Time = time;
            TimeFin = timeFin;
            Height = height;
            Description = description;
            DescriptionFin = descriptionFin;
            Material = material;
        }
    }

    public static Dictionary<string, Sculpture> Sculptures =
    new Dictionary<string, Sculpture>()
    {
        {
            "Kouros",
            new Sculpture(
                "Kouros", "Unknown", "Tuntematon",
                "6th century BC", "6. vuosisata eKr.",
                2.06m,
                @"Depicts a nude young male figure standing
rigidly with one foot forward and arms at
his sides. This is typical for ancient
Greek ""Kouros"" style sculptures which are
meant to represent the Archaic ideal of
youth, strength, and perfection rather
than any individual person. Multiple
original marble Kouros statues have
survived.",
                @"Esittää alastonta nuorta mieshahmoa, joka
seisoo jäykässä asennossa toinen jalka
hieman edessä ja kädet sivuillaan. Tämä
on tyypillistä antiikin Kreikan
kouros-veistoksille, joiden tarkoituksena
oli kuvata arkaaisen kauden ihannetta
nuoruudesta, voimasta ja täydellisyydestä
yksittäisen henkilön sijaan. Useita
alkuperäisiä marmorisia kouros-patsaita
on säilynyt nykypäivään asti.",
                "Marble")
        },
        {
            "Peplos Kore",
            new Sculpture(
                "Peplos-kore", "Unknown", "Tuntematon",
                "6th century BC", "6. vuosisata eKr.",
                1.28m,
                @"This marble statue depicts a young female
figure, most likely a goddess, in a fairly
typical rigid and frontal pose. Originally
the sculpture would have been painted in
vivid colors. Korai are the female
counterparts of the male Kouroi sculptures.
Notably Kore statues are depicted clothed
as opposed to the heroic nudity of Kouros
sculptures.",
                @"Tämä marmoripatsas esittää nuorta naishahmoa,
todennäköisesti jumalatarta, melko
tyypillisessä jäykässä ja suoraan eteenpäin
suuntautuvassa asennossa. Alun perin
veistos olisi ollut maalattu kirkkailla
väreillä. Koraiveistokset ovat naispuolisia
vastineita miespuolisille kouros-veistoksille.
Huomionarvoista on, että kore-patsaat
esitetään pukeutuneina, toisin kuin
kouros-veistosten sankarillisen alastomat
hahmot.",
                "Marble")
        },
        {
            "Athena, Temple of Aphaia, west pediment",
            new Sculpture(
                "Afaian temppelin länsipäädyn Athena", "Unknown", "Tuntematon",
                "6th century BC", "6. vuosisata eKr.",
                1.68m,
                @"Part of a larger collection of marble
statues originally placed at the west
pediment of the Temple of Aphaia in Greece.
Depicts the goddess Athena watching over
a battle scene. The battle in question is
most likely the second sack of Troy by
the Achaeans. Unlike later classical
figures, her pose is rigid, reflecting
the Archaic ideals of order and clarity
rather than natural movement.",
                @"Osa suurempaa marmoripatsaiden kokonaisuutta,
joka sijaitsi alun perin Kreikassa
sijaitsevan Afaian temppelin länsipäädyssä.
Esittää jumalatar Ateenaa tarkkailemassa
taistelukohtausta. Kyseessä oleva taistelu
on todennäköisesti akhaialaisten toinen
Troijan ryöstö. Toisin kuin myöhemmät
klassisen kauden hahmot, hänen asentonsa
on jäykkä, mikä heijastaa arkaaisen kauden
järjestyksen ja selkeyden ihanteita
luonnollisen liikkeen sijaan.",
                "Marble")
        },
        {
            "Kritios Boy",
            new Sculpture(
                "Kritioksen poika", "Kritios", "Kritios",
                "5th century BC", "5. vuosisata eKr.",
                1.17m,
                @"A marble statue from the Early Classical
era. The first known use of contrapposto,
where the weight of the body is placed
mostly on one leg which causes the body
to take the shape of a subtle S curve.
The statue is attributed to the sculptor
Kritos, it is not known how truthful this
is. Kritos is known for being the teacher
of Myron, who would later go on to perfect
the Classical style.",
                @"Varhaisklassisen kauden marmoripatsas.
Siinä esiintyy ensimmäistä kertaa tunnettu
contrapposto-asento, jossa vartalon paino
on pääasiassa yhden jalan varassa, mikä
saa kehon muodostamaan hienovaraisen
S-kirjaimen muotoisen kaaren. Patsas on
liitetty kuvanveistäjä Kritiokseen, mutta
tämän tiedon paikkansapitävyydestä ei ole
varmuutta. Kritioksen tiedetään olleen
Myronin opettaja. Joka tulisi myöhemmin
kehittämään klassisen tyylin sen
huippuunsa.",
                "Marble")
        },
        {
            "Artemision Bronze",
            new Sculpture(
                "Artemisionin pronssipatsas", "Unknown", "Tuntematon",
                "5th century BC", "5. vuosisata eKr.",
                2.09m,
                @"This original Early Classical bronze statue
depicts either Zeus or Poseidon depending
on if the now missing attribute in his
hand was a thunderbolt or a trident. The
dynamic, open pose displays shift away
from the rigid frontality of Archaic
sculpture toward the harmony and naturalism
that would come to define the Classical
style.",
                @"Tämä alkuperäinen varhaisklassisen kauden
pronssipatsas esittää joko Zeusta tai
Poseidonia riippuen siitä, oliko hänen
kädessään alun perin salama vai atraimen.
Dynaaminen ja avoin asento osoittaa
siirtymää pois arkaaisen kuvanveiston
jäykästä etuasennosta kohti harmoniaa ja
luonnollisuutta, jotka tulisivat määrittelemään
klassista tyyliä.",
                "Bronze")
        },
        {
            "Giustiniani Hestia",
            new Sculpture(
                "Giustiniani-Hestia", "Unknown", "Tuntematon",
                "5th century BC", "5. vuosisata eKr.",
                1.93m,
                @"Depicts the goddess Hestia clothed in a
garment called peplos. One of the few
surviving examples of early classical
female sculptures. The original bronze
has not survived, but the statue is known
today through Roman marble copies.",
                @"Esittää jumalatar Hestiaa peplos-nimisessä
vaatteessa. Tämä on yksi harvoista
säilyneistä esimerkeistä varhaisklassisen
kauden naiskuvanveistosta. Alkuperäinen
pronssiveistos ei ole säilynyt, mutta
patsas tunnetaan nykyään roomalaisten
marmorikopioiden kautta.",
                "Original bronze")
        },
        {
            "Doryphoros",
            new Sculpture(
                "Keihäänkantaja", "Polykleitos", "Polykleitos",
                "5th century BC", "5. vuosisata eKr.",
                2.12m,
                @"Depicts a warrior in a relaxed contrapposto
stance, having most of his weight on one
foot. As one of the most famous examples
of Classical Greek art, the sculpture
embodies Polykleitos's concept of the
ideal human proportions and harmony, or
""canon"". The canon set here by Polykleitos
will go on to inspire and guide artists
for millenniums to come. The original
bronze is lost and would have included a
spear, but numerous Roman marble copies
exist.",
                @"Esittää soturia rennossa contrapposto-asennossa,
jossa suurin osa hänen painostaan on yhden
jalan varassa. Yhtenä klassisen kreikkalaisen
taiteen tunnetuimmista esimerkeistä veistos
ilmentää Polykleitoksen käsitystä ihmisen
ihanteellisista mittasuhteista ja harmoniasta
eli ”kaanonia”. Polykleitoksen tässä
määrittelemä kaanon tulisi inspiroimaan
ja ohjaamaan taiteilijoita vuosituhansien
ajan. Alkuperäinen pronssiveistos on
kadonnut, ja siihen olisi kuulunut keihäs,
mutta lukuisia roomalaisia marmorikopioita
on säilynyt.",
                "Original bronze")
        },
        {
            "Discophoros",
            new Sculpture(
                "Kiekonkantaja", "Polykleitos", "Polykleitos",
                "5th century BC", "5. vuosisata eKr.",
                1.80m,
                @"Depicts an athlete in a moment of thought
before throwing a discus. This is another
great example along with Doryphoros of
Polykleitos's idea of the ideal human
form, called ""canon"". It is easy to see
why Polyclitus is regarded as one of the
most important sculptors of classical
antiquity. The original bronze sculpture
hasn't survived, but multiple Roman marble
copies still exist.",
                @"Esittää urheilijaa pohtimassa hetkeä ennen
kiekon heittämistä. Tämä on toinen
erinomainen esimerkki Doryforoksen ohella
Polykleitoksen käsityksestä ihanteellisesta
ihmiskehosta, jota kutsutaan ”kaanoniksi”.
On helppo ymmärtää, miksi Polykleitosta
pidetään yhtenä antiikin klassisen kauden
merkittävimmistä kuvanveistäjistä.
Alkuperäinen pronssiveistos ei ole säilynyt,
mutta useita roomalaisia marmorikopioita
on edelleen olemassa.",
                "Original bronze")
        },
        {
            "Discobolus",
            new Sculpture(
                "Kiekonheittäjä", "Myron", "Myron",
                "5th century BC", "5. vuosisata eKr.",
                1.70m,
                @"Depicts an athlete throwing a discus.
Notably the athlete's muscles don't seem
strained from the effort and his expression
remains calm. Typical for Myron's search
for harmony and perfection. The original
bronze sculpture hasn't survived, but
multiple Roman marble and bronze copies
still exist.",
                @"Esittää kiekkoa heittävää urheilijaa.
Huomionarvoista on, etteivät urheilijan
lihakset vaikuta jännittyneiltä suorituksen
aikana ja hänen ilmeensä pysyy rauhallisena.
Tämä on tyypillistä Myronin pyrkimykselle
harmoniaan ja täydellisyyteen. Alkuperäinen
pronssiveistos ei ole säilynyt, mutta
useita roomalaisia marmori- ja pronssikopioita
on edelleen olemassa.",
                "Original bronze")
        },
        {
            "Athena Giustiniani",
            new Sculpture(
                "Giustiniani-Athena", "Unknown", "Tuntematon",
                "5th century BC", "5. vuosisata eKr.",
                2.25m,
                @"Depicts the goddess Athena armed with a
spear, standing in a dignified and calm
pose. At her feet is a coiled serpent.
The original Greek bronze is lost, but
the statue survives through Roman marble
copies.",
                @"Esittää jumalatar Ateenaa, joka on
aseistautunut keihäällä ja seisoo arvokkaassa
ja rauhallisessa asennossa. Hänen jalkojensa
vieressä on kerälle kiertynyt käärme.
Alkuperäinen kreikkalainen pronssiveistos
on kadonnut, mutta patsas on säilynyt
roomalaisten marmorikopioiden kautta.",
                "Original bronze")
        },
        {
            "Aphrodite of Knidos",
            new Sculpture(
                "Knidoksen Afrodite", "Praxiteles", "Praxiteles",
                "4th century BC", "4. vuosisata eKr.",
                2.00m,
                @"Depicts the goddess Aphrodite nude as
she's reaching for her bath towel. It was
revolutionary as one of the first female
nudes in Greek art, offering an alternative
idea to the prevalent male heroic nudity.
As one of the most renowned sculptors of
the classical period, Praxiteles established
a canon for the proportions of the female
nude with this sculpture. The original
bronze is lost, but many Roman marble
copies exist.",
                @"Esittää jumalatar Afroditea alastomana
kurottamassa kylpypyyhettään kohti. Veistos
oli vallankumouksellinen yhtenä kreikkalaisen
taiteen ensimmäisistä naisalastomuutta
esittävistä veistoksista, tarjoten
vaihtoehdon tuolloin vallinneelle
miespuoliselle sankarilliselle alastomuudelle.
Klassisen kauden yhtenä tunnetuimmista
kuvanveistäjistä Praksiteleella oli tämän
veistoksen myötä merkittävä rooli
naisalastomuuden mittasuhteiden kaanonin
luomisessa. Alkuperäinen pronssiveistos
on kadonnut, mutta monia roomalaisia
marmorikopioita on säilynyt.",
                "Original Marble")
        },
        {
            "Farnese Hercules",
            new Sculpture(
                "Farnesen Herkules", "Lysippos", "Lysippos",
                "4th century BC", "4. vuosisata eKr.",
                3.17m,
                @"Depicts the hero Hercules resting against
his club which has the skin of Nemean lion
draped over it. Behind his back he holds
the three golden apples of Hesperides.
According to Greek mythology both slaying
the lion and stealing the apples were two
of the 12 labours tasked to Hercules by
the king Eurystheus. The original Greek
bronze was melted down by the crusaders
in 1205 during the sack of Constantinople,
but Roman marble copy survives. The sculptor
Lysippos was seen as a successor to the
famous Polykleitos. Amongst other
accomplishments Lysippos was the personal
sculptor to Alexander the Great.",
                @"Esittää sankari Herkulesta nojaamassa
nuijaansa, jonka päälle on ripustettu
Nemean leijonan talja. Selkänsä takana
hän pitää kolmea Hesperidien kultaista
omenaa. Kreikkalaisen mytologian mukaan
sekä leijonan surmaaminen että omenoiden
varastaminen olivat kaksi niistä kahdestatoista
urotyöstä, jotka kuningas Eurystheus
määräsi Herkulesin suoritettaviksi.
Alkuperäinen kreikkalainen pronssiveistos
sulatettiin ristiretkeläisten toimesta
vuonna 1205 Konstantinopolin ryöstön
aikana, mutta roomalainen marmorikopio on
säilynyt. Kuvanveistäjä Lysipposta pidettiin
kuuluisan Polykleitoksen seuraajana. Muiden
saavutustensa ohella Lysippos toimi
Aleksanteri Suuren henkilökohtaisena
kuvanveistäjänä.",
                "Original bronze")
        },
        {
            "Venus de' Medici",
            new Sculpture(
                "Medici-Venus", "Unknown", "Tuntematon",
                "4th century BC", "4. vuosisata eKr.",
                1.53m,
                @"Depicts the goddess of love Aphrodite
emerging from the sea covering herself
with her hands. The sculpture takes
inspiration from Praxiteles's 'Aphrodite
of Knidos' as is evident in the pose.
Original bronze is lost, but a 1st century
BC marble copy has survived.",
                @"Esittää rakkauden jumalatar Afroditea
nousemassa merestä ja peittämässä itseään
käsillään. Veistos on saanut vaikutteita
Praksiteleen Knidoksen Afrodite -veistoksesta,
mikä näkyy selvästi hahmon asennossa.
Alkuperäinen pronssiveistos on kadonnut,
mutta siitä on säilynyt ensimmäiseltä
vuosisadalta eaa. peräisin oleva
marmorikopio.",
                "Probably bronze")
        },
        {
            "Dying Gaul",
            new Sculpture(
                "Kuoleva gallialainen", "Epigonus", "Epigonos",
                "3rd century BC", "3. vuosisata eKr.",
                1.86m,
                @"Depicts a wounded Gallic warrior in his
last moments before death, emphasizing
pain, defeat, and dignity. His sword and
shield lie besides him. The original bronze
would have been commissioned to celebrate
Greek's victory over the Gaulish people,
but nowadays only a later marble copy
survives.",
                @"Esittää haavoittunutta gallialaista soturia
hänen viimeisinä hetkinään ennen kuolemaa
korostaen tuskaa, tappiota ja arvokkuutta.
Hänen miekkansa ja kilpensä makaavat hänen
vieressään. Alkuperäinen pronssiveistos
tilattiin todennäköisesti juhlistamaan
kreikkalaisten voittoa gallialaisista,
mutta nykyään siitä on säilynyt ainoastaan
myöhempi marmorikopio.",
                "Probably bronze")
        },
        {
            "Drunken Satyr",
            new Sculpture(
                "Juopunut satyyri", "Unknown", "Tuntematon",
                "3rd century BC", "3. vuosisata eKr.",
                2.05m,
                @"Depicts a satyr collapsed into a drunken
slumber. The sculpture is notable in its
seemingly sexual nudity, in contrast to
the idealized heroic nudity of earlier
Greek art, reflecting the Hellenistic
period's departure from Classical restraint.
It is unknown if the sculpture is a marble
copy of an earlier bronze, or if its an
original.",
                @"Esittää kaatunutta satyyria, joka on
vaipunut humalaiseen uneen. Veistos on
huomionarvoinen näennäisen eroottisen
alastomuutensa vuoksi, mikä eroaa aiemman
kreikkalaisen taiteen ihannoidusta
sankarillisesta alastomuudesta. Tämä
heijastaa hellenistisen kauden irtautumista
klassisen kauden pidättyväisyydestä. Ei
tiedetä, onko veistos kopio aiemmasta
pronssiveistoksesta vai alkuperäinen
teos.",
                "Possibly bronze")
        },
        {
            "Venus de Milo",
            new Sculpture(
                "Miloksen Venus", "Alexandros", "Aleksandros",
                "2nd century BC", "2. vuosisata eKr.",
                2.00m,
                @"Believed to depict Aphrodite/Venus, the
goddess of love. The statue is missing
both of her arms, but this hasn't stopped
it from becoming perhaps the most famous
ancient Greek sculpture in the world.
Unlike many others, this sculpture survives
as an original Greek marble, not a Roman
copy.",
                @"Veistoksen uskotaan esittävän rakkauden
jumalatar Afroditea/Venusta. Patsaalta
puuttuvat molemmat kädet, mutta tämä ei
ole estänyt sitä muodostumasta ehkä maailman
tunnetuimmaksi antiikin kreikkalaiseksi
veistokseksi. Toisin kuin monet muut
veistokset, tämä on säilynyt alkuperäisenä
kreikkalaisena marmoriteoksena eikä
roomalaisena kopiona.",
                "Marble")
        },
        {
            "Nike of Samothrace",
            new Sculpture(
                "Samothraken Nike", "Unknown", "Tuntematon",
                "2nd century BC", "2. vuosisata eKr.",
                2.75m,
                @"This masterpiece of the Hellenistic era
depicts the goddess Nike (Victory) alighting
from flight on the bow of a warship. The
statue survives as an original marble,
though the head and arms of the goddess
are missing.",
                @"Tämä hellenistisen kauden mestariteos
esittää voiton jumalatar Nikeä laskeutumassa
lentäen sotalaivan keulalle. Patsas on
säilynyt alkuperäisenä marmoriveistoksena,
vaikka jumalattaren pää ja kädet
puuttuvat.",
                "Marble")
        },
        {
            "Laocoön and His Sons",
            new Sculpture(
                "Laokoon ja hänen poikansa", "Unknown", "Tuntematon",
                "2nd century BC", "2. vuosisata eKr.",
                2.39m,
                @"Depicts the Trojan priest Laocoön and his
sons Antiphantes and Thymbraeus being
attacked by sea serpents. The stories vary
on how the group became to be attacked by
the serpents, but interestingly one version
notes that the eldest son was able to
escape, and the composition of the sculpture
seems to allow for that possibility. After
its discovery in Rome in 1506 it made a
great impression on the Italian artists
of Renaissance, like Michelangelo. It is
not known if the marble is an original or
a copy of an earlier bronze.",
                @"Esittää troijalaista pappia Laokoonia ja
hänen poikiaan Antifantesta ja Thymbraiosta
merikäärmeiden hyökkäyksen kohteena.
Tarinat vaihtelevat sen suhteen, miksi
käärmeet hyökkäsivät heidän kimppuunsa,
mutta erään version mukaan vanhin poika
onnistui pakenemaan. Veistoksen sommittelu
näyttääkin jättävän tälle mahdollisuudelle
tilaa. Löytämisensä jälkeen Roomasta vuonna
1506 veistos teki suuren vaikutuksen
renessanssin italialaisiin taiteilijoihin,
kuten Michelangeloon. Ei tiedetä, onko
marmoriveistos alkuperäinen vai kopio
aiemmasta pronssiveistoksesta.",
                "Original bronze")
        },
        {
            "Sleeping Hermaphroditus",
            new Sculpture(
                "Nukkuva hermafrodiitti", "Polycles", "Polycles",
                "2nd century BC", "2. vuosisata eKr.",
                1.74m,
                @"The sculpture depicts a sleeping
Hermaphroditus, when viewed from behind,
the figure can easily be mistaken for a
sleeping woman, highlighting the deliberate
androgyny of the sculpture. The original
Greek bronze is lost, but the work is
known today through multiple Roman marble
copies. The depicted mattress is a later
17th century addition.",
                @"Veistos esittää nukkuvaa Hermafroditosta.
Takaa katsottuna hahmon voi helposti
sekoittaa nukkuvaan naiseen, mikä korostaa
veistoksen tarkoituksellista kaksisukupuolisuutta.
Alkuperäinen kreikkalainen pronssiveistos
on kadonnut, mutta teos tunnetaan nykyään
useiden roomalaisten marmorikopioiden
kautta. Kuvattu patja on myöhempi,
1600-luvulla lisätty osa.",
                "Original bronze")
        },
        {
            "Crouching Venus",
            new Sculpture(
                "Kyyristyvä Afrodite", "Doidalsas", "Doidalsas",
                "3rd century BC", "3. vuosisata eKr.",
                1.25m,
                @"Depicts the goddess of love, Aphrodite
crouching while shielding herself with
her arms. In Hellenistic fashion her pose
is dynamic and twisting, designed to be
viewed from multiple angles. The original
sculpture was likely cast in bronze and
is attributed to Doidalsas, but the work
survives today only through numerous Roman
marble copies.",
                @"Esittää rakkauden jumalatar Afroditea
kyyristyneenä ja suojaamassa itseään
käsivarsillaan. Hellenistiselle kaudelle
tyypilliseen tapaan hänen asentonsa on
dynaaminen ja kiertynyt, ja veistos on
suunniteltu katsottavaksi useista eri
kulmista. Alkuperäinen veistos oli
todennäköisesti valettu pronssista, ja se
on liitetty kuvanveistäjä Doidalsakseen.
Teos on kuitenkin säilynyt nykypäivään
ainoastaan lukuisten roomalaisten
marmorikopioiden kautta.",
                "Marble")
        },
        {
            "Farnese Bull",
            new Sculpture(
                "Farnesen härkä", "Apollonius of Tralles", "Apollonios ja Tauriskos",
                "2nd century BC", "2. vuosisata eKr.",
                3.70m,
                @"The sculpture depicts Amphion and Zethus,
twin sons of Zeus and Antiope, restraining
a powerful bull to whose horns they are
about to bind Drice to, shown cowering in
fear at the animal's feet. Antiope stands
nearby observing the act of retribution.
Dirce is the cruel wife of King Lycus of
Thebes, who abused Antiope for many years.
After escaping from Dirce's grasp Antiope
is reunited with her sons who then take
revenge upon the cruel woman. The sculpture
is a Roman copy of an earlier Greek marble,
it is also the largest surviving single
sculpture from antiquity.",
                @"Veistos esittää Amfionia ja Zethosta,
Zeuksen ja Antiopen kaksoispoikia, jotka
pitelevät voimakasta härkää ennen Dirke
nimisen naisen sitomista sen sarviin.
Dirke on kuvattu kyyristyneenä pelosta
eläimen jalkojen juuressa. Antiope seisoo
lähistöllä tarkkailemassa kostoa. Dirke
oli Theban kuninkaan Lykoksen julma vaimo,
joka oli pahoinpidellyt Antiopeta vuosien
ajan. Paettuaan Dirken vallasta Antiope
palaa poikeinsa luokse, jonka jälkeen he
kostavat julmalle naiselle. Veistos on
roomalainen kopio aiemmasta kreikkalaisesta
marmoriveistoksesta. Se on myös suurin
antiikin ajalta säilynyt yksittäinen
veistos.",
                "Marble")
        }
    };
}
