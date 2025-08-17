using ProductManagement.Services;
using ProductManagement.Models;
using System.Text.Json;

namespace ProductManagement.Middleware
{
    public class RoutingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IProductService _productService;

        public RoutingMiddleware(RequestDelegate next, IProductService productService)
        {
            _next = next;
            _productService = productService;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();
            var method = context.Request.Method;

            if (path == "/login")
            {
                context.Response.StatusCode = 404;
                await context.Response.WriteAsync("<h1>404 - Page Not Found</h1>");
                return;
            }

            if (path == "/" || path == "/home")
            {
                await ShowHomePage(context);
                return;
            }

            if (path == "/products" && method == "GET")
            {
                await ShowAllProducts(context);
                return;
            }

            if (path?.StartsWith("/products/") == true && method == "GET")
            {
                var id = int.Parse(path.Split('/')[2]);
                await ShowProduct(context, id);
                return;
            }

            if (path == "/products" && method == "POST")
            {
                await CreateProduct(context);
                return;
            }

            if (path?.StartsWith("/products/") == true && method == "PUT")
            {
                var id = int.Parse(path.Split('/')[2]);
                await UpdateProduct(context, id);
                return;
            }

            if (path?.StartsWith("/products/") == true && method == "DELETE")
            {
                var id = int.Parse(path.Split('/')[2]);
                await DeleteProduct(context, id);
                return;
            }

            context.Response.StatusCode = 404;
            await context.Response.WriteAsync("<h1>404 - Page Not Found</h1>");
        }


        private async Task ShowHomePage(HttpContext context)
        {
            context.Response.ContentType = "text/html; charset=utf-8";
            var html = @"
                <!DOCTYPE html>
                <html>
                <head>
                    <title>Product Management</title>
                    <style>
                        body {
                            font-family: Arial;
                            margin: 0;
                            background: #f5f5f5;
                            padding-top: 80px;
                            text-align: center;
                        }
                        .container {
                            max-width: 500px;
                            margin: 0 auto;
                            background: white;
                            padding: 40px;
                            border-radius: 8px;
                            box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
                        }
                        .btn {
                            padding: 12px 24px;
                            background: #007bff;
                            color: white;
                            text-decoration: none;
                            border-radius: 4px;
                            display: inline-block;
                            margin-top: 20px;
                        }
                        .btn:hover {
                            background: #0056b3;
                        }
                        .credentials {
                            background: #e9ecef;
                            padding: 15px;
                            border-radius: 4px;
                            margin: 20px 0;
                        }

                    </style>
                </head>
                <body>
                    <div class='container'>
                        <h1>Управление товарами</h1>
                        <p>Добро пожаловать в систему управления товарами</p>
                        <div class='credentials'>
                            <strong>Данные для входа:</strong><br>
                            Логин: admin<br>
                            Пароль: 123
                        </div>
                        <a href='/products' class='btn'>Авторизоваться</a>
                    </div>
                </body>
                </html>";
            await context.Response.WriteAsync(html);
        }


