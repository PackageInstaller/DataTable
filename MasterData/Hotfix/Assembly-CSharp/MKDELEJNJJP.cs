using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MKDELEJNJJP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EFNOIKNHAMO
	{
		public CCLIEPEBJPB GCJKPDLBMCJ;

		public uint KBACEGIIKHH;

		public Action JJKNCOLEFOO;

		public CCLIEPEBJPB MIJPIPCHGIE;

		public EFNOIKNHAMO()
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

	[CompilerGenerated]
	private sealed class LLOIHMPOOFP
	{
		public Transform tmpParent;

		public MKDELEJNJJP _003C_003E4__this;

		public LLOIHMPOOFP()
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

		internal void OBPHOOHHPCC()
		{
			_003C_003E4__this.AFHIDLPJKLJ();
		}
	}

	[CompilerGenerated]
	private sealed class EGBODGKCANL
	{
		public int i1;

		public LLOIHMPOOFP CS_0024_003C_003E8__locals1;

		public EGBODGKCANL()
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

		internal void EJJKDPMOOPA()
		{
			CS_0024_003C_003E8__locals1.tmpParent.GetChild(i1 - 1).GetChild(0).gameObject.SetActive(value: true);
			CS_0024_003C_003E8__locals1._003C_003E4__this.KNGEOLAIADA.gameObject.SetActive(value: false);
			CS_0024_003C_003E8__locals1._003C_003E4__this.KNGEOLAIADA.gameObject.SetActive(value: true);
			CS_0024_003C_003E8__locals1._003C_003E4__this.KNGEOLAIADA.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + i1);
			CS_0024_003C_003E8__locals1.tmpParent.GetChild(i1 - 1).GetChild(1).gameObject.SetActive(i1 == CS_0024_003C_003E8__locals1._003C_003E4__this.KBACEGIIKHH + 1);
		}
	}

	public CCLIEPEBJPB GCJKPDLBMCJ;

	public CCLIEPEBJPB MIJPIPCHGIE;

	public bool BLLOBKNJAOD;

	public uint KBACEGIIKHH;

	public float HEAJPELLGFI = 0.3f;

	public float OFEJCELGMLK;

	public AJKNCHEJGEA FLLOELFBMHC;

	public float FJHAHCOKMJH = 0.5f;

	public float JILABBMAFBC = 0.3f;

	public float MOOFDPDDIOB = 1.334f;

	public Transform CAGCENCPJKB;

	public Transform BPGBDFMKHLL;

	private Action JJKNCOLEFOO;

	private EFNOIKNHAMO IDGJLKCJKIE;

	private Animator GMFBBOKKALC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BOAPBPOJHII;

	private Animator KNLOEPNJDIK;

	private Image KNGEOLAIADA;

	private Component KEHGLNKGCKO;

	private Button GDAFPBPJKPG;

	public void AFHIDLPJKLJ()
	{
		if (BLLOBKNJAOD)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn_3");
			GMFBBOKKALC.SetTrigger("FadeIn_3");
		}
		else
		{
			KNLOEPNJDIK.SetTrigger("FadeIn_2");
			GMFBBOKKALC.SetTrigger("FadeIn_2");
		}
		KNLOEPNJDIK.SetTrigger("FadeIn_2");
		GMFBBOKKALC.SetTrigger("FadeIn_2");
		KNGEOLAIADA.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + GCJKPDLBMCJ.ABNCCEFKMDP);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		KBACEGIIKHH = IDGJLKCJKIE.KBACEGIIKHH;
		JJKNCOLEFOO = IDGJLKCJKIE.JJKNCOLEFOO;
		GCJKPDLBMCJ = IDGJLKCJKIE.GCJKPDLBMCJ;
		MIJPIPCHGIE = IDGJLKCJKIE.MIJPIPCHGIE;
		BLLOBKNJAOD = GCJKPDLBMCJ.ABNCCEFKMDP == GCJKPDLBMCJ.JKBFIAPPDKF.GGCEHIGIJMO;
		CAGCENCPJKB = BarrackHelper.JPLAOKPLEJF.JIOEMOJHACM.transform.Find("WeaponPowerUp");
		BPGBDFMKHLL = CAGCENCPJKB.transform.Find("Root/GrpBg/GrpRound");
		Transform transform = CAGCENCPJKB.transform.Find("Root");
		GMFBBOKKALC = transform.gameObject.GetComponent<Animator>();
		KNKOIAHKCCE();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		HGPHAOJIIHC();
	}

	public void OALOOCBDELC()
	{
		Transform bPGBDFMKHLL = BPGBDFMKHLL;
		for (int i = 0; i < bPGBDFMKHLL.childCount - 1; i++)
		{
			bPGBDFMKHLL.GetChild(i).GetChild(1).gameObject.SetActive(value: false);
		}
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BOAPBPOJHII = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weapon");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Bg");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		KNKOIAHKCCE();
	}

	private void KNKOIAHKCCE()
	{
	}

	private void CIJBFOCLGNG(bool HAGLNLAFGNA)
	{
		if (HAGLNLAFGNA)
		{
			Singleton<KELJMBAIJAC>.Instance.DCLGKLNOIBF(MOOFDPDDIOB, FJHAHCOKMJH);
		}
		else
		{
			Singleton<KELJMBAIJAC>.Instance.DCLGKLNOIBF(1f, JILABBMAFBC);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HGPHAOJIIHC();
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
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

	public void BLDMJEAOMHE()
	{
		LLOIHMPOOFP CS_0024_003C_003E8__locals17 = new LLOIHMPOOFP();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.tmpParent = BPGBDFMKHLL;
		Sequence s = DOTween.Sequence();
		float num = CPCHHGOFGPK.CPEEOCNICLP(KNLOEPNJDIK, "FadeIn_1");
		float num2 = CPCHHGOFGPK.CPEEOCNICLP(KNLOEPNJDIK, "FadeIn_2");
		if (BLLOBKNJAOD)
		{
			num2 = CPCHHGOFGPK.CPEEOCNICLP(KNLOEPNJDIK, "FadeIn_3");
		}
		OFEJCELGMLK = num + num2;
		s.AppendInterval(num);
		for (int i = (int)(KBACEGIIKHH + 1); i <= GCJKPDLBMCJ.ABNCCEFKMDP; i++)
		{
			EGBODGKCANL CS_0024_003C_003E8__locals16 = new EGBODGKCANL();
			CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals17;
			s.AppendInterval(HEAJPELLGFI);
			CS_0024_003C_003E8__locals16.i1 = i;
			s.AppendCallback(() =>
			{
				CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1.tmpParent.GetChild(CS_0024_003C_003E8__locals16.i1 - 1).GetChild(0).gameObject.SetActive(value: true);
				CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1._003C_003E4__this.KNGEOLAIADA.gameObject.SetActive(value: false);
				CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1._003C_003E4__this.KNGEOLAIADA.gameObject.SetActive(value: true);
				CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1._003C_003E4__this.KNGEOLAIADA.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + CS_0024_003C_003E8__locals16.i1);
				CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1.tmpParent.GetChild(CS_0024_003C_003E8__locals16.i1 - 1).GetChild(1).gameObject.SetActive(CS_0024_003C_003E8__locals16.i1 == CS_0024_003C_003E8__locals16.CS_0024_003C_003E8__locals1._003C_003E4__this.KBACEGIIKHH + 1);
			});
			OFEJCELGMLK += HEAJPELLGFI;
		}
		s.AppendCallback(() =>
		{
			CS_0024_003C_003E8__locals17._003C_003E4__this.AFHIDLPJKLJ();
		});
	}

	public void BKLNOBHICGJ()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(GDAFPBPJKPG, JLDANEKNAAH: true);
		GDAFPBPJKPG.ABKMCKCGHPF(FGHBFHIIBJK);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		JJKNCOLEFOO?.Invoke();
		CAGCENCPJKB.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void MODICEEOPPK()
	{
		HNPDKPBBNJF.EJIOKCJNFOL(GDAFPBPJKPG, JLDANEKNAAH: false);
		GDAFPBPJKPG.ABKMCKCGHPF(() =>
		{
		});
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		HGPHAOJIIHC();
	}

	public MKDELEJNJJP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		IDGJLKCJKIE = (EFNOIKNHAMO)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		FLLOELFBMHC?.OFCHJEBIIKP();
		FLLOELFBMHC = null;
		MODICEEOPPK();
	}

	[CompilerGenerated]
	private void GNMMFCJKIAP(object FMDHHEJLPML)
	{
		BKLNOBHICGJ();
	}

	public void HGPHAOJIIHC()
	{
		CAGCENCPJKB.KJKHOEOBEPE(JLDANEKNAAH: true);
		OALOOCBDELC();
		BOAPBPOJHII.text = GCJKPDLBMCJ.MOLMKCBPIAH;
		KNGEOLAIADA.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + KBACEGIIKHH);
		Transform transform = BPGBDFMKHLL.transform;
		for (int i = 0; i < GCJKPDLBMCJ.JKBFIAPPDKF.GGCEHIGIJMO; i++)
		{
			transform.GetChild(i).gameObject.transform.GetChild(0).gameObject.SetActive(i < KBACEGIIKHH);
		}
		BLDMJEAOMHE();
		HNPDKPBBNJF.EJIOKCJNFOL(GDAFPBPJKPG, JLDANEKNAAH: false);
		FLLOELFBMHC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(OFEJCELGMLK, (object FMDHHEJLPML) =>
		{
			BKLNOBHICGJ();
		});
		CIJBFOCLGNG(HAGLNLAFGNA: true);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		HGPHAOJIIHC();
	}

	public void FGHBFHIIBJK()
	{
		CIJBFOCLGNG(HAGLNLAFGNA: false);
		KNLOEPNJDIK.SetTrigger("FadeOut");
		GMFBBOKKALC.SetTrigger("FadeOut");
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponPowerUpDialogV3);
	}
}
