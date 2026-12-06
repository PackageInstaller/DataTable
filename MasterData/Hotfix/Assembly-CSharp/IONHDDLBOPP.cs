using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Cutscene;
using GF2.Message;
using LogEngine;
using UnityEngine;
using Utage;

public class IONHDDLBOPP : IMHOCDOPHBO
{
	public class KIDMALPAHNE
	{
		public bool OFMAMAOICIF;

		public KIDMALPAHNE(bool HFEPAIDKKNO)
		{
			OFMAMAOICIF = HFEPAIDKKNO;
		}
	}

	[CompilerGenerated]
	private sealed class CNBEKBPKDGC
	{
		public IONHDDLBOPP _003C_003E4__this;

		public Action onComplete;

		public AdvEngineController advEngineController;

		public string[] plotId;

		internal void IHGAIBIICAM()
		{
			if (_003C_003E4__this.MAAAEGGLGON == _003C_003E4__this.KDAAKOENDAD - 1 || _003C_003E4__this.KDAAKOENDAD == 0)
			{
				onComplete();
				return;
			}
			if ((_003C_003E4__this.DCNOMECGFDO == POAGNKEACJG.EMBATTLE_AFTER || _003C_003E4__this.DCNOMECGFDO == POAGNKEACJG.EMBATTLE_BEFORE) && !_003C_003E4__this.CELMLDNPNDJ)
			{
				Singleton<AccountNetCmdHandler>.Instance.BJFLCFIHGBB(_003C_003E4__this.MJPPEOAKJFE.IHCHOJFOAAJ, _003C_003E4__this.MAAAEGGLGON);
			}
			IONHDDLBOPP iONHDDLBOPP = _003C_003E4__this;
			AdvEngineController iMOHCIIKBPF = advEngineController;
			string[] bHOGADKFOCF = plotId;
			int num = _003C_003E4__this.MAAAEGGLGON + 1;
			_003C_003E4__this.MAAAEGGLGON = num;
			iONHDDLBOPP.KKGLEBGLMLO(iMOHCIIKBPF, bHOGADKFOCF, num, onComplete);
		}

		public CNBEKBPKDGC()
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

	private GameObject HIGLIEHAPOC;

	private string AGKAFJHGEHA;

	private string DEIKFFINJAO;

	private int DDHCFKAHHAI;

	private string BFJLJLIKOCP;

	private string MEMLBIMHGEO;

	private POAGNKEACJG DCNOMECGFDO;

	private Action<Action, bool, bool> NBMEINEPCOJ;

	private Action<KIDMALPAHNE> NOAAAOPBEDD;

	private Dictionary<string, uint> GGNEIDIDMEI;

	private bool CELMLDNPNDJ;

	private bool BMNMCDOLLLN;

	private bool MIJOBIEIBDJ;

	public Action AAFICHJBFAP;

	private LLPHMABKIKL MJPPEOAKJFE;

	private JAFFCABNAIL LOFIJDPCMDE;

	private FKDNMALGPJJ IPFKKCBEAKH;

	private bool GBKHEHMGGDJ;

	private bool GNGMBMEMKMC;

	private AdvImportScenarios IDADMCFELPL;

	[CompilerGenerated]
	private int CNACMMEFDIF__BackingField;

	[CompilerGenerated]
	private int GMMEBDPCFJF__BackingField;

	[CompilerGenerated]
	private bool ABPAGJDGIKB__BackingField;

	[CompilerGenerated]
	private bool OIEOLHKEIGA__BackingField;

	public uint PGOIBKFGLIA => MJPPEOAKJFE.IHCHOJFOAAJ;

	public bool PEJGINFAFPM => GBKHEHMGGDJ;

	public bool NMHGBIHEKMN => BMNMCDOLLLN;

	public bool LHLEIFMFIDM => MIJOBIEIBDJ;

	public int MAAAEGGLGON
	{
		[CompilerGenerated]
		get
		{
			return CNACMMEFDIF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CNACMMEFDIF__BackingField = value;
		}
	}

	public int KDAAKOENDAD
	{
		[CompilerGenerated]
		get
		{
			return GMMEBDPCFJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GMMEBDPCFJF__BackingField = value;
		}
	}