        private async Task ShowAllProducts(HttpContext context)
        {
            var products = _productService.GetAllProducts();
            context.Response.ContentType = "text/html; charset=utf-8";
            
            var html = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <title>Все товары</title>
                        <style>
                            body {{
                                font-family: Arial;
                                margin: 20px;
                                background: #f9f9f9;
                            }}
                            table {{
                                border-collapse: collapse;
                                width: 100%;
                                background: white;
                            }}
                            th,td {{
                                border: 1px solid #ddd;
                                padding: 8px;
                            }}
                            .btn {{
                                padding: 5px 10px;
                                text-decoration: none;
                                margin: 2px;
                                color: white;
                                font-size: 12px;
                            }}
                            .blue {{
                                background: #007bff;
                            }}
                            .red {{
                                background: #dc3545;
                                border: none;
                                cursor: pointer;
                            }}
                            .error {{
                                color: red;
                                font-size: 14px;
                                margin-top: 10px;
                            }}
                        </style>
                </head>
                <body>
                    <h1>Список товаров</h1>
                    <a href='/' class='btn blue'>Главная</a>

                    <h3>Добавить товар:</h3>
                    <form method='post' action='/products' onsubmit='return validateForm()'>
                        <input name='name' id='name' placeholder='Название (мин. 3 символа)' required>
                        <input name='description' id='description' placeholder='Описание (мин. 5 символов)' required>
                        <input name='price' id='price' type='number' step='0.01' min='0.01' placeholder='Цена' required>
                        <input name='quantity' id='quantity' type='number' min='0' placeholder='Количество' required>
                        <input name='category' id='category' placeholder='Категория' required>
                        <input name='imagePath' id='imagePath' placeholder='URL фото (опционально)'>
                        <button type='submit'>Добавить</button>
                        <div id='formError' class='error'></div>
                    </form>

                    <table>
                        <tr>
                            <th>ID</th>
                            <th>Название</th>
                            <th>Описание</th>
                            <th>Цена</th>
                            <th>Количество</th>
                            <th>Категория</th>
                            <th>Фото</th>
                            <th>Действия</th>
                        </tr>
                        {string.Join("", products.Select(p => $@"
                        <tr>
                            <td>{p.Id}</td>
                            <td>{p.Name}</td>
                            <td>{p.Description}</td>
                            <td>{p.Price}</td>
                            <td>{p.Quantity}</td>
                            <td>{p.Category}</td>
                            <td>{(string.IsNullOrEmpty(p.ImagePath) ? "Нет фото" : $"<img src='{p.ImagePath}' width='50' onerror='this.style.display=\"none\"; this.nextSibling.style.display=\"inline\";'><span style='display:none;'>Нет фото</span>")}
                            <td>
                                <a href='/products/{p.Id}' class='btn blue'>Просмотр</a>
                                <button onclick='deleteProduct({p.Id})' class='btn red'>Удалить</button>
                            </td>
                        </tr>
                        "))}
                    </table>

                    <script>
                        function validateForm() {{
                            const name = document.getElementById('name').value.trim();
                            const description = document.getElementById('description').value.trim();
                            const price = parseFloat(document.getElementById('price').value);
                            const quantity = parseInt(document.getElementById('quantity').value);
                            const category = document.getElementById('category').value.trim();
                            const errorDiv = document.getElementById('formError');
                            
                            if (name.length < 3) {{
                                errorDiv.textContent = 'Название должно содержать минимум 3 символа';
                                return false;
                            }}
                            if (description.length < 5) {{
                                errorDiv.textContent = 'Описание должно содержать минимум 5 символов';
                                return false;
                            }}
                            if (price <= 0) {{
                                errorDiv.textContent = 'Цена должна быть больше 0';
                                return false;
                            }}
                            if (quantity < 0) {{
                                errorDiv.textContent = 'Количество не может быть отрицательным';
                                return false;
                            }}
                            if (category.length === 0) {{
                                errorDiv.textContent = 'Категория обязательна';
                                return false;
                            }}
                            
                            errorDiv.textContent = '';
                            return true;
                        }}

                        function deleteProduct(id) {{
                            if (confirm('Удалить?')) {{
                                fetch('/products/' + id, {{ method: 'DELETE' }})
                                    .then(() => location.reload());
                            }}
                        }}
                    </script>
                </body>
                </html>";
            await context.Response.WriteAsync(html);
        }


        private async Task ShowProduct(HttpContext context, int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null)
            {
                context.Response.StatusCode = 404;
                await context.Response.WriteAsync("<h1>Товар не найден</h1>");
                return;
            }

            context.Response.ContentType = "text/html; charset=utf-8";
            var html = $@"
                <!DOCTYPE html>
                <html>
                <head>
            <title>{product.Name}</title>
                <style>
                    body {{
                        font-family: Arial;
                        margin: 40px;
                        background: #f9f9f9;
                    }}
                    .btn {{
                        padding: 10px;
                        text-decoration: none;
                        margin: 10px 5px 10px 0;
                        color: white;
                    }}
                    .blue {{
                        background: #007bff;
                    }}
                    .red {{
                        background: #dc3545;
                        border: none;
                        cursor: pointer;
                    }}
                    .error {{
                        color: red;
                        font-size: 14px;
                        margin-top: 10px;
                    }}
                </style>
                </head>
                <body>
                    <h1>{product.Name}</h1>
                    
                    {(string.IsNullOrEmpty(product.ImagePath) ? "<div style='font-size:100px;'>Нет фото</div>" : $"<img src='{product.ImagePath}' width='200' onerror='this.style.display=\"none\"; this.nextSibling.style.display=\"block\";'><div style='font-size:100px; display:none;'>Нет фото</div>")}
                    
                    <p><strong>ID:</strong> {product.Id}</p>
                    <p><strong>Описание:</strong> {product.Description}</p>
                    <p><strong>Цена:</strong> {product.Price}</p>
                    <p><strong>Количество:</strong> {product.Quantity}</p>
                    <p><strong>Категория:</strong> {product.Category}</p>
                    
                    <h3>Изменить товар:</h3>
                    <form id='updateForm'>
                        <input id='name' value='{product.Name}' placeholder='Название (мин. 3 символа)' required><br>
                        <input id='description' value='{product.Description}' placeholder='Описание (мин. 5 символов)' required><br>
                        <input id='price' type='number' step='0.01' min='0.01' value='{product.Price}' placeholder='Цена' required><br>
                        <input id='quantity' type='number' min='0' value='{product.Quantity}' placeholder='Количество' required><br>
                        <input id='category' value='{product.Category}' placeholder='Категория' required><br>
                        <input id='imagePath' value='{product.ImagePath}' placeholder='URL фото (опционально)'><br>
                        <button type='submit'>Сохранить</button>
                        <div id='updateError' class='error'></div>
                    </form>
                    
                    <a href='/products' class='btn blue'>Все товары</a>
                    <button onclick='deleteProduct()' class='btn red'>Удалить</button>
                    
                    <script>
                        document.getElementById('updateForm').addEventListener('submit', async function(e) {{
                            e.preventDefault();
                            
                            const name = document.getElementById('name').value.trim();
                            const description = document.getElementById('description').value.trim();
                            const price = parseFloat(document.getElementById('price').value);
                            const quantity = parseInt(document.getElementById('quantity').value);
                            const category = document.getElementById('category').value.trim();
                            const imagePath = document.getElementById('imagePath').value.trim();
                            const errorDiv = document.getElementById('updateError');
                            
                            
                            if (name.length < 3) {{
                                errorDiv.textContent = 'Название должно содержать минимум 3 символа';
                                return;
                            }}
                            if (description.length < 5) {{
                                errorDiv.textContent = 'Описание должно содержать минимум 5 символов';
                                return;
                            }}
                            if (price <= 0) {{
                                errorDiv.textContent = 'Цена должна быть больше 0';
                                return;
                            }}
                            if (quantity < 0) {{
                                errorDiv.textContent = 'Количество не может быть отрицательным';
                                return;
                            }}
                            if (category.length === 0) {{
                                errorDiv.textContent = 'Категория обязательна для заполнения';
                                return;
                            }}
                            
                            const data = {{
                                name: name,
                                description: description,
                                price: price,
                                quantity: quantity,
                                category: category,
                                imagePath: imagePath || null
                            }};
                            
                            const response = await fetch('/products/{product.Id}', {{
                                method: 'PUT',
                                headers: {{ 'Content-Type': 'application/json' }},
                                body: JSON.stringify(data)
                            }});
                            
                            if (response.ok) {{
                                alert('Товар обновлен!');
                                location.reload();
                            }} else {{
                                const errorText = await response.text();
                                errorDiv.textContent = 'Ошибка: ' + errorText;
                            }}
                        }});
                        
                        function deleteProduct() {{
                            if (confirm('Удалить товар?')) {{
                                fetch('/products/{product.Id}', {{ method: 'DELETE' }})
                                    .then(() => window.location.href = '/products');
                            }}
                        }}
                    </script>
                </body>
                </html>";
            await context.Response.WriteAsync(html);
        }

        private async Task CreateProduct(HttpContext context)
        {
            var form = context.Request.Form;
            
            var name = form["name"].ToString().Trim();
            var description = form["description"].ToString().Trim();
            var category = form["category"].ToString().Trim();
            var imagePath = form["imagePath"].ToString().Trim();
            
            if (name.Length < 3)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("<h1>Ошибка: Название должно содержать минимум 3 символа</h1>");
                return;
            }

            if (description.Length < 5)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("<h1>Ошибка: Описание должно содержать минимум 5 символов</h1>");
                return;
            }

            if (string.IsNullOrWhiteSpace(category))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("<h1>Ошибка: Категория обязательна для заполнения</h1>");
                return;
            }

