using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PHHFLDFCGNB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class GGOAEMCDDEB
	{
		public uint lastGetId;

		internal bool OKKAMIOHNKP(uint x)
		{
			return x > lastGetId;
		}

		public GGOAEMCDDEB()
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

	private (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) DMCOPBMBLDP;

	private List<uint> ODOFBGJCOIF = new List<uint>();

	private int BHGOIJHLNEG;

	private List<uint> OPIAHJENBAC = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text KBADMONMIGD;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button HHLCCPMCHCB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform MKHIDAGGAKH;

	private Image OFHBANCKCFI;

	private Text OACFIEHLCBI;

	private RectTransform BPHOHGJFFDP;

	private RectTransform LMKEAIFOCPP;

	[CompilerGenerated]
	private void FOKBEPICNLD(int JENJHNLHGFO)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			_ = ((Array)/*Error near IL_0003: Stack underflow*/).Length;
			/*Error near IL_0004: Unknown opcode: 0xC7*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ >> (int)/*Error near IL_0015: Stack underflow*/ < 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((byte[])6)[732.8022f];
		/*Error near IL_001f: Invalid branch target*/;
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

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = JLMGMABEHIP;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		DMCOPBMBLDP = DNGPEKOHODC.BPFMKFIILKJ((int)Singleton<MHJIIPMGNOD>.Instance.MOMMBKHJCOP.LDGIGHCJCIM);
		OBKEPMPJGJK();
		CMKMNMPAKDE.OOBMAFNFHCM();
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.Common, null);
		HBNAPAMJJNB();
	}

	private void JNAFDKEGPHB()
	{
		bool flag = false;
		for (int num = ODOFBGJCOIF.Count - 1; num > 0; num--)
		{
			if (Singleton<MHJIIPMGNOD>.Instance.APLLMGLFJHI((int)ODOFBGJCOIF.get_Item(num)) == MHJIIPMGNOD.KJHOHHFCOOF.NeedClaim)
			{
				flag = true;
				BHGOIJHLNEG = num;
				break;
			}
		}
		if (!flag)
		{
			GGOAEMCDDEB CS_0024_003C_003E8__locals2 = new GGOAEMCDDEB();
			List<uint> source = new List<uint>(Singleton<MHJIIPMGNOD>.Instance.MOMMBKHJCOP.MIJJPJNFIFC);
			source = source.OrderBy((uint x) => x).ToList();
			CS_0024_003C_003E8__locals2.lastGetId = ((source.Count > 0) ? source.get_Item(source.Count - 1) : 0u);
			BHGOIJHLNEG = ODOFBGJCOIF.FindIndex((uint x) => x > CS_0024_003C_003E8__locals2.lastGetId);
			if (BHGOIJHLNEG < 0)
			{
				BHGOIJHLNEG = 0;
			}
		}
	}

	private void GHOJAGEDILB(LoopGridViewItem OIAPNLFMIFI)
	{
		EGJDLDGNLJJ iMBDBDFDNLH = new EGJDLDGNLJJ(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		ODOFBGJCOIF.Clear();
		LKPKEOCIFAI.HBDLHHPLNKP.ForcePreLoadAll();
		List<OMPPPPLGCLH> list = LKPKEOCIFAI.HBDLHHPLNKP.GetList();
		uint num = LKPKEOCIFAI.PBKDJDIEMAG.PCMMOEJPPCC;
		foreach (OMPPPPLGCLH item in list)
		{
			if (item.IHCHOJFOAAJ <= num && item.MJBEIBBKNIN.Count > 0)
			{
				ODOFBGJCOIF.Add(item.IHCHOJFOAAJ);
			}
		}
		ODOFBGJCOIF = ODOFBGJCOIF.OrderBy((uint x) => x).ToList();
		JNAFDKEGPHB();
		CMKMNMPAKDE.FNDPOPNPFMI = GHOJAGEDILB;
		CMKMNMPAKDE.PLPAJEHLGFB = BJFIAEGCIHM;
		OBKEPMPJGJK();
		CMKMNMPAKDE.FHFAPLPACHG(ODOFBGJCOIF.Count);
		CMKMNMPAKDE.CHMBEHKCGJE(BHGOIJHLNEG);
	}

	[CompilerGenerated]
	private void DLJNKOEOGMG(int JENJHNLHGFO)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			_ = ((Array)/*Error near IL_0003: Stack underflow*/).Length;
			/*Error near IL_0004: Unknown opcode: 0xC7*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ >> (int)/*Error near IL_0015: Stack underflow*/ < 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((byte[])6)[732.8022f];
		/*Error near IL_001f: Invalid branch target*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		KBADMONMIGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextNum");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		OFHBANCKCFI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Normal");
		OACFIEHLCBI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TransLvMax");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		LMKEAIFOCPP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemProps");
	}

	private void OBKEPMPJGJK()
	{
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(400078, $"{DMCOPBMBLDP.level:D2}");
		if (DMCOPBMBLDP.maxLv)
		{
			KBADMONMIGD.text = HOMJKCMHFCE.OEFJKLGKDEC(2006027);
			KBADMONMIGD.KJKHOEOBEPE(JLDANEKNAAH: false);
			OACFIEHLCBI.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			KBADMONMIGD.text = HOMJKCMHFCE.OEFJKLGKDEC(2006034, DMCOPBMBLDP.lvExp, DMCOPBMBLDP.lvUpExp);
			KBADMONMIGD.KJKHOEOBEPE(JLDANEKNAAH: true);
			OACFIEHLCBI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		OFHBANCKCFI.fillAmount = (float)DMCOPBMBLDP.lvExp / (float)DMCOPBMBLDP.lvUpExp;
		bool flag = DMCOPBMBLDP.level >= Singleton<MHJIIPMGNOD>.Instance.PIOHALLEBPM();
		bool flag2 = DMCOPBMBLDP.lvExp >= DMCOPBMBLDP.lvUpExp;
		BPHOHGJFFDP.KJKHOEOBEPE((flag & flag2) && !DMCOPBMBLDP.maxLv);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void BJFIAEGCIHM(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as EGJDLDGNLJJ).PKBKGFGNFBL(JFDBEBMJNEE, ODOFBGJCOIF.get_Item(JFDBEBMJNEE), MHDCCEKHAKH, LMKEAIFOCPP);
	}

	private void MHDCCEKHAKH(EGJDLDGNLJJ OIAPNLFMIFI)
	{
		List<uint> jMPAMAHIFAE = new List<uint> { OIAPNLFMIFI.KJCIKGFCDEP };
		Singleton<MHJIIPMGNOD>.Instance.IMKFDLJAKED(jMPAMAHIFAE, (int JENJHNLHGFO) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				_ = ((Array)/*Error near IL_0003: Stack underflow*/).Length;
				/*Error near IL_0004: Unknown opcode: 0xC7*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ >> (int)/*Error near IL_0015: Stack underflow*/ < 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((byte[])6)[732.8022f];
			/*Error near IL_001f: Invalid branch target*/;
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
	}

	public PHHFLDFCGNB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void JLMGMABEHIP(GameObject PJIBLJBPEAO)
	{
		if (OPIAHJENBAC.Count <= 0)
		{
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.IMKFDLJAKED(OPIAHJENBAC, (int JENJHNLHGFO) =>
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				_ = ((Array)/*Error near IL_0003: Stack underflow*/).Length;
				/*Error near IL_0004: Unknown opcode: 0xC7*/;
			}
			if (/*Error near IL_0015: Stack underflow*/ >> (int)/*Error near IL_0015: Stack underflow*/ < 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((byte[])6)[732.8022f];
			/*Error near IL_001f: Invalid branch target*/;
		});
	}

	private void HBNAPAMJJNB()
	{
		OPIAHJENBAC.Clear();
		foreach (uint item in ODOFBGJCOIF)
		{
			if (Singleton<MHJIIPMGNOD>.Instance.APLLMGLFJHI((int)item) == MHJIIPMGNOD.KJHOHHFCOOF.NeedClaim)
			{
				OPIAHJENBAC.Add(item);
			}
		}
		MKHIDAGGAKH.KJKHOEOBEPE(OPIAHJENBAC.Count > 0);
	}
}
