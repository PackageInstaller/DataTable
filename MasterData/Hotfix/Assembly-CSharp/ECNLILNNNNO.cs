using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECNLILNNNNO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<ANKPCLEFLPB> GBLGNOBFEOG = new List<ANKPCLEFLPB>();

	private List<ALFKIHBGENP> HLOCKIBHKCK = new List<ALFKIHBGENP>();

	private int KALELNHKEBM = -1;

	private bool HLPGNKOKMNL = true;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GNKBGIIPLIC;

	private Text EJOAKGLBFIL;

	private Text KHGHOLHKKCM;

	private Text JDHONFBEKIM;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Component EKHBDBMKFPO;

	private Component PEGOBMDHGLA;

	private Component ADMILMFEDPH;

	private Component KHEKGHMKFKL;

	private Component HPLNCAGPOOH;

	private Component PHFCKFEONJG;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button MGIFPKPHBDC;

	private Button GHINPAFHJAJ;

	private ScrollListChild OOFABCBKAND;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild NPOKMAKLLFI;

	private ScrollListChild EMDFAECEFCL;

	private Component KIODJFFNMID;

	private SuperGridScrollerController CMKMNMPAKDE;

	private SuperGridScrollerController BNBIKOOBJNC;

	private RectTransform AOJDGMLABDG;

	private RectTransform NGPCEILIDJC;

	private Animator KNLOEPNJDIK;

	private Image GCLAMIDCKEG;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		EJOAKGLBFIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Job");
		KHGHOLHKKCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerName");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level ");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		EKHBDBMKFPO = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Ranking_1");
		PEGOBMDHGLA = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_PlayerName_1");
		ADMILMFEDPH = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Rank_1");
		KHEKGHMKFKL = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_GuildName");
		HPLNCAGPOOH = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Level_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Num_2");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		MGIFPKPHBDC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRankReward");
		GHINPAFHJAJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReward");
		OOFABCBKAND = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabContent");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NPOKMAKLLFI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpPlayerAvatar");
		EMDFAECEFCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_1");
		KIODJFFNMID = EBPOFLJGDIC.GMBACJEEACH<Component>("mScrollListChild_GrpPlayerAvatar_1");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		BNBIKOOBJNC = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList_1");
		AOJDGMLABDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerInfoList_01");
		NGPCEILIDJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GuildrInfoList_02");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private void DFCLAJHAKPH()
	{
		for (int i = 0; i < 2; i++)
		{
			ANKPCLEFLPB aNKPCLEFLPB = new ANKPCLEFLPB(OOFABCBKAND.GHHMGPGKEBD());
			aNKPCLEFLPB.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC(390183 + i), JANJCJEIHJC, i);
			aNKPCLEFLPB.LDAEHIJLPDJ(JPCEOHBHHGJ: false);
			GBLGNOBFEOG.Add(aNKPCLEFLPB);
		}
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

	private void CDKGIJJKNAL(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattleScorelRewardDialog, KALELNHKEBM);
	}

	public ECNLILNNNNO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			HLPGNKOKMNL = (bool)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(GHINPAFHJAJ).onClick = CDKGIJJKNAL;
		MHCKECCEIAH.DCCGIKDBLPO(MGIFPKPHBDC).onClick = PAEFKONIJAG;
		GHINPAFHJAJ.transform.parent.gameObject.JMHGAPHAOEO(HLPGNKOKMNL);
		MGIFPKPHBDC.transform.parent.gameObject.JMHGAPHAOEO(HLPGNKOKMNL);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		CIBHKKGJLFC();
		DFCLAJHAKPH();
		JANJCJEIHJC(0);
	}

	private void JANJCJEIHJC(int OFIODIIEEBC)
	{
		KNLOEPNJDIK.SetTrigger("ListTab");
		if (KALELNHKEBM >= 0 && KALELNHKEBM < HLOCKIBHKCK.Count)
		{
			GBLGNOBFEOG.get_Item(KALELNHKEBM).NKKEJDKGIKJ(GFDABLKFBKG: false);
			HLOCKIBHKCK.get_Item(KALELNHKEBM).BNMIMODLHDJ();
		}
		KALELNHKEBM = OFIODIIEEBC;
		GBLGNOBFEOG.get_Item(KALELNHKEBM).NKKEJDKGIKJ(GFDABLKFBKG: true);
		if (KALELNHKEBM < HLOCKIBHKCK.Count)
		{
			HLOCKIBHKCK.get_Item(KALELNHKEBM).FJCKNDEFDKB();
		}
		else if (KALELNHKEBM == 0)
		{
			AIFOPBJCDLD aIFOPBJCDLD = new AIFOPBJCDLD(AOJDGMLABDG);
			HLOCKIBHKCK.Add(aIFOPBJCDLD);
			aIFOPBJCDLD.FJCKNDEFDKB();
		}
		else
		{
			FKEKBMPJLJJ fKEKBMPJLJJ = new FKEKBMPJLJJ(NGPCEILIDJC);
			HLOCKIBHKCK.Add(fKEKBMPJLJJ);
			fKEKBMPJLJJ.FJCKNDEFDKB();
		}
		MGIFPKPHBDC.KJKHOEOBEPE(KALELNHKEBM == 1);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < HLOCKIBHKCK.Count; i++)
		{
			HLOCKIBHKCK.get_Item(i).FALCDMCOLAO();
		}
		HLOCKIBHKCK.Clear();
		for (int j = 0; j < GBLGNOBFEOG.Count; j++)
		{
			GBLGNOBFEOG.get_Item(j).MHEEICBDOEE();
		}
		GBLGNOBFEOG.Clear();
	}

	private void PAEFKONIJAG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildBattleRankRewardDialog, new CBCIJEHFGFN
		{
			LHDBHFGNLEJ = IELLALDBBDC.GuildBattle
		});
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	private void CIBHKKGJLFC()
	{
	}
}
