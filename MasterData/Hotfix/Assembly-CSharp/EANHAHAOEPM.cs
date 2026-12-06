using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EANHAHAOEPM
{
	[CompilerGenerated]
	private sealed class NIKMNINEMCF
	{
		public Action<EBOAPJKHDLL> onClick;

		public EBOAPJKHDLL departType;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke(departType);
		}

		public NIKMNINEMCF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private const int GKBIFAJHHBM = 2;

	private readonly List<AGMFOHADLFB> IAJFIPFFNJF = new List<AGMFOHADLFB>();

	[CompilerGenerated]
	private EBOAPJKHDLL FGKLNONNLFG__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OOPAKCGHMGM;

	private Text JDHONFBEKIM;

	private Text DCMBJCNLOPN;

	private ScrollListChild ANLEAFFGLFJ;

	private Text DCLHIBHKHKB;

	private RectTransform DLKGNKNFGEA;

	private RectTransform HDNOCBKKKCH;

	private Image GCLAMIDCKEG;

	public EBOAPJKHDLL GDJJFDDDKFC
	{
		[CompilerGenerated]
		get
		{
			return FGKLNONNLFG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FGKLNONNLFG__BackingField = value;
		}
	}

	private void PMMBEDKOBFP()
	{
		uint aIHEPMBNIJA = (uint)GDJJFDDDKFC;
		HDNOCBKKKCH.KJKHOEOBEPE(PDJCJKCBEOC.PFJDJMLOMPG(aIHEPMBNIJA));
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void DOMBANADAJK()
	{
		LPFFIKAOPKH();
		int num = Singleton<MHJIIPMGNOD>.Instance.IFOGBKOGMBJ(GDJJFDDDKFC);
		EJAIBCHNOLL.PFOACBGJPJP.LENOPOHNOGD lENOPOHNOGD = Singleton<MHJIIPMGNOD>.Instance.FDLPCOMEKOB((uint)GDJJFDDDKFC);
		for (int i = 0; i < IAJFIPFFNJF.Count; i++)
		{
			EJAIBCHNOLL.PFOACBGJPJP.BJOFKALNDIG cMGICGNOAJD = null;
			if (lENOPOHNOGD != null && i < lENOPOHNOGD.CGEIPFNNNGC.Count)
			{
				cMGICGNOAJD = lENOPOHNOGD.CGEIPFNNNGC[i];
			}
			IAJFIPFFNJF.get_Item(i).MCLJAJLDLNG(i < num, (uint)GDJJFDDDKFC, (uint)i, cMGICGNOAJD, PMMBEDKOBFP);
		}
	}

	private void LPFFIKAOPKH()
	{
		if (!(ANLEAFFGLFJ == null) && IAJFIPFFNJF.Count <= 0)
		{
			for (int i = 0; i < 2; i++)
			{
				AGMFOHADLFB item = new AGMFOHADLFB(ANLEAFFGLFJ.GHHMGPGKEBD());
				IAJFIPFFNJF.Add(item);
			}
		}
	}

	public void PKBKGFGNFBL(EBOAPJKHDLL GGACIOJMJKF, Action<EBOAPJKHDLL> FAPMMFAGJFE = null)
	{
		NIKMNINEMCF CS_0024_003C_003E8__locals7 = new NIKMNINEMCF();
		CS_0024_003C_003E8__locals7.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals7.departType = GGACIOJMJKF;
		GDJJFDDDKFC = CS_0024_003C_003E8__locals7.departType;
		uint num = (uint)CS_0024_003C_003E8__locals7.departType;
		uint num2 = Singleton<MHJIIPMGNOD>.Instance.AKHNMLFBABO(num);
		JIDKHMPHPCB dataById = LKPKEOCIFAI.KOCENLDCNGP.GetDataById(num);
		if (dataById != null)
		{
			if (GCLAMIDCKEG != null)
			{
				GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF($"UIRes/Atlas/ES/Science/Icon_EsTechEnum_{(int)CS_0024_003C_003E8__locals7.departType}"));
			}
			if (DCLHIBHKHKB != null)
			{
				DCLHIBHKHKB.text = dataById.NALBOGJHKLA.EFBNCCHMFCE;
			}
			if (DCMBJCNLOPN != null)
			{
				DCMBJCNLOPN.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
			}
			if (JDHONFBEKIM != null)
			{
				JDHONFBEKIM.text = "Lv." + num2;
			}
			DLKGNKNFGEA.KJKHOEOBEPE(num2 == 0);
			PMMBEDKOBFP();
			DOMBANADAJK();
			MHCKECCEIAH.DCCGIKDBLPO(OOPAKCGHMGM).onClick = (GameObject o) =>
			{
				CS_0024_003C_003E8__locals7.onClick?.Invoke(CS_0024_003C_003E8__locals7.departType);
			};
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OOPAKCGHMGM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESScienceMainEntranceItem");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		ANLEAFFGLFJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemList");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void LKOLLIOIEBI()
	{
		for (int i = 0; i < IAJFIPFFNJF.Count; i++)
		{
			IAJFIPFFNJF.get_Item(i)?.LKOLLIOIEBI();
		}
	}

	public EANHAHAOEPM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LPFFIKAOPKH();
	}

	public void MHEEICBDOEE()
	{
		foreach (AGMFOHADLFB item in IAJFIPFFNJF)
		{
			item?.MHEEICBDOEE();
		}
		IAJFIPFFNJF.Clear();
	}
}
