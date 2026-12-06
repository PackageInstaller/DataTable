using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJKBODMEJON : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DOLMCBMKJPO
	{
		public bool DNPKBCDPKAJ;

		public uint LFHHNPJNCFB;

		public uint FCOHCHKLDMM;

		public DOLMCBMKJPO(bool HDNMEONPGJK, uint GMLINCINJON, uint OJIGHNKMNJK)
		{
			DNPKBCDPKAJ = HDNMEONPGJK;
			LFHHNPJNCFB = GMLINCINJON;
			FCOHCHKLDMM = OJIGHNKMNJK;
		}
	}

	private DOLMCBMKJPO AJPEPFHABLL;

	private uint OJIGHNKMNJK;

	private uint GMLINCINJON;

	private LMAIIFAKIDH EHIIODBCPNF = Singleton<LMAIIFAKIDH>.Instance;

	private List<MJHJCPICCOD> OEBGDILGMMH = new List<MJHJCPICCOD>();

	private StringBuilder OOBLCJJACEH = new StringBuilder();

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text JDKIEHGMKJN;

	private Text JHIGFGKCCNJ;

	private Button GDAFPBPJKPG;

	private GFButton PALEGJCLHGL;

	private GFButton IJFNCCCGOPJ;

	private ScrollListChild FAALMOIFKAC;

	private Text FAGDOMMECDK;

	private Text HFNPHAELKID;

	private RectTransform BAAFPGKNIBH;

	private RectTransform NIFCGCLBCOH;

	private RectTransform EAMAENAGFLD;

	private RectTransform HAMIOCAPJIL;

	private Image HLOIHNDBNBI;

	private Image EFEGNMHMMLE;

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

	private void BGLOMPPCOBC()
	{
		JHCFGJPMEPJ jHCFGJPMEPJ = EHIIODBCPNF.EJENDMJMANP(OJIGHNKMNJK).DABNOEPPGIB;
		for (int i = 0; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			uint num = jHCFGJPMEPJ.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = jHCFGJPMEPJ.DNKINNAGKKE[i];
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD());
			OEBGDILGMMH.Add(mJHJCPICCOD);
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			mJHJCPICCOD.AGBIEHDPONB(dataById, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			AJPEPFHABLL = (DOLMCBMKJPO)MMCIMBBDCPD.CEGOMBCLFEM;
			OJIGHNKMNJK = AJPEPFHABLL.FCOHCHKLDMM;
			GMLINCINJON = AJPEPFHABLL.LFHHNPJNCFB;
		}
		EAIELJDFLDI();
	}

	[CompilerGenerated]
	private void CJBMIDJMAKF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(PALEGJCLHGL).onClick = (GameObject go) =>
		{
			_ = 7;
			/*Error near IL_0001: Unknown opcode: 0xE5*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(IJFNCCCGOPJ).onClick = (GameObject go) =>
		{
			_ = 7;
			/*Error near IL_0001: Unknown opcode: 0xE5*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<EEDEOLNDCFF>.Instance?.KJHPHEEFAOK();
		foreach (MJHJCPICCOD item in OEBGDILGMMH)
		{
			item.MHEEICBDOEE();
		}
		OEBGDILGMMH.Clear();
	}

	protected override bool HCDKEKMLENA()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public OJKBODMEJON(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		JDKIEHGMKJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute_1");
		JHIGFGKCCNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute_2");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		PALEGJCLHGL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto_1");
		IJFNCCCGOPJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Goto_2");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FAGDOMMECDK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextText");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		BAAFPGKNIBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAttribute1");
		NIFCGCLBCOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAttribute2");
		EAMAENAGFLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAttributeList");
		HAMIOCAPJIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRewardList");
		HLOIHNDBNBI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_LogoBg");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HFNPHAELKID.text = LKPKEOCIFAI.FJHELPGOLFH(275063).EIMFKKINHMG.EFBNCCHMFCE;
		OJIGHNKMNJK = EHIIODBCPNF.MHHFMANHECB;
		CILOMMIAMEI cILOMMIAMEI = Singleton<LMAIIFAKIDH>.Instance.FJKHBIBHLJF((int)OJIGHNKMNJK);
		GAPBBEOBNKF.text = cILOMMIAMEI.LBAHFFPMGPP.EFBNCCHMFCE;
		BFFLNDKBEAA();
		BGLOMPPCOBC();
		string text = "UIRes/Atlas/KittyCafe/Img_KittyCafeHandbook_LevelBadge_1";
		if (!MFOJJCADFLK.FNGCCMMKDEK(cILOMMIAMEI.HEKAPLDLAML))
		{
			text = "UIRes/Atlas/KittyCafe/" + cILOMMIAMEI.HEKAPLDLAML;
		}
		Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(text.Replace("Badge", "Bg"));
		if (sprite != null)
		{
			HLOIHNDBNBI.KJKHOEOBEPE(JLDANEKNAAH: true);
			HLOIHNDBNBI.sprite = sprite;
		}
		else
		{
			HLOIHNDBNBI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		EFEGNMHMMLE.sprite = APCFNMEIDEM.CBCCOEEJCOB(text);
	}

	private void BFFLNDKBEAA()
	{
		BAAFPGKNIBH.KJKHOEOBEPE(JLDANEKNAAH: false);
		NIFCGCLBCOH.KJKHOEOBEPE(JLDANEKNAAH: false);
		EAMAENAGFLD.KJKHOEOBEPE(JLDANEKNAAH: false);
		CILOMMIAMEI cILOMMIAMEI = EHIIODBCPNF.EJENDMJMANP(OJIGHNKMNJK);
		if (cILOMMIAMEI == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = cILOMMIAMEI.ODOOGKNMLHD;
		if (repeatedField.Count <= 0)
		{
			return;
		}
		HashSet<uint> hashSet = Singleton<LMAIIFAKIDH>.Instance.JNHBOAHEPIE((int)(OJIGHNKMNJK - 1));
		HashSet<uint> hashSet2 = Singleton<LMAIIFAKIDH>.Instance.JNHBOAHEPIE((int)OJIGHNKMNJK);
		if (hashSet2.Count - hashSet.Count > 0)
		{
			BAAFPGKNIBH.KJKHOEOBEPE(JLDANEKNAAH: true);
			EAMAENAGFLD.KJKHOEOBEPE(JLDANEKNAAH: true);
			OOBLCJJACEH.Clear();
			int num = 0;
			foreach (uint item in hashSet2)
			{
				OOBLCJJACEH.Append("<color=#d67849>");
				if (!hashSet.Contains(item))
				{
					JEDEKMJOHBA dataById = LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(item);
					if (num > 0)
					{
						OOBLCJJACEH.Append("、");
					}
					OOBLCJJACEH.Append(dataById.GOHECCOMGAD.EFBNCCHMFCE);
					num++;
				}
				OOBLCJJACEH.Append("</color>");
			}
			JDKIEHGMKJN.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275112), OOBLCJJACEH.ToString());
		}
		if (repeatedField.Count > 0)
		{
			NIFCGCLBCOH.KJKHOEOBEPE(JLDANEKNAAH: true);
			EAMAENAGFLD.KJKHOEOBEPE(JLDANEKNAAH: true);
			OOBLCJJACEH.Clear();
			JHIGFGKCCNJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275113), repeatedField.Count);
		}
	}
}
