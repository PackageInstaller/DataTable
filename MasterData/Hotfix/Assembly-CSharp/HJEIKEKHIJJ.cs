using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HJEIKEKHIJJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public MLOBFBNHHHG NMFNCAJDPAA;

	private Dictionary<uint, int> OJHODPDLBKN = new Dictionary<uint, int>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private RectTransform MHFGLPEKMKP;

	private RectTransform FOIAPLCIFOA;

	private Text PGNJGOFEKHH;

	private RectTransform BPAABAGIIAH;

	private Text CACFOENHGOB;

	private RectTransform DJEKNLLLAAJ;

	private Image GCLAMIDCKEG;

	private Text MDPHBEDHNFI;

	private Text BALPIFAECBK;

	private RectTransform KDFOIIFBOEB;

	private Text HFNPHAELKID;

	private Text HKBFFCPCLEB;

	private Image EPKOJGCOCJN;

	private Text ALECGJNLLNK;

	private RectTransform FOCFJHAFIMD;

	private Image FFJKENICFLD;

	private Image KAJEHEONJGJ;

	private RectTransform EHFLHKDBHDD;

	private Image HFOGFBKLOBK;

	private Text BNOBOHHKJDK;

	private RectTransform FLPKHBEKEOA;

	protected override void EHGDEJNJBGA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: starg 157 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void EILJDPCONPA()
	{
	}

	private void FLLNFLHPKIJ()
	{
		MHFGLPEKMKP.KJKHOEOBEPE(JLDANEKNAAH: true);
		FOIAPLCIFOA.KJKHOEOBEPE(JLDANEKNAAH: false);
		BPAABAGIIAH.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (NMFNCAJDPAA != null && NMFNCAJDPAA.EBKOMKJLDGG > 0)
		{
			BPAABAGIIAH.KJKHOEOBEPE(JLDANEKNAAH: true);
			KAJEHEONJGJ.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
			CACFOENHGOB.text = NMFNCAJDPAA.EBKOMKJLDGG.ToString();
		}
	}

	[CompilerGenerated]
	private void DNGDMHHCGPD(GameObject PJIBLJBPEAO)
	{
		_ = NMFNCAJDPAA.EBCPIOGLCMP;
		_ = 3;
		OBBAHOMKLNP();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void NILEKBPHIKK()
	{
		KDFOIIFBOEB.KJKHOEOBEPE(JLDANEKNAAH: true);
		CGDHPKGCMEG dataById = LKPKEOCIFAI.CJEBKEMLJOF.GetDataById(NMFNCAJDPAA.JHNIONLDMFA);
		NKAKBHCEGCP dataById2 = LKPKEOCIFAI.LFGLOPKKMHP.GetDataById(dataById.LLHOLOLDGHL);
		if (dataById2 != null)
		{
			OJHODPDLBKN.Clear();
			foreach (uint item in dataById2.BJHIGAPDGBP)
			{
				LHPIMKLPKNJ dataById3 = LKPKEOCIFAI.FHKCEKIGFAO.GetDataById(item);
				OJHODPDLBKN.Add(item, (int)dataById3.HKBKMKOIBMD);
			}
		}
		uint num = BPEABJHNNOE.OLHNGIBBFEO(OJHODPDLBKN);
		LHPIMKLPKNJ dataById4 = LKPKEOCIFAI.FHKCEKIGFAO.GetDataById(num);
		HKBFFCPCLEB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById4.EFAOABPGIJN);
		FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (NMFNCAJDPAA.EBKOMKJLDGG > 0)
		{
			EPKOJGCOCJN.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
			ALECGJNLLNK.text = NMFNCAJDPAA.EBKOMKJLDGG.ToString();
			HFNPHAELKID.text = HOMJKCMHFCE.OEFJKLGKDEC(410150);
		}
		else
		{
			FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void BKLNOBHICGJ()
	{
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			_ = NMFNCAJDPAA.EBCPIOGLCMP;
			_ = 3;
			OBBAHOMKLNP();
		});
		JMNKAHAFJKC(1f, (object BPHHALPPCME) =>
		{
			GDAFPBPJKPG.interactable = true;
			FLPKHBEKEOA.KJKHOEOBEPE(JLDANEKNAAH: true);
		});
		JMNKAHAFJKC(5f, (object BPHHALPPCME) =>
		{
			GDAFPBPJKPG.onClick.Invoke();
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MHFGLPEKMKP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ComReward");
		FOIAPLCIFOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward1");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		BPAABAGIIAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward2");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		DJEKNLLLAAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CardReward");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		KDFOIIFBOEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ScoreReward");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		EPKOJGCOCJN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon2");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward");
		FFJKENICFLD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_Gold");
		KAJEHEONJGJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_Score");
		EHFLHKDBHDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LuckyRandomReward");
		HFOGFBKLOBK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_Lucky");
		BNOBOHHKJDK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_Lucky");
		FLPKHBEKEOA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextNext");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JPEAOPCAEDK.EBPLGDHFGAM($"LuckId={NMFNCAJDPAA.GECBCHCAKNC}");
		if (NMFNCAJDPAA.GECBCHCAKNC != 0)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourLuckyRandomDialog, NMFNCAJDPAA);
		}
		else if (NMFNCAJDPAA != null && NMFNCAJDPAA.LBMGENDDBAI != null)
		{
			NMFNCAJDPAA.LBMGENDDBAI.OIGDDKFNLFK();
		}
	}

	private void NEACOBHCGMM()
	{
		EHFLHKDBHDD.KJKHOEOBEPE(JLDANEKNAAH: true);
		HFOGFBKLOBK.sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
		BNOBOHHKJDK.text = NMFNCAJDPAA.EBKOMKJLDGG.ToString();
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

	[CompilerGenerated]
	private void FIJGMPNDHKA(object BPHHALPPCME)
	{
		GDAFPBPJKPG.interactable = true;
		FLPKHBEKEOA.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		NMFNCAJDPAA = null;
	}

	[CompilerGenerated]
	private void FPDFDIGOOFK(object BPHHALPPCME)
	{
		GDAFPBPJKPG.onClick.Invoke();
	}

	public HJEIKEKHIJJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NMFNCAJDPAA = BLBAOLKJKLI.CEGOMBCLFEM as MLOBFBNHHHG;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		BKLNOBHICGJ();
		BLNADMDHGNK();
	}

	private void BLNADMDHGNK()
	{
		GDAFPBPJKPG.interactable = false;
		FLPKHBEKEOA.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHFGLPEKMKP.KJKHOEOBEPE(JLDANEKNAAH: false);
		DJEKNLLLAAJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		KDFOIIFBOEB.KJKHOEOBEPE(JLDANEKNAAH: false);
		EHFLHKDBHDD.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (NMFNCAJDPAA.EBCPIOGLCMP)
		{
		case 1:
			FLLNFLHPKIJ();
			break;
		case 2:
			EILJDPCONPA();
			break;
		case 3:
			NILEKBPHIKK();
			break;
		case 4:
			NEACOBHCGMM();
			break;
		}
	}
}
