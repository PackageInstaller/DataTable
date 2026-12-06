using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NHDJDOOPPFP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<DEPHOBFOHLE> DCCJILOFBDK;

	private OLDEEANKNNL KAPPPNFJGGM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private SuperGridScrollerController INIGIHHLAOL;

	private RectTransform ABDALNLHEPI;

	private RectTransform JHMAABNFFJK;

	private Text LDIMAGLOLCN;

	private ScrollListChild HCHOLFAPAKC;

	private Text KHGHOLHKKCM;

	private Text JDHONFBEKIM;

	private Text ALECGJNLLNK;

	private RectTransform ECCDNIIODOI;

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

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		DEPHOBFOHLE dEPHOBFOHLE = DCCJILOFBDK.get_Item(JFDBEBMJNEE);
		if (dEPHOBFOHLE != null)
		{
			((KDDILNODNOB)FDMMKGKDJHI.DMLAAAJAFLL).PKBKGFGNFBL(dEPHOBFOHLE, JFDBEBMJNEE + 1);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		KAPPPNFJGGM?.MHEEICBDOEE();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void NKBDCNOMNKC()
	{
		JHMAABNFFJK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (Singleton<HNODGCDADKL>.Instance.DDGCOMEIDHJ > 0)
		{
			LDIMAGLOLCN.text = Singleton<HNODGCDADKL>.Instance.DDGCOMEIDHJ.ToString();
			ECCDNIIODOI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		else
		{
			LDIMAGLOLCN.text = "";
			ECCDNIIODOI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		if (KAPPPNFJGGM == null)
		{
			KAPPPNFJGGM = new OLDEEANKNNL(HCHOLFAPAKC.GHHMGPGKEBD());
		}
		KAPPPNFJGGM.HGLGGKOKINM(DOPNDNCHIAB: false);
		KAPPPNFJGGM.PKBKGFGNFBL(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.OJMMBKNFBDC);
		KHGHOLHKKCM.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		JDHONFBEKIM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), Singleton<AccountNetCmdHandler>.Instance.GetLevel());
		if (Singleton<HNODGCDADKL>.Instance.FOBMLJOLBPK != null)
		{
			ALECGJNLLNK.text = Singleton<HNODGCDADKL>.Instance.FOBMLJOLBPK.OOPCDMFNNIE.ToString();
		}
		else
		{
			ALECGJNLLNK.text = "0";
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		CPEDBGDJBEP();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
	}

	public NHDJDOOPPFP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		KDDILNODNOB iMBDBDFDNLH = new KDDILNODNOB(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HOKOHMCNCBB();
	}

	public void HOKOHMCNCBB()
	{
		if (DCCJILOFBDK.Count == 0)
		{
			ABDALNLHEPI.gameObject.SetActive(value: true);
		}
		else
		{
			ABDALNLHEPI.gameObject.SetActive(value: false);
			INIGIHHLAOL.NDHGHLJMJKB = DCCJILOFBDK.Count;
			INIGIHHLAOL.CHMBEHKCGJE(0);
			INIGIHHLAOL.OOBMAFNFHCM();
		}
		NKBDCNOMNKC();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		INIGIHHLAOL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_PlayerInfoList");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		JHMAABNFFJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		HCHOLFAPAKC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PlayerAvatar");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level ");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ECCDNIIODOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty1");
	}

	private void CPEDBGDJBEP()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKKIEBOAPAL).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		DCCJILOFBDK = Singleton<HNODGCDADKL>.Instance.FNLGCOGHDMC();
		INIGIHHLAOL.FNDPOPNPFMI = IMEGMNLEKDE;
		INIGIHHLAOL.PLPAJEHLGFB = IBKHNIKNMJB;
	}
}
