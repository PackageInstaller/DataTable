using UnityEngine;
using XLua.LuaUiBind;

public class PGIAAAMODAM : JJJIPEBLKII
{
	public ScrollListChild BKFJAAAGBMG;

	public LuaBindingNew DNCIMIPOOLA;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mScrollChild_BubbleMsgRoot", out BKFJAAAGBMG);
		GameObject jKMODABLHPC = AGAKLCLLJEN.KELFAFLJCMA(BKFJAAAGBMG.childItem.gameObject, BKFJAAAGBMG.transform);
		DNCIMIPOOLA = AGAKLCLLJEN.HFDJAMHIMAA<LuaBindingNew>(jKMODABLHPC);
	}
}
