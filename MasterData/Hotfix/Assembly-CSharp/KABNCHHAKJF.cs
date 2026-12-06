using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KABNCHHAKJF
{
	public List<CLHCJFDJOKG> NBGJBKAKGMN = new List<CLHCJFDJOKG>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text MAEJBIBCOKK;

	private Text AEMLCJFLJDI;

	private Text FGAHOIFGAHH;

	private Text GAJCHKPOJOD;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text PHFCKFEONJG;

	private Text PKFKHBDEMNG;

	private Text NILJOMJJKHL;

	private Text ELNEBIHKNEI;

	private Text AEAEMNGPIFA;

	private Text CODCJAHHAHH;

	private Text LDIMAGLOLCN;

	private Text JNPILGNPHGO;

	private GFButton BOHLNFJKHAD;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild ANLEAFFGLFJ;

	private RectTransform IJHCBDGNDKO;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MAEJBIBCOKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum");
		AEMLCJFLJDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_BeforeNum");
		FGAHOIFGAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum_1");
		GAJCHKPOJOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostNewNum_2");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		NILJOMJJKHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_2");
		ELNEBIHKNEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_Level");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		CODCJAHHAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_1");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		JNPILGNPHGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_3");
		BOHLNFJKHAD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComStoreBuyItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		ANLEAFFGLFJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemList");
		IJHCBDGNDKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemList");
	}

	public ScrollListChild JHPGPJDEJBC()
	{
		return ANLEAFFGLFJ;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public RectTransform INCFAMAAHEP()
	{
		return IJHCBDGNDKO;
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public KABNCHHAKJF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
