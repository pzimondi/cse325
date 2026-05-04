# CSE325 W01 - Build .NET Applications with C#

**Course:** CSE325.002 - .NET Software Development
**Assignment:** W01 - Build .NET Applications with C#

This week's work covered the six Microsoft Learn modules plus the two extra
deliverables required by the assignment: an extra pizza record on the web API
side, and a sales summary report function on the files side.

---

## Part 1: Pizza API Evidence

### Pizzas List (with my additional record)

The module starts you off with two pizzas. I added a third one —
**Hawaiian Heatwave** — to the seeded list inside `Services/PizzaService.cs`.

| Id | Name              | IsGlutenFree |
|----|-------------------|--------------|
| 1  | Classic Italian   | false        |
| 2  | Veggie            | true         |
| 3  | Hawaiian Heatwave | false        |  ← my added record

### CRUD Operation Tests

All four operations were tested through the Swagger UI at
`http://localhost:5115/swagger` while the API was running locally.

---

#### GET `/Pizza` — list all pizzas

**Status:** `200 OK`

**Response body:**
```json
[
  { "id": 1, "name": "Classic Italian", "isGlutenFree": false },
  { "id": 2, "name": "Veggie", "isGlutenFree": true },
  { "id": 3, "name": "Hawaiian Heatwave", "isGlutenFree": false }
]
```

---

#### GET `/Pizza/{id}` — get a single pizza

**Request:** `GET /Pizza/1`
**Status:** `200 OK`

**Response body:**
```json
{ "id": 1, "name": "Classic Italian", "isGlutenFree": false }
```

---

#### POST `/Pizza` — create a new pizza

**Request body:**
```json
{
  "name": "Pepperoni Supreme",
  "isGlutenFree": false
}
```

**Status:** `201 Created`

**Response body:**
```json
{ "id": 4, "name": "Pepperoni Supreme", "isGlutenFree": false }
```

---

#### PUT `/Pizza/{id}` — update an existing pizza

**Request:** `PUT /Pizza/3`

**Request body:**
```json
{
  "id": 3,
  "name": "Hawaiian Deluxe",
  "isGlutenFree": false
}
```

**Status:** `204 No Content`

---

#### DELETE `/Pizza/{id}` — remove a pizza

**Request:** `DELETE /Pizza/3`

**Status:** `204 No Content`

---

#### GET `/Pizza` (after the changes above) — confirms the operations worked

**Status:** `200 OK`

**Response body:**
```json
[
  { "id": 1, "name": "Classic Italian", "isGlutenFree": false },
  { "id": 2, "name": "Veggie", "isGlutenFree": true },
  { "id": 4, "name": "Pepperoni Supreme", "isGlutenFree": false }
]
```

The Hawaiian pizza is gone (deleted) and the new Pepperoni Supreme is sitting
there with id 4 — exactly what we'd expect.

---

## Part 2: Sales Summary Function

This function lives in `DotNetFiles/Program.cs`. It walks every sales JSON file
the program already found, totals everything up, and writes a formatted report
out to `salesTotalDir/salesSummary.txt`. I used a `StringBuilder` to assemble
the text (as suggested in the assignment) and the `:C` currency format inside
the interpolated strings to handle the dollar formatting.

```csharp
void GenerateSalesSummaryReport(IEnumerable<string> salesFiles, string outputDir)
{
    // Building the report piece by piece using StringBuilder
    var report = new StringBuilder();
    var details = new StringBuilder();
    double totalSales = 0;

    foreach (var file in salesFiles)
    {
        string salesJson = File.ReadAllText(file);
        SalesData? data = JsonConvert.DeserializeObject<SalesData?>(salesJson);
        double fileTotal = data?.Total ?? 0;
        totalSales += fileTotal;

        // Show the store folder + filename so each line is easy to identify
        string folderName = Path.GetFileName(Path.GetDirectoryName(file)) ?? "";
        string fileName = Path.GetFileName(file);
        string displayName = string.IsNullOrEmpty(folderName) || folderName == "stores"
            ? fileName
            : $"{folderName}/{fileName}";

        details.AppendLine($"  {displayName}: {fileTotal:C}");
    }

    // Stitching the final report together
    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {totalSales:C}");
    report.AppendLine();
    report.AppendLine(" Details:");
    report.Append(details);

    // Save it and also print it so we can see the result right away
    File.WriteAllText(Path.Combine(outputDir, "salesSummary.txt"), report.ToString());
    Console.WriteLine(report.ToString());
}
```

### Sample Output

This is the actual output that gets written to `salesSummary.txt`:

```
Sales Summary
----------------------------
 Total Sales: $91,727.26

 Details:
  sales.json: $22,385.32
  201/sales.json: $29,696.62
  202/sales.json: $12,345.78
  203/sales.json: $8,534.11
  204/sales.json: $18,765.43
```
