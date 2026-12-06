using UnityEngine;
using UnityEngine.UI;

public class KNMCHNABAMJ
{
	private GameObject HKHNLOMKDMN;

	private Text NCEBAAPECLN;

	private Text PFLIGAEAJKF;

	public Transform PPFBNAPFEHN;

	public void MEGBENKDIPG(string LOFOELMBDBM, string IMBDBDFDNLH)
	{
		NCEBAAPECLN.text = LOFOELMBDBM;
		PFLIGAEAJKF.text = IMBDBDFDNLH + " % ";
	}

	public KNMCHNABAMJ(GameObject BPNAMLNEDMJ)
	{
		HKHNLOMKDMN = BPNAMLNEDMJ;
		NCEBAAPECLN = BJELBPNBMGF.HFDJAMHIMAA<Text>(HKHNLOMKDMN.transform, "SkillEstimateType/Text_SkillEstimateTypeText");
		PFLIGAEAJKF = BJELBPNBMGF.HFDJAMHIMAA<Text>(HKHNLOMKDMN.transform, "SkillEstimateType/Text_SkillEstimateCount");
		PPFBNAPFEHN = HKHNLOMKDMN.transform.Find("SkillEstimateInfoList");
	}
}
