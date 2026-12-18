# TP1 : ASP.NET Core MVC et systèmes de routage

Projet `ASPCoreFirstApp` (ASP.NET Core MVC, .NET 10). Pas de base de données dans ce TP : les films, les clients et
les réservations sont des listes statiques en mémoire (`Data/CinemaData.cs`).

## Lancer le projet

```bash
cd tp1/ASPCoreFirstApp
dotnet run
```

Puis ouvrir http://localhost:5134/movie.

## Arborescence

```
ASPCoreFirstApp/
├─ Controllers/   HomeController, MovieController, CustomerController
├─ Models/        Movie, Customer
├─ ViewModels/    MovieCustomerViewModel
├─ Data/          CinemaData (listes statiques)
├─ Views/Movie/   Index, Details, MovieCustomers
└─ wwwroot/images affiches des films
```

Les traces des tests sont dans `docs/` et les captures dans `docs/captures/`. Chaque étape a son commit.

## Premiers pas : modèle, contrôleur, vue

- `Models/Movie.cs` : `Id` et `Name`, plus `ImageUrl` ajouté pour la question 7.
- `MovieController.Index()` renvoie une liste de films à la vue `Views/Movie/Index.cshtml` (`@model IEnumerable<Movie>`).
- `Edit(int id)` reçoit l'id depuis l'URL et renvoie `Content("Test Id " + id)` :

```
GET /movie/edit/1      -> HTTP 200 : Test Id 1
GET /movie/edit/abc    -> HTTP 404
```

## 1. Systèmes de routage

### Q1. Route `Movie/released/{year}/{month}` vers l'action ByRelease

Action :

```csharp
public IActionResult ByRelease(int year, int month)
{
    return Content("Films sortis en " + month + "/" + year);
}
```

**Routage conventionnel** (commit `319c8d9`), dans `Program.cs`, **avant** la route par défaut, car les routes sont essayées
dans l'ordre et la route par défaut accepterait aussi cette URL :

```csharp
app.MapControllerRoute(
    name: "moviesByRelease",
    pattern: "movie/released/{year}/{month}",
    defaults: new { controller = "Movie", action = "ByRelease" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

**Routage par attributs** (commit `6181133`, voir Q4) : la même URL est déclarée directement sur l'action, et la route
conventionnelle `moviesByRelease` est supprimée :

```csharp
[HttpGet("movie/released/{year}/{month}")]
public IActionResult ByRelease(int year, int month)
```

### Q2. `/Movie/released/2020` sans le mois

```
Route conventionnelle : movie/released/{year}/{month}
GET /Movie/released/2020/03        -> HTTP 200 : Films sortis en 3/2020
GET /Movie/released/2020           -> HTTP 404
```

**Ce qui se passe** : la route `movie/released/{year}/{month}` exige les deux segments, donc `/Movie/released/2020` ne la
respecte pas. La route par défaut `{controller}/{action}/{id?}` est alors essayée : elle lit `controller = Movie`,
`action = released`, `id = 2020`. Il n'existe aucune action `released` dans `MovieController`, donc on obtient une **404**.

**Rendre le mois optionnel** : ajouter `?` au paramètre dans la route, et rendre le paramètre de l'action nullable
pour savoir si le mois a été donné :

```csharp
pattern: "movie/released/{year}/{month?}"

public IActionResult ByRelease(int year, int? month)
{
    if (month is null)
        return Content("Films sortis en " + year);
    return Content("Films sortis en " + month + "/" + year);
}
```

```
Route conventionnelle : movie/released/{year}/{month?} et paramètre int? month
GET /Movie/released/2020/03        -> HTTP 200 : Films sortis en 3/2020
GET /Movie/released/2020           -> HTTP 200 : Films sortis en 2020
```

Avec `int month` (non nullable), un mois absent vaudrait `0`, et on ne pourrait pas distinguer « pas de mois » d'un mois invalide.
Autre possibilité : une valeur par défaut dans la route, par exemple `{month=1}`.

### Q3. Contraintes de type

```csharp
pattern: "movie/released/{year:int:length(4)}/{month:int:range(1,12)?}"
```

- `year:int:length(4)` : un entier écrit avec exactement 4 caractères ;
- `month:int:range(1,12)?` : un entier entre 1 et 12, toujours optionnel.

```
GET /Movie/released/2020/03        -> HTTP 200 : Films sortis en 3/2020
GET /Movie/released/2020           -> HTTP 200 : Films sortis en 2020
GET /Movie/released/2020/12        -> HTTP 200 : Films sortis en 12/2020
GET /Movie/released/2020/13        -> HTTP 404
GET /Movie/released/2020/0         -> HTTP 404
GET /Movie/released/20/03          -> HTTP 404
GET /Movie/released/20201/03       -> HTTP 404
GET /Movie/released/abcd/03        -> HTTP 404
GET /Movie/released/2020/ab        -> HTTP 404
```

Quand une contrainte n'est pas respectée, la route ne correspond simplement pas : l'action n'est jamais appelée et
on obtient une 404, pas une erreur 400. Les contraintes servent à choisir la bonne route, pas à valider les données métier.

### Q4. Routage par attributs pour Index, Edit et ByRelease

```csharp
public class MovieController : Controller
{
    [HttpGet("movie")]
    [HttpGet("movie/index")]
    public IActionResult Index() { ... }

    [HttpGet("movie/edit/{id:int}")]
    public IActionResult Edit(int id) { ... }

