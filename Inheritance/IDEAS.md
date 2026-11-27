# Inheritance and interfaces: exercise ideas

These exercises use the console app in `ConsoleApp` to introduce inheritance, polymorphism, and interfaces in small steps. They are ordered so learners can predict behavior before changing the code, then build on what they have learned.

## Inheritance and polymorphism

1. **Predict, run, and explain**
   - Before running the program, ask what `myCar.Alert()` will do.
   - Run it and explain why it throws even though `Car` defines an `Alert()` method.
   - Inspect the compiler warning: `Car.Alert()` hides the inherited member rather than overriding it.

2. **Make alerts polymorphic**
   - Change the derived `Alert()` methods to override the base method.
   - Put a `Car`, `Bicycle`, and `DeLorean` in a `List<Vehicle>` and call `Alert()` on each.
   - Goal: each vehicle produces its own alert without checking the object's concrete type.

3. **Decide what the base class promises**
   - Should a plain `Vehicle` be instantiable if its `Alert()` method only throws?
   - Compare making `Vehicle` abstract with an abstract `Alert()` method to providing a virtual method with a sensible default implementation.
   - Ask learners to choose and explain the trade-offs.

4. **Model the DeLorean**
   - Decide whether a DeLorean should inherit from `Car`, and what alert it should make.
   - Preserve its unique `TravelTo(DateTime)` ability.
   - Discuss whether the *is-a* relationship makes sense and which behavior should be inherited.

5. **Explore reference types**
   - Store a DeLorean in a `Vehicle` variable.
   - Ask: can you call `Alert()`? Can you call `TravelTo()`? Why?
   - Have learners find a safe way to access the specialized ability.

6. **Add a new vehicle**
   - Add a `Boat` with its own alert.
   - Verify that the existing loop over `List<Vehicle>` works without modification.

## Interfaces and capabilities

Introduce interfaces after learners have seen overriding work. Use time travel to show a capability that is not shared by every vehicle.

1. **Introduce a capability**
   - Define `ITimeTraveler` with a `TravelTo(DateTime destination)` method.
   - Have `DeLorean` implement it and make the method's behavior observable, for example by printing the destination.

2. **Use the interface as a type**
   - Write a method that accepts an `ITimeTraveler` and calls `TravelTo()`.
   - Pass it a DeLorean. Discuss why the method does not need to know that the object is a car or a vehicle.

3. **Add an unrelated implementation**
   - Add a `TimeMachine` that implements `ITimeTraveler` but does not inherit from `Vehicle`.
   - Pass both the DeLorean and the TimeMachine to the same method.
   - Discuss how an interface lets unrelated types share a contract.

4. **Compare inheritance and interfaces**
   - Ask whether an `IAlertable` interface would help in this example, or whether `Vehicle.Alert()` already expresses the shared behavior.
   - Discuss the distinction: inheritance can share state and implementation as well as define a type relationship; an interface describes a contract or capability.
   - There is no single answer for every design—the goal is to justify the choice rather than add an interface for every method.

## Suggested short session

For a short lesson, focus on exercises 1–3 in the inheritance section. They make the difference between inheriting a method, hiding it, and overriding it observable. Follow with the first three interface exercises to contrast a shared base type with a shared capability.

## Class diagrams

### Current code

```mermaid
classDiagram
    class Vehicle {
        +string Brand
        +string ModelName
        +Alert() void
    }
    class Car {
        +Alert() void
    }
    class Bicycle {
        +Alert() void
    }
    class DeLorean {
        +Alert() void
        +TravelTo(DateTime dateTime) void
    }

    Vehicle <|-- Car
    Vehicle <|-- Bicycle
    Vehicle <|-- DeLorean
```

The derived `Alert()` methods **hide** `Vehicle.Alert()` rather than override it. Because `myCar` is declared as `Vehicle`, `myCar.Alert()` calls the base method and throws.

### After the overriding exercise (proposed)

```mermaid
classDiagram
    class Vehicle {
        +string Brand
        +string ModelName
        +Alert() void
    }
    class Car {
        +Alert() void
    }
    class Bicycle {
        +Alert() void
    }
    class DeLorean {
        +Alert() void
        +TravelTo(DateTime dateTime) void
    }

    Vehicle <|-- Car
    Vehicle <|-- Bicycle
    Vehicle <|-- DeLorean
```

The class diagram looks the same, but the behavior changes when each derived `Alert()` uses `override`. The hierarchy alone does not show whether a method hides or overrides another method.

### After the interface exercise (proposed)

This example assumes the learners decide that a DeLorean is a kind of `Car`.

```mermaid
classDiagram
    class Vehicle {
        +string Brand
        +string ModelName
        +Alert() void
    }
    class Car {
        +Alert() void
    }
    class Bicycle {
        +Alert() void
    }
    class DeLorean {
        +TravelTo(DateTime destination) void
    }
    class TimeMachine {
        +TravelTo(DateTime destination) void
    }
    class ITimeTraveler {
        <<interface>>
        +TravelTo(DateTime destination) void
    }

    Vehicle <|-- Car
    Vehicle <|-- Bicycle
    Car <|-- DeLorean
    ITimeTraveler <|.. DeLorean
    ITimeTraveler <|.. TimeMachine
```

Solid arrows indicate inheritance; dashed arrows indicate interface implementation. `TimeMachine` shares the time-travel contract without being a vehicle.
