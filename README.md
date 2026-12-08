# Dota2 Hero Stats Browser

A Blazor app for browsing hero statistics for the game Dota 2, from the openDota API

Live site link: https://danielluns.github.io/Dota2HeroStatsBrowser/

## What it does

- Heroes Page: Search by name, filter by primary attribute, choose a rank bracket, sort by name, win rate or pick rate
- Specific Hero's Page: Shows hero's health, mana, armor and attack values at level 1 that had to be calculated as the API only returns the raw values, as well as their stats scaling throughout the game, also shows the hero's attack range and movespeed.
-Shows a graph of the Hero's winrate accross all 8 ranks, with the ability to compare that hero's winrate versus another hero.
- Input validation for the search box, and error handling of API failures

## Technologies used

Blazor WebAssembly (.net 10), Blazor-ApexCharts, Playwright with NUnit, GitHub Actions, GitHub Pages

## Run locally

dotnet run

## Run tests

Start the app, and in a second terminal:

cd Dota2HeroStatsBrowser.tests
dotnet test

## Limitations
- hero stat values are only visible for level 1, using rounded calculations, as these values can often change between patches
- the rank data in the API is aggregated, so Hero's with a low pickrate in a certain bracket can show up as a gap on the graph 