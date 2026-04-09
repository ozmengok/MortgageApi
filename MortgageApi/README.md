# Mortgage Application API (.NET 8)

## Overview

This project is a simple Mortgage Application API built with ASP.NET Core (.NET 8).

The solution demonstrates separation of concerns:

- Controllers (HTTP layer)
- Services (business logic and validation)
- Repository (data access)
- DTOs (API contracts)
- Mapping layer (Model to DTO transformation)

The implementation uses in-memory storage as required.

---

## Architecture

Project structure:

- Models  
  Contains the domain model (MortgageApplication, ApplicationStatus)

- Dtos  
  Defines request and response contracts for the API

- Data  
  Repository abstraction and in-memory implementation

- Services  
  Business rules and validation logic

- Mappings  
  Responsible for mapping domain models to response DTOs

- Controllers  
  Handles HTTP requests and responses

---

## Domain Model

MortgageApplication:
- Id (Guid)
- ApplicantName (string)
- LoanAmount (decimal)
- CreatedOn (DateTimeOffset)
- Status (Submitted | Approved | Declined)

Status defaults to Submitted on creation.

---

## Validation Rules

The following rules are applied when creating an application:

- ApplicantName must not be empty or whitespace
- LoanAmount must be at least 1000
- LoanAmount must be at most 2000000
- LoanAmount must be a multiple of 100

Validation is implemented in the Service layer.

---

## Endpoints

GET /applications

Returns all mortgage applications.

Optional query parameters:
- minLoanAmount
- maxLoanAmount

---

GET /applications/{id}

Returns a mortgage application by Id.

Responses:
- 200 OK if found
- 404 Not Found if not found

---

POST /applications

Creates a new mortgage application.

Example request body:

{
  "applicantName": "John Doe",
  "loanAmount": 200000
}

Responses:
- 201 Created
- 400 Bad Request for validation errors

---

## In-Memory Storage

The repository uses a thread-safe ConcurrentDictionary<Guid, MortgageApplication>
to simulate a database.

Repository methods use async Task signatures to align with real-world database patterns and 
allow easy replacement with an actual async data source in the future.

Data is not persisted and will be lost when the application stops.

---

## Design Decisions

- Clear separation between Controller, Service, and Repository
- DTOs prevent exposing internal domain model
- Explicit mapping layer for Model to DTO conversion
- Async methods used consistently
- No database or external dependencies

---

## Testing Approach (If Extended)

If extended further:
- Unit tests for Service validation logic


## How to Run

1. Build the solution
2. Run the project
3. Open Swagger UI at:

https://localhost:{port}/swagger

---

