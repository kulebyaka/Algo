# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository Structure

This is a multi-language algorithm problems collection with solutions in both Python and C#/.NET:

- **py3/**: Python implementations organized by problem category (Arrays_and_Strings, Dynamic_Programming, Graphs_and_Search, etc.)
- **net/**: .NET solution with multiple projects:
  - `Models/`: Core data structures and algorithm implementations
  - `Tests/`: NUnit test project with FluentAssertions
  - `ConsoleApp/`: Main console application
  - `NetFeatures/`: .NET language feature demonstrations
- **todo/**: Weekly organized algorithm problems (likely study plan)
- **docs/**: Documentation including resource mappings and tasks

## Development Commands

### Python Development
```bash
# Navigate to Python directory
cd py3

# Install dependencies
pip install -r ../requirements.txt
```

### .NET Development
```bash
# Navigate to .NET directory
cd net

# Build solution
dotnet build Algo.sln

# Run tests
dotnet test Tests/Tests.csproj

# Run console app
dotnet run --project ConsoleApp/ConsoleApp.csproj
```

## Key Architecture Notes

- **Python**: Individual algorithm files follow naming convention `_{problem_number}_{problem_name}.py`
- **.NET**: Uses project references between Models, Tests, and ConsoleApp
- **Testing**: .NET uses NUnit with FluentAssertions and Moq
- **Data Structures**: Common structures like LinkedList, Tree nodes are in `net/Models/Structures/`
- **Problem Sources**: Solutions are categorized by source (LeetCode, Microsoft, YouTube, etc.)

## Testing Framework Details

- **.NET**: NUnit 3.13.1 with FluentAssertions 6.7.0 and Moq 4.16.1 for mocking

