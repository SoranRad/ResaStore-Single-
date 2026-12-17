namespace SmsBan.DataLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPerformanceIndexes : DbMigration
    {
        public override void Up()
        {
            DropIndex("SmsBan.tbl_SmsArchive", new[] { "SentAt" });

            // برای پوشش ستون CreatedAt در گروه‌بندی «آخرین فعالیت» (EF این امکان را ندارد،
            // بنابراین با SQL مستقیم ساخته می‌شود).
            Sql("CREATE NONCLUSTERED INDEX [IX_PhoneNumber_SentAt] " +
                "ON [SmsBan].[tbl_SmsArchive] ([PhoneNumber] ASC, [SentAt] ASC) INCLUDE ([CreatedAt]);");

            CreateIndex("SmsBan.tbl_SmsArchive", new[] { "Status", "CreatedAt" });
            CreateIndex("SmsBan.tbl_SmsInbox", "ModemIndex");
            CreateIndex("SmsBan.tbl_SmsInbox", new[] { "TelNumber", "ReceivedAt" });
        }
        
        public override void Down()
        {
            //DropIndex("SmsBan.tbl_SmsInbox", new[] { "TelNumber", "ReceivedAt" });
            //DropIndex("SmsBan.tbl_SmsInbox", new[] { "ModemIndex" });
            //DropIndex("SmsBan.tbl_SmsArchive", new[] { "Status", "CreatedAt" });
            //DropIndex("SmsBan.tbl_SmsArchive", new[] { "PhoneNumber", "SentAt" });
            //CreateIndex("SmsBan.tbl_SmsArchive", "SentAt");
        }
    }
}
