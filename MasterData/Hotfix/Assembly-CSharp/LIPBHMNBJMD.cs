using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LIPBHMNBJMD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LNAIGHBDKDM
	{
		public ScrollListChild FLKDLAOBEKO;

		public int MOMEFAKPFBL;

		public string MHEOFPKFHEI;

		public CCEGECBFMPB CJNHNOMOOOA;

		public int JGHOMMNALCB;

		public LJHCHBPDCDA EGHFJLKMDGJ;

		public LNAIGHBDKDM()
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

	private List<LNAIGHBDKDM> DLHDPFMLPLK = new List<LNAIGHBDKDM>();

	private List<DAGFMAJLKEJ> APBCOBENELL = new List<DAGFMAJLKEJ>();

	private int AGABAINNCEO;

	private JHICJLFNNHO IEHJGDFOIFB;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MKKIEBOAPAL;

	private ScrollListChild LLKJNOPPFOK;

	private ScrollListChild DONKDKOAKNP;

	private ScrollListChild GMGPNIEJIID;

	private ScrollListChild FMEKKJDDCFP;

	public LIPBHMNBJMD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as JHICJLFNNHO;
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FBPAOGFHBPE;
		MHCKECCEIAH.DCCGIKDBLPO(MKKIEBOAPAL).onClick = FBPAOGFHBPE;
		DLHDPFMLPLK.Clear();
		for (int i = 0; i < IEHJGDFOIFB.PHOAAGHLDAN; i++)
		{
			ScrollListChild fLKDLAOBEKO = null;
			string mHEOFPKFHEI = $"Icon_LobbyCleanlinessVitality_Tab{i + 1}";
			int mOMEFAKPFBL = 0;
			switch (i)
			{
			case 0:
				fLKDLAOBEKO = DONKDKOAKNP;
				mOMEFAKPFBL = 805048;
				break;
			case 1:
				fLKDLAOBEKO = GMGPNIEJIID;
				mOMEFAKPFBL = 805049;
				break;
			case 2:
				fLKDLAOBEKO = FMEKKJDDCFP;
				mOMEFAKPFBL = 805050;
				break;
			}
			DLHDPFMLPLK.Add(new LNAIGHBDKDM
			{
				FLKDLAOBEKO = fLKDLAOBEKO,
				MHEOFPKFHEI = mHEOFPKFHEI,
				CJNHNOMOOOA = (CCEGECBFMPB)i,
				JGHOMMNALCB = i,
				MOMEFAKPFBL = mOMEFAKPFBL
			});
		}
		for (int j = 0; j < DLHDPFMLPLK.Count; j++)
		{
			if (j >= APBCOBENELL.Count)
			{
				APBCOBENELL.Add(new DAGFMAJLKEJ(LLKJNOPPFOK.GHHMGPGKEBD()));
			}
			APBCOBENELL.get_Item(j).PKBKGFGNFBL(j, DLHDPFMLPLK.get_Item(j), ANGFFANMHKK);
			if (DLHDPFMLPLK.get_Item(j).CJNHNOMOOOA == CCEGECBFMPB.DailyQuest)
			{
				UIRedPointWatcher.FNHOIPPPNIL(APBCOBENELL.get_Item(j).IBJLGPDJCPN(), "Main/LobbyDailyQuest/LobbyHeatDaily");
			}
			else if (DLHDPFMLPLK.get_Item(j).CJNHNOMOOOA == CCEGECBFMPB.Cleanliness)
			{
				UIRedPointWatcher.FNHOIPPPNIL(APBCOBENELL.get_Item(j).IBJLGPDJCPN(), "Main/LobbyDailyQuest/LobbyCleanliness");
			}
			else if (DLHDPFMLPLK.get_Item(j).CJNHNOMOOOA == CCEGECBFMPB.Flower)
			{
				UIRedPointWatcher.FNHOIPPPNIL(APBCOBENELL.get_Item(j).IBJLGPDJCPN(), "Main/LobbyDailyQuest/LobbyFlower");
			}
		}
		MIIAINAMDGH();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest/LobbyHeatDaily");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest/LobbyCleanliness");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/LobbyDailyQuest/LobbyFlower");
	}

	private bool KEGBPJKBLJN(LNAIGHBDKDM NHDKMPHLFFC)
	{
		return NHDKMPHLFFC.CJNHNOMOOOA switch
		{
			CCEGECBFMPB.DailyQuest => Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/LobbyDailyQuest/LobbyHeatDaily") > 0, 
			CCEGECBFMPB.Cleanliness => Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/LobbyDailyQuest/LobbyCleanliness") > 0, 
			CCEGECBFMPB.Flower => Singleton<EDKIFPKEJCF>.Instance.KNNDKJODPIM("Main/LobbyDailyQuest/LobbyFlower") > 0, 
			_ => false, 
		};
	}

	private int LCKNKHCCCKM()
	{
		for (int i = 0; i < DLHDPFMLPLK.Count; i++)
		{
			if (KEGBPJKBLJN(DLHDPFMLPLK.get_Item(i)))
			{
				return i;
			}
		}
		return 0;
	}

	private void GBCKOKBCFKD(DNJBEJGCEKM DKMPBDOFJNA)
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

	private void FBPAOGFHBPE(GameObject PJIBLJBPEAO)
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

	private void MIIAINAMDGH()
	{
		for (int i = 0; i < DLHDPFMLPLK.Count; i++)
		{
			if (DLHDPFMLPLK.get_Item(i).CJNHNOMOOOA == CCEGECBFMPB.Cleanliness)
			{
				bool iDJOLHPECMD = Singleton<BKEHAFOPMIA>.Instance.MDNFNKCANMD();
				APBCOBENELL.get_Item(i).MDNFNKCANMD(iDJOLHPECMD);
			}
			else if (DLHDPFMLPLK.get_Item(i).CJNHNOMOOOA == CCEGECBFMPB.Flower)
			{
				OAPCJLJDEDA oAPCJLJDEDA = Singleton<ELCLECKEIGP>.Instance.KBIMHCOBFIF();
				if (oAPCJLJDEDA == OAPCJLJDEDA.None || oAPCJLJDEDA == OAPCJLJDEDA.Mature)
				{
					APBCOBENELL.get_Item(i).PGBDAPNOHNJ(IDJOLHPECMD: false, null);
					continue;
				}
				BJDIAEPAPMC bJDIAEPAPMC = Singleton<ELCLECKEIGP>.Instance.MDKMJFGKKPK;
				APBCOBENELL.get_Item(i).PGBDAPNOHNJ(IDJOLHPECMD: true, BNBIEELLEML.LDKCPAPPAEM(bJDIAEPAPMC.JENMMJFKBCO));
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < DLHDPFMLPLK.Count; i++)
		{
			DLHDPFMLPLK.get_Item(i).EGHFJLKMDGJ?.MHEEICBDOEE();
		}
		LJPLLGHNKKN();
	}

	private void OOHEPKKFENF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MIIAINAMDGH();
	}

	private void ANGFFANMHKK(int JFDBEBMJNEE)
	{
		LNAIGHBDKDM lNAIGHBDKDM = DLHDPFMLPLK.get_Item(JFDBEBMJNEE);
		for (int i = 0; i < DLHDPFMLPLK.Count; i++)
		{
			DLHDPFMLPLK.get_Item(i).FLKDLAOBEKO.KJKHOEOBEPE(i == JFDBEBMJNEE);
		}
		for (int j = 0; j < APBCOBENELL.Count; j++)
		{
			APBCOBENELL.get_Item(j).AMMIGFJMANB(j != JFDBEBMJNEE);
		}
		if (lNAIGHBDKDM.EGHFJLKMDGJ == null)
		{
			switch (lNAIGHBDKDM.CJNHNOMOOOA)
			{
			case CCEGECBFMPB.DailyQuest:
				if (lNAIGHBDKDM.EGHFJLKMDGJ == null)
				{
					lNAIGHBDKDM.EGHFJLKMDGJ = new HEJPPLECNFB(lNAIGHBDKDM.FLKDLAOBEKO.GHHMGPGKEBD());
				}
				break;
			case CCEGECBFMPB.Cleanliness:
				if (lNAIGHBDKDM.EGHFJLKMDGJ == null)
				{
					lNAIGHBDKDM.EGHFJLKMDGJ = new EMCEKBNHDFA(lNAIGHBDKDM.FLKDLAOBEKO.GHHMGPGKEBD());
				}
				break;
			case CCEGECBFMPB.Flower:
				if (lNAIGHBDKDM.EGHFJLKMDGJ == null)
				{
					lNAIGHBDKDM.EGHFJLKMDGJ = new LODAHHODLNH(lNAIGHBDKDM.FLKDLAOBEKO.GHHMGPGKEBD());
				}
				break;
			}
		}
		lNAIGHBDKDM.EGHFJLKMDGJ?.IPPHGLHMOEI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MKKIEBOAPAL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close1");
		LLKJNOPPFOK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tab");
		DONKDKOAKNP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Vitality");
		GMGPNIEJIID = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Level");
		FMEKKJDDCFP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Flower");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
		MLMKNPCIAIB(BEPKGMHGKDF.OnCleanliness_RefreshMainUI, OOHEPKKFENF);
		MLMKNPCIAIB(BEPKGMHGKDF.OnCleanliness_CloseMainUI, GBCKOKBCFKD);
		Singleton<BNBBMLJDNKF>.Instance.BCBDMPDBEMG();
		ANGFFANMHKK(LCKNKHCCCKM());
	}

	private void LJPLLGHNKKN()
	{
		BPFLPEPFCEE mOJJDDMMIGE = Singleton<BKEHAFOPMIA>.Instance.MOJJDDMMIGE;
		if (mOJJDDMMIGE == null || mOJJDDMMIGE.ONCCNADKNHO != EECCAIEJDDD.Cleanliness)
		{
			return;
		}
		KGDLGLCNIIF kGDLGLCNIIF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.PartyItemsManager;
		if (kGDLGLCNIIF == null)
		{
			return;
		}
		GKCBAPJODHF dataById = LKPKEOCIFAI.DKNCNJIBOGH.GetDataById(mOJJDDMMIGE.OMLLHNECHED);
		if (dataById == null)
		{
			return;
		}
		if (dataById.MEOBLINMHAE == 1)
		{
			if (kGDLGLCNIIF.OMOJADDIPLE(mOJJDDMMIGE.OMLLHNECHED) == null)
			{
				Singleton<BKEHAFOPMIA>.Instance.KHELBGLBGMD();
			}
		}
		else if (dataById.MEOBLINMHAE == 2 && kGDLGLCNIIF.BMPKOJIDJHP(mOJJDDMMIGE.OMLLHNECHED) == null)
		{
			Singleton<BKEHAFOPMIA>.Instance.KHELBGLBGMD();
		}
	}
}
