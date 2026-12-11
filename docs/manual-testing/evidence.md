# Manual API Testing Evidence

## Approach

Manual API discovery using curl on 9 December 2026 established expected responses for the nine automated scenarios.

A subsequent Swagger UI walkthrough on 10 December 2026 and replacement evidence captured on 11 December 2026 documented the OpenAPI contract and observed responses separately from automated regression testing.

- [DummyJSON documentation](https://dummyjson.com/docs)
- [DummyJSON OpenAPI specification](https://dummyjson.com/openapi.json)

## Evidence captured

[Swagger TC01 - Manual Authentication Evidence (PDF)](Swagger-TC01-redacted.pdf)

| ID | PDF page | Description |
|---|---|---|
| E01 | 1 | API overview and server configuration |
| E02 | 2-3 | Authentication endpoint and request payload |
| E03 | 3-4 | Actual HTTP 200 response and user details |
| E04 | 4 | Documented HTTP 200 and 400 response examples |

## TC01 - Authentication

Endpoint: POST /auth/login

| Validation | Expected | Actual | Result |
|---|---|---|---|
| HTTP status | 200 | 200 | PASS |
| User ID | 1 | 1 | PASS |
| Username | emilys | emilys | PASS |
| First name | Emily | Emily | PASS |
| Last name | Johnson | Johnson | PASS |
| Access token | Present | Present | PASS |
| Refresh token | Present | Present | PASS |
| Requested token expiry | 30 minutes | 30 minutes | PASS |

## Security and limitations

Both authentication token values have been permanently redacted from the PDF. Public DummyJSON demonstration credentials remain visible.

The evidence demonstrates token issuance, not programmatic token storage, JWT signature verification or token expiry verification.

The documented HTTP 400 response is an API contract example, not an executed negative test.

The PDF capture date does not establish the original request execution time.

## Swagger evidence coverage

Manual validation completed on 11 December 2026.

| Test | Endpoint | HTTP | Result |
|---|---|---|---|
| TC01 | POST /auth/login | 200 | PASS |
| TC02 | GET /auth/me | 200 | PASS |
| TC02-N01 | GET /auth/me | 401 | PASS |
| TC03 | GET /users/filter | 200 | PASS |
| TC04 | POST /users/add | 201 | PASS |
| TC05 | GET /products/search | 200 | PASS |
| TC06 | GET /products | 200 | PASS |
| TC07 | PATCH /products/121 | 200 | PASS |
| TC08 | POST /carts/add | 201 | PASS |
| TC09 | DELETE /carts/1 | 200 | PASS |

**Results: 9/9 assessment scenarios and 1/1 supplementary negative scenario passed.**

## Detailed Results and Evidence

### TC02 - Authenticated User

User ID 1, Emily Johnson. Bearer authentication successful.

- [Positive test PDF](Swagger-TC02-redacted.pdf)
- [Negative test PDF](Swagger-TC02-negative-401.pdf)

The unauthenticated request correctly returned HTTP 401.
After correcting Swagger authorization, HTTP 200 was returned.

### TC03 - Filter Users

25 red-haired users returned, 25 unique IDs and zero non-matching records.

- [Swagger PDF](Swagger-TC03-evidence.pdf)
- [Minimised JSON](Swagger-TC03-response-minimised.json)

### TC04 - Create User

Generated ID 209. All submitted personal, hair, address
and coordinate attributes matched.

- [Swagger PDF](Swagger-TC04-evidence.pdf)
- [JSON response](Swagger-TC04-response.json)

### TC05 - Product Price

Product ID 123, iPhone 13 Pro, price 1099.99.
Exactly one matching title returned.

- [Swagger PDF](Swagger-TC05-evidence.pdf)
- [Minimised JSON](Swagger-TC05-response-minimised.json)

### TC06 - Pagination

Limit 1, skip 14. Product ID 15 returned.
Title: Wooden Bathroom Sink With Mirror.
Price: 799.99. Observed catalogue total: 194.

- [Swagger PDF](Swagger-TC06-evidence.pdf)
- [Minimised JSON](Swagger-TC06-response-minimised.json)

### TC07 - Update Product

Product ID 121.
Updated title: iPhone 5s - QA Test Update.

- [Swagger PDF](Swagger-TC07-evidence.pdf)
- [JSON response](Swagger-TC07-response.json)

### TC08 - Cart Discounts

Five products added for user ID 1.

| Calculation | Result |
|---|---:|
| Original total | 66.95 |
| Discounted total | 58.00 |
| Monetary saving | 8.95 |
| Sum of discount percentages | 62.11 percentage points |
| Effective cart discount | 13.37% |

Effective discount = (66.95 - 58.00) / 66.95 x 100.

Calculations use the observed rounded line prices.

- [Swagger PDF](Swagger-TC08-evidence.pdf)
- [JSON response](Swagger-TC08-response.json)

### TC09 - Delete Cart

Cart ID 1, isDeleted true.
Valid UTC timestamp: 2026-12-11T20:32:56.448Z.

- [Swagger PDF](Swagger-TC09-evidence.pdf)
- [JSON response](Swagger-TC09-response.json)

## Additional Evidence Limitations

- Create, update and delete operations are simulated.
- Permanent database persistence is not verified.
- Scenarios are independent.
- Minimised JSON files retain relevant original values.
- Downloaded JSON supplements truncated PDF responses.
- Authentication tokens are redacted.
- The negative test is supplementary manual coverage.
- Manual results are separate from automated regression.
- TC07 does not verify preservation of every omitted field.