            if (!decimal.TryParse(form["price"], out decimal price) || price <= 0)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("<h1>Ошибка: Цена должна быть больше 0</h1>");
                return;
            }

            if (!int.TryParse(form["quantity"], out int quantity) || quantity < 0)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("<h1>Ошибка: Количество не может быть отрицательным</h1>");
                return;
            }

            var product = new Product
            {
                Name = name,
                Description = description,
                Price = price,
                Quantity = quantity,
                Category = category,
                ImagePath = string.IsNullOrWhiteSpace(imagePath) ? null : imagePath
            };

            _productService.CreateProduct(product);
            
            context.Response.Redirect("/products");
        }


        private async Task UpdateProduct(HttpContext context, int id)
        {
            var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
            var product = JsonSerializer.Deserialize<Product>(body, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });

            if (string.IsNullOrWhiteSpace(product.Name) || product.Name.Trim().Length < 3)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Название должно содержать минимум 3 символа");
                return;
            }

            if (string.IsNullOrWhiteSpace(product.Description) || product.Description.Trim().Length < 5)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Описание должно содержать минимум 5 символов");
                return;
            }

            if (product.Price <= 0)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Цена должна быть больше 0");
                return;
            }

            if (product.Quantity < 0)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Количество не может быть отрицательным");
                return;
            }

            if (string.IsNullOrWhiteSpace(product.Category))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Категория обязательна для заполнения");
                return;
            }

            product.Name = product.Name.Trim();
            product.Description = product.Description.Trim();
            product.Category = product.Category.Trim();
            product.ImagePath = string.IsNullOrWhiteSpace(product.ImagePath) ? null : product.ImagePath.Trim();

            var updated = _productService.UpdateProduct(id, product);
            if (updated == null)
            {
                context.Response.StatusCode = 404;
                await context.Response.WriteAsync("Товар не найден");
                return;
            }

            await context.Response.WriteAsync("OK");
        }


        private async Task DeleteProduct(HttpContext context, int id)
        {
            var success = _productService.DeleteProduct(id);
            if (!success)
            {
                context.Response.StatusCode = 404;
                await context.Response.WriteAsync("Товар не найден");
                return;
            }

            await context.Response.WriteAsync("Товар удален");
        }
    }
}
