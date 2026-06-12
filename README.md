# Unit Conversion API

A RESTful ASP.NET Core Web API for performing unit conversions across multiple categories.

## Overview

This API performs unit conversions across different categories such as:

- Length
- Temperature
- Weight

The application follows a layered architecture using Controllers, Services, Dependency Injection, and Swagger documentation.

---

## Technologies Used

- ASP.NET Core 8.0
- C#
- Swagger / OpenAPI
- Dependency Injection

---

## Project Structure

```text
Controllers/
    ConversionController.cs

Models/
    ConversionRequest.cs
    ConversionResponse.cs

Services/
    IConversionService.cs
    ConversionService.cs

Program.cs
README.md
```

---

## API Endpoint

### Convert Units

**POST**

```text
/api/Conversion/convert
```

### Sample Request

```json
{
  "value": 10,
  "fromUnit": "meter",
  "toUnit": "feet"
}
```

### Sample Response

```json
{
  "originalValue": 10,
  "fromUnit": "meter",
  "toUnit": "feet",
  "convertedValue": 32.8084
}
```

---

## Supported Conversions

### Length

- meter ↔ feet
- meter ↔ kilometer
- meter ↔ centimeter

### Temperature

- celsius ↔ fahrenheit
- celsius ↔ kelvin

### Weight

- kg ↔ pound
- kg ↔ gram


### Additional Features

- Input validation
- Same-unit conversion support
- Error handling for unsupported conversions
- Swagger API documentation
- Dependency Injection

---

## Error Handling

Unsupported conversions return a descriptive error message.

Example:

```json
{
  "success": false,
  "message": "Conversion from 'meter' to 'kg' is not supported."
}
```

---

## Testing

The API was tested successfully using Swagger UI.

Test scenarios covered:

- Length conversions
- Temperature conversions
- Weight conversions
- Same unit conversions
- Unsupported conversion validation

---

## How to Run

1. Open the solution in Visual Studio 2022.
2. Build the project.
3. Run the application.
4. Swagger UI will open automatically.
5. Test the endpoint using Swagger.

---

## Author

Anurag Raghunath Mahakalkar

- PG-DAC (CDAC Pune)
- B.Tech Artificial Intelligence
- Software Engineer (.NET) Technical Assessment Submission
