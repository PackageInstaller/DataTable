using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KAEGFPAGOKO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CHDLHMEOPPP
	{
		public KAEGFPAGOKO _003C_003E4__this;

		public LIFBIGEGPHL luckData;

		internal void FDHIBPOGJDI(object o)
		{
			_003C_003E4__this.IIDIMADGEBH.get_Item(0).PKBKGFGNFBL((int)luckData.CHAMBAIFJGK, HPACDJGFHPC: true);
			JPEAOPCAEDK.EBPLGDHFGAM($"骰子数是{luckData.CHAMBAIFJGK}, 翻倍后的分数为{_003C_003E4__this.NMFNCAJDPAA.EBKOMKJLDGG}");
		}

		public CHDLHMEOPPP()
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

	public MLOBFBNHHHG NMFNCAJDPAA;

	private float JHAPPEPODDK;

	private bool KLBIPBKEJBD;

	private int NEGAEADCBMM;

	private int HNICJNKDOLC;

	private List<EIBCDFJLLJM> IIDIMADGEBH = new List<EIBCDFJLLJM>();

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text ALECGJNLLNK;

	private Button BJKJFNBDFGP;

	private Button AHPKDCHMMLK;

	private ScrollListChild KGMLMKFNPCJ;

	private ScrollListChild FGAPGLDIIPK;

	private Animator KNLOEPNJDIK;

	private void BLNADMDHGNK()
	{
		BJKJFNBDFGP.KJKHOEOBEPE(JLDANEKNAAH: true);
		AHPKDCHMMLK.KJKHOEOBEPE(JLDANEKNAAH: false);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
		ALECGJNLLNK.text = NMFNCAJDPAA.EBKOMKJLDGG.ToString();
		IIDIMADGEBH.Clear();
		IIDIMADGEBH.Add(new EIBCDFJLLJM(KGMLMKFNPCJ.GHHMGPGKEBD()));
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (EIBCDFJLLJM item in IIDIMADGEBH)
		{
			item.MHEEICBDOEE();
		}
		IIDIMADGEBH.Clear();
	}

	[CompilerGenerated]
	private void IBGEOFJLKMM(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourRewardDialog, NMFNCAJDPAA);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		BKLNOBHICGJ();
		JHAPPEPODDK = 0f;
		KLBIPBKEJBD = true;
		BLNADMDHGNK();
		GEGNFCGCBPP();
	}

	private void BKLNOBHICGJ()
	{
		BJKJFNBDFGP.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BJKJFNBDFGP.KJKHOEOBEPE(JLDANEKNAAH: false);
			AHPKDCHMMLK.KJKHOEOBEPE(JLDANEKNAAH: true);
			OBICEGIJPHB();
		});
		AHPKDCHMMLK.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			OBBAHOMKLNP();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourRewardDialog, NMFNCAJDPAA);
		});
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!KLBIPBKEJBD)
		{
			JHAPPEPODDK += Time.deltaTime;
			if (JHAPPEPODDK > 0.05f)
			{
				NEGAEADCBMM = BPEABJHNNOE.KBFGBBJPFCI(0, Singleton<HNODGCDADKL>.Instance.MFKLJNGMLPK, NEGAEADCBMM);
				IIDIMADGEBH.get_Item(0).PKBKGFGNFBL(NEGAEADCBMM, HPACDJGFHPC: false);
				JHAPPEPODDK = 0f;
			}
		}
	}

	public KAEGFPAGOKO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NMFNCAJDPAA = BLBAOLKJKLI.CEGOMBCLFEM as MLOBFBNHHHG;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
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
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		BJKJFNBDFGP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStop");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		KGMLMKFNPCJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpNum1");
		FGAPGLDIIPK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpNum2");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void OBICEGIJPHB()
	{
		CHDLHMEOPPP CS_0024_003C_003E8__locals7 = new CHDLHMEOPPP();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.luckData = LKPKEOCIFAI.JFIIIDMMJMD.GetDataById(NMFNCAJDPAA.GECBCHCAKNC);
		NMFNCAJDPAA.EBKOMKJLDGG *= (int)CS_0024_003C_003E8__locals7.luckData.CHAMBAIFJGK;
		NMFNCAJDPAA.EBCPIOGLCMP = 4;
		NMFNCAJDPAA.GECBCHCAKNC = 0u;
		KLBIPBKEJBD = true;
		JMNKAHAFJKC(0.05f, (object o) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.IIDIMADGEBH.get_Item(0).PKBKGFGNFBL((int)CS_0024_003C_003E8__locals7.luckData.CHAMBAIFJGK, HPACDJGFHPC: true);
			JPEAOPCAEDK.EBPLGDHFGAM($"骰子数是{CS_0024_003C_003E8__locals7.luckData.CHAMBAIFJGK}, 翻倍后的分数为{CS_0024_003C_003E8__locals7._003C_003E4__this.NMFNCAJDPAA.EBKOMKJLDGG}");
		});
	}

	[CompilerGenerated]
	private void MKHMIADOCKE(GameObject PJIBLJBPEAO)
	{
		BJKJFNBDFGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		AHPKDCHMMLK.KJKHOEOBEPE(JLDANEKNAAH: true);
		OBICEGIJPHB();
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

	private void GEGNFCGCBPP()
	{
		KLBIPBKEJBD = false;
	}
}
