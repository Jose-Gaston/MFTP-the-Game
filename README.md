# MFTP The Game

A browser game I made for [Meatballs for the People](https://meatball.se/), a restaurant in Stockholm. Animals fall from the sky, and a pile of meatballs has to catch them without touching the cutlery.

**[Play it on itch.io](https://truesoul.itch.io/mftp-the-game)**, on a computer or a phone. It has more than 21,000 views and 10,000 plays.

![Catching animals and dodging forks](docs/images/gameplay.webp)

## How to play

Move with **A** and **D** or the arrow keys. On a phone, touch the left or right side of the screen.

| What falls | What it does |
|---|---|
| Animals | One point each |
| Forks and knives | Take one of your three lives |
| Lingonberries | Make you faster for six seconds |
| Pizza and burgers | Not Swedish food, so they slow you down for six seconds |

Objects fall more often as your score goes up.

## How it's made

Unity 2022.3 and C#. The scripts are in [`Assets/Scripts`](Assets/Scripts):

| Folder | What it does |
|---|---|
| `Manager` | Score, lives, scene changes and the game over screen |
| `Player` | Keyboard and touch movement, speed changes and the blink after a hit |
| `Objects` | Falling speed, and what each object does when it touches the player |
| `Spawners` | When and where each kind of object appears |
| `UI` | Score on screen |

The code also has a prize coupon that falls every three minutes, made for guests at the restaurant.

## Open the project

Clone this repository and open it with Unity 2022.3.36f1. Start from `Assets/Scenes/MainMenu.unity`.
