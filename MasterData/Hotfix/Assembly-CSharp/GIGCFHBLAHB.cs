using DarkSpace.UI;
using UnityEngine;
using XLua.LuaUiBind;

public class GIGCFHBLAHB : JJJIPEBLKII
{
	private LuaBindingNew DKCLHBFLPPC;

	public DzEnemyWarningEdgeUI NFGJHCOMBOP;

	public Transform JCKFJKJEKGB;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mTran_NameRoot", out var LFMBGFBHEBI);
		GameObject jKMODABLHPC = AGAKLCLLJEN.KELFAFLJCMA(CKABOMNFOLJ.EOOJPPCBNLE<GameObject>("Assets/_UI/Darkzone/DarkzoneEnergyAttackTipItem.prefab"), LFMBGFBHEBI.transform);
		DKCLHBFLPPC = AGAKLCLLJEN.HFDJAMHIMAA<LuaBindingNew>(jKMODABLHPC);
		DKCLHBFLPPC.DEEGNNPPAOH<DzEnemyWarningEdgeUI>("mComp_MarkHelper", out NFGJHCOMBOP);
	}
}
