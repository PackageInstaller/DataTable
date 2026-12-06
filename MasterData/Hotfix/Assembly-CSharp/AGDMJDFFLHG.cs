using System.Collections.Generic;
using Utage;

public class AGDMJDFFLHG
{
	public List<HIGDLDHKHIP> EKJBFIPKFGP = new List<HIGDLDHKHIP>();

	private string LOFOELMBDBM;

	public static AGDMJDFFLHG AFCCDIJHLBN(AdvImportBook DMLAAAJAFLL)
	{
		AGDMJDFFLHG aGDMJDFFLHG = new AGDMJDFFLHG
		{
			EKJBFIPKFGP = new List<HIGDLDHKHIP>()
		};
		List<AdvImportScenarioSheet> importGridList = DMLAAAJAFLL.ImportGridList;
		aGDMJDFFLHG.LOFOELMBDBM = DMLAAAJAFLL.name;
		if (importGridList != null)
		{
			foreach (AdvImportScenarioSheet item in importGridList)
			{
				aGDMJDFFLHG.EKJBFIPKFGP.Add(HIGDLDHKHIP.AFCCDIJHLBN(item));
			}
		}
		return aGDMJDFFLHG;
	}

	public void FPGIGCKCDBB(HIGDLDHKHIP DMLAAAJAFLL)
	{
		EKJBFIPKFGP.Add(DMLAAAJAFLL);
	}
}
