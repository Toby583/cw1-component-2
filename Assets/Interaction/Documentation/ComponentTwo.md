**COMPONENT TWO - INTERACTION**

Creator: Toby Edney

**Overview**

This interaction component allows you to interact with objects and is easy to implement.

## How It Works

The component uses one script: `Interactable`.

``Interactable`` - This script works by using OnTrigger events to see if the player (with tag "Player") hits the interactables collider, then showing UI text, conveying that you are able to interact with the interactable.

## Setup & Usage

**The component contains three interactable objects coloured red, yellow and green**

**The interactable script contains 2 variables:**
``readyToInteract`` - Is the player ready to interact with the interactable?
``text`` - The UI text that you want to appear when your close to an interactable. 

**This script requires a character object to run.**

- Attach the Interactable script to your interactable object, make sure to include a box collider with trigger set to FALSE.
- On your character object, make sure the tag is set to PLAYER and Is Trigger is set to TRUE.
- A Rigidbody is required for the character object.

How close you need to be before the interactable object presents the UI text and option to interact depends on how large you make the box collider. Simply go up to the interactable and press the key you have set within the update method.

## Design Decisions & Reflection

The goal for this component was to make it very simple to put into your game and make use of, the code isnt complex to understand and is friendly for begineers! Reflecting on the development of this component, I believe it came out well and works
as it should.

## Extending the component

This component could be extended by making the text appear over the interactable object, so converting its position into screen space.

## Example of what this code achieves

This component achieves a simple game mechanic that allows a player to interact with objects, and that interaction causes something to happen. A great example of where this could be useful is for chests, where interacting with them gives you
treasure!
