# Old Phone Pad Decoder

A high-performance C# implementation of the classic "Old Phone Pad" (T9-style) state machine. This tool decodes numeric keypad sequences—like those found on vintage mobile phones—into their corresponding alphanumeric text.

## 📱 The Problem
Before smartphones, texting required multiple presses of numeric keys to cycle through letters. For example:
- Pressing `2` once results in **'A'**.
- Pressing `2` twice (`22`) results in **'B'**.
- Pressing `2` three times (`222`) results in **'C'**.
- A space (` `) acts as a pause to "lock in" a character and start a new sequence on the same key.
- An asterisk (`*`) acts as a backspace.
- A hash (`#`) marks the end of the input.

## 🚀 Implementation Logic
The solution is built as a **Finite State Machine (FSM)**. It processes the input string character by character, maintaining a small internal state to determine whether to append a new character or "evolve" the existing one.

### 1. State Management
The decoder tracks two primary variables:
- `lastButton`: The last numeric key pressed.
- `pressCount`: How many times that specific key has been pressed consecutively.

### 2. Processing Steps
- **Numeric Input:** If the current digit matches `lastButton`, the code calculates the new character index using the modulo operator (`%`) and updates the last character in the output buffer. If it's a new digit, it appends the first letter for that key.
- **The Pause (` `):** Resets the `lastButton` and `pressCount`. This allows the user to type "AA" by inputting `2 2` instead of `22` (which would be 'B').
- **Backspace (`*`):** Removes the last character from the output buffer and resets the current key state.
- **Termination (`#`):** Immediately stops processing and returns the result.

## 🛠️ Modern C# Features Used
This implementation leverages modern C# (versions 8 through 12) for performance and readability:

- **Switch Expressions:** Replaces bulky `if-else` chains with a compact, jump-table optimized mapping.
- **ReadOnlySpan<char>:** Allows the decoder to iterate through the input string with zero extra allocations, making it highly memory-efficient.
- **StringBuilder:** Used for the output buffer to avoid the "string concatenation in a loop" performance trap ($O(N^2)$ vs $O(N)$).
- **Pattern Matching:** Used in the switch statement (e.g., `case '0' or '1' or >= '2' and <= '9'`) to categorize inputs cleanly.

## 📊 Complexity Analysis
- **Time Complexity:** $O(N)$, where $N$ is the number of characters in the input string. We visit each character exactly once.
- **Space Complexity:** $O(M)$, where $M$ is the length of the resulting message. We only store the final decoded string.

## ⌨️ Example Usage
| Input | Output | Explanation |
| :--- | :--- | :--- |
| `33#` | `E` | '3' is DEF, pressed twice. |
| `227*#` | `B` | '22' is B, '7' is P, '*' deletes P. |
| `4433555 555666#` | `HELLO` | '44' (H), '33' (E), '555' (L), pause, '555' (L), '666' (O). |
| `8 88777444666*664#` | `TURING` | Demonstrates pauses, backspaces, and multi-presses. |

## 🏗️ How to Run
1. Ensure you have the **.NET 8.0 SDK** (or later) installed.
2. Copy the code into a file named `Program.cs`.
3. Run `dotnet run` in your terminal.
4. Enter your sequences and see the magic happen!
