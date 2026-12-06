using System;
using System.Collections.Generic;

namespace GF2.RichMan;

[Serializable]
public class RichManReport
{
	public LAPEEEBLNEP reportKind;

	public List<int> reportValue;

	public RichManReport(LAPEEEBLNEP IDMNDPMGNJD, List<int> DLMELAFLEDO)
	{
		reportKind = IDMNDPMGNJD;
		reportValue = DLMELAFLEDO;
	}
}