	public bool ECACHAFPGOH
	{
		[CompilerGenerated]
		get
		{
			return ABPAGJDGIKB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ABPAGJDGIKB__BackingField = value;
		}
	}

	public bool KFCKJCKGPOE
	{
		[CompilerGenerated]
		get
		{
			return OIEOLHKEIGA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OIEOLHKEIGA__BackingField = value;
		}
	}

	[CompilerGenerated]
	private void HALMFKHICPA(JMONJFCHFJH CPDOALPIAEE, object LCHDHKPOFMB)
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JPNOPJHMLHB jPNOPJHMLHB)
		{
			jPNOPJHMLHB.PFOFMJEPBMC.SetActive(value: true);
		}
		if (!Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK() || DCNOMECGFDO != POAGNKEACJG.RESULT_BEFORE_SUCCESS)
		{
			if (BMNMCDOLLLN)
			{
				Singleton<KOOODOBOGBA>.Instance.GHGKDHJCBGK(NMBFAHLNFFF: true);
			}
			JHNFOKMOAPC();
		}
		NBMEINEPCOJ?.Invoke(null, GBKHEHMGGDJ, ECACHAFPGOH || KFCKJCKGPOE);
		CPDOALPIAEE.HHJFKIFEALP();
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
	}

	public void JHNFOKMOAPC(bool KOIOGLNOFPH = false)
	{
		try
		{
			KECMOMBLHJL.DDKKIEHMBEG = false;
			if (BMNMCDOLLLN | KOIOGLNOFPH)
			{
				if ((Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK() && DCNOMECGFDO == POAGNKEACJG.RESULT_BEFORE_SUCCESS) | KOIOGLNOFPH)
				{
					Singleton<KOOODOBOGBA>.Instance.GHGKDHJCBGK(NMBFAHLNFFF: true);
					if (DCNOMECGFDO != POAGNKEACJG.RESULT_BEFORE_SUCCESS || !MIJOBIEIBDJ)
					{
						Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default | KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
					}
				}
				if (Singleton<FBMILMFLJFI>.Instance.BINFDJMIGOI())
				{
					Singleton<FBMILMFLJFI>.Instance.LOMMDGKGONB(this);
				}
			}
			if (IDADMCFELPL != null)
			{
				AdvImportScenariosCreator.UnloadAssets();
				IDADMCFELPL = null;
			}
			CutsceneInstance.PPJGAIDNBAC();
		}
		catch (Exception ex)
		{
			Debug.LogError("卸载AVG发生异常：" + ex);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(301059u, null);
		LoggerHelper.Info($"[Tutorial] Avg CloseScene  FrameCount:{Time.frameCount}");
	}

	protected override void GDFIIIIBNKO()
	{
		DebugCenter.Instance.MLOELOEPCIB(1f);
		MJPPEOAKJFE = (LLPHMABKIKL)DMLAAAJAFLL.JOKJKBCBJAG("PlotId");
		LOFIJDPCMDE = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(MJPPEOAKJFE.BJHIGAPDGBP, ignoreEmpty: true);
		if (LOFIJDPCMDE == null)
		{
			IPFKKCBEAKH = LKPKEOCIFAI.LJHBBHBCDBE.GetDataById(MJPPEOAKJFE.BJHIGAPDGBP, ignoreEmpty: true);
			if (IPFKKCBEAKH != null)
			{
				GBKHEHMGGDJ = IPFKKCBEAKH.OAGMJOBOMEP == 5 || IPFKKCBEAKH.OAGMJOBOMEP == 6;
			}
		}
		else
		{
			GBKHEHMGGDJ = LOFIJDPCMDE.OAGMJOBOMEP == 5 || LOFIJDPCMDE.OAGMJOBOMEP == 6;
			GNGMBMEMKMC = LOFIJDPCMDE.NGDKPCNDGIK == 1;
		}
		DCNOMECGFDO = (POAGNKEACJG)DMLAAAJAFLL.JOKJKBCBJAG("AVGBattleState");
		NBMEINEPCOJ = (Action<Action, bool, bool>)DMLAAAJAFLL.JOKJKBCBJAG("OnComplete");
		CELMLDNPNDJ = (bool)DMLAAAJAFLL.JOKJKBCBJAG("SceneParams");
		BMNMCDOLLLN = ((bool?)DMLAAAJAFLL.JOKJKBCBJAG("AutoCloseAvg")) ?? false;
		MIJOBIEIBDJ = ((bool?)DMLAAAJAFLL.JOKJKBCBJAG("ReadAvgConfig")) ?? true;
		NOAAAOPBEDD = (Action<KIDMALPAHNE>)DMLAAAJAFLL.JOKJKBCBJAG("AvgEndInfoCB");
		GGNEIDIDMEI = new Dictionary<string, uint>();
		if (DMLAAAJAFLL.JOKJKBCBJAG("AvgParams") != null)
		{
			GGNEIDIDMEI = (Dictionary<string, uint>)DMLAAAJAFLL.JOKJKBCBJAG("AvgParams");
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
		Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default | KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JPNOPJHMLHB jPNOPJHMLHB)
		{
			jPNOPJHMLHB.PFOFMJEPBMC.SetActive(value: false);
		}
		Singleton<KOOODOBOGBA>.Instance.GHGKDHJCBGK(NMBFAHLNFFF: false);
		if (!GNGMBMEMKMC || !LHLEIFMFIDM)
		{
			AGKAFJHGEHA = CriWareAudioController.s_CurBGMSheet;
			DEIKFFINJAO = CriWareAudioController.s_CurBGMCue;
			BFJLJLIKOCP = CriWareAudioController.CurBGMSelector;
			MEMLBIMHGEO = CriWareAudioController.CurBGMLabel;
			CriWareAudioController.s_CurBGMSheet = string.Empty;
			CriWareAudioController.s_CurBGMCue = string.Empty;
			CriWareAudioController.CurBGMSelector = string.Empty;
			CriWareAudioController.CurBGMLabel = string.Empty;
			CriWareAudioController.AHLADIMICNF();
			if (CriWareAudioController.IMEHFOJFKKB != null)
			{
				CriWareAudioController.IMEHFOJFKKB.bgmSources.FirstOrDefault((ECFJENIIFGJ s) => s.BIOFEJMNAIB.cueName == "BGM_MainMenu" && s.BIOFEJMNAIB.cueSheet == "BGM_MainMenu")?.OFCHJEBIIKP();
			}
		}
		if (mCCHHLJGDBF is DBAKBFIAOEF || mCCHHLJGDBF is MCNJLOMGIPL)
		{
			JPNOPJHMLHB.NIGDOHHFOJD();
		}
		else
		{
			CriWareAudioController.NIFKNICFMKK();
		}
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: false);
		if (AdvEngineController.IMEHFOJFKKB != null)
		{
			try
			{
				AdvEngineController.IMEHFOJFKKB.AOOMJIOKDJI(((bool?)DMLAAAJAFLL.JOKJKBCBJAG("AvgCameraBackgroundClear")) ?? false);
				string[] array = null;
				_ = string.Empty;
				if (Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL == 0 && !string.IsNullOrEmpty(MJPPEOAKJFE.DGGEHBFKFJN) && MJPPEOAKJFE.DGGEHBFKFJN != MJPPEOAKJFE.DJAJFGJAAFC)
				{
					_ = $"{DMKMMCGGAKC.CN}_{MJPPEOAKJFE.IHCHOJFOAAJ}/{DMKMMCGGAKC.CN}_{MJPPEOAKJFE.IHCHOJFOAAJ}.scenarios.asset";
					array = MJPPEOAKJFE.DGGEHBFKFJN.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				}
				else
				{
					_ = $"{MJPPEOAKJFE.IHCHOJFOAAJ}/{MJPPEOAKJFE.IHCHOJFOAAJ}.scenarios.asset";
					array = MJPPEOAKJFE.DJAJFGJAAFC.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				}
				KDAAKOENDAD = array.Length;
				MAAAEGGLGON = Singleton<AccountNetCmdHandler>.Instance.CPJMPAJGJOB(MJPPEOAKJFE.IHCHOJFOAAJ);
				if (MAAAEGGLGON == 0 && (DCNOMECGFDO == POAGNKEACJG.EMBATTLE_AFTER || DCNOMECGFDO == POAGNKEACJG.EMBATTLE_BEFORE) && !CELMLDNPNDJ)
				{
					Singleton<AccountNetCmdHandler>.Instance.BJFLCFIHGBB(MJPPEOAKJFE.IHCHOJFOAAJ, -1);
				}
				IDADMCFELPL = AdvImportScenariosCreator.Create(array);
				AdvEngineController.IMEHFOJFKKB.GFNJKEABLFD.Scenarios = IDADMCFELPL;
				AdvEngineController.IMEHFOJFKKB.LMNDIBMPBNI();
				AdvEngineController.IMEHFOJFKKB.PLPPMFNOBAO.MessageWindowManager.AutoClose = BMNMCDOLLLN;
				AdvEngineController.IMEHFOJFKKB.PLPPMFNOBAO.MessageWindowManager.SetButton(MIJOBIEIBDJ);
				AdvEngineController.IMEHFOJFKKB.PLPPMFNOBAO.SoundManager.BgmVolume = DOIAAKIFOEE.LFAJGENDKND;
				AdvEngineController.IMEHFOJFKKB.PLPPMFNOBAO.SoundManager.SeVolume = DOIAAKIFOEE.BEKFODABDDP;
				AdvEngineController.IMEHFOJFKKB.PLPPMFNOBAO.SoundManager.VoiceVolume = DOIAAKIFOEE.BFGNNBJIFNA;
				KKGLEBGLMLO(AdvEngineController.IMEHFOJFKKB, array, MAAAEGGLGON, () =>
				{
					NIJCKENBIHJ();
				});
				LKMJADJGNNL lKMJADJGNNL = default;
				lKMJADJGNNL.DMHCKOJOPNN = MJPPEOAKJFE.IHCHOJFOAAJ;
				lKMJADJGNNL.CANLHBDBIBC = MJPPEOAKJFE.PAPJDGEPNMB;
				lKMJADJGNNL.PGOIBKFGLIA = MJPPEOAKJFE.PGOIBKFGLIA;
				lKMJADJGNNL.EHDNNEELLOF = MJPPEOAKJFE.PAPNJOHELJJ;
				lKMJADJGNNL.BAHAOJPLAEG = ((!Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL(lKMJADJGNNL.DMHCKOJOPNN)) ? 1u : 0u);
				lKMJADJGNNL.OFCHBADIANN = 1u;
				lKMJADJGNNL.AOJFJLPGCDP = (GGNEIDIDMEI.TryGetValue("interface_id", out var value) ? value : 0u);
				lKMJADJGNNL.IOKJMCCGMHO = 0u;
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryLog, null, lKMJADJGNNL);
			}
			catch (Exception)
			{
				NIJCKENBIHJ("Avg遇到异常，进入保护模式尝试跳过AVG");
			}
		}
		else
		{
			NIJCKENBIHJ("Avg没有找到AdvEngineController脚本，尝试跳过AVG");
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(301068u, MJPPEOAKJFE.IHCHOJFOAAJ);
	}

	public void ECGNALNEGOJ()
	{
		if (!AdvEngineController.IMEHFOJFKKB.PLPPMFNOBAO.IsEndScenario)
		{
			BMNMCDOLLLN = true;
			PBFFJGGCJIH.PBIKIAHCHJG();
			AdvEngineController.IMEHFOJFKKB.OMAAAOABIMI();
		}
		else
		{
			JHNFOKMOAPC(KOIOGLNOFPH: true);
		}
	}

	private void KKGLEBGLMLO(AdvEngineController IMOHCIIKBPF, string[] BHOGADKFOCF, int JFDBEBMJNEE, Action NBMEINEPCOJ)
	{
		CNBEKBPKDGC CS_0024_003C_003E8__locals21 = new CNBEKBPKDGC();
		CS_0024_003C_003E8__locals21._003C_003E4__this = this;
		CS_0024_003C_003E8__locals21.onComplete = NBMEINEPCOJ;
		CS_0024_003C_003E8__locals21.advEngineController = IMOHCIIKBPF;
		CS_0024_003C_003E8__locals21.plotId = BHOGADKFOCF;
		CS_0024_003C_003E8__locals21.advEngineController.KLNMDGINDBL(CS_0024_003C_003E8__locals21.plotId[JFDBEBMJNEE], 0, () =>
		{
			if (CS_0024_003C_003E8__locals21._003C_003E4__this.MAAAEGGLGON == CS_0024_003C_003E8__locals21._003C_003E4__this.KDAAKOENDAD - 1 || CS_0024_003C_003E8__locals21._003C_003E4__this.KDAAKOENDAD == 0)
			{
				CS_0024_003C_003E8__locals21.onComplete();
			}
			else
			{
				if ((CS_0024_003C_003E8__locals21._003C_003E4__this.DCNOMECGFDO == POAGNKEACJG.EMBATTLE_AFTER || CS_0024_003C_003E8__locals21._003C_003E4__this.DCNOMECGFDO == POAGNKEACJG.EMBATTLE_BEFORE) && !CS_0024_003C_003E8__locals21._003C_003E4__this.CELMLDNPNDJ)
				{
					Singleton<AccountNetCmdHandler>.Instance.BJFLCFIHGBB(CS_0024_003C_003E8__locals21._003C_003E4__this.MJPPEOAKJFE.IHCHOJFOAAJ, CS_0024_003C_003E8__locals21._003C_003E4__this.MAAAEGGLGON);
				}
				IONHDDLBOPP iONHDDLBOPP = CS_0024_003C_003E8__locals21._003C_003E4__this;
				AdvEngineController iMOHCIIKBPF = CS_0024_003C_003E8__locals21.advEngineController;
				string[] bHOGADKFOCF = CS_0024_003C_003E8__locals21.plotId;
				int num = CS_0024_003C_003E8__locals21._003C_003E4__this.MAAAEGGLGON + 1;
				CS_0024_003C_003E8__locals21._003C_003E4__this.MAAAEGGLGON = num;
				iONHDDLBOPP.KKGLEBGLMLO(iMOHCIIKBPF, bHOGADKFOCF, num, CS_0024_003C_003E8__locals21.onComplete);
			}
		});
	}

	[CompilerGenerated]
	private void OCBDOEDOGOD()
	{
		NIJCKENBIHJ();
	}

	public IONHDDLBOPP()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -108)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void BNMIMODLHDJ()
	{
	}

	public void HLJNCMNMHMN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1429u, HLJNCMNMHMN);
		JHNFOKMOAPC(KOIOGLNOFPH: true);
	}

	public void NIJCKENBIHJ(string MMIMCGDGAMJ = null)
	{
		if (!string.IsNullOrEmpty(MMIMCGDGAMJ))
		{
			Debug.LogError(MMIMCGDGAMJ);
		}
		object[] content = new object[2] { MJPPEOAKJFE.BJHIGAPDGBP, KFCKJCKGPOE };
		Singleton<MessageSystemEx>.Instance.SendMessage(3001u, null, content);
		KECMOMBLHJL.DDKKIEHMBEG = false;
		JMONJFCHFJH jMONJFCHFJH = null;
		if (!Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK() || DCNOMECGFDO != POAGNKEACJG.RESULT_BEFORE_SUCCESS)
		{
			_ = BMNMCDOLLLN;
			jMONJFCHFJH = Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default | KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		CriWareAudioController.OJNDGHBNPBB();
		if (GameRoot.Instance == null)
		{
			return;
		}
		if (DCNOMECGFDO != POAGNKEACJG.RESULT_BEFORE_SUCCESS)
		{
			if (!string.IsNullOrEmpty(AGKAFJHGEHA) && !string.IsNullOrEmpty(DEIKFFINJAO))
			{
				HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
				if (hNOIJIAPLAD == null || hNOIJIAPLAD.AINGHICAGKC == 0)
				{
					GameRoot.Instance.StartCoroutine(KECMOMBLHJL.LDNFGLPNJAP(AGKAFJHGEHA, DEIKFFINJAO, DDHCFKAHHAI, BFJLJLIKOCP, MEMLBIMHGEO));
				}
			}
			AGKAFJHGEHA = string.Empty;
			DEIKFFINJAO = string.Empty;
			DDHCFKAHHAI = 0;
			BFJLJLIKOCP = string.Empty;
			MEMLBIMHGEO = string.Empty;
		}
		if (!BMNMCDOLLLN)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(1429u, HLJNCMNMHMN);
		}
		LKMJADJGNNL lKMJADJGNNL = default;
		lKMJADJGNNL.DMHCKOJOPNN = MJPPEOAKJFE.IHCHOJFOAAJ;
		lKMJADJGNNL.CANLHBDBIBC = MJPPEOAKJFE.PAPJDGEPNMB;
		lKMJADJGNNL.PGOIBKFGLIA = MJPPEOAKJFE.PGOIBKFGLIA;
		lKMJADJGNNL.EHDNNEELLOF = MJPPEOAKJFE.PAPNJOHELJJ;
		lKMJADJGNNL.BAHAOJPLAEG = ((!Singleton<AccountNetCmdHandler>.Instance.CMPGHPJCHDL(lKMJADJGNNL.DMHCKOJOPNN)) ? 1u : 0u);
		lKMJADJGNNL.IGBHOCONEEK = ((ECACHAFPGOH || KFCKJCKGPOE) ? 1u : 0u);
		lKMJADJGNNL.OFCHBADIANN = 2u;
		lKMJADJGNNL.AOJFJLPGCDP = (GGNEIDIDMEI.TryGetValue("interface_id", out var value) ? value : 0u);
		lKMJADJGNNL.IOKJMCCGMHO = (ECACHAFPGOH ? 1u : 0u);
		if (DCNOMECGFDO == POAGNKEACJG.RESULT_BEFORE_SUCCESS || DCNOMECGFDO == POAGNKEACJG.RESULT_BEFORE_FAILED || DCNOMECGFDO == POAGNKEACJG.SETTLE_BEFORE_SUCCESS || DCNOMECGFDO == POAGNKEACJG.SETTLE_BEFORE_FAILED)
		{
			lKMJADJGNNL.GPLMJDMLKJA = lKMJADJGNNL.IGBHOCONEEK;
		}
		else if (DCNOMECGFDO == POAGNKEACJG.EMBATTLE_AFTER || DCNOMECGFDO == POAGNKEACJG.EMBATTLE_BEFORE)
		{
			lKMJADJGNNL.EMKDAPOEPHI = lKMJADJGNNL.IGBHOCONEEK;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StageStoryLog, null, lKMJADJGNNL);
		KIDMALPAHNE obj = new KIDMALPAHNE(KFCKJCKGPOE);
		NOAAAOPBEDD?.Invoke(obj);
		if (jMONJFCHFJH != null)
		{
			JMONJFCHFJH jMONJFCHFJH2 = NJAHFIIIBEB.CEEEABDKJKP.GEPGPCLFDMP(Singleton<NJAHFIIIBEB>.Instance, (JMONJFCHFJH CPDOALPIAEE, object LCHDHKPOFMB) =>
			{
				if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JPNOPJHMLHB jPNOPJHMLHB)
				{
					jPNOPJHMLHB.PFOFMJEPBMC.SetActive(value: true);
				}
				if (!Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK() || DCNOMECGFDO != POAGNKEACJG.RESULT_BEFORE_SUCCESS)
				{
					if (BMNMCDOLLLN)
					{
						Singleton<KOOODOBOGBA>.Instance.GHGKDHJCBGK(NMBFAHLNFFF: true);
					}
					JHNFOKMOAPC();
				}
				NBMEINEPCOJ?.Invoke(null, GBKHEHMGGDJ, ECACHAFPGOH || KFCKJCKGPOE);
				CPDOALPIAEE.HHJFKIFEALP();
			}, null, null, null);
			jMONJFCHFJH2.CNBIGEOONOG(jMONJFCHFJH);
			Singleton<NJAHFIIIBEB>.Instance.KDOJKMKHMGB(jMONJFCHFJH2);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
			JHNFOKMOAPC();
			if (Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK() && DCNOMECGFDO == POAGNKEACJG.RESULT_BEFORE_SUCCESS)
			{
				NBMEINEPCOJ?.Invoke(null, GBKHEHMGGDJ, ECACHAFPGOH || KFCKJCKGPOE);
			}
			else
			{
				NBMEINEPCOJ?.Invoke(null, GBKHEHMGGDJ, ECACHAFPGOH || KFCKJCKGPOE);
			}
		}
		AAFICHJBFAP?.Invoke();
		Singleton<MessageSystemEx>.Instance.SendMessage(1411u, null);
	}
}
