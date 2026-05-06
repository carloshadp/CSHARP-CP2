using Microsoft.EntityFrameworkCore;
using ProjetoBanco.API.Models;

namespace ProjetoBanco.API.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }

    public DbSet<Agencia> Agencias => Set<Agencia>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<PessoaFisica> PessoasFisicas => Set<PessoaFisica>();
    public DbSet<PessoaJuridica> PessoasJuridicas => Set<PessoaJuridica>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    public DbSet<MaquinaDeCartao> MaquinasDeCartao => Set<MaquinaDeCartao>();
    public DbSet<ReceberSalario> ReceberSalarios => Set<ReceberSalario>();
    public DbSet<Contratacao> Contratacoes => Set<Contratacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Herança Cliente com discriminator
        modelBuilder.Entity<Cliente>()
            .HasDiscriminator<string>("Tipo")
            .HasValue<PessoaFisica>("PF")
            .HasValue<PessoaJuridica>("PJ");

        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("TB_CLIENTE");
            e.Property(c => c.Nome).HasMaxLength(200).IsRequired();
            e.Property(c => c.Email).HasMaxLength(200).IsRequired();
            e.Property(c => c.Telefone).HasMaxLength(20);
            e.HasOne(c => c.Agencia)
             .WithMany(a => a.Clientes)
             .HasForeignKey(c => c.AgenciaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PessoaFisica>(e =>
        {
            e.Property(p => p.Cpf).HasMaxLength(11).IsRequired();
            e.HasIndex(p => p.Cpf).IsUnique();
            e.Property(p => p.DataNascimento).IsRequired();
        });

        modelBuilder.Entity<PessoaJuridica>(e =>
        {
            e.Property(p => p.Cnpj).HasMaxLength(14).IsRequired();
            e.HasIndex(p => p.Cnpj).IsUnique();
            e.Property(p => p.RazaoSocial).HasMaxLength(300).IsRequired();
        });

        // Herança Produto com discriminator
        modelBuilder.Entity<Produto>()
            .HasDiscriminator<string>("Tipo")
            .HasValue<Emprestimo>("EMPRESTIMO")
            .HasValue<MaquinaDeCartao>("MAQUINA_CARTAO")
            .HasValue<ReceberSalario>("RECEBER_SALARIO");

        modelBuilder.Entity<Produto>(e =>
        {
            e.ToTable("TB_PRODUTO");
            e.Property(p => p.Nome).HasMaxLength(200).IsRequired();
            e.Property(p => p.Descricao).HasMaxLength(500);
        });

        modelBuilder.Entity<Emprestimo>(e =>
        {
            e.Property(p => p.ValorMinimo).HasPrecision(18, 2);
            e.Property(p => p.ValorMaximo).HasPrecision(18, 2);
        });

        modelBuilder.Entity<MaquinaDeCartao>(e =>
        {
            e.Property(p => p.Modelo).HasMaxLength(100);
        });

        modelBuilder.Entity<ReceberSalario>(e =>
        {
            e.Property(p => p.SalarioMinimo).HasPrecision(18, 2);
            e.Property(p => p.EmpresaConveniada).HasMaxLength(300);
        });

        // Agência
        modelBuilder.Entity<Agencia>(e =>
        {
            e.ToTable("TB_AGENCIA");
            e.Property(a => a.Nome).HasMaxLength(200).IsRequired();
            e.Property(a => a.Numero).HasMaxLength(10).IsRequired();
            e.HasIndex(a => a.Numero).IsUnique();
            e.Property(a => a.Cidade).HasMaxLength(100).IsRequired();
        });

        // Contratação
        modelBuilder.Entity<Contratacao>(e =>
        {
            e.ToTable("TB_CONTRATACAO");
            e.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(c => c.Observacao).HasMaxLength(500);
            e.Property(c => c.ValorSolicitado).HasPrecision(18, 2);
            e.Property(c => c.TaxaJurosAplicada).HasPrecision(5, 2);
            e.Property(c => c.VolumeMensalEstimado).HasPrecision(18, 2);
            e.Property(c => c.TaxaMdrAplicada).HasPrecision(5, 2);
            e.HasOne(c => c.Cliente)
             .WithMany(cl => cl.Contratacoes)
             .HasForeignKey(c => c.ClienteId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.Produto)
             .WithMany(p => p.Contratacoes)
             .HasForeignKey(c => c.ProdutoId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
