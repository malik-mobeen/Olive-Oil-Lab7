using System.Net;
using System.Globalization;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var products = new List<Product> { new(1,"Extra Virgin",500,1800,25), new(2,"Virgin",250,950,15) };
int nextId = 3;
string H(string s) => WebUtility.HtmlEncode(s);
string Page(Product? edit = null, string error = "") {
 var rows = string.Join("", products.Select(p => $"<tr><td>{p.Id}</td><td>{H(p.Name)}</td><td>{p.Volume} ml</td><td>PKR {p.Price:0.00}</td><td>{p.Stock}</td><td><a href='/edit/{p.Id}'>Edit</a> <form class='inline' method='post' action='/delete/{p.Id}'><button class='danger'>Delete</button></form></td></tr>"));
 return $$"""
 <!doctype html><html><head><meta charset='utf-8'><meta name='viewport' content='width=device-width, initial-scale=1'><title>Olive Oil Store</title><style>
 body{font-family:Arial;background:#f5f6ef;color:#28351f;margin:0} main{max-width:1000px;margin:40px auto;padding:24px} section{background:white;padding:24px;border-radius:12px;margin-bottom:24px} input,button{padding:10px;margin:5px;border:1px solid #ccd2c3;border-radius:5px} button{background:#456238;color:white;cursor:pointer} .danger{background:#a43d36} table{width:100%;border-collapse:collapse} td,th{padding:12px;border-bottom:1px solid #ddd;text-align:left} .inline{display:inline} a{color:#456238} label{display:inline-block} .error{color:#a43d36}
 </style></head><body><main><small>SOFTWARE MODELING &amp; TECHNOLOGY | LAB 07</small><h1>Olive Oil Product Management</h1><section><h2>{{(edit is null ? "Add Product" : "Edit Product")}}</h2><p class='error'>{{H(error)}}</p><form method='post' action='/save'><input type='hidden' name='id' value='{{edit?.Id ?? 0}}'><label>Product name<br><input required name='name' value='{{H(edit?.Name ?? "")}}'></label><label>Volume (ml)<br><input required type='number' min='1' name='volume' value='{{edit?.Volume}}'></label><label>Price (PKR)<br><input required type='number' min='0.01' step='0.01' name='price' value='{{edit?.Price.ToString(CultureInfo.InvariantCulture)}}'></label><label>Stock<br><input required type='number' min='0' name='stock' value='{{edit?.Stock}}'></label><button>Save Product</button> <a href='/'>Cancel</a></form></section><section><h2>Product Inventory</h2><table><thead><tr><th>ID</th><th>Product</th><th>Volume</th><th>Price</th><th>Stock</th><th>Actions</th></tr></thead><tbody>{{rows}}</tbody></table></section></main></body></html>
 """;
}
app.MapGet("/", () => Results.Content(Page(), "text/html"));
app.MapGet("/edit/{id:int}", (int id) => products.Find(p => p.Id == id) is Product p ? Results.Content(Page(p), "text/html") : Results.NotFound());
app.MapPost("/save", async (HttpRequest request) => {
 var f = await request.ReadFormAsync();
 if (!int.TryParse(f["id"],out int id) || string.IsNullOrWhiteSpace(f["name"]) || !int.TryParse(f["volume"],out int volume) || volume <= 0 || !decimal.TryParse(f["price"],NumberStyles.Number,CultureInfo.InvariantCulture,out decimal price) || price <= 0 || !int.TryParse(f["stock"],out int stock) || stock < 0) return Results.Content(Page(error:"Enter valid product details."),"text/html");
 if (id == 0) products.Add(new(nextId++,f["name"].ToString(),volume,price,stock));
 else { int index = products.FindIndex(p=>p.Id==id); if(index<0) return Results.NotFound(); products[index]=new(id,f["name"].ToString(),volume,price,stock); }
 return Results.Redirect("/");
});
app.MapPost("/delete/{id:int}", (int id) => { products.RemoveAll(p=>p.Id==id); return Results.Redirect("/"); });
app.Run();
record Product(int Id,string Name,int Volume,decimal Price,int Stock);
