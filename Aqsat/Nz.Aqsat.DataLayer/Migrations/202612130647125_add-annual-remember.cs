namespace Nz.Aqsat.DataLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addannualremember : DbMigration
    {
        public override void Up()
        {
            AddColumn("Aqsat.tbl_Aqsat_Main", "AnnualRemember", c => c.Boolean(nullable: false,defaultValue:false));
            AddColumn("Aqsat.tbl_Aqsat_Main", "AnnualRememberDay", c => c.Byte(nullable: false , defaultValue: 0));
        }
        
        public override void Down()
        {
            //DropColumn("Aqsat.tbl_Aqsat_Main", "AnnualRememberDay");
            //DropColumn("Aqsat.tbl_Aqsat_Main", "AnnualRemember");
        }
    }
}
