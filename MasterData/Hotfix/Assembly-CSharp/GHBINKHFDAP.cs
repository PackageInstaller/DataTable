using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GHBINKHFDAP
{
	private List<KODGAPCIPFA> DJAGJGJKFNE = new List<KODGAPCIPFA>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private ScrollListChild APOLPNDCDDM;

	private RectTransform KPONALPDKBB;

	private RectTransform BHKFELNABHN;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		APOLPNDCDDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Type");
		KPONALPDKBB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Type1");
		BHKFELNABHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEffect");
	}

	public void PKBKGFGNFBL(uint CABMHIFLLGP, uint BLJABADIBLL, bool ILJJJLJFJAN = false)
	{
		JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(CABMHIFLLGP);
		if (dataById == null)
		{
			return;
		}
		DCLHIBHKHKB.text = dataById.NKJEENJHGMG.EFBNCCHMFCE;
		ALECGJNLLNK.text = BLJABADIBLL.ToString();
		for (int i = 0; i < dataById.CGHJOKOFMKN.Count; i++)
		{
			uint iHCHOJFOAAJ = dataById.CGHJOKOFMKN[i];
			if (i >= DJAGJGJKFNE.Count)
			{
				KODGAPCIPFA item = new KODGAPCIPFA(Object.Instantiate(KPONALPDKBB, KPONALPDKBB.parent));
				DJAGJGJKFNE.Add(item);
			}
			DJAGJGJKFNE.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: true);
			DJAGJGJKFNE.get_Item(i).PKBKGFGNFBL(iHCHOJFOAAJ);
		}
		BHKFELNABHN.KJKHOEOBEPE(ILJJJLJFJAN);
	}

	public GHBINKHFDAP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KPONALPDKBB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
