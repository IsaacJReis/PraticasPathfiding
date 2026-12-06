# Practical Report - Unity Laboratory
### STUDENT: ISAAC REIS
### PROFESSOR: MURILO BORATTO
### COURSE: ARTIFICIAL INTELLIGENCE
1. Pathfinding (The Houses Pathfinding)
What was done: The objective was to modify a system that allowed the user to manually choose a path between two houses, changing it so it automatically calculates the shortest path using the Breadth-First Search (BFS) algorithm.

How it was solved: The Node script already built a graph automatically (using Raycast to check which houses were neighbors, ignoring blockages). The main change was in the MapController and Pathfinder. We replaced the old logic with a pure BFS, which uses a Queue to explore the houses in layers. When the user clicks "From" and "To", the script calculates the shortest route, reconstructs the path using a dictionary of "parents", and draws the line on the map using the LineRenderer.

Result: The system shows the shortest path in green, avoiding the black obstacles, and displays the message: "Shortest path found: X streets away."

<img width="833" height="469" alt="Captura de tela 2026-12-06 122826" src="https://github.com/user-attachments/assets/e40530b0-2dfa-4b4f-964e-0ed651352855" />


<img width="832" height="441" alt="Captura de tela 2026-12-06 122832" src="https://github.com/user-attachments/assets/5c0cfc31-cd54-43f7-adf8-57f46be4e3ec" />


<img width="827" height="477" alt="Captura de tela 2026-12-06 122837" src="https://github.com/user-attachments/assets/79c57bfa-013e-4367-a07f-0706bfdeeac9" />
