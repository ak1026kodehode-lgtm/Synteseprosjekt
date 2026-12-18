# Refleksjonsnotat

## Planlegging og oppdeling

Jeg delte opp prosjektet etter ansvar i `Robot`, `RobotCommand`, `RobotService` og `Program`, og startet med å få selve kommandotolkinga og bevegelsen til å fungere før jeg la på statistikk, filrapport og feilhåndtering.

## Utfordringer og løsning

Det var litt knot med å holde styr på tilstand og ugyldige kommandoer uten at programmet krasjet. Jeg løste dette ved å parse kommandoer til `RobotCommand`-objekter med `IsValid` først.

## Endringer underveis

Jeg endret tilstanden fra å ligge som felt i `RobotService` til å ligge på `Robot`. Hadde endret måten kommandoene kjørte til å være en mer ryddig måte. Jeg fikk også mer tid enn jeg trodde, så jeg utvidet løsningen til å støtte flere roboter med egne oppdragsfiler.

## Videre arbeid

Med enda mer tid ville jeg prøvd å gjøre den siste oppryddingen selv, og gjort resten av koden som ble laget med AI mer til min egen stil, slik som `ParseCommand`.

## Bruk av KI

Brukte KI underveis når jeg satt fast til med deler underveis, til å råde meg hva jeg kan gjøre og til å få kode jeg har glemt hvordan skrives. Brukte mer AI på slutten men leste og prøvde å forstå hva jeg drev med, for å gjøre bedre måte å håndtere kommandoene på. Samtidig brukte på grunn av hvor mye tid jeg hadde på meg igjen.
