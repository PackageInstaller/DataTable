using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class MHAMHHNKGJL : Singleton<MHAMHHNKGJL>
{
	public GameObject OLCAIJACNBB(uint DLCAAJHOCGI, uint GLMHFKJLMDP, bool BPPFPFPHPLB = false)
	{
		BEMGCGEFLBP dataById = LKPKEOCIFAI.KCOFINJGOFI.GetDataById(DLCAAJHOCGI);
		HIEJIPNLGIL dataById2 = LKPKEOCIFAI.GMHNKBKLEIH.GetDataById(GLMHFKJLMDP);
		uint oMCFMAAIIDJ = dataById.DMNKAJIIKHO;
		uint eICKOKPLAJM = dataById2.FGMDAFAMOFP;
		OOEDOMCFFAM oKOHJMONMDH = null;
		Dictionary<uint, uint> dictionary = null;
		if (dataById.LCGJGHODNLB != 0)
		{
			oKOHJMONMDH = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.LCGJGHODNLB);
		}
		if (dataById.OPJPDCEEFEP.Count > 0)
		{
			dictionary = new Dictionary<uint, uint>();
			foreach (KeyValuePair<uint, uint> item in dataById.OPJPDCEEFEP)
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		return Singleton<GLMEJIBLAKL>.Instance.MGHBIHNFAHG(oMCFMAAIIDJ, eICKOKPLAJM, dataById2.IJANCPEJPBA, BPPFPFPHPLB, oKOHJMONMDH, dataById.OPJPDCEEFEP.HFIOGCOCBPK(dataById.LCGJGHODNLB));
	}
}
