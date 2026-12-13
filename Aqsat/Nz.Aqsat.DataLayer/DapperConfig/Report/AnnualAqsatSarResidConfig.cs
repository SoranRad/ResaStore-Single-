using Nz.Aqsat.Model.Report;
using ShareLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nz.Aqsat.DataLayer.DapperConfig.Report
{
	public class AnnualAqsatSarResidConfig : DapperEntityConfiguration<AnnualAqsatSarResid>
	{
		public AnnualAqsatSarResidConfig()
		{
			SetList(@"

SELECT 

tam.ID,
tam.Serial,
LTRIM(RTRIM(tak.Title))         AS KindTitle,
ddStart.PersianStr              AS TarixStart,
ddEnd.PersianStr                AS TarixEnd,
LTRIM(RTRIM(ta_shaxs.title))    AS Shaxs,
LTRIM(RTRIM(ta_shaxs.mobile))   AS Mobile,
DATEDIFF(DAY,CAST(DATEADD(YEAR, 1, tam.StartDate) AS Date), CAST(GETDATE() AS DATE)) AS DaysRemaining

FROM                Aqsat.tbl_Aqsat_Main    AS tam
INNER JOIN          Aqsat.tbl_Aqsat_Kind    AS tak          ON  tak.ID          = tam.FK_Noh
INNER JOIN          Base.tbl_Ashxas         AS ta_shaxs     ON  ta_shaxs.ID     = tam.FK_Shaxs
LEFT OUTER JOIN     General.DimDate         AS ddStart      ON  tam.StartDate   = ddStart.GregorianDate 
LEFT OUTER JOIN     General.DimDate         AS ddEnd        ON  CAST(DATEADD(YEAR, 1, tam.StartDate) AS Date)   = ddEnd.GregorianDate 

WHERE tam.AnnualRemember = 1 
AND CAST(GETDATE() AS DATE) BETWEEN  CAST(DATEADD(YEAR, 1, tam.StartDate) AS Date)  AND CAST(DATEADD(DAY, -3, DATEADD(YEAR, 1, tam.StartDate)) AS DATE)


");
		}
	}
}
