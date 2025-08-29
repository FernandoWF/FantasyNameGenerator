# Fantasy Name Generator

A console application that generates fantasy-style names. The program employs interactive, letter-by-letter name creation, allowing you to customize the final result.

## How It Works

The generator uses a rule system that determines valid next letters based on the current already selected letters. Each letter has specific rules about what letters can follow it, with one of the candidates being picked by weighted random selection. This strategy aims to generate names that are natural-sounding in the English language, even if sometimes with unusual combinations, while still allowing user interaction along the generation.

In essence, what this generator is really about is selecting random letters that sound good together in English. While this makes it possible to get common words in many languages, including real names, the weights used in the random selection tend to produce words that are likely more fitting as names in a fantasy setting.

## How To Use It

These instructions are printed by the program at startup:
```
Press Right Arrow or Spacebar to randomly generate the next letter
Press Left Arrow or Backspace to delete the last letter
Press a letter from A to Z to, if valid according to the generation rules, add it as the next letter
Press Enter to finish the name and start another
Press Escape to quit

Names get awkward when made too long, keep them at reasonable sizes for good results
Some letter combinations may not be suited for the end of the name, needing more letters after them
```