    [HttpGet("movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
    public IActionResult ByRelease(int year, int? month) { ... }
}
```

**Faut-il ajouter `app.MapControllers()` ?** Pas dans ce projet. Deux essais (trace complète : `docs/q4-attributs.txt`) :

| URL | A : seulement `MapControllerRoute("default", ...)` | B : seulement `MapControllers()` |
|---|---|---|
| `/` (HomeController, sans attribut) | 200 | **404** |
| `/Movie`, `/Movie/Index` | 200 | 200 |
| `/Movie/Edit/1` | 200 | 200 |
| `/Movie/released/2020/03` | 200 | 200 |
| `/Movie/released/2020/13` | 404 | 404 |
| `/Movie/ByRelease?year=2020` | **404** | **404** |

- `MapControllerRoute()` ajoute une route conventionnelle **et** enregistre aussi les actions qui ont des attributs de route.
  Dans une application MVC qui l'appelle déjà, les attributs fonctionnent sans `MapControllers()`.
- `MapControllers()` n'enregistre **que** les routes par attributs. Sans route conventionnelle, `HomeController`, qui n'a pas
  d'attributs, n'est plus accessible (essai B : `/` renvoie 404). Il sert surtout aux API Web, où tous les contrôleurs
  ont `[Route]`/`[HttpGet]`.
- Une action qui a un attribut de route **n'est plus accessible par les routes conventionnelles** : `/Movie/ByRelease?year=2020`
  renvoie 404 dans les deux essais.

Le projet garde donc `MapControllerRoute("default", ...)` pour `HomeController`, et des attributs sur `MovieController`.

**Comparaison**

| Critère | Routage par attributs | Routage conventionnel |
|---|---|---|
| Lisibilité | l'URL est écrite juste au-dessus de l'action | il faut aller voir `Program.cs` pour savoir quelle URL mène à l'action |
| Granularité | chaque action peut avoir une URL libre (`movie/released/...`), plusieurs URL, un verbe HTTP précis | même forme `{controller}/{action}/{id?}` pour tous, les cas particuliers demandent des routes en plus, dans le bon ordre |
| Maintenance | renommer une action ne change pas son URL ; mais les routes sont dispersées dans tous les contrôleurs | une règle centrale ; mais une route spéciale mal placée peut en masquer une autre (ordre important, voir Q1) |
| API ou vues | standard pour les API REST (`[Route("api/[controller]")]`, `[HttpGet("{id}")]`) | adapté aux sites MVC classiques avec des vues, où les URL suivent les noms des contrôleurs |

## 2. Contrôleurs, modèles et ViewModel

### Q5. Un film et la liste des clients qui l'ont réservé

```csharp
public class MovieCustomerViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Customer> Customers { get; set; } = new();
}
```

Les réservations sont des couples (film, client) dans `CinemaData.Reservations`. L'action construit le ViewModel :

```csharp
[HttpGet("movie/{id:int}/customers")]
public IActionResult MovieCustomers(int id)
{
    var movie = CinemaData.Movies.FirstOrDefault(m => m.Id == id);
    if (movie is null)
        return NotFound();

    var viewModel = new MovieCustomerViewModel
    {
        Movie = movie,
        Customers = CinemaData.CustomersWhoReserved(id),
    };
    return View(viewModel);
}
```

Vue `Views/Movie/MovieCustomers.cshtml` :

```cshtml
@model ASPCoreFirstApp.ViewModels.MovieCustomerViewModel

<h2>@Model.Movie.Name</h2>
<h4>Clients ayant réservé ce film</h4>
<ul>
    @foreach (var customer in Model.Customers)
    {
        <li>@customer.Name</li>
    }
</ul>
```

![Film et clients](docs/captures/q5-film-et-clients-viewmodel.png)

**Pourquoi pas `@model Movie` et `@model List<Customer>` sur la même vue ?** Une vue Razor a **un seul** modèle typé :
elle est compilée en une classe `RazorPage<TModel>`, et `@model` fixe ce `TModel`. Deux directives `@model` provoquent
une erreur de compilation. De plus, le contrôleur ne transmet qu'**un** objet avec `return View(objet)`.

**Ce que résout le ViewModel** : il regroupe dans un seul objet tout ce dont la vue a besoin (ici un film et ses clients).
La vue reste fortement typée (IntelliSense, erreurs détectées à la compilation), sans passer par `ViewBag`/`ViewData`, qui ne
sont pas typés. Il permet aussi de n'envoyer à la vue que les données utiles, sans modifier les modèles du domaine.

### Q6. Récupérer un client par son Id

```csharp
public class CustomerController : Controller
{
    public IActionResult CustomerDetails(int id)
    {
        var customer = CinemaData.Customers.FirstOrDefault(c => c.Id == id);
        if (customer is null)
            return Content("Client introuvable");
        return Content(customer.Name!);
    }
}
```

```
GET /Customer/CustomerDetails/1    -> HTTP 200 : Amira Ben Salah
GET /Customer/CustomerDetails/2    -> HTTP 200 : Youssef Trabelsi
GET /Customer/CustomerDetails/99   -> HTTP 200 : Client introuvable
```

Cette action n'a pas d'attribut de route : elle passe par la route conventionnelle `{controller}/{action}/{id?}`.
Comme demandé, le cas introuvable renvoie un message avec `Content()` (code 200). Les pages de films, elles, renvoient
`NotFound()` (404) pour un id inconnu.

### Q7. Interfaces liste et détails

- `Views/Movie/Index.cshtml` : tableau centré (70 % de la largeur), colonnes ID, Nom, Image, lignes alternées et espacées ;
  le nom est un lien vers les détails.
- `Views/Movie/Details.cshtml` : affiche à gauche et carte ID / Nom alignée à droite (flexbox).
- Le CSS est écrit dans chaque vue (`<style>`), comme demandé.

![Liste des films](docs/captures/q7-liste-des-films.png)

![Détails du film](docs/captures/q7-details-du-film.png)

```
GET /movie                 -> HTTP 200
GET /movie/details/1       -> HTTP 200
GET /movie/details/99      -> HTTP 404
```
