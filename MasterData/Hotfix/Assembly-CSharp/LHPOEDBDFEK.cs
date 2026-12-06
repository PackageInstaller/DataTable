using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHPOEDBDFEK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private GFButton CJJGDDPMCII;

	private ScrollListChild FAALMOIFKAC;

	private Image GCLAMIDCKEG;

	private Animator JMKLHBNKAPE;

	private RectTransform CMKLGAFEKJI;

	private TextImgColorList GBPKIOJKBPO;

	[CompilerGenerated]
	private KLHLNPFLBCH NLMJHEKELHA__BackingField;

	[CompilerGenerated]
	private List<GHCJGELIJML> HKBBHKNJMEL__BackingField;

	[CompilerGenerated]
	private List<KLALALBIPIB> MPCDNNCAMOE__BackingField;

	[CompilerGenerated]
	private bool ANGJPIEOEHH__BackingField;

	public KLHLNPFLBCH NHGJFHDBOKM
	{
		[CompilerGenerated]
		get
		{
			return NLMJHEKELHA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NLMJHEKELHA__BackingField = value;
		}
	}

	public List<GHCJGELIJML> NILJEPNPIEM
	{
		[CompilerGenerated]
		get
		{
			return HKBBHKNJMEL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKBBHKNJMEL__BackingField = value;
		}
	}

	public List<KLALALBIPIB> OBCBIHPJBBM
	{
		[CompilerGenerated]
		get
		{
			return MPCDNNCAMOE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MPCDNNCAMOE__BackingField = value;
		}
	}

	public bool CPFDFBDLDFF
	{
		[CompilerGenerated]
		get
		{
			return ANGJPIEOEHH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ANGJPIEOEHH__BackingField = value;
		}
	}

	public static int NADEMIILKHC(GHCJGELIJML JBMFNALODFH)
	{
		if (JBMFNALODFH != null)
		{
			return JLMMBKBOCMB.BBMFBHBLPLO(JBMFNALODFH.BFNMHCFDELN);
		}
		return 99;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void IBANJAHEGHE()
	{
		CMKLGAFEKJI.KJKHOEOBEPE(JLDANEKNAAH: true);
		OOJNGADBFIK.IGGJPGDOCPM(NHGJFHDBOKM, out var ONKHCFCMHDE);
		string cBPHFOJGIMJ = ONKHCFCMHDE.CBPHFOJGIMJ;
		ColorUtility.TryParseHtmlString("#161616", out var color);
		GCLAMIDCKEG.color = color;
		GCLAMIDCKEG.NOKAKOLECDM(string.IsNullOrEmpty(cBPHFOJGIMJ) ? null : APCFNMEIDEM.FMDKIMCMDMB(cBPHFOJGIMJ));
	}

	private void LNEAMAGCDGA(GameObject PJIBLJBPEAO)
	{
		OLLKGLEHOLM(!CPFDFBDLDFF);
	}

	public void JBDBPMBIBFC(KLHLNPFLBCH JDHFDOCGBMJ, List<GHCJGELIJML> KLCBNCGKNPH, Action<KLALALBIPIB> FAPMMFAGJFE, bool OLKMELEKANL = true)
	{
		NHGJFHDBOKM = JDHFDOCGBMJ;
		NILJEPNPIEM = KLCBNCGKNPH;
		MHCKECCEIAH.DCCGIKDBLPO(CJJGDDPMCII).onClick = LNEAMAGCDGA;
		LDIMAGLOLCN.text = JLMMBKBOCMB.IAEDPHLJFEL(JDHFDOCGBMJ);
		OOJNGADBFIK.IGGJPGDOCPM(NHGJFHDBOKM, out var ONKHCFCMHDE);
		GBPKIOJKBPO.GetComponent<Image>().color = ONKHCFCMHDE.BBNGAJEBFHD;
		ELJBEGGFCNM(FAPMMFAGJFE, OLKMELEKANL);
		OLLKGLEHOLM(LNNJAJPDCIK: true);
	}

	public void OLLKGLEHOLM(bool LNNJAJPDCIK)
	{
		CPFDFBDLDFF = LNNJAJPDCIK;
		JMKLHBNKAPE.SetBool("Open", LNNJAJPDCIK);
		FAALMOIFKAC.KJKHOEOBEPE(LNNJAJPDCIK);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		CJJGDDPMCII = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Open");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		JMKLHBNKAPE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Open");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mImg_Bg");
	}

	public LHPOEDBDFEK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		FAALMOIFKAC.PNIJEOPHBEE();
	}

	public void LHGFPOCOEIL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < OBCBIHPJBBM.Count)
		{
			OBCBIHPJBBM.get_Item(JFDBEBMJNEE).NKKEJDKGIKJ(BBIDFCCAKMM: true);
		}
	}

	public void IFDOLALENLD()
	{
		foreach (KLALALBIPIB item in OBCBIHPJBBM)
		{
			item.NKKEJDKGIKJ(BBIDFCCAKMM: false);
		}
	}

	private void ELJBEGGFCNM(Action<KLALALBIPIB> FAPMMFAGJFE, bool OLKMELEKANL)
	{
		FAALMOIFKAC.PNIJEOPHBEE();
		OBCBIHPJBBM = new List<KLALALBIPIB>();
		foreach (GHCJGELIJML item in NILJEPNPIEM)
		{
			KLALALBIPIB kLALALBIPIB = new KLALALBIPIB(FAALMOIFKAC.DADLGCOOECC());
			kLALALBIPIB.PKBKGFGNFBL(item, FAPMMFAGJFE, OLKMELEKANL);
			kLALALBIPIB.NKKEJDKGIKJ(BBIDFCCAKMM: false);
			OBCBIHPJBBM.Add(kLALALBIPIB);
		}
		IBANJAHEGHE();
	}
}
