using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GDCHIDDDNNN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint GEEPPLKKIGB;

	private uint GFDNPJDBLFP;

	private DJINAHNHCPP EOPEECGPBJI;

	private List<uint> HNJCCLCCKDL;

	private List<IFLPGKOLNIP> GIGFCMDHEIJ = new List<IFLPGKOLNIP>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAOKJFNMCKA;

	private Text OMEABNGAPNJ;

	private Text BDLDDBOMOHF;

	private Text AEAEMNGPIFA;

	private Text JLANDIPLNBF;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform JKGFPEAMHJH;

	private Text KBOMLNAKKAE;

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAOKJFNMCKA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text1");
		OMEABNGAPNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text2");
		BDLDDBOMOHF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text3");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JKGFPEAMHJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public GDCHIDDDNNN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FALCDMCOLAO()
	{
		foreach (IFLPGKOLNIP item in GIGFCMDHEIJ)
		{
			item.MHEEICBDOEE();
		}
		GIGFCMDHEIJ.Clear();
		base.FALCDMCOLAO();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			GFDNPJDBLFP = Convert.ToUInt32(MMCIMBBDCPD.CEGOMBCLFEM);
		}
		CABFAEFNFJI();
		EAIELJDFLDI();
		if (GFDNPJDBLFP == 0)
		{
			return;
		}
		GEEPPLKKIGB = LKPKEOCIFAI.OBAGNMAMIMJ.GetDataById(GFDNPJDBLFP).GDNKIFLCOPK;
		if (!HOMJKCMHFCE.LCKCNCHCODK(GEEPPLKKIGB, HOMJKCMHFCE.AMIMOHLAOML.AchievementChallenge))
		{
			return;
		}
		EOPEECGPBJI = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(GEEPPLKKIGB);
		KBOMLNAKKAE.text = EOPEECGPBJI.MOLMKCBPIAH.EFBNCCHMFCE;
		JLANDIPLNBF.text = EOPEECGPBJI.LFGKLDPELDJ.EFBNCCHMFCE;
		bool flag = Singleton<MGBNOPPFPEK>.Instance.NKAOGMDPPCM(GEEPPLKKIGB);
		JKGFPEAMHJH.gameObject.KLCJCELOAKB(flag);
		if (HNJCCLCCKDL == null)
		{
			HNJCCLCCKDL = new List<uint>();
		}
		HNJCCLCCKDL.Clear();
		int num = Singleton<MGBNOPPFPEK>.Instance.HLMEBIOGOFD(GEEPPLKKIGB, HNJCCLCCKDL);
		if (num == 0)
		{
			AEAEMNGPIFA.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			return;
		}
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			uint num3 = HNJCCLCCKDL.get_Item(i);
			if (LKPKEOCIFAI.OBAGNMAMIMJ.GetDataById(num3) != null)
			{
				DJINAHNHCPP dataById = LKPKEOCIFAI.MKAGOOMJMOA.GetDataById(num3);
				if (i >= GIGFCMDHEIJ.Count)
				{
					IFLPGKOLNIP item = new IFLPGKOLNIP(FAALMOIFKAC.GHHMGPGKEBD());
					GIGFCMDHEIJ.Add(item);
				}
				IFLPGKOLNIP iFLPGKOLNIP = GIGFCMDHEIJ.get_Item(i);
				iFLPGKOLNIP.PKBKGFGNFBL(dataById, i + 1);
				if (iFLPGKOLNIP.EDLALKJILIH)
				{
					num2++;
				}
			}
		}
		if (flag)
		{
			AEAEMNGPIFA.text = Singleton<MGBNOPPFPEK>.Instance.CMGFILEPHLK(GEEPPLKKIGB);
		}
		else
		{
			AEAEMNGPIFA.text = string.Format($"{num2}/{HNJCCLCCKDL.Count}");
		}
	}
}
