namespace VarzeaOnline.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "public.Usuario",
                c => new
                {
                    IdUsuario = c.Int(nullable: false, identity: true),
                    Nome = c.String(nullable: false, maxLength: 100),
                    Email = c.String(nullable: false),
                    Senha = c.String(nullable: false, maxLength: 100),
                })
                .PrimaryKey(t => t.IdUsuario);

            CreateTable(
                "public.Time",
                c => new
                {
                    IdTime = c.Int(nullable: false, identity: true),
                    Nome = c.String(nullable: false, maxLength: 100),
                    Liga = c.String(maxLength: 50),
                    Pais = c.String(maxLength: 50),
                })
                .PrimaryKey(t => t.IdTime);

            CreateTable(
                "public.Campeonato",
                c => new
                {
                    IdCampeonato = c.Int(nullable: false, identity: true),
                    Nome = c.String(nullable: false, maxLength: 100),
                    TipoCampeonato = c.String(nullable: false),
                    QuantidadeJogadores = c.Int(nullable: false),
                    RodadaAtual = c.Int(nullable: false),
                    TotalRodadas = c.Int(nullable: false),
                    DataCriacao = c.DateTime(nullable: false),
                    Status = c.String(),
                    IdUsuario = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.IdCampeonato)
                .ForeignKey("public.Usuario", t => t.IdUsuario)
                .Index(t => t.IdUsuario);

            CreateTable(
                "public.Jogador",
                c => new
                {
                    IdJogador = c.Int(nullable: false, identity: true),
                    NomeJogador = c.String(nullable: false, maxLength: 100),
                    IdTime = c.Int(nullable: false),
                    IdCampeonato = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.IdJogador)
                .ForeignKey("public.Time", t => t.IdTime)
                .ForeignKey("public.Campeonato", t => t.IdCampeonato)
                .Index(t => t.IdTime)
                .Index(t => t.IdCampeonato);

            CreateTable(
                "public.Partida",
                c => new
                {
                    IdPartida = c.Int(nullable: false, identity: true),
                    Rodada = c.Int(nullable: false),
                    GolsCasa = c.Int(),
                    GolsFora = c.Int(),
                    ResultadoRegistrado = c.Boolean(nullable: false),
                    DataPartida = c.DateTime(nullable: false),
                    IdCampeonato = c.Int(nullable: false),
                    IdJogadorCasa = c.Int(nullable: false),
                    IdJogadorFora = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.IdPartida)
                .ForeignKey("public.Campeonato", t => t.IdCampeonato)
                .ForeignKey("public.Jogador", t => t.IdJogadorCasa, cascadeDelete: false)
                .ForeignKey("public.Jogador", t => t.IdJogadorFora, cascadeDelete: false)
                .Index(t => t.IdCampeonato)
                .Index(t => t.IdJogadorCasa)
                .Index(t => t.IdJogadorFora);

            CreateTable(
                "public.Classificacao",
                c => new
                {
                    IdClassificacao = c.Int(nullable: false, identity: true),
                    Jogos = c.Int(nullable: false),
                    Pontos = c.Int(nullable: false),
                    Vitorias = c.Int(nullable: false),
                    Empates = c.Int(nullable: false),
                    Derrotas = c.Int(nullable: false),
                    GolsPro = c.Int(nullable: false),
                    GolsContra = c.Int(nullable: false),
                    SaldoGols = c.Int(nullable: false),
                    IdCampeonato = c.Int(nullable: false),
                    IdJogador = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.IdClassificacao)
                .ForeignKey("public.Campeonato", t => t.IdCampeonato)
                .ForeignKey("public.Jogador", t => t.IdJogador)
                .Index(t => t.IdCampeonato)
                .Index(t => t.IdJogador);
        }

        public override void Down()
        {
            DropForeignKey("public.Classificacao", "IdJogador", "public.Jogador");
            DropForeignKey("public.Classificacao", "IdCampeonato", "public.Campeonato");
            DropForeignKey("public.Partida", "IdJogadorFora", "public.Jogador");
            DropForeignKey("public.Partida", "IdJogadorCasa", "public.Jogador");
            DropForeignKey("public.Partida", "IdCampeonato", "public.Campeonato");
            DropForeignKey("public.Jogador", "IdCampeonato", "public.Campeonato");
            DropForeignKey("public.Jogador", "IdTime", "public.Time");
            DropForeignKey("public.Campeonato", "IdUsuario", "public.Usuario");
            DropIndex("public.Classificacao", new[] { "IdJogador" });
            DropIndex("public.Classificacao", new[] { "IdCampeonato" });
            DropIndex("public.Partida", new[] { "IdJogadorFora" });
            DropIndex("public.Partida", new[] { "IdJogadorCasa" });
            DropIndex("public.Partida", new[] { "IdCampeonato" });
            DropIndex("public.Jogador", new[] { "IdCampeonato" });
            DropIndex("public.Jogador", new[] { "IdTime" });
            DropIndex("public.Campeonato", new[] { "IdUsuario" });
            DropTable("public.Classificacao");
            DropTable("public.Partida");
            DropTable("public.Jogador");
            DropTable("public.Campeonato");
            DropTable("public.Time");
            DropTable("public.Usuario");
        }
    }
}
