using UnityEngine;
using UnityEngine.UI;

public class BFMBJELMFEJ
{
	private GameObject HKHNLOMKDMN;

	private Text NCEBAAPECLN;

	private Text PFLIGAEAJKF;

	public void MEGBENKDIPG(string LOFOELMBDBM, string IMBDBDFDNLH)
	{
		NCEBAAPECLN.text = LOFOELMBDBM;
		PFLIGAEAJKF.text = IMBDBDFDNLH + " % ";
	}

	public BFMBJELMFEJ(GameObject BPNAMLNEDMJ)
	{
		HKHNLOMKDMN = BPNAMLNEDMJ;
		NCEBAAPECLN = BJELBPNBMGF.HFDJAMHIMAA<Text>(HKHNLOMKDMN.transform, "Text_SkillEstimateNameText");
		PFLIGAEAJKF = BJELBPNBMGF.HFDJAMHIMAA<Text>(HKHNLOMKDMN.transform, "Text_SkillEstimateNameText/Text_SkillEstimateInfoCount");
	}
}
