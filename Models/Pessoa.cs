using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiDbSqlite.Models
{
    [Table("pessoas")]
    public class Pessoa
    {
        [Key] 
        [Column("cpf")]
        public string? Cpf { get; set; }

        [Column("cns")]
        public string? Cns { get; set; }

        [Column("nome")]
        public string? Nome { get; set; }

        [Column("nascimento")]
        public string? Nascimento { get; set; }

        [Column("sexo")]
        public string? Sexo { get; set; }

        [Column("raca_cor")]
        public string? RacaCor { get; set; }

        [Column("falecido")]
        public string? Falecido { get; set; }

        [Column("data_falecimento")]
        public string? DataFalecimento { get; set; }

        [Column("mae")]
        public string? Mae { get; set; }

        [Column("pai")]
        public string? Pai { get; set; }

        [Column("celular")]
        public string? Celular { get; set; }

        [Column("telefone")]
        public string? Telefone { get; set; }

        [Column("contato")]
        public string? Contato { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("rua")]
        public string? Rua { get; set; }

        [Column("numero")]
        public string? Numero { get; set; }

        [Column("complemento")]
        public string? Complemento { get; set; }

        [Column("bairro")]
        public string? Bairro { get; set; }

        [Column("cidade")]
        public string? Cidade { get; set; }

        [Column("estado")]
        public string? Estado { get; set; }

        [Column("cep")]
        public string? Cep { get; set; }

        [Column("rg")]
        public string? Rg { get; set; }

        [Column("rg_orgao_emissor")]
        public string? RgOrgaoEmissor { get; set; }

        [Column("rg_data_emissao")]
        public string? RgDataEmissao { get; set; }

        [Column("nis")]
        public string? Nis { get; set; }
    }
}
