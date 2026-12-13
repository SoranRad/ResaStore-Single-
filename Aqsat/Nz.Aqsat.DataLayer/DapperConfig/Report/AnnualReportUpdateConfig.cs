using Nz.Aqsat.Model.Report;
using ShareLib.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nz.Aqsat.DataLayer.DapperConfig.Report
{
	public class AnnualReportUpdateConfig :  DapperEntityConfiguration<AnnualReportUpdate>
	{
		public AnnualReportUpdateConfig()
		{
			SetItem(@"
UPDATE Aqsat.tbl_Aqsat_Main
SET
    AnnualRemember		= @AnnualRemember,
    AnnualRememberDay	= @AnnualRememberDay
WHERE ID --IN()

");
		}
	}
}
