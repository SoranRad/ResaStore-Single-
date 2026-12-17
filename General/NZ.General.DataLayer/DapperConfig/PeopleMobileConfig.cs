using ShareLib.Interfaces;
using ShareLib.Models;
using ShareLib.Models.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NZ.General.DataLayer.DapperConfig
{
	public class PeopleMobileConfig : DapperEntityConfiguration<PeopleMobile>
	{
		public PeopleMobileConfig()
		{
			SetList(@"

SELECT

RTRIM(LTRIM(tga.title))    AS GroupTitle,
RTRIM(LTRIM(ta.title))     AS Title,
RTRIM(LTRIM(ta.mobile))    AS Mobile   

FROM Base.tbl_Ashxas AS ta
INNER JOIN Base.tbl_Group_Ashxas AS tga on ta.FK_Group = tga.ID
WHERE LTRIM(RTRIM(ta.mobile)) IS NOT NULL AND LTRIM(RTRIM(ta.mobile))<>N''

UNION ALL

SELECT

RTRIM(LTRIM(tga.title))    AS GroupTitle,
RTRIM(LTRIM(ta.title))     AS Title,
RTRIM(LTRIM(ta.mobDowom))    AS Mobile   

FROM Base.tbl_Ashxas AS ta
INNER JOIN Base.tbl_Group_Ashxas AS tga on ta.FK_Group = tga.ID
WHERE LTRIM(RTRIM(ta.mobDowom)) IS NOT NULL AND LTRIM(RTRIM(ta.mobDowom))<>N''

UNION ALL

SELECT
RTRIM(LTRIM(tga.title))    AS GroupTitle,
RTRIM(LTRIM(ta.title))     AS Title,
RTRIM(LTRIM(ta.tel))    AS Mobile   

FROM Base.tbl_Ashxas AS ta
INNER JOIN Base.tbl_Group_Ashxas AS tga on ta.FK_Group = tga.ID
WHERE LTRIM(RTRIM(ta.tel)) IS NOT NULL AND LTRIM(RTRIM(ta.tel))<>N''

UNION ALL

SELECT
RTRIM(LTRIM(tga.title))    AS GroupTitle,
RTRIM(LTRIM(ta.title))     AS Title,
RTRIM(LTRIM(ta.telDowom))    AS Mobile   

FROM Base.tbl_Ashxas AS ta
INNER JOIN Base.tbl_Group_Ashxas AS tga on ta.FK_Group = tga.ID
WHERE LTRIM(RTRIM(ta.telDowom)) IS NOT NULL AND LTRIM(RTRIM(ta.telDowom))<>N''



");
		}
	}
}
