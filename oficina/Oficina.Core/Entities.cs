namespace Oficina.Core;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string CpfCnpj { get; set; } = "";
    public string Telefone { get; set; } = "";
    public string Email { get; set; } = "";
}

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
}

public enum StatusOs
{
    Aberta,
    Concluida
}

public class OrdemDeServico
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string Descricao { get; set; } = "";
    public StatusOs Status { get; set; } = StatusOs.Aberta;
    public decimal Valor { get; set; }
}

public class Usuario
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}
