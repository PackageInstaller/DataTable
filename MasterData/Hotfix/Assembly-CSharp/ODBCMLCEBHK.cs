using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ODBCMLCEBHK
{
	private uint ICJNHHHIECJ;

	[CompilerGenerated]
	private bool IHLPBIGJIFN__BackingField;

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	[CompilerGenerated]
	private bool JOJAPPGCJHE__BackingField;

	private JFKNMFIILIM FMPNMGPFAAF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform ELPBFMPILJM;

	private Image GCLAMIDCKEG;

	private RectTransform MGKMKMGDOFF;

	private RectTransform ELOACBFFLGO;

	private RectTransform MHNJAKMHHGE;

	private RectTransform INCHGGOMKDI;

	private RectTransform OEJJFBBMOGN;

	public bool AOJLKMGGJCD
	{
		[CompilerGenerated]
		get
		{
			return IHLPBIGJIFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IHLPBIGJIFN__BackingField = value;
		}
	}

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	public bool GBAGCEGMLIF
	{
		[CompilerGenerated]
		get
		{
			return JOJAPPGCJHE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOJAPPGCJHE__BackingField = value;
		}
	}

	public string MOLMKCBPIAH
	{
		get
		{
			if (FMPNMGPFAAF == null)
			{
				return "";
			}
			return JPKBLHJDOAI.MEKONCAOKFG(FMPNMGPFAAF.PCLNCKJKHCF);
		}
	}

	public KFLIAGEDAPH.DKDIPDDKKCJ FNJJOPCGFGB
	{
		get
		{
			if (FMPNMGPFAAF == null)
			{
				return KFLIAGEDAPH.DKDIPDDKKCJ.Ice;
			}
			return (KFLIAGEDAPH.DKDIPDDKKCJ)FMPNMGPFAAF.IHCHOJFOAAJ;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		AOJLKMGGJCD = IDJOLHPECMD;
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public int HACMGHNIMIE(uint KBDANJBLDEE)
	{
		if (KBDANJBLDEE == 0)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return 0;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		ICJNHHHIECJ = KBDANJBLDEE;
		FMPNMGPFAAF = LKPKEOCIFAI.PJFJFJJAGON.GetDataById(KBDANJBLDEE);
		if (FMPNMGPFAAF == null)
		{
			return 0;
		}
		Sprite sprite = APCFNMEIDEM.AADFCAPJPMN(FMPNMGPFAAF.ANOHIOPMODN);
		GCLAMIDCKEG.sprite = sprite;
		NGEAKPCEBBH(FMDHHEJLPML: false);
		return 1;
	}

	private void HOBJOPKIAIN()
	{
		GGMBBFPLMHH();
		OEJJFBBMOGN.KJKHOEOBEPE(JLDANEKNAAH: true);
		MHNJAKMHHGE.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		ELPBFMPILJM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Making");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MGKMKMGDOFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Fail");
		ELOACBFFLGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Now");
		MHNJAKMHHGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFinish");
		INCHGGOMKDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFail");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
	}

	public void EABCIINFCBH(bool FMDHHEJLPML)
	{
		ELOACBFFLGO.KJKHOEOBEPE(FMDHHEJLPML);
	}

	public void GGMBBFPLMHH()
	{
		NGEAKPCEBBH(FMDHHEJLPML: false);
	}

	public void MHEEICBDOEE()
	{
	}

	public bool MNKHDIHLMBK(KFLIAGEDAPH.DKDIPDDKKCJ KGKPNEBOKHH)
	{
		bool flag = ICJNHHHIECJ == (uint)KGKPNEBOKHH;
		if (!flag)
		{
			EEABEEHBPOE();
			return flag;
		}
		HOBJOPKIAIN();
		return flag;
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
	}

	private void EEABEEHBPOE()
	{
		GGMBBFPLMHH();
		OEJJFBBMOGN.KJKHOEOBEPE(JLDANEKNAAH: true);
		MGKMKMGDOFF.KJKHOEOBEPE(JLDANEKNAAH: true);
		INCHGGOMKDI.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void NGEAKPCEBBH(bool FMDHHEJLPML)
	{
		GBAGCEGMLIF = FMDHHEJLPML;
		OBOEPKHJEBJ.KJKHOEOBEPE(FMDHHEJLPML);
		ELPBFMPILJM.KJKHOEOBEPE(!FMDHHEJLPML);
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: false);
		MGKMKMGDOFF.KJKHOEOBEPE(JLDANEKNAAH: false);
		INCHGGOMKDI.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHNJAKMHHGE.KJKHOEOBEPE(JLDANEKNAAH: false);
		OEJJFBBMOGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		ELOACBFFLGO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public ODBCMLCEBHK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
