using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JBLDELIMJME : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum EIELNHEIFJL
	{
		DayTask = 1,
		WeekTask,
		DuideTask,
		AchievementTask,
		ChallengeTask
	}

	public interface GDKALPLFHLC
	{
		void BNMIMODLHDJ();

		uint LFKPMFPILNF();

		void FJCKNDEFDKB();

		void PCDNAMDGCKH();

		void LCLBPPALKCI();

		bool HCDKEKMLENA();

		void GCOIBHGFMOC();
	}

	private class JPNHKPHMBME
	{
		private ALGMBMKKMHF GBHEEMBOAEC;

		private uint ACLCIKLAFPD;

		private EIELNHEIFJL GGFKMNJJDLE;

		public uint EPONAAMJCHJ()
		{
			return ACLCIKLAFPD;
		}

		public void POKBGJFONGD(IDACGGJGIGJ MJIGOBNCCHP, int OFIODIIEEBC, Action<int> LBMGENDDBAI)
		{
			if (MJIGOBNCCHP == null || GBHEEMBOAEC == null)
			{
				LoggerHelper.Error("[UIQuestPanel.InitByTaskTypeData] taskTypeData or tabItem null!");
				return;
			}
			ACLCIKLAFPD = MJIGOBNCCHP.IDHNKHMOEHN;
			GGFKMNJJDLE = (EIELNHEIFJL)MJIGOBNCCHP.PAPJDGEPNMB;
			GBHEEMBOAEC.PKBKGFGNFBL(MJIGOBNCCHP.PKODEHJJAIN.EFBNCCHMFCE, LBMGENDDBAI, OFIODIIEEBC);
		}

		public void IHJMHDNIFAP(bool KGLHBNLBMMA)
		{
			GBHEEMBOAEC?.IHJMHDNIFAP(KGLHBNLBMMA);
		}

		public void OHCIPMJEGKO(bool KGLHBNLBMMA)
		{
			GBHEEMBOAEC?.LDAEHIJLPDJ(KGLHBNLBMMA);
		}

		public JPNHKPHMBME(ALGMBMKKMHF OIAPNLFMIFI)
		{
			GBHEEMBOAEC = OIAPNLFMIFI;
		}

		public void MHEEICBDOEE()
		{
			GBHEEMBOAEC?.MHEEICBDOEE();
		}

		public EIELNHEIFJL JAJBFMICABJ()
		{
			return GGFKMNJJDLE;
		}

		public void IGHBHNGFACP()
		{
			GBHEEMBOAEC?.HDAMEHKPKIH(EKKMGGLDCHA: true);
		}

		public void MLOGMAKDOEA()
		{
			GBHEEMBOAEC?.HDAMEHKPKIH(EKKMGGLDCHA: false);
		}
	}

	private int MPCJCJHCFDP;

	private List<JPNHKPHMBME> AMMDCDGFOJP = new List<JPNHKPHMBME>();

	private List<GDKALPLFHLC> NOODHFCLCLG = new List<GDKALPLFHLC>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FABIAFHFLOC;

	private RectTransform ELFOKGEGEKL;

	private RectTransform MIIMBLHILKG;

	private Animator EOBHELMIIEL;

	private RectTransform PNCKADHDIBH;

	private RectTransform MAPPPADFFEB;

	private GFButton DMELKKBCDIJ;

	private RectTransform HMFHDOLHHDC;

	private RectTransform GHPFPPDGMOF;

	protected override void FALCDMCOLAO()
	{
		if (NOODHFCLCLG != null)
		{
			for (int i = 0; i < NOODHFCLCLG.Count; i++)
			{
				NOODHFCLCLG.get_Item(i)?.GCOIBHGFMOC();
			}
			NOODHFCLCLG.Clear();
		}
		if (AMMDCDGFOJP != null)
		{
			for (int j = 0; j < AMMDCDGFOJP.Count; j++)
			{
				AMMDCDGFOJP.get_Item(j)?.MHEEICBDOEE();
				AMMDCDGFOJP.set_Item(j, (JPNHKPHMBME)null);
			}
			AMMDCDGFOJP.Clear();
		}
		base.FALCDMCOLAO();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		NECLJLECFEO();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		FPIGJMKLOLJ();
	}

	protected override void BLCJCOKPOPD()
	{
		base.BLCJCOKPOPD();
		FILCDMIDPFN.IDCPGGDODCJ = MPCJCJHCFDP;
		_ = FILCDMIDPFN.IDCPGGDODCJ;
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = GAMHBELBNHH;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = AEEILKBIADE;
		AMMDCDGFOJP = new List<JPNHKPHMBME>();
		MPCJCJHCFDP = 0;
		NOODHFCLCLG = new List<GDKALPLFHLC>();
		EHOHAHBPHND();
		HDMJKHJGINI();
	}

	[CompilerGenerated]
	private void PEHKBEBGHKP(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			_ = FILCDMIDPFN.IDCPGGDODCJ;
			MPCJCJHCFDP = FILCDMIDPFN.IDCPGGDODCJ;
			BMFCNNGCNIO(MPCJCJHCFDP);
			FILCDMIDPFN.IDCPGGDODCJ = 0;
		}
	}

	public JBLDELIMJME(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void CEKLFHPJCFK(int OFIODIIEEBC)
	{
		BMFCNNGCNIO(OFIODIIEEBC);
	}

	private void LIHGIJHPHOD(int MPCJCJHCFDP)
	{
		if (NOODHFCLCLG.get_Item(MPCJCJHCFDP) != null)
		{
			return;
		}
		JPNHKPHMBME jPNHKPHMBME = AMMDCDGFOJP.get_Item(MPCJCJHCFDP);
		if (jPNHKPHMBME == null)
		{
			LoggerHelper.Error($"[UIQuestPanel.onTabChanged] curTabIndex {MPCJCJHCFDP} null!");
			return;
		}
		switch (jPNHKPHMBME.JAJBFMICABJ())
		{
		case EIELNHEIFJL.DayTask:
			NOODHFCLCLG.set_Item(MPCJCJHCFDP, (GDKALPLFHLC)new PAONNJBMJJF(ELFOKGEGEKL, this));
			break;
		case EIELNHEIFJL.WeekTask:
			NOODHFCLCLG.set_Item(MPCJCJHCFDP, (GDKALPLFHLC)new AEDLOBEDANH(PNCKADHDIBH, this));
			break;
		case EIELNHEIFJL.AchievementTask:
			NOODHFCLCLG.set_Item(MPCJCJHCFDP, (GDKALPLFHLC)new GLFBMPINMHE(MIIMBLHILKG, this, 1));
			break;
		case EIELNHEIFJL.ChallengeTask:
			NOODHFCLCLG.set_Item(MPCJCJHCFDP, (GDKALPLFHLC)new DDJDPPBEBGM(MAPPPADFFEB, this, 1));
			break;
		case EIELNHEIFJL.DuideTask:
			break;
		}
	}

	private void JMILMBFKJKN(int CIPBFKKAFPL, int MPCJCJHCFDP)
	{
		if (MPCJCJHCFDP < 0 || MPCJCJHCFDP >= AMMDCDGFOJP.Count)
		{
			return;
		}
		List<GDKALPLFHLC> nOODHFCLCLG = NOODHFCLCLG;
		if (nOODHFCLCLG != null && nOODHFCLCLG.Count == 0)
		{
			NOODHFCLCLG = new List<GDKALPLFHLC>(AMMDCDGFOJP.Count);
			for (int i = 0; i < AMMDCDGFOJP.Count; i++)
			{
				NOODHFCLCLG.Add(null);
			}
		}
		LIHGIJHPHOD(MPCJCJHCFDP);
		for (int j = 0; j < NOODHFCLCLG.Count; j++)
		{
			NOODHFCLCLG.get_Item(j)?.BNMIMODLHDJ();
		}
		NOODHFCLCLG.get_Item(MPCJCJHCFDP)?.FJCKNDEFDKB();
	}

	private void NMNKCFAKAGJ()
	{
		if (AMMDCDGFOJP == null)
		{
			return;
		}
		for (int i = 0; i < AMMDCDGFOJP.Count; i++)
		{
			JPNHKPHMBME jPNHKPHMBME = AMMDCDGFOJP.get_Item(i);
			if (jPNHKPHMBME != null)
			{
				bool kGLHBNLBMMA = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(jPNHKPHMBME.EPONAAMJCHJ()) && Singleton<MGPGAIFINMN>.Instance.EIFJHKHAKLF((uint)jPNHKPHMBME.JAJBFMICABJ());
				jPNHKPHMBME.OHCIPMJEGKO(kGLHBNLBMMA);
			}
		}
	}

	private void NECLJLECFEO()
	{
		if (MPCJCJHCFDP >= 0 && MPCJCJHCFDP < NOODHFCLCLG?.Count)
		{
			NOODHFCLCLG.get_Item(MPCJCJHCFDP)?.PCDNAMDGCKH();
		}
		OOBMAFNFHCM();
	}

	private void GAMHBELBNHH(GameObject PJIBLJBPEAO)
	{
		MPCJCJHCFDP = 0;
		BLCJCOKPOPD();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIQuestPanel);
	}

	private void HDMJKHJGINI()
	{
		if (AMMDCDGFOJP == null || AMMDCDGFOJP.Count == 0)
		{
			return;
		}
		JPNHKPHMBME jPNHKPHMBME = AMMDCDGFOJP.get_Item(0);
		if (jPNHKPHMBME == null || jPNHKPHMBME.JAJBFMICABJ() != EIELNHEIFJL.DayTask)
		{
			return;
		}
		List<GDKALPLFHLC> nOODHFCLCLG = NOODHFCLCLG;
		if (nOODHFCLCLG != null && nOODHFCLCLG.Count == 0)
		{
			NOODHFCLCLG = new List<GDKALPLFHLC>(AMMDCDGFOJP.Count);
			for (int i = 0; i < AMMDCDGFOJP.Count; i++)
			{
				NOODHFCLCLG.Add(null);
			}
		}
		NOODHFCLCLG.set_Item(0, (GDKALPLFHLC)new PAONNJBMJJF(ELFOKGEGEKL, this));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FABIAFHFLOC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollItem_TopTab");
		ELFOKGEGEKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Daily");
		MIIMBLHILKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Novice");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		PNCKADHDIBH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DailyActions");
		MAPPPADFFEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Challenge");
		DMELKKBCDIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnAfk");
		HMFHDOLHHDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Afk");
		GHPFPPDGMOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnBack_PS");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		MHCKECCEIAH.DCCGIKDBLPO(DMELKKBCDIJ).onClick = (GameObject go) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)(short)checked(/*Error near IL_0002: Stack underflow*/ * 3))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		};
		HMFHDOLHHDC.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.AfkAssistant));
	}

	private void EHOHAHBPHND()
	{
		List<IDACGGJGIGJ> list = LKPKEOCIFAI.LMPJAFJMPBF.GetList();
		Transform childItem = FABIAFHFLOC.childItem;
		List<IDACGGJGIGJ> list2 = new List<IDACGGJGIGJ>();
		for (int i = 0; i < list.Count; i++)
		{
			IDACGGJGIGJ iDACGGJGIGJ = list.get_Item(i);
			if (iDACGGJGIGJ.EJINJNLEOFD == 0 || iDACGGJGIGJ.NLCEOGLCJCH == 3)
			{
				continue;
			}
			if (iDACGGJGIGJ.NLCEOGLCJCH == 2)
			{
				if (Singleton<MGPGAIFINMN>.Instance.IMJILODPJOC().Count > 0)
				{
					list2.Add(iDACGGJGIGJ);
				}
			}
			else
			{
				list2.Add(iDACGGJGIGJ);
			}
		}
		list2.Sort((IDACGGJGIGJ a, IDACGGJGIGJ b) => b.EJINJNLEOFD.CompareTo(a.EJINJNLEOFD));
		for (int num = 0; num < list2.Count; num++)
		{
			IDACGGJGIGJ mJIGOBNCCHP = list2.get_Item(num);
			JPNHKPHMBME jPNHKPHMBME = new JPNHKPHMBME(new ALGMBMKKMHF(UnityEngine.Object.Instantiate(childItem, FABIAFHFLOC.transform)));
			jPNHKPHMBME.POKBGJFONGD(mJIGOBNCCHP, num, (int OFIODIIEEBC) =>
			{
				BMFCNNGCNIO(OFIODIIEEBC);
			});
			bool flag = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(jPNHKPHMBME.EPONAAMJCHJ());
			bool kGLHBNLBMMA = flag && Singleton<MGPGAIFINMN>.Instance.EIFJHKHAKLF((uint)jPNHKPHMBME.JAJBFMICABJ());
			jPNHKPHMBME.OHCIPMJEGKO(kGLHBNLBMMA);
			jPNHKPHMBME.IHJMHDNIFAP(!flag);
			AMMDCDGFOJP.Add(jPNHKPHMBME);
		}
	}

	private void FPIGJMKLOLJ()
	{
		if (MPCJCJHCFDP >= 0 && MPCJCJHCFDP < NOODHFCLCLG?.Count)
		{
			NOODHFCLCLG.get_Item(MPCJCJHCFDP)?.LCLBPPALKCI();
		}
		OOBMAFNFHCM();
	}

	protected override bool HCDKEKMLENA()
	{
		if (NOODHFCLCLG == null || MPCJCJHCFDP < 0 || MPCJCJHCFDP >= NOODHFCLCLG.Count)
		{
			return false;
		}
		if (NOODHFCLCLG.get_Item(MPCJCJHCFDP) != null)
		{
			return NOODHFCLCLG.get_Item(MPCJCJHCFDP).HCDKEKMLENA();
		}
		return false;
	}

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
		MPCJCJHCFDP = 0;
		BLCJCOKPOPD();
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	public void DPOGBMIGHCB(bool ECACABAAFDJ)
	{
		if (!(GHPFPPDGMOF == null))
		{
			HNPDKPBBNJF.EJIOKCJNFOL(GHPFPPDGMOF, ECACABAAFDJ);
		}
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

	private void BMFCNNGCNIO(int OFIODIIEEBC)
	{
		if (AMMDCDGFOJP == null || OFIODIIEEBC < 0 || OFIODIIEEBC >= AMMDCDGFOJP.Count)
		{
			return;
		}
		JPNHKPHMBME jPNHKPHMBME = AMMDCDGFOJP.get_Item(OFIODIIEEBC);
		if (jPNHKPHMBME == null || !Singleton<KPCJJPMADCP>.Instance.OMDBMKFHFIE((int)jPNHKPHMBME.EPONAAMJCHJ()))
		{
			if (MPCJCJHCFDP >= 0 && MPCJCJHCFDP < AMMDCDGFOJP.Count)
			{
				AMMDCDGFOJP.get_Item(MPCJCJHCFDP)?.IGHBHNGFACP();
			}
			int mPCJCJHCFDP = MPCJCJHCFDP;
			MPCJCJHCFDP = OFIODIIEEBC;
			jPNHKPHMBME?.MLOGMAKDOEA();
			JMILMBFKJKN(mPCJCJHCFDP, MPCJCJHCFDP);
			BLCJCOKPOPD();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<JIOGEJPBIEP>.Instance.HMCHLCOPJCB((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				_ = FILCDMIDPFN.IDCPGGDODCJ;
				MPCJCJHCFDP = FILCDMIDPFN.IDCPGGDODCJ;
				BMFCNNGCNIO(MPCJCJHCFDP);
				FILCDMIDPFN.IDCPGGDODCJ = 0;
			}
		});
	}

	protected override void CGECMKLPJAO()
	{
		NMNKCFAKAGJ();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		HEIOIBOCHLK();
		OOBMAFNFHCM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (MPCJCJHCFDP < 0 || MPCJCJHCFDP >= NOODHFCLCLG?.Count || MPCJCJHCFDP >= AMMDCDGFOJP?.Count)
		{
			LoggerHelper.Error($"[UIQuestPanel.OnUpdate] subPanelTable null or curTabIndex{MPCJCJHCFDP} invalid!");
			return;
		}
		JPNHKPHMBME jPNHKPHMBME = AMMDCDGFOJP.get_Item(MPCJCJHCFDP);
		if (jPNHKPHMBME != null && jPNHKPHMBME.JAJBFMICABJ() == EIELNHEIFJL.DayTask)
		{
			if (!(NOODHFCLCLG.get_Item(MPCJCJHCFDP) is PAONNJBMJJF pAONNJBMJJF))
			{
				LoggerHelper.Error("[UIQuestPanel.OnUpdate] UIGrpDaily_0 is null!");
			}
			else
			{
				pAONNJBMJJF.LKOLLIOIEBI();
			}
		}
	}
}
