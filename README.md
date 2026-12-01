# PrinterPDF

![Capture d'écran de l'application](<Capture d'écran 2026-12-01 081927.png>)

Application Windows Forms (.NET Framework) permettant d’imprimer en série tous les fichiers PDF d’un dossier via **SumatraPDF**, sur l’imprimante sélectionnée.

## Fonctionnalités

- Sélection d’une imprimante depuis l’interface
- Sélection d’un dossier contenant des PDF
- Détection automatique des fichiers `*.pdf`
- Envoi des impressions une par une via SumatraPDF
- Affichage du nombre total de PDF et de la progression d’envoi

## Stack technique

- Windows Forms
- .NET Framework 4.7.2
- C# 7.3
- SumatraPDF `3.4.6` (32 bits)

## Prérequis

- Windows
- .NET Framework 4.7.2 installé
- Une imprimante disponible sur le poste
- Exécutable SumatraPDF présent au chemin :

`sumatra\SumatraPDF-3.4.6-32.exe` (relatif au dossier de l’application)

## Comportement actuel

- L’application attend la fin de chaque processus SumatraPDF avant de lancer le suivant.
- Si aucune imprimante n’est renseignée, un message d’erreur est affiché.
- Seuls les fichiers avec extension `.pdf` sont pris en compte.

## Arborescence attendue (exemple)

PrinterPDF/ ├─ PrinterPDF.exe └─ sumatra/ └─ SumatraPDF-3.4.6-32.exe

## Limites connues

- Le chemin de SumatraPDF est codé en dur.
- Pas de journalisation détaillée des erreurs d’impression.
- Pas de tri personnalisé des PDF avant impression.
