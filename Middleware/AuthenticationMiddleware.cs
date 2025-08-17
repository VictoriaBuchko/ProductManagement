namespace ProductManagement.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        
        private readonly Dictionary<string, string> _users = new Dictionary<string, string>
        {
            { "admin", "123" }
        };

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();
            
            if (path == "/" || path == "/home")
            {
                await _next(context);
                return;
            }

            var authCookie = context.Request.Cookies["auth_user"];
            if (!string.IsNullOrEmpty(authCookie) && _users.ContainsKey(authCookie))
            {
                await _next(context);
                return;
            }

            if (path == "/login" && context.Request.Method == "POST")
            {
                try
                {
                    var username = context.Request.Form["username"].ToString().Trim();
                    var password = context.Request.Form["password"].ToString();
                    
                    Console.WriteLine($"Попытка входа: {username} / {password}");
                    
                    if (_users.ContainsKey(username) && _users[username] == password)
                    {
                        Console.WriteLine("Логин успешный! Устанавливаем cookie...");
                        

                        context.Response.Cookies.Append("auth_user", username, new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = false,
                            SameSite = SameSiteMode.Strict,
                            Expires = DateTimeOffset.Now.AddHours(1)
                        });
                        
                        context.Response.Redirect("/products");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Неправильный логин!");
                        await ShowLoginForm(context, "Неправильний логін або пароль!");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при входе: {ex.Message}");
                    await ShowLoginForm(context, "Помилка входу!");
                    return;
                }
            }

            if (path == "/logout")
            {
                context.Response.Cookies.Delete("auth_user");
                context.Response.Redirect("/");
                return;
            }


            await ShowLoginForm(context);
        }

        private async Task ShowLoginForm(HttpContext context, string errorMessage = "")
        {
            context.Response.ContentType = "text/html; charset=utf-8";
            
            var html = $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <title>Вхід</title>
                    <meta charset='utf-8'>
                    <style>
                        body {{
                            font-family: Arial;
                            margin: 50px;
                        }}          
                        .container {{
                            max-width: 300px;
                            margin: 0 auto;
                        }}
                        input {{
                            width: 100%;
                            padding: 8px;
                            margin: 5px 0;
                            box-sizing: border-box;
                        }}
                        .error {{
                            color: red;
                        }}
                        .btn {{
                            width: 100%;
                            padding: 10px;
                            background: #007bff;
                            color: white;
                            border: none;
                            cursor: pointer;
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <h2>Вхід у систему</h2>
                        
                        {(string.IsNullOrEmpty(errorMessage) ? "" : $"<p class='error'>{errorMessage}</p>")}
                        
                        <form method='post' action='/login'>
                            <input type='text' name='username' value='admin' placeholder='Логін' required>
                            <input type='password' name='password' value='123' placeholder='Пароль' required>
                            <button type='submit' class='btn'>Увійти</button>
                        </form>
                        
                        <p><a href='/'>← На головну</a></p>
                        
                        <p><small>Тестовий логін: admin / 123</small></p>
                    </div>
                </body>
                </html>";
            
            await context.Response.WriteAsync(html);
        }
    }
}
