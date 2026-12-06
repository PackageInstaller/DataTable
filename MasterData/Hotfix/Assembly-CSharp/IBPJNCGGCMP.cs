using UnityEngine;
using XLua.LuaUiBind;

public class IBPJNCGGCMP : JJJIPEBLKII
{
	public LuaBindingNew NBFPDBKFMJJ;

	public DzMarkCarrierHelper OJPHKDCINME;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mBind_CarTips", out var LFMBGFBHEBI);
		GameObject jKMODABLHPC = AGAKLCLLJEN.KELFAFLJCMA(CKABOMNFOLJ.EOOJPPCBNLE<GameObject>("Assets/_UI/Darkzone/DarkzoneMarkCarrierItem.prefab"), LFMBGFBHEBI.transform);
		NBFPDBKFMJJ = AGAKLCLLJEN.HFDJAMHIMAA<LuaBindingNew>(jKMODABLHPC);
		NBFPDBKFMJJ.DEEGNNPPAOH<DzMarkCarrierHelper>("mComp_MarkHelper", out OJPHKDCINME);
	}
}
