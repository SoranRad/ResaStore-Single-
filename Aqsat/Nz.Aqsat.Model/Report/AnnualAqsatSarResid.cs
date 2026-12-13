using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nz.Aqsat.Model.Report
{
	public class AnnualAqsatSarResid
	{
		public long		Serial				{ get; set; }
		public long		ID					{ get; set; }
		public string	Shaxs				{ get; set; }
		public string	Mobile				{ get; set; }
		public string	KindTitle			{ get; set; }
		public string	TarixStart			{ get; set; }
		public string	TarixEnd			{ get; set; }
		public int		DaysRemaining		{ get; set; }
	}
}
