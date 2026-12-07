# course_registration_system

A course registration system in two parts: an ASP.NET MVC backend and a static HTML front end.

## Backend (`backend/`)

An ASP.NET MVC project:

| Path | What it is |
| --- | --- |
| `Controllers/CoursController.cs` | Course actions |
| `Controllers/UsersController.cs` | User actions |
| `Controllers/HomeController.cs` | Default MVC home actions |
| `Models/` | Model classes |
| `App_Start/`, `Content/`, `.vs/Registration` | MVC wiring, styles and the Visual Studio project folder |

## Frontend (`frontend/`)

Static pages with their own `css/`, `js/` and `Img/` folders, including `aboutus.html` and `cart.html`.

## Run it

The backend is opened and run from Visual Studio (the `.vs/Registration` folder is the solution's IDE state). The front end is plain HTML: open `frontend/aboutus.html` in a browser.

---

Elsayed Elmandoh - NLP/LLM Engineer - [elsayedelmandoh.github.io](https://elsayedelmandoh.github.io/)
