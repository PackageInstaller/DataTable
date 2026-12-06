using UnityEngine;
using XLua.LuaUiBind;

public class EGJCJLKGIDB
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform PMGIGMFDFMD;

	private RectTransform BMKFAMCAJPC;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PMGIGMFDFMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Selected");
		BMKFAMCAJPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnSelected");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		PMGIGMFDFMD.KJKHOEOBEPE(AEGBDPPNNHC);
		BMKFAMCAJPC.KJKHOEOBEPE(!AEGBDPPNNHC);
	}

	public EGJCJLKGIDB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
