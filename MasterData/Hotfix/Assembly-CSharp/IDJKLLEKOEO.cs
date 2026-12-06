using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IDJKLLEKOEO
{
	private MJHJCPICCOD GLDNHPMNLLD;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild GGAPFOCGNLL;

	private Text DCLHIBHKHKB;

	public IDJKLLEKOEO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		GLDNHPMNLLD.MHEEICBDOEE();
		GLDNHPMNLLD = null;
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(KeyValuePair<uint, uint> ILIEJECHCID, bool CEBFNMDHFAA = false)
	{
		uint key = ILIEJECHCID.Key;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(key);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		Transform iIHMKDNGOAA = GGAPFOCGNLL.GHHMGPGKEBD();
		GLDNHPMNLLD = new MJHJCPICCOD(iIHMKDNGOAA);
		GLDNHPMNLLD.OEFDOBHINHI(key, (int)ILIEJECHCID.Value, 0L);
		if (GLDNHPMNLLD != null)
		{
			GLDNHPMNLLD.OEHACFHOMIH(CEBFNMDHFAA);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GGAPFOCGNLL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ImgItem");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}
}
