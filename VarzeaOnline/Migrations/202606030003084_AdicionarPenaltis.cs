namespace VarzeaOnline.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AdicionarPenaltis : DbMigration
    {
        public override void Up()
        {
            AddColumn("public.Partida", "PenaltisCasa", c => c.Int());
            AddColumn("public.Partida", "PenaltisFora", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("public.Partida", "PenaltisFora");
            DropColumn("public.Partida", "PenaltisCasa");
        }
    }
}
