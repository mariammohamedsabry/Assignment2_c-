# Assignment 2 - C#

## Code
All tasks are in `Assignment2_c#/Program.cs`, each one in a separate method (Task1 ... Task7).

## What happens
- Q2: FormatException is thrown because "123abc" is not a valid number.
- Q3: 0.1 + 0.2 gives 0.30000000000000004, so comparing it with 0.3 is False (floating-point numbers are stored approximately).
- Q5: Value types are copied, so changing y does not affect x (x = 10, y = 20).
- Q6: Both variables reference the same object, so changing it through p2 also changes p1 (both print Mohamed).

## Multiple choice
- Q8: b) A value 1 will be assigned to d
- Q9: d) 6 1
- Q10: d) 7 7