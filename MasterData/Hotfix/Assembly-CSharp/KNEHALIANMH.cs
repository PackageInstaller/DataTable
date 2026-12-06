using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KNEHALIANMH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum INHCNKDPMLP
	{
		GetValue,
		NeedValue,
		NextGrade
	}

	public class LFNBCHLNJAD
	{
		[CompilerGenerated]
		private uint LAHMGMEMOIL__BackingField;

		[CompilerGenerated]
		private uint BLOKELDANLN__BackingField;

		[CompilerGenerated]
		private INHCNKDPMLP DJJBOMGCMMH__BackingField;

		public uint AFCKCGOPEPP
		{
			[CompilerGenerated]
			get
			{
				return LAHMGMEMOIL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				LAHMGMEMOIL__BackingField = value;
			}
		}

		public uint BAOANCPGBEK
		{
			[CompilerGenerated]
			get
			{
				return BLOKELDANLN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BLOKELDANLN__BackingField = value;
			}
		}

		public INHCNKDPMLP LHDBHFGNLEJ
		{
			[CompilerGenerated]
			get
			{
				return DJJBOMGCMMH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				DJJBOMGCMMH__BackingField = value;
			}
		}

		public LFNBCHLNJAD(uint MDBGKGEPCJF, uint FLFGOJGALIK, INHCNKDPMLP NCKJEFLCKJB)
		{
			AFCKCGOPEPP = MDBGKGEPCJF;
			BAOANCPGBEK = FLFGOJGALIK;
			LHDBHFGNLEJ = NCKJEFLCKJB;
		}
	}

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private Text LNMLDMAKCDO;

	private Text BENCIODCELI;

	public KNEHALIANMH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		CABFAEFNFJI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = PMFPKGHKKNI;
		uint num;
		uint value;
		INHCNKDPMLP iNHCNKDPMLP;
		if (MMCIMBBDCPD.CEGOMBCLFEM != null && MMCIMBBDCPD.CEGOMBCLFEM is LFNBCHLNJAD lFNBCHLNJAD)
		{
			num = lFNBCHLNJAD.AFCKCGOPEPP;
			value = lFNBCHLNJAD.BAOANCPGBEK;
			iNHCNKDPMLP = lFNBCHLNJAD.LHDBHFGNLEJ;
		}
		else
		{
			IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH();
			num = iKNJDCOHGPN.DOBPJKAEKBP.GKOCPPCFGLO.GBAHOHHICCB.HHOGJINJJFJ;
			iKNJDCOHGPN.DOBPJKAEKBP.GKOCPPCFGLO.EKDOBCIBHKE.TryGetValue(num, out value);
			iNHCNKDPMLP = INHCNKDPMLP.NextGrade;
		}
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		GCLAMIDCKEG.sprite = APCFNMEIDEM.INFDKHBCLGO(dataById.DFLFMBCLPAC);
		DCLHIBHKHKB.text = dataById.FGEANDDHBBM.EFBNCCHMFCE;
		BENCIODCELI.text = dataById.BFMLOLHOLPC.EFBNCCHMFCE;
		switch (iNHCNKDPMLP)
		{
		case INHCNKDPMLP.GetValue:
			ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382143), value);
			LNMLDMAKCDO.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case INHCNKDPMLP.NeedValue:
			ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382144), value);
			LNMLDMAKCDO.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case INHCNKDPMLP.NextGrade:
		{
			ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382102), value);
			bool flag = false;
			uint num2 = 0u;
			for (int i = 0; i < dataById.KAPIAFCKDFL.Count; i++)
			{
				uint num3 = dataById.KAPIAFCKDFL[i];
				if (value < num3)
				{
					flag = true;
					num2 = num3;
					break;
				}
			}
			LNMLDMAKCDO.KJKHOEOBEPE(flag);
			if (flag)
			{
				LNMLDMAKCDO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(382103), num2);
			}
			break;
		}
		default:
			ICGIBJMKKJL.HCACLDKOOCC("意外显示模式.");
			break;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LNMLDMAKCDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextNum");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
	}

	protected override void FALCDMCOLAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0012: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	public static void PGGIPMNNIKI(uint MDBGKGEPCJF, uint FLFGOJGALIK, INHCNKDPMLP NCKJEFLCKJB, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRogueV2BuildNextGradeDialog, new LFNBCHLNJAD(MDBGKGEPCJF, FLFGOJGALIK, NCKJEFLCKJB), 0u, EPCAPMFKLCA);
	}
}
