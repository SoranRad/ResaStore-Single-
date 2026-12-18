using ShareLib.Utils;

namespace SmsBan.DataLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
                public override void Up()
        {
	        if (SystemConstant.MultiFileGroup)
	        {
				Sql(@"
					IF NOT EXISTS (SELECT * FROM sys.filegroups where name = 'FG_SMS') BEGIN
						ALTER DATABASE CURRENT
						ADD FILEGROUP [FG_SMS]
					END
								", true);
				Sql(@"
					 IF EXISTS (SELECT * FROM sys.filegroups where name = 'FG_SMS') AND NOT EXISTS (SELECT * FROM sys.master_files where name = 'ResaaStore_Sms') BEGIN
							DECLARE @Path nvarchar(max)
							DECLARE @SQL nvarchar(max)

							SELECT TOP 1 @Path = physical_name 
							FROM sys.master_files 
							WHERE database_id = DB_ID() AND file_id = 1 AND type_desc = N'ROWS'
		
							SET @Path = (left((@Path),LEN(@Path)- charindex('\', reverse(@Path))+1))+N'ResaaStore_Sms.ndf';

							SET @SQL = N'ALTER DATABASE CURRENT
											ADD FILE (
												NAME = [ResaaStore_Sms],
												FILENAME = N''' + @Path + ''',
												SIZE =50MB,
												MAXSIZE = UNLIMITED,
												FILEGROWTH = 20MB
												)
											TO FILEGROUP [FG_SMS]';
							EXECUTE sp_executesql @SQL
					END
					", true);
				// ساخت Schema در صورت نبودن؛ تا نیازی به ساخت دستی نباشد.
				Sql("IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'SmsBan') " +
				    "EXEC(N'CREATE SCHEMA [SmsBan] AUTHORIZATION [dbo];');",true);

				Sql(@"

CREATE TABLE [SmsBan].[tbl_SmsArchive](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[OutboxID] [bigint] NULL,
	[SortOrder] [decimal](18, 6) NOT NULL,
	[Priority] [int] NOT NULL,
	[PhoneNumber] [nvarchar](32) NULL,
	[MessageText] [nvarchar](max) NULL,
	[PageCount] [int] NOT NULL,
	[Status] [int] NOT NULL,
	[RetryCount] [int] NOT NULL,
	[ErrorMessage] [nvarchar](1024) NULL,
	[SmsReference] [nvarchar](64) NULL,
	[IsDelivered] [bit] NOT NULL,
	[DeliveredAt] [datetime] NULL,
	[DeliveredAtShamsi] [varchar](19) NULL,
	[CreatedAt] [datetime] NOT NULL,
	[CreatedAtShamsi] [varchar](19) NULL,
	[SentAt] [datetime] NULL,
	[SentAtShamsi] [varchar](19) NULL,
	[DurationMs] [int] NULL,
	[ModemDevice] [nvarchar](128) NULL,
	[EnqueuedBy] [nvarchar](128) NULL,
	[SentBy] [nvarchar](128) NULL,
	[SendInterval] [int] NOT NULL,
	[RetryTimes] [int] NOT NULL,
	[SmsValidity] [int] NOT NULL,
	[SmsCenter] [nvarchar](32) NULL,
	CONSTRAINT [PK_SmsBan.tbl_SmsArchive] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [FG_SMS]
) ON [FG_SMS] TEXTIMAGE_ON [FG_SMS]
GO

				", true);

				Sql(@"

					 
CREATE TABLE [SmsBan].[tbl_SmsInbox](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[ModemIndex] [int] NOT NULL,
	[SmsCenter] [nvarchar](32) NULL,
	[SmsType] [nvarchar](64) NULL,
	[TelNumber] [nvarchar](32) NULL,
	[TimeStamp] [nvarchar](32) NULL,
	[Discharge] [nvarchar](32) NULL,
	[SmsText] [nvarchar](max) NULL,
	[TPPid] [nvarchar](8) NULL,
	[TPDcs] [nvarchar](8) NULL,
	[TPVp] [nvarchar](8) NULL,
	[TPSt] [nvarchar](8) NULL,
	[SReference] [nvarchar](64) NULL,
	[AllPart] [int] NOT NULL,
	[PartNo] [int] NOT NULL,
	[DeviceName] [nvarchar](128) NULL,
	[SimId] [nvarchar](64) NULL,
	[DedupHash] [varchar](64) NULL,
	[ReceivedAt] [datetime] NOT NULL,
	[ReceivedAtShamsi] [varchar](19) NULL,
	[IsRead] [bit] NOT NULL,
	[IsDeletedFromModem] [bit] NOT NULL,
 CONSTRAINT [PK_SmsBan.tbl_SmsInbox] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [FG_SMS]
) ON [FG_SMS] TEXTIMAGE_ON [FG_SMS]
GO



				", true);
				Sql(@"

 CREATE TABLE [SmsBan].[tbl_SmsOutbox](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[SortOrder] [decimal](18, 6) NOT NULL,
	[Priority] [int] NOT NULL,
	[PhoneNumber] [nvarchar](32) NULL,
	[MessageText] [nvarchar](max) NULL,
	[PageCount] [int] NOT NULL,
	[Status] [int] NOT NULL,
	[RetryCount] [int] NOT NULL,
	[LastError] [nvarchar](1024) NULL,
	[CreatedAt] [datetime] NOT NULL,
	[CreatedAtShamsi] [varchar](19) NULL,
	[EnqueuedBy] [nvarchar](128) NULL,
	[LockedBy] [nvarchar](128) NULL,
	[LockedAt] [datetime] NULL,
	[LockedAtShamsi] [varchar](19) NULL,
 CONSTRAINT [PK_SmsBan.tbl_SmsOutbox] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [FG_SMS]
) ON [FG_SMS] TEXTIMAGE_ON [FG_SMS]
GO


				", true);
				Sql(@"

CREATE TABLE [SmsBan].[tbl_SmsRateCounter](
	[ID] [bigint] IDENTITY(1,1) NOT NULL,
	[PeriodType] [int] NOT NULL,
	[PeriodKey] [varchar](20) NULL,
	[PeriodKeyShamsi] [varchar](20) NULL,
	[PeriodStart] [datetime] NOT NULL,
	[PeriodStartShamsi] [varchar](19) NULL,
	[PageCount] [int] NOT NULL,
	[MessageCount] [int] NOT NULL,
	[UpdatedAt] [datetime] NOT NULL,
 CONSTRAINT [PK_SmsBan.tbl_SmsRateCounter] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [FG_SMS]
) ON [FG_SMS]
GO

				", true);
				Sql(@"

CREATE TABLE [SmsBan].[tbl_SmsWorkerState](
	[ID] [int] NOT NULL,
	[IsPaused] [bit] NOT NULL,
	[PausedAt] [datetime] NULL,
	[PausedAtShamsi] [varchar](19) NULL,
	[PausedBy] [nvarchar](128) NULL,
	[ModemDevice] [nvarchar](128) NULL,
	[OwnerID] [nvarchar](128) NULL,
	[Heartbeat] [datetime] NULL,
	[UpdatedAt] [datetime] NOT NULL,
 CONSTRAINT [PK_SmsBan.tbl_SmsWorkerState] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [FG_SMS]
) ON [FG_SMS]
GO


				", true);

			}
	        else
	        {
				// ساخت Schema در صورت نبودن؛ تا نیازی به ساخت دستی نباشد.
				Sql("IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'SmsBan') " +
					"EXEC(N'CREATE SCHEMA [SmsBan] AUTHORIZATION [dbo];');");
				CreateTable(
					"SmsBan.tbl_SmsArchive",
					c => new
					{
						ID = c.Long(nullable: false, identity: true),
						OutboxID = c.Long(),
						SortOrder = c.Decimal(nullable: false, precision: 18, scale: 6),
						Priority = c.Int(nullable: false),
						PhoneNumber = c.String(maxLength: 32),
						MessageText = c.String(),
						PageCount = c.Int(nullable: false),
						Status = c.Int(nullable: false),
						RetryCount = c.Int(nullable: false),
						ErrorMessage = c.String(maxLength: 1024),
						SmsReference = c.String(maxLength: 64),
						IsDelivered = c.Boolean(nullable: false),
						DeliveredAt = c.DateTime(),
						DeliveredAtShamsi = c.String(maxLength: 19, unicode: false),
						CreatedAt = c.DateTime(nullable: false),
						CreatedAtShamsi = c.String(maxLength: 19, unicode: false),
						SentAt = c.DateTime(),
						SentAtShamsi = c.String(maxLength: 19, unicode: false),
						DurationMs = c.Int(),
						ModemDevice = c.String(maxLength: 128),
						EnqueuedBy = c.String(maxLength: 128),
						SentBy = c.String(maxLength: 128),
						SendInterval = c.Int(nullable: false),
						RetryTimes = c.Int(nullable: false),
						SmsValidity = c.Int(nullable: false),
						SmsCenter = c.String(maxLength: 32),
					})
					.PrimaryKey(t => t.ID)
					.Index(t => new { t.Status, t.SentAt })
					.Index(t => t.SentAt);

				CreateTable(
					"SmsBan.tbl_SmsInbox",
					c => new
					{
						ID = c.Long(nullable: false, identity: true),
						ModemIndex = c.Int(nullable: false),
						SmsCenter = c.String(maxLength: 32),
						SmsType = c.String(maxLength: 64),
						TelNumber = c.String(maxLength: 32),
						TimeStamp = c.String(maxLength: 32),
						Discharge = c.String(maxLength: 32),
						SmsText = c.String(),
						TPPid = c.String(maxLength: 8),
						TPDcs = c.String(maxLength: 8),
						TPVp = c.String(maxLength: 8),
						TPSt = c.String(maxLength: 8),
						SReference = c.String(maxLength: 64),
						AllPart = c.Int(nullable: false),
						PartNo = c.Int(nullable: false),
						DeviceName = c.String(maxLength: 128),
						SimId = c.String(maxLength: 64),
						DedupHash = c.String(maxLength: 64, unicode: false),
						ReceivedAt = c.DateTime(nullable: false),
						ReceivedAtShamsi = c.String(maxLength: 19, unicode: false),
						IsRead = c.Boolean(nullable: false),
						IsDeletedFromModem = c.Boolean(nullable: false),
					})
					.PrimaryKey(t => t.ID)
					.Index(t => t.DedupHash, unique: true)
					.Index(t => t.ReceivedAt);

				CreateTable(
					"SmsBan.tbl_SmsOutbox",
					c => new
					{
						ID = c.Long(nullable: false, identity: true),
						SortOrder = c.Decimal(nullable: false, precision: 18, scale: 6),
						Priority = c.Int(nullable: false),
						PhoneNumber = c.String(maxLength: 32),
						MessageText = c.String(),
						PageCount = c.Int(nullable: false),
						Status = c.Int(nullable: false),
						RetryCount = c.Int(nullable: false),
						LastError = c.String(maxLength: 1024),
						CreatedAt = c.DateTime(nullable: false),
						CreatedAtShamsi = c.String(maxLength: 19, unicode: false),
						EnqueuedBy = c.String(maxLength: 128),
						LockedBy = c.String(maxLength: 128),
						LockedAt = c.DateTime(),
						LockedAtShamsi = c.String(maxLength: 19, unicode: false),
					})
					.PrimaryKey(t => t.ID)
					.Index(t => new { t.Status, t.SortOrder });

				CreateTable(
					"SmsBan.tbl_SmsRateCounter",
					c => new
					{
						ID = c.Long(nullable: false, identity: true),
						PeriodType = c.Int(nullable: false),
						PeriodKey = c.String(maxLength: 20, unicode: false),
						PeriodKeyShamsi = c.String(maxLength: 20, unicode: false),
						PeriodStart = c.DateTime(nullable: false),
						PeriodStartShamsi = c.String(maxLength: 19, unicode: false),
						PageCount = c.Int(nullable: false),
						MessageCount = c.Int(nullable: false),
						UpdatedAt = c.DateTime(nullable: false),
					})
					.PrimaryKey(t => t.ID)
					.Index(t => new { t.PeriodType, t.PeriodKey }, unique: true);

				CreateTable(
					"SmsBan.tbl_SmsWorkerState",
					c => new
					{
						ID = c.Int(nullable: false),
						IsPaused = c.Boolean(nullable: false),
						PausedAt = c.DateTime(),
						PausedAtShamsi = c.String(maxLength: 19, unicode: false),
						PausedBy = c.String(maxLength: 128),
						ModemDevice = c.String(maxLength: 128),
						OwnerID = c.String(maxLength: 128),
						Heartbeat = c.DateTime(),
						UpdatedAt = c.DateTime(nullable: false),
					})
					.PrimaryKey(t => t.ID);

			}

		}
        
        public override void Down()
        {
            //DropIndex("SmsBan.tbl_SmsRateCounter", new[] { "PeriodType", "PeriodKey" });
            //DropIndex("SmsBan.tbl_SmsOutbox", new[] { "Status", "SortOrder" });
            //DropIndex("SmsBan.tbl_SmsInbox", new[] { "ReceivedAt" });
            //DropIndex("SmsBan.tbl_SmsInbox", new[] { "DedupHash" });
            //DropIndex("SmsBan.tbl_SmsArchive", new[] { "SentAt" });
            //DropIndex("SmsBan.tbl_SmsArchive", new[] { "Status", "SentAt" });
            //DropTable("SmsBan.tbl_SmsWorkerState");
            //DropTable("SmsBan.tbl_SmsRateCounter");
            //DropTable("SmsBan.tbl_SmsOutbox");
            //DropTable("SmsBan.tbl_SmsInbox");
            //DropTable("SmsBan.tbl_SmsArchive");
        }
    }
}
