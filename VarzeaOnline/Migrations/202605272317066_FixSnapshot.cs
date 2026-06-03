namespace VarzeaOnline.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FixSnapshot : DbMigration
    {
        public override void Up()
        {
            // Snapshot update only — tables already in public schema
        }

        public override void Down()
        {
        }
    }
}
