ReadMe

Video af brug af hjemmesiden er vedhæftet.


Opsætning:

I "Visual Studio Community 2022" installeres "ASP.NET and web development" under "tools and features".

Nyt projekt laves af typen "ASP.NET Core Web App (Model-View-Controller)" hvor "Authentication type" sættes til "None".

"MsSQL" og "Microsoft SQL Server Management Studio" bruges til databasen. 
I "Microsoft SQL Server Management Studio" skal der oprettes en server og database.
I Visual Studio projektet i "appsettings.json" skal "DefaultConnection" have "Server=" og "Database=" tilsvarende ændret.

Følgende NuGet pakker skal være installeret: 
	"Microsoft.EntityFrameworkCore"
	"Microsoft.EntityFrameworkCore.SqlServer"
	"Microsoft.EntityFrameworkCore.Tools"
	"Microsoft.VisualStudio.Web.CodeGeneration.Design"

Ved brug af "Package Manager Console" laves migrations "add-migration GiveName"
og databasen opdateres "update-database".


Navigation til enkelte sider:

Formularer til login og registrering findes i "Views" -> "WebUser" -> "SignUserUp.cshtml" og "Views" -> "WebUser" -> "LogUserIn.cshtml".
Logout findes i "Views" -> "Shared" -> "_LoginPartial.cshtml".


Validering af brugerinput findes i "Models" -> "SignUpViewModel.cs". Her er der brugt RegEx på linje 10 og 15. "DataAnnotation" attributterne bruger JavaScript som jeg forstår det.

SQL Injection er der sikret mod igennem brugen af Entity Framework som et ORM lag som automatisk går igennem nogle ekstra trin for at have parameteriseret statements. 
Dette kan f.eks. ses i "Controllers" -> "WebUserController.cs" på linje 108-116. 
"DbSt<UserAccount>" finde i "Data" -> "ApplicationDbContext.cs" og "UserAccount" modellen fides i "Models" -> "UserAccount".

En liste over brugere og deres billeder ses i "Views" - "WebUser" > "ListUsers". 
Billedere kommer i en ViewBag lavet i "WebUserontroller". 
Billede modellen finde i "Models" -> "Picture". 
Upload metoden af billederne findes i "WebCntrollers" på linje 31-53
Upload visningen findes i "Views" -> "Webser -> "Index".
Billeder gemmes i en mappe i projektet: "wwwroot" -> "images". Metoden kan ses i "WebUserController" på linje 42-52.

Det er noget responsit i "Views" -> "Shared" -> "_Layout.cshtml" på lije 5.

Der er noget css f.eks. i "View" -> "WebUser" -> "ListUser.cshtml" på linje 30. 

Der er noget javascript i "View" -> "Shared" -> "_Layout.cshtml" på linje 53.

Der laves et ajax kald i "View" -> "Shared" -> "_Layout.cshtml" på linje 35.

[Authorize] er over metoderne, hvor man skal være logget ind. Dette kan ses i "Controllers" -> "WebUserController.cs" 
