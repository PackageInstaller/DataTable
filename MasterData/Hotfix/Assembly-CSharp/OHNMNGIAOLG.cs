using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OHNMNGIAOLG
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild FAALMOIFKAC;

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB)
	{
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(PLIAKPIMEOB.MOLMKCBPIAH);
		foreach (KeyValuePair<uint, uint> item in PLIAKPIMEOB.KMKKPPIPBCC)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
			mJHJCPICCOD.OEHACFHOMIH(CEBFNMDHFAA: true);
		}
	}

	public OHNMNGIAOLG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}
}
