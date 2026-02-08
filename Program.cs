using QueryObjectPattern;

var clientes = new ClienteService(
    new GetAllClientesQuery("Server=localhost;Database=TestDB;User Id=sa;Password=Your_password123;")
);

clientes.MostrarClientes();