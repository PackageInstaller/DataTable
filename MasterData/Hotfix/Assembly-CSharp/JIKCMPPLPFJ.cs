using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JIKCMPPLPFJ
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private ScrollListChild OOIPMKOBOMB;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		OOIPMKOBOMB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpContent");
	}

	public JIKCMPPLPFJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(string FGEANDDHBBM, HashSet<uint> CJNGNFKPNBF)
	{
		LDIMAGLOLCN.text = FGEANDDHBBM;
		foreach (uint item in CJNGNFKPNBF)
		{
			new BPMHEGGHBAC(OOIPMKOBOMB.GHHMGPGKEBD()).PKBKGFGNFBL(item);
		}
	}
}
