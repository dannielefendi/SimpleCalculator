# Simple Calculator

A basic desktop calculator application built with C# and Windows Forms.

## UI
<img width="367" height="524" alt="image" src="https://github.com/user-attachments/assets/d584aea8-f6e5-431d-bf0b-54eb67f4c079" />

## Features

- Basic arithmetic operations: addition (+), subtraction (-), multiplication (*), and division (/)
- Clear function to reset calculations
- Error handling for invalid inputs and division by zero
- Simple and intuitive user interface

## Requirements

- .NET Framework (version compatible with Windows Forms)
- Windows operating system
- Visual Studio (recommended for development)

## Installation

1. Clone the repository:
```
   git clone https://github.com/dannielefendi/SimpleCalculator.git
```

2. Open the solution file (`.slnx` or `.sln`) in Visual Studio

3. Build the solution (Ctrl + Shift + B)

4. Run the application (F5)

## Usage

1. Click number buttons (0-9) to enter digits
2. Click an operation button (+, -, *, /) to select an operation
3. Enter the second number
4. Click the equals button (=) to see the result
5. Click the Clear (C) button to reset the calculator

## Project Structure

- `Form1.cs` - Main calculator logic and event handlers
- `Form1.Designer.cs` - UI components and layout
- `Program.cs` - Application entry point
- `App.config` - Application configuration

## Error Handling

- **Invalid Input**: Displays "Invalid" when non-numeric input is detected
- **Division by Zero**: Displays "Error" when attempting to divide by zero

## Contributing

Feel free to fork this repository and submit pull requests for any improvements.

## License

This project is open source and available for educational purposes.
