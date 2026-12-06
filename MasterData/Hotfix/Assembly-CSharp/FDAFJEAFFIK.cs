using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FDAFJEAFFIK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NIEAPBIJIMH
	{
		public uint EICKOKPLAJM;

		public bool KLIFOPLIIPH;

		public NIEAPBIJIMH()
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

	private uint NAJLGICBCHE;

	private bool JPMCHJCEKNN;

	private LuaBindingNew EBPOFLJGDIC;

	private Image OLLHFPJANGP;

	private Text BALPIFAECBK;

	private Text JLANDIPLNBF;

	private Text DCLHIBHKHKB;

	private Image LAPLMAKOKHJ;

	private Button GDAFPBPJKPG;

	private RectTransform GLNEEDAGHCE;

	private RectTransform HNDEFIPDLCN;

	private Button HLBCLDBCECP;

	private Button MPKOHBAKKFK;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OLLHFPJANGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LAPLMAKOKHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weapon");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GLNEEDAGHCE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkipTasks");
		HNDEFIPDLCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextBottom");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		MPKOHBAKKFK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Go");
	}

	[CompilerGenerated]
	private void HGEHCOOKLDA(GameObject BPHHALPPCME)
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

	private void BLNADMDHGNK()
	{
		GLNEEDAGHCE.KJKHOEOBEPE(JPMCHJCEKNN);
		HNDEFIPDLCN.KJKHOEOBEPE(!JPMCHJCEKNN);
		GDAFPBPJKPG.KJKHOEOBEPE(!JPMCHJCEKNN);
		if (NAJLGICBCHE == 0)
		{
			return;
		}
		uint num = 0u;
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(NAJLGICBCHE, ignoreEmpty: true);
		if (dataById != null)
		{
			num = dataById.OMPKIALFHKL;
		}
		if (num == 0)
		{
			num = MHJIIPMGNOD.EOCCLCPLHGG(NAJLGICBCHE);
		}
		string text = string.Empty;
		if (num != 0)
		{
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
			if (dataById2 != null)
			{
				text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			if (OLLHFPJANGP != null)
			{
				OLLHFPJANGP.NOKAKOLECDM(APCFNMEIDEM.CDALNEDOMKA(num));
			}
		}
		if (BALPIFAECBK != null)
		{
			BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(2021010, text);
		}
		AFNLIALJFKH dataById3 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(NAJLGICBCHE, ignoreEmpty: true);
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = ((dataById3 != null) ? dataById3.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
		}
		if (LAPLMAKOKHJ != null)
		{
			LAPLMAKOKHJ.NOKAKOLECDM(APCFNMEIDEM.LHBOAKNAHIG(MHJIIPMGNOD.POGBFONKPDI(NAJLGICBCHE)));
		}
		if (JLANDIPLNBF != null)
		{
			JLANDIPLNBF.text = ((dataById3 != null) ? dataById3.LFGKLDPELDJ.EFBNCCHMFCE : string.Empty);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		BLNADMDHGNK();
	}

	private void DLOFEACKEEJ()
	{
		if (GDAFPBPJKPG != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
			};
		}
		if (HLBCLDBCECP != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject BPHHALPPCME) =>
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
			};
		}
		if (MPKOHBAKKFK != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(MPKOHBAKKFK).onClick = (GameObject o) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponMainPanel);
			};
		}
	}

	protected override void FALCDMCOLAO()
	{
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

	[CompilerGenerated]
	private void NEOFPBLFFGN(GameObject BPHHALPPCME)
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

	public FDAFJEAFFIK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is NIEAPBIJIMH nIEAPBIJIMH)
		{
			NAJLGICBCHE = nIEAPBIJIMH.EICKOKPLAJM;
			JPMCHJCEKNN = nIEAPBIJIMH.KLIFOPLIIPH;
		}
	}
}
