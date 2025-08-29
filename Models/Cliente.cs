using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrudMvcPostgres.Models
{
    [Table("Clientes")] // tabela do banco de dados
    public class Cliente
    {
        [Key]
        public int Id { get; set; } // chave primária - PK
        
        [Required(ErrorMessage = "O nome é obrigatório")]
        public string nome { get; set; } // nome do cliente
        
        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string email { get; set; } // email do cliente
        
        [Column("dt_cadastro")]
        public DateTime dt_Cadastro { get; set; } = DateTime.UtcNow; // data de cadastro do cliente
        
        [Column("Telefone")]
        public string Telefone { get; set; } // telefone do cliente
    }
}