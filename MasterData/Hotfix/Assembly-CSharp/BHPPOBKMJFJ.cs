using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BHPPOBKMJFJ
{
	private Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform OOIAHJJJGDH;

	private RectTransform JBOINMKFKJF;

	private Image MFBDDGHMMPK;

	private Text DPOOBKNNJHN;

	private Image CNMPGFNMAKF;

	private Text MCFDAIFFBDL;

	private Image LCPFOKBDDDD;

	private Text DCLHIBHKHKB;

	private ScrollListChild DCKOJGDLHHB;

	private Text JABNHGDEKLC;

	private SmoothMask KKMJNDNGAAG;

	private SmoothMask FIMACNCIDPI;

	private Text JDHONFBEKIM;

	private Text ACGLEOGCEBB;

	private ScrollListChild DFONPIPNPFD;

	private ScrollListChild OAJDHHJHIIB;

	private Image PJAAAIALPAL;

	private Image IJJPELNEJFL;

	private Text FLFKJEAOGIH;

	private RectTransform JIOHEHAHCEB;

	private ScrollListChild BFOKNIJIKPM;

	private GFButton GDCIIOBLOLD;

	private GFButton OKICAEENIPJ;

	private GFButton DDECONPAGFP;

	public BHPPOBKMJFJ(Transform IIHMKDNGOAA)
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

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OOIAHJJJGDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ContentRoot");
		JBOINMKFKJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NoneRoot");
		MFBDDGHMMPK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_CharIcon");
		DPOOBKNNJHN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_QiangGu");
		CNMPGFNMAKF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Will");
		MCFDAIFFBDL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Will");
		LCPFOKBDDDD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_NameBG");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		DCKOJGDLHHB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_BuffRoot");
		JABNHGDEKLC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hp");
		KKMJNDNGAAG = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mProgress_Hp");
		FIMACNCIDPI = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mProgress_Exp");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		DFONPIPNPFD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_Deep");
		OAJDHHJHIIB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_Chip");
		PJAAAIALPAL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_WeaponIcon");
		IJJPELNEJFL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_WeaponRare");
		FLFKJEAOGIH = EBPOFLJGDIC.GMBACJEEACH<Text>("mImage_WeaponLevel");
		JIOHEHAHCEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponRedPoint");
		BFOKNIJIKPM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSCL_WeaponPart");
		GDCIIOBLOLD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CharInfo");
		OKICAEENIPJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_CharReplace");
		DDECONPAGFP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_None");
	}
}
