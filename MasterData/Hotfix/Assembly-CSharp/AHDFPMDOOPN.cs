using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AHDFPMDOOPN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint PJKJJMPGAJL;

	private Action LCFOKDFLPPJ;

	private GameObject OMKGJJDOJKM;

	private GameObject BLGOHOFGELL;

	private Button HAPHBIGIMBG;

	private GFButton INADDIKEGLM;

	private Text IFGBBALIPOJ;

	private Image AFHJMEJDGOA;

	private RectTransform GPIEPMLFKAI;

	private GFButton LCDNKKKLHAA;

	private GFButton FGGHLNEHCHH;

	private RectTransform FPKBBHPOEKB;

	private RectTransform OPAKNOAFOML;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private LuaBindingNew EBPOFLJGDIC;

	private Image LAPLMAKOKHJ;

	private Text DCLHIBHKHKB;

	private Image GCLAMIDCKEG;

	private Text POLLHGLNHMB;

	private Image JACADCHOLAN;

	private RectTransform DDKJEHBNIIB;

	private Image GBPKIOJKBPO;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public AHDFPMDOOPN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		KOCGKBGPAJM kOCGKBGPAJM = BLBAOLKJKLI.CEGOMBCLFEM as KOCGKBGPAJM;
		PJKJJMPGAJL = kOCGKBGPAJM.HFECNFHCGGM;
		LCFOKDFLPPJ = kOCGKBGPAJM.EKNGGLBKLLF;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NBHIPDNOGND();
		BECGLGNGOJH();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPNAMLNEDMJ) =>
		{
			LMMIFLJBNFP();
		});
	}

	private void NBHIPDNOGND()
	{
		OMKGJJDOJKM = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("Gashapon/GashaponSkipPanelV2.prefab", MOAEJIFDJCF: false);
		BLGOHOFGELL = UnityEngine.Object.Instantiate(OMKGJJDOJKM);
		BLGOHOFGELL.transform.SetParent(DDKJEHBNIIB.transform, worldPositionStays: false);
		LuaBindingNew component = BLGOHOFGELL.GetComponent<LuaBindingNew>();
		HAPHBIGIMBG = component.GMBACJEEACH<Button>("mBtn_BgSkip");
		INADDIKEGLM = component.GMBACJEEACH<GFButton>("mBtn_IconSkip");
		IFGBBALIPOJ = component.GMBACJEEACH<Text>("mText_Skip");
		AFHJMEJDGOA = component.GMBACJEEACH<Image>("mImage_Skip");
		GPIEPMLFKAI = component.GMBACJEEACH<RectTransform>("mTrans_NextTips");
		LCDNKKKLHAA = component.GMBACJEEACH<GFButton>("mBtn_NormalSkip");
		FGGHLNEHCHH = component.GMBACJEEACH<GFButton>("mBtn_AllSkip");
		FPKBBHPOEKB = component.GMBACJEEACH<RectTransform>("mTrans_TouchPad");
		OPAKNOAFOML = component.GMBACJEEACH<RectTransform>("mTrans_Drag");
		INADDIKEGLM.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		LCDNKKKLHAA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		FGGHLNEHCHH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HNPDKPBBNJF.EJIOKCJNFOL(GPIEPMLFKAI, JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(HAPHBIGIMBG).onClick = KDNCKMFEGJL;
		MHCKECCEIAH.DCCGIKDBLPO(LCDNKKKLHAA).onClick = KDNCKMFEGJL;
	}

	private void KDNCKMFEGJL(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private string FJHHNKCFJNH(int LLHOLOLDGHL)
	{
		string text = "";
		return LLHOLOLDGHL switch
		{
			3 => "SkinGashapon/Img_SkinGashaponWeaponDisplay_Bg3", 
			4 => "SkinGashapon/Img_SkinGashaponWeaponDisplay_Bg2", 
			5 => "SkinGashapon/Img_SkinGashaponWeaponDisplay_Bg1", 
			_ => "SkinGashapon/Img_SkinGashaponWeaponDisplay_Bg3", 
		};
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OMKGJJDOJKM);
		DAJCDMAMFBD?.OFCHJEBIIKP();
		LCFOKDFLPPJ?.Invoke();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LAPLMAKOKHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weapon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
	}

	private void BECGLGNGOJH()
	{
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(PJKJJMPGAJL);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(oIJFLKHENML.MOLMKCBPIAH);
		if ((long)oIJFLKHENML.NLCEOGLCJCH == 60)
		{
			LAPLMAKOKHJ.sprite = APCFNMEIDEM.OMHIIHAEJCI(oIJFLKHENML.GPCAEFFCAME);
			MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]);
			CAAHGJBFEFC dataById2 = LKPKEOCIFAI.BDFGLDMDAMM.GetDataById(dataById.KGLNODDBMAF);
			POLLHGLNHMB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.MOLMKCBPIAH);
			JACADCHOLAN.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL, JACADCHOLAN.color.a);
			GBPKIOJKBPO.sprite = APCFNMEIDEM.ELMBHNGLMGJ(FJHHNKCFJNH(dataById.LLHOLOLDGHL));
		}
		else if ((long)oIJFLKHENML.NLCEOGLCJCH == 61)
		{
			LAPLMAKOKHJ.sprite = APCFNMEIDEM.LEBANBDENFK(oIJFLKHENML.GPCAEFFCAME);
			IPLKCKKPEBM dataById3 = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(oIJFLKHENML.FJOHFBDLKDH[0]);
			CAAHGJBFEFC dataById4 = LKPKEOCIFAI.BDFGLDMDAMM.GetDataById(dataById3.KGLNODDBMAF);
			string text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.PDEIPPJCCJH.GetDataById(dataById3.NLCEOGLCJCH).MOLMKCBPIAH);
			POLLHGLNHMB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById4.MOLMKCBPIAH) + "/" + text;
			JACADCHOLAN.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById3.LLHOLOLDGHL, JACADCHOLAN.color.a);
			GBPKIOJKBPO.sprite = APCFNMEIDEM.ELMBHNGLMGJ(FJHHNKCFJNH(dataById3.LLHOLOLDGHL));
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LMMIFLJBNFP()
	{
		DAJCDMAMFBD?.OFCHJEBIIKP();
		LCDNKKKLHAA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
	}

	[CompilerGenerated]
	private void BKIPOLHLCDC(object BPNAMLNEDMJ)
	{
		LMMIFLJBNFP();
	}
}
