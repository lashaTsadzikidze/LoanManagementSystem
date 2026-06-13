# Loan Management System

Simple Loan Management REST API built with ASP.NET Core Web API, EF Core, and SQLite.

## Features
- Customer management
- Loan application with approval logic
- Payment processing
- Swagger UI documentation

## Prerequisites
- .NET 8 SDK

## Setup

1. Clone the repository
2. Navigate to `src/LoanManagementSystem.Api`
3. Run `dotnet restore`
4. Run `dotnet ef database update` (if migrations needed, but inline db)
5. Run `dotnet run`

## Endpoints
- POST /api/Customers (Create customer)
- GET /api/Customers/{id}
- POST /api/Loans/CreateApplication
- GET /api/loans/{id}
- POST /api/payments
- GET /api/customers/loans?customerId={id}

Access Swagger at `/swagger`
