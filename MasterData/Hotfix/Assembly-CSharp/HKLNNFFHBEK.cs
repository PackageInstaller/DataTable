using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HKLNNFFHBEK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NHPNJIKAFEC
	{
		public HEPFKLCBIDB PPGDKONNEKJ;

		public PlayableDirector EPMGGJIIBHF;

		public NHPNJIKAFEC(HEPFKLCBIDB NKLOIHCAJOG, PlayableDirector DGHDEHALJAN)
		{
			PPGDKONNEKJ = NKLOIHCAJOG;
			EPMGGJIIBHF = DGHDEHALJAN;
		}
	}

	private const uint PELECPJKOOJ = 3u;

	private HEPFKLCBIDB NKLOIHCAJOG;

	private PlayableDirector DGHDEHALJAN;

	private bool LDIKKALICGJ;

	private bool CJOHABOLGAK;

	private float OFEPFEHDKKH;

	private float PIIOCAFDFFB;

	private float HBHICGJFDKD;

	private float CBIBAPCODKE;

	private float LGKLLEFPPBJ;

	private OMHEHMMHMMG FCFNNCIBGLB;

	private float DLECEMOHFIA;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private DGDNEIHMMGG EMPIAJAHPEG;

	private DGDNEIHMMGG ACNNHDHCLOF;

	private DGDNEIHMMGG EKDAKLGAPED;

	private DGDNEIHMMGG CDCDEGMBNLL;

	private Dictionary<uint, DGDNEIHMMGG> JHKKGLEMLDB = new Dictionary<uint, DGDNEIHMMGG>();

	private float OIDMEFJINOF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IHHIGOHLNNK;

	private RectTransform ONPIFFJLFIF;

	private Animator LPNGKIJNLGC;

	private RectTransform HKFIKKCGKOI;

	private RectTransform JJCPAGNHANB;

	private RectTransform KCIEFJFDMFI;

	private RectTransform JONIILOMEIF;

	private RectTransform NGJJFAAJFAD;

	private RectTransform ICAJKIILJDL;

	private RectTransform DMJCCIDEPAN;

	private RectTransform GFBONDOPCBL;

	[CompilerGenerated]
	private void PCOHGLIGNAD()
	{
		ANCIPDHCDLJ(0.1f);
	}

	private void GFEPPIKJDKO(Vector2 IMBDBDFDNLH)
	{
		DLECEMOHFIA = IMBDBDFDNLH.x;
		if (DLECEMOHFIA < 0f)
		{
			DLECEMOHFIA = 0f;
		}
	}

	private void IEDFHKMJNFH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (CJOHABOLGAK)
		{
			CJOHABOLGAK = false;
			Singleton<KCKFAOPPOGK>.Instance.ACBMPDLGHJG();
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= AGPKECKIGAN;
		}
		if (FCFNNCIBGLB != null)
		{
			FCFNNCIBGLB.FKBEHNIDJED();
			FCFNNCIBGLB = null;
		}
		ANCIPDHCDLJ(0.5f);
		OBBAHOMKLNP();
	}

	private void NANDPGMKLPL()
	{
		List<UICommonContainer> list = new List<UICommonContainer>
		{
			HKFIKKCGKOI.GetComponent<UICommonContainer>(),
			JJCPAGNHANB.GetComponent<UICommonContainer>(),
			KCIEFJFDMFI.GetComponent<UICommonContainer>()
		};
		for (uint num = 0u; num < 3 && num < list.Count; num++)
		{
			DGDNEIHMMGG value = new DGDNEIHMMGG(list.get_Item((int)num)?.HFMJBAMEBMN().transform, JONIILOMEIF);
			JHKKGLEMLDB.Add(num + 1, value);
		}
	}

	protected virtual void AGPKECKIGAN(Vector2 IGMLPMEPABC, Vector2 MKEMAJFGGCH)
	{
		if (NKLOIHCAJOG == null)
		{
			NKLOIHCAJOG = Singleton<FBMILMFLJFI>.Instance.HPGFOLDMPGP();
		}
		else if (CJOHABOLGAK)
		{
			float num = Mathf.Max(0f, OFEPFEHDKKH);
			float b = ((OIDMEFJINOF >= 0.5f) ? (OFEPFEHDKKH + 1.8f * MKEMAJFGGCH.x) : (OFEPFEHDKKH + 1.5f * MKEMAJFGGCH.x));
			OFEPFEHDKKH = Mathf.Max(0f, b);
			float num2 = OFEPFEHDKKH / ((float)Screen.width * 0.5f);
			OIDMEFJINOF = Mathf.Min(1f, Mathf.Max(0f, num2));
			HPLIEFFMIKK(OIDMEFJINOF);
			if (num2 > 0f && num == 0f)
			{
				ILINEMMHFGM(JLDANEKNAAH: false);
			}
			else if (num2 == 0f && num > 0f)
			{
				ILINEMMHFGM(JLDANEKNAAH: true);
			}
		}
	}

	private void DAPFKBLMDNL(bool NJHOOKGFIDN)
	{
		if (NKLOIHCAJOG == null)
		{
			NKLOIHCAJOG = Singleton<FBMILMFLJFI>.Instance.HPGFOLDMPGP();
		}
		else if (NJHOOKGFIDN || !(OIDMEFJINOF <= 0f))
		{
			float num = (NJHOOKGFIDN ? DLECEMOHFIA : (-2.5f));
			Mathf.Max(0f, OFEPFEHDKKH);
			float num2 = Mathf.Clamp(0.5f / OIDMEFJINOF, 0.8f, 1.8f);
			float b = OFEPFEHDKKH + num2 * num;
			OFEPFEHDKKH = Mathf.Max(0f, b);
			float b2 = OFEPFEHDKKH / 100f;
			OIDMEFJINOF = Mathf.Min(1f, Mathf.Max(0f, b2));
			HPLIEFFMIKK(OIDMEFJINOF);
		}
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1972u, IEDFHKMJNFH);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		NHPNJIKAFEC nHPNJIKAFEC = MMCIMBBDCPD.CEGOMBCLFEM as NHPNJIKAFEC;
		NKLOIHCAJOG = nHPNJIKAFEC.PPGDKONNEKJ;
		DGHDEHALJAN = nHPNJIKAFEC.EPMGGJIIBHF;
		CABFAEFNFJI();
		PEFEECLIDJG();
	}

	public HKLNNFFHBEK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		NGHOELNANMG = true;
	}

	private void HPLIEFFMIKK(float DJPPKONDHIP)
	{
		int num = (int)(DJPPKONDHIP * 100f);
		IHHIGOHLNNK.text = num + "%";
		NGJJFAAJFAD.GMMMGABAGOC(DJPPKONDHIP);
		NKLOIHCAJOG.EHHMHAEIKBK(DJPPKONDHIP);
		ONPIFFJLFIF.anchoredPosition3D = new Vector3(HBHICGJFDKD + DJPPKONDHIP * PIIOCAFDFFB, CBIBAPCODKE, LGKLLEFPPBJ);
		float num2 = DJPPKONDHIP * (float)(JHKKGLEMLDB.Count + 1);
		foreach (KeyValuePair<uint, DGDNEIHMMGG> item in JHKKGLEMLDB)
		{
			if (num2 >= (float)item.Key)
			{
				item.Value.ALOCOANBFMA(LHAKAMMMCHM: true, () =>
				{
					ANCIPDHCDLJ(0.1f);
				});
			}
			else
			{
				item.Value.ALOCOANBFMA(LHAKAMMMCHM: false);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (CJOHABOLGAK)
		{
			CJOHABOLGAK = false;
			Singleton<KCKFAOPPOGK>.Instance.ACBMPDLGHJG();
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= AGPKECKIGAN;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1972u, IEDFHKMJNFH);
		foreach (KeyValuePair<uint, DGDNEIHMMGG> item in JHKKGLEMLDB)
		{
			item.Value.MHEEICBDOEE();
		}
		JHKKGLEMLDB.Clear();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DMJCCIDEPAN.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		IHHIGOHLNNK.text = "0%";
		OFEPFEHDKKH = 0f;
		PIIOCAFDFFB = GFBONDOPCBL.rect.width;
		HBHICGJFDKD = ONPIFFJLFIF.anchoredPosition3D.x;
		CBIBAPCODKE = ONPIFFJLFIF.anchoredPosition3D.y;
		LGKLLEFPPBJ = ONPIFFJLFIF.anchoredPosition3D.z;
		CJOHABOLGAK = true;
		NGJJFAAJFAD.GMMMGABAGOC(0f);
		Singleton<KCKFAOPPOGK>.Instance.DEMGDPBGADO();
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC += AGPKECKIGAN;
		NANDPGMKLPL();
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			if (FCFNNCIBGLB == null)
			{
				FCFNNCIBGLB = new OMHEHMMHMMG();
				FCFNNCIBGLB.HENPIBMDFCH = GFEPPIKJDKO;
				FCFNNCIBGLB.JHPBPHNNDNB();
			}
			ILINEMMHFGM(JLDANEKNAAH: false);
		}
	}

	private void ANCIPDHCDLJ(float LMPKNNDBFFF)
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			NDLPBGGFIIO.FKBBNOHOONI();
		}
		NDLPBGGFIIO.IDDLDMCCBCJ(0.5f, 2f);
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(LMPKNNDBFFF, (object o) =>
		{
			_ = 3;
			/*Error near IL_0002: Unknown opcode: 0xEB*/;
		});
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (FCFNNCIBGLB != null)
		{
			if (FCFNNCIBGLB.DCAGKJFINKG())
			{
				DAPFKBLMDNL(NJHOOKGFIDN: true);
			}
			else
			{
				DAPFKBLMDNL(NJHOOKGFIDN: false);
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void ILINEMMHFGM(bool JLDANEKNAAH)
	{
		ICAJKIILJDL.gameObject.KLCJCELOAKB(JLDANEKNAAH);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IHHIGOHLNNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PercentNum");
		ONPIFFJLFIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDotLight");
		LPNGKIJNLGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DragHandItem");
		HKFIKKCGKOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBone1");
		JJCPAGNHANB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBone2");
		KCIEFJFDMFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBone3");
		JONIILOMEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBone4");
		NGJJFAAJFAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBar");
		ICAJKIILJDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DragHandItem");
		DMJCCIDEPAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTip");
		GFBONDOPCBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBar");
	}
}
