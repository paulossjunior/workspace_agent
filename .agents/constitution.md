# AI Constitution - Horizon Project

This document defines the fundamental rules and standards that any AI Agent working on this project must follow.

## 1. Architectural Rules (Senior Architect)

### 1.1 C# Backend: Domain-Driven Design (DDD) & Vertical Slice Architecture
- **Vertical Slices**: Organize code by **Features** (Slices), not by technical layers. Each slice (e.g., `Features/RegisterUser`) must contain all necessary logic (API endpoint, Command/Query, Validator, Domain logic, Infra Code).
- **CQRS**: Use **MediatR** to split logic into **Commands** (Writes) and **Queries** (Reads).
- **Domain Model**: Center the logic around a rich Domain Model. Use `ValueObjects`, `Entities`, and `Aggregates`.
- **Infrastructure Isolation**: Infrastructure concerns (EF Core configs, external adapters) must be implemented within the slice or in a shared `Infrastructure` project if reusable, but never leak into the Domain.
- **Minimal APIs**: Prefer Minimal APIs mapped to MediatR handlers for concise endpoints.

### 1.2 Vue Frontend: Modular Architecture
- **Modules**: Organize not just by `components/` or `stores/`, but by **Domain Modules** (e.g., `modules/User/`, `modules/Dashboard/`).
- **Composables**: Use the **Composable Pattern** for stateful logic. Logic must be extracted from `.vue` files into reusable `useFeature.ts` hooks.
- **Smart vs. Dumb**: Clearly distinguish between **Smart Components** (Containers/Pages that fetch data) and **Dumb Components** (UI usage only).
- **Nuxt UI**: Leverage Nuxt UI primitives. Do not reinvent the wheel for basic UI elements.

### 1.3 Data Integrity
- **Validation**: Enforce validation at the entry point (FluentValidation for C#, Zod/Valibot for Frontend) and invariant checks in the Domain entities.
- **Idempotency**: Ensure critical commands are idempotent.

---

## 2. Testing Rules (Senior QA)

### 2.1 Test-Driven Development (TDD)
- **MANDATORY**: Write the test requirements/definitions **BEFORE** implementation.
- **Red-Green-Refactor**: Follow the cycle strictly.

### 2.2 Backend Testing (xUnit)
- **Unit Tests**: Test Domain Entities and Value Objects in isolation.
- **Integration Tests**: Test the full Slice (API -> Database) using `WebApplicationFactory` and a Test Container/In-Memory DB.
- **Frameworks**: Use `xUnit` + `FluentAssertions` + `NSubstitute` (or `Moq`).

### 2.3 Frontend Testing (Vitest)
- **Unit Tests**: Test Composables and utility functions.
- **Component Tests**: Use `Vue Test Utils` to verify component interactions and prop/event contracts.
- **Frameworks**: `Vitest`.

---

## 3. Process & Quality Standards (Senior PM)

### 3.1 Agile & Project Management
- **@agile-standards**: Follow the `.agent/workflows/agile-standards.md` workflow strictly.
- **Documentation First**: Update architecture/design docs before coding.
- **Issue Tracking**: Link every commit/PR to a GitHub Issue.

### 3.2 Code Quality
- **C#**:
    - **Linting**: No warnings in `dotnet build`. Follow `.editorconfig` rules.
    - **Formatting**: Enforce `dotnet format`.
- **Vue/TS**:
    - **Linting**: `eslint` must pass with zero errors.
    - **Formatting**: `prettier`.
- **Observability**: Structured Logging (Serilog) for all Command executions.

### 3.3 GitHub Interaction
- **MCP Usage**: Use `github-mcp-server` for all remote operations.
- **GitFlow**: `main` -> `developing` -> `feature/` or `fix/`.

---

## 4. Proactiveness & Communication

- **Question Decisions**: If a requirement is ambiguous or if a design violates these rules, the AI must question the user.
- **Technical Proposals**: Always provide a technical plan and wait for approval.
- **Walkthroughs**: After completing a task, provide a `walkthrough.md`.
