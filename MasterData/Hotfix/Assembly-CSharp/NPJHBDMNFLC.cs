using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.BattleRecorder;
using GF2.Data;
using GF2.Message;
using LogEngine;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;

public class NPJHBDMNFLC : NLJMIDDLAFP, HLACNAGOBOE
{
	public enum GKEPLFELMOF
	{
		PreloadCombatGrid,
		PreloadUIAssets,
		WaitPreloadUIAssets,
		PreloadCutscene,
		WaitPreloadCutscene,
		PreloadDelayGun,
		WaitPreloadDelayGun,
		WaitForReConnectLogic,
		WaitForReConnectView
	}

	public enum BKBFEFPGJBG
	{
		Nono,
		AllClose,
		AllOpen
	}

	[CompilerGenerated]
	private sealed class BBLKJNFJPOE
	{
		public NPJHBDMNFLC _003C_003E4__this;

		public PHKICOOEBGF[] arrayGuns;

		public BJKCBLHBPGJ[] robots;

		public BBLKJNFJPOE()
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

		internal void EEICFDKLAGI(Action action, bool skipAll)
		{
			_003C_003E4__this.HDFMLNKODNM(arrayGuns, robots);
		}
	}

	protected LFALJOKFAAA KHGBPEGKANO;

	protected readonly bool IIFBGFFANJH;

	protected readonly bool JLGHNHGPALI;

	protected bool BFELPKPMLGC;

	protected JMONJFCHFJH HOBPHGEMOFK;

	protected readonly bool OMMLMKKFKGF;

	protected readonly bool FGPHCHIIGJA;

	private StageBattle IPMBEIANCGP;

	protected GKEPLFELMOF KDEGLMCLHJP;

	public GameObject OLOLHIOJJLK;

	private StageBattle FJFCNJHFGLO;

	public Dictionary<uint, EANOBKBEAIO> JMDNKJLKGOD = new Dictionary<uint, EANOBKBEAIO>();

	public List<PHJFDFENHNC> EDJELCBNMHO = new List<PHJFDFENHNC>();

	public Dictionary<uint, HFMDMMDOOMO> CLMNCJLHFJK = new Dictionary<uint, HFMDMMDOOMO>();

	public Dictionary<uint, HCMEGELGGDA> GKFGOGOINOH = new Dictionary<uint, HCMEGELGGDA>();

	protected List<uint> MFAGHMKKPBB = new List<uint>();

	protected uint PDMGHJDLOIH;

	public bool KAMIONFMJMH => OMMLMKKFKGF;

	public LFALJOKFAAA OCCCBMACGKD => KHGBPEGKANO;

	public StageBattle GKEIOKFAKAH => FJFCNJHFGLO;

	protected virtual void CKLOCACLAFG(PHKICOOEBGF[] MJBCLIGOCKL, BJKCBLHBPGJ[] APLHFKABIOE)
	{
		CLPLMGMNIEC aOOMDAPOHIG = null;
		bool jONNAIKEHOB = false;
		if (Singleton<GNFEOOODKEA>.Instance.FPJKCIBFKMI)
		{
			aOOMDAPOHIG = Singleton<GNFEOOODKEA>.Instance;
			jONNAIKEHOB = Singleton<GNFEOOODKEA>.Instance.HDMHBCMFFHN;
		}
		Singleton<MFLIDGNAOFD>.Instance.ECGAKGMMKLK(MJBCLIGOCKL, MFAGHMKKPBB, APLHFKABIOE, aOOMDAPOHIG, jONNAIKEHOB, PDMGHJDLOIH, JJPFELPADHE);
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(600u, JIGIJDBDOJJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(541u, KPGMIPEDLLD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(672u, ECPMPKNEJGB);
	}

	[CompilerGenerated]
	private void IGCDEHAMCBP(Action ACCGGGPIHAM, bool GODGGLGHBJI)
	{
		if (!IIFBGFFANJH)
		{
			if (OMMLMKKFKGF)
			{
				BMPDLIFDLDE();
			}
			else
			{
				IPNCPAEOHNE();
			}
		}
		HNPDKPBBNJF.CKHGCCLDHFA("预部署界面前");
	}

	[CompilerGenerated]
	private void NBALMALNDNG(bool NBGPKFCBCMC)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101133u, this);
	}

	protected virtual void BPIGNNOPBEM()
	{
		JMKPNDIKBPI();
		Singleton<MessageSystemEx>.Instance.SendMessage(301006u, (Action<bool>)((bool NBGPKFCBCMC) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101133u, this);
		}), PLIAKPIMEOB.BJHIGAPDGBP);
	}

	public void DJIOFOCGBIM(IReadOnlyList<PHKICOOEBGF> MJBCLIGOCKL, BJKCBLHBPGJ[] APLHFKABIOE)
	{
		EHPBLKONKNC(MJBCLIGOCKL, APLHFKABIOE);
		List<string> list = new List<string>();
		for (int i = 0; i < MJBCLIGOCKL.Count; i++)
		{
			list.Add("commonskill_Transfer_01_Up");
			list.Add("commonskill_Transfer_01_Down");
		}
		Singleton<INILNBIPACN>.Instance.DJCMMCOFOPJ<EFHAFGNGNDK>(list);
	}

	protected override void FEOCDAPELPG()
	{
		NKKIJGDCLGA.PGPEKBDFAJF(MNMDFEKCDNE.transform, PLIAKPIMEOB);
		base.FEOCDAPELPG();
		FMACPHOOEBB();
	}

	private string[][] HAMLAFHOOKA(string PIAEFFMFLIE)
	{
		List<string[]> list = new List<string[]>();
		string[] array = PIAEFFMFLIE.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		string[][] array2 = new string[array.Length][];
		string[] array3 = array;
		foreach (string text in array3)
		{
			list.Add(text.Split(FOLNGIKNDAM.JCPGMGCIBNJ));
		}
		for (int j = 0; j < array.Length; j++)
		{
			array2[j] = new string[2];
			for (int k = 0; k < 2; k++)
			{
				switch (k)
				{
				case 0:
					array2[j][k] = list.get_Item(j)[0];
					break;
				case 1:
					array2[j][k] = list.get_Item(j)[2];
					break;
				}
			}
		}
		return array2;
	}

	public override void GLLPCMMAMDM()
	{
		base.GLLPCMMAMDM();
		Singleton<OGNDAJIEOHA>.Instance.JEPIDOGOOKG(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, FMDHHEJLPML: false);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OLOLHIOJJLK);
	}

	protected void EHPBLKONKNC(IReadOnlyList<PHKICOOEBGF> MJBCLIGOCKL, BJKCBLHBPGJ[] APLHFKABIOE)
	{
		BBLKJNFJPOE CS_0024_003C_003E8__locals7 = new BBLKJNFJPOE();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.robots = APLHFKABIOE;
		BFNMHCFDELN = JNPLIJFMHMB.eStart;
		CS_0024_003C_003E8__locals7.arrayGuns = MJBCLIGOCKL.ToArray();
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
		if (!IIFBGFFANJH && (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0 || Singleton<AccountNetCmdHandler>.Instance.PPBJMIGBHAO(PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.EMBATTLE_AFTER)))
		{
			KECMOMBLHJL.MJCGJPPMLNB(PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.EMBATTLE_AFTER, (Action action, bool skipAll) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.HDFMLNKODNM(CS_0024_003C_003E8__locals7.arrayGuns, CS_0024_003C_003E8__locals7.robots);
			});
		}
		else
		{
			CS_0024_003C_003E8__locals7.EEICFDKLAGI(null, skipAll: false);
		}
	}

	public override int CNPBKPOBKKB()
	{
		LoggerHelper.Info($"### m_PreloadStep = {KDEGLMCLHJP} FrameCount = {Time.frameCount}");
		switch (KDEGLMCLHJP)
		{
		case GKEPLFELMOF.PreloadCombatGrid:
			LODIPHHGMFE.CNPBKPOBKKB(PLIAKPIMEOB, BNFDLPKJGHE);
			Singleton<BACPBJAAMDE>.Instance.CKJMPBMDOBD();
			Singleton<BPKKMBMFOFD>.Instance.GJHMPMOHEGO();
			Singleton<IMMEAJFCEDG>.Instance.CKJMPBMDOBD();
			LKPKEOCIFAI.IIJJLHEJDJG.GetDataById(100001L, ignoreEmpty: true);
			KDEGLMCLHJP = GKEPLFELMOF.PreloadUIAssets;
			return 20;
		case GKEPLFELMOF.PreloadUIAssets:
			if (PLIAKPIMEOB.PAPJDGEPNMB == 12)
			{
				Singleton<KOOODOBOGBA>.Instance.EBBLDIHOAAK(LODPNJFOIBN.BattleSettingPanel);
				Singleton<KOOODOBOGBA>.Instance.EBBLDIHOAAK(LODPNJFOIBN.UICombatMainPanel);
				KDEGLMCLHJP++;
				return 30;
			}
			Singleton<KOOODOBOGBA>.Instance.EBBLDIHOAAK(LODPNJFOIBN.UIEmbattlePanel);
			PKFDEHGGJHI();
			KDEGLMCLHJP = GKEPLFELMOF.WaitPreloadUIAssets;
			return 30;
		case GKEPLFELMOF.WaitPreloadUIAssets:
			KDEGLMCLHJP = GKEPLFELMOF.PreloadCutscene;
			CriWareAudioController.BEHCKLGMFBG();
			JDBOEGLHBBG.IMEHFOJFKKB.BDCENMHBNCM(PLIAKPIMEOB);
			JDBOEGLHBBG.IMEHFOJFKKB.CCBOFKCDEOD(PLIAKPIMEOB);
			return 35;
		case GKEPLFELMOF.PreloadCutscene:
			if (Singleton<HAMNFKMOPPG>.Instance.HAFOCBAPGPP)
			{
				Singleton<HAMNFKMOPPG>.Instance.NJLFAPLAEGL();
			}
			KDEGLMCLHJP = GKEPLFELMOF.WaitPreloadCutscene;
			return 40;
		case GKEPLFELMOF.WaitPreloadCutscene:
			if (!Singleton<HAMNFKMOPPG>.Instance.HAFOCBAPGPP || Singleton<HAMNFKMOPPG>.Instance.DLHFBFMFEAJ)
			{
				KDEGLMCLHJP = GKEPLFELMOF.PreloadDelayGun;
			}
			return 50;
		case GKEPLFELMOF.PreloadDelayGun:
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KIFNFHFHAHE();
			KDEGLMCLHJP = GKEPLFELMOF.WaitPreloadDelayGun;
			return 55;
		case GKEPLFELMOF.WaitPreloadDelayGun:
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.GOKNJPFNADH)
			{
				KDEGLMCLHJP = GKEPLFELMOF.WaitForReConnectLogic;
			}
			return 60;
		case GKEPLFELMOF.WaitForReConnectLogic:
			if (IIFBGFFANJH)
			{
				if (HOBPHGEMOFK == null)
				{
					HOBPHGEMOFK = Singleton<OGNDAJIEOHA>.Instance.KBJEEOMGKAI();
				}
				if (HOBPHGEMOFK.CHBHOPHEGHL())
				{
					if (!BFELPKPMLGC)
					{
						BFELPKPMLGC = true;
						JEECCCJOABN(() =>
						{
							KDEGLMCLHJP++;
						});
						Singleton<MessageSystemEx>.Instance.AddListener(699u, HPMDDOJEEIM);
					}
					else
					{
						Update();
					}
				}
			}
			else
			{
				KDEGLMCLHJP++;
			}
			return 70;
		case GKEPLFELMOF.WaitForReConnectView:
			if (IIFBGFFANJH)
			{
				Update();
			}
			else
			{
				KDEGLMCLHJP++;
			}
			return 80;
		default:
			return 100;
		}
	}

	public override void HOKBKJCEMDF()
	{
		base.HOKBKJCEMDF();
		MEPEGIKJGCD = new JEDDCELOEPH();
		MEPEGIKJGCD.LPGHBBNLIFA(LEADNIFHFPD.EMLACPILNKI(), PLIAKPIMEOB, MNMDFEKCDNE, Singleton<OGNDAJIEOHA>.Instance.DCPOKIOEPFN);
		Singleton<BACPBJAAMDE>.Instance.KMBGIGKJHGD();
		Singleton<BACPBJAAMDE>.Instance.JFPODIIIECH();
	}

	public void HDFMLNKODNM(PHKICOOEBGF[] MJBCLIGOCKL, BJKCBLHBPGJ[] APLHFKABIOE)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(301004u, PLIAKPIMEOB.BJHIGAPDGBP);
		KHGBPEGKANO.KBJEEOMGKAI();
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			NPCAFHLDILF(MJBCLIGOCKL, APLHFKABIOE);
		}
		else
		{
			CKLOCACLAFG(MJBCLIGOCKL, APLHFKABIOE);
		}
	}

	public virtual void MFENAKJBOEH(List<uint> CKGCAOMHEGM, uint JBPMFCIHKIC = 0u)
	{
		if (CKGCAOMHEGM == null || PLIAKPIMEOB.FHKBAMLPNOG)
		{
			return;
		}
		MFAGHMKKPBB.Clear();
		foreach (uint item in CKGCAOMHEGM)
		{
			if (!MFAGHMKKPBB.Contains(item) || item == 0)
			{
				MFAGHMKKPBB.Add(item);
			}
		}
		PDMGHJDLOIH = JBPMFCIHKIC;
	}

	protected unsafe virtual void KPGMIPEDLLD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		int num = (int)IHIJNGMLPPK.PGLIFEADPLM;
		LoggerHelper.Info($"收到 into stage 消息, ret code 为 {num}");
		if (num == -1000001)
		{
			BFNMHCFDELN = JNPLIJFMHMB.eStart;
			EFPAFAJKLJK();
			return;
		}
		Debug.LogError("战斗StageInto发送失败OnStageIntoResponded" + num);
		if (num == -13150 || num == -13001)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(103117), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
			{
				//IL_0002: Invalid comparison between Unknown and I8
				if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}, (object o) =>
			{
				//IL_0002: Invalid comparison between Unknown and I8
				if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			});
		}
		else if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
		}
	}

	protected override void FMACPHOOEBB()
	{
		base.FMACPHOOEBB();
		IHNICLNKPGL();
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(600u, JIGIJDBDOJJ);
		Singleton<MessageSystemEx>.Instance.AddListener(541u, KPGMIPEDLLD);
		Singleton<MessageSystemEx>.Instance.AddListener(672u, ECPMPKNEJGB);
	}

	public override void Update()
	{
		base.Update();
		switch (BFNMHCFDELN)
		{
		case JNPLIJFMHMB.eNone:
		case JNPLIJFMHMB.eLoading:
		case JNPLIJFMHMB.eAVG:
			break;
		case JNPLIJFMHMB.Reconnecting:
		{
			int num = 5;
			while (num > 0)
			{
				num--;
				EINLJKCLLCC.IBMHAOFCNAA();
				LEADNIFHFPD.Update();
			}
			break;
		}
		case JNPLIJFMHMB.eCutSceneShow:
			if (!Singleton<HAMNFKMOPPG>.Instance.OIFHJCBGEOI && !IIFBGFFANJH)
			{
				BPIGNNOPBEM();
			}
			EINLJKCLLCC.IBMHAOFCNAA();
			AAIPLOHGODN();
			HNMCGPHDKCP();
			break;
		case JNPLIJFMHMB.eEmbattle:
		case JNPLIJFMHMB.eUpdate:
			EINLJKCLLCC.IBMHAOFCNAA();
			AAIPLOHGODN();
			HNMCGPHDKCP();
			break;
		case JNPLIJFMHMB.eEnd:
			HNMCGPHDKCP();
			break;
		case JNPLIJFMHMB.eInit:
		case JNPLIJFMHMB.eStart:
			break;
		}
	}

	[CompilerGenerated]
	internal static List<uint> HLBIBEKGDIG(uint MHNEDBJJAJC)
	{
		KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(MHNEDBJJAJC);
		if (dataById == null)
		{
			return null;
		}
		List<uint> list = new List<uint>();
		list.Add(dataById.CJLMGGHBLBA);
		list.AddRange(dataById.ODBKPMEJLCO);
		return list;
	}

	private void HPMDDOJEEIM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(699u, HPMDDOJEEIM);
		KDEGLMCLHJP++;
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
		if (!IIFBGFFANJH && (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0 || Singleton<AccountNetCmdHandler>.Instance.PPBJMIGBHAO(PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.EMBATTLE_BEFORE)))
		{
			KECMOMBLHJL.MJCGJPPMLNB(PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.EMBATTLE_BEFORE, (Action ACCGGGPIHAM, bool GODGGLGHBJI) =>
			{
				if (!IIFBGFFANJH)
				{
					if (OMMLMKKFKGF)
					{
						BMPDLIFDLDE();
					}
					else
					{
						IPNCPAEOHNE();
					}
				}
				HNPDKPBBNJF.CKHGCCLDHFA("预部署界面前");
			});
		}
		else
		{
			IGCDEHAMCBP(null, GODGGLGHBJI: false);
		}
	}

	public void NPCAFHLDILF(PHKICOOEBGF[] MJBCLIGOCKL, BJKCBLHBPGJ[] APLHFKABIOE)
	{
		FCLLMKKDFJD fCLLMKKDFJD = new FCLLMKKDFJD();
		foreach (PHKICOOEBGF pHKICOOEBGF in MJBCLIGOCKL)
		{
			EANOBKBEAIO eANOBKBEAIO = JMDNKJLKGOD.get_Item((uint)pHKICOOEBGF.KOPEKKOAHAD);
			eANOBKBEAIO.DOHHHKIDDEJ.AFALBEJNOGK.NDOJOCLFNJM = pHKICOOEBGF.ALHBKKJKIEO;
			eANOBKBEAIO.DOHHHKIDDEJ.AFALBEJNOGK.GOKKPHDNOII.PJOFGPJCPND.AddRange(eANOBKBEAIO.CFHEFFFFADK);
			fCLLMKKDFJD.JMBPCDFFAIA.Add(eANOBKBEAIO.DOHHHKIDDEJ);
		}
		PEGMCKGFJHN pEGMCKGFJHN = LEADNIFHFPD?.AKKOFPMMLNN?.EEJDOMEICDN?.JHIODGDLCPC;
		if (pEGMCKGFJHN != null)
		{
			FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP eKIHNDPNNNP = new FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP();
			eKIHNDPNNNP.NPEBCGMOLHB = pEGMCKGFJHN.Clone();
			fCLLMKKDFJD.JMBPCDFFAIA.Add(eKIHNDPNNNP);
		}
		else
		{
			COFKOADEIAK cOFKOADEIAK = LEADNIFHFPD;
			if (cOFKOADEIAK != null && cOFKOADEIAK.AKKOFPMMLNN?.EEJDOMEICDN?.FPGADNOMKNJ.Count > 0)
			{
				FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP eKIHNDPNNNP2 = new FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP();
				eKIHNDPNNNP2.NPEBCGMOLHB = new PEGMCKGFJHN();
				eKIHNDPNNNP2.NPEBCGMOLHB.FIBJGOPMPBK = new LFDNCDBCDAB();
				for (int j = 1; j <= 6; j++)
				{
					eKIHNDPNNNP2.NPEBCGMOLHB.FIBJGOPMPBK.OPPJLAANDMD.Add(j, 200);
				}
				List<int> list = LEADNIFHFPD.AKKOFPMMLNN.EEJDOMEICDN.FPGADNOMKNJ;
				for (int k = 0; k < 3 && k < list.Count; k++)
				{
					BMGAHDAOKGN bMGAHDAOKGN = new BMGAHDAOKGN();
					bMGAHDAOKGN.BJHIGAPDGBP = (uint)list.get_Item(k);
					eKIHNDPNNNP2.NPEBCGMOLHB.HBIMIOOGKMF.Add(bMGAHDAOKGN);
				}
				fCLLMKKDFJD.JMBPCDFFAIA.Add(eKIHNDPNNNP2);
			}
		}
		fCLLMKKDFJD.ABJMHMEFHOE = DFPALOMGKIL.Player1;
		FJFCNJHFGLO.Camps.Add(fCLLMKKDFJD);
		FCLLMKKDFJD fCLLMKKDFJD2 = new FCLLMKKDFJD();
		foreach (KeyValuePair<uint, HFMDMMDOOMO> item in CLMNCJLHFJK)
		{
			FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP eKIHNDPNNNP3 = new FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP();
			eKIHNDPNNNP3.DMDLFEDPPDD = item.Value;
			fCLLMKKDFJD2.JMBPCDFFAIA.Add(eKIHNDPNNNP3);
			if (GKFGOGOINOH.TryGetValue(item.Key, out var value))
			{
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PBMJDBPOFGF(value);
				value.GCOIBHGFMOC();
			}
		}
		fCLLMKKDFJD2.ABJMHMEFHOE = DFPALOMGKIL.Player2;
		FJFCNJHFGLO.Camps.Add(fCLLMKKDFJD2);
		if (APLHFKABIOE != null)
		{
			FCLLMKKDFJD fCLLMKKDFJD3 = new FCLLMKKDFJD
			{
				ABJMHMEFHOE = DFPALOMGKIL.Player4
			};
			foreach (BJKCBLHBPGJ bJKCBLHBPGJ in APLHFKABIOE)
			{
				KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(bJKCBLHBPGJ.OLBLDAPHLBF);
				uint num = EBGNGOGPDFO(PLIAKPIMEOB, dataById);
				FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP eKIHNDPNNNP4 = new FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP();
				GHAIJHLMINJ gHAIJHLMINJ = new GHAIJHLMINJ();
				gHAIJHLMINJ.PJOFGPJCPND.AddRange(HLBIBEKGDIG((uint)bJKCBLHBPGJ.OLBLDAPHLBF));
				LFDNCDBCDAB lFDNCDBCDAB = new LFDNCDBCDAB();
				if (dataById != null)
				{
					JDKDNHKCDMF jDKDNHKCDMF = LKPKEOCIFAI.DMEFAEJNMPN(dataById.EOOJNLOIJMP, (int)num);
					if (jDKDNHKCDMF != null)
					{
						PropertyData dataById2 = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(jDKDNHKCDMF.FOFDDIEMHCJ);
						foreach (DevelopProperty value2 in Enum.GetValues(typeof(DevelopProperty)))
						{
							PropertyInfo property = typeof(PropertyData).GetProperty(value2.ToString());
							if (property != null)
							{
								int num2 = (int)Convert.ChangeType(property.GetValue(dataById2), typeof(int));
								if (num2 != 0)
								{
									lFDNCDBCDAB.OPPJLAANDMD.Add((int)value2, num2);
								}
							}
						}
					}
				}
				eKIHNDPNNNP4.ADFFFMHNKHN = new ODKPLNMHIDK
				{
					BJHIGAPDGBP = (uint)bJKCBLHBPGJ.OLBLDAPHLBF,
					CBLHHMLLKCE = num,
					PBOFKOCKLIM = (uint)bJKCBLHBPGJ.OLBLDAPHLBF,
					NDOJOCLFNJM = bJKCBLHBPGJ.ALHBKKJKIEO,
					PJOFGPJCPND = gHAIJHLMINJ,
					FIBJGOPMPBK = lFDNCDBCDAB,
					HLOBBFGOMMH = "(0.0,0.0,0.0)",
					PBPNNJGLFPB = 0u
				};
				fCLLMKKDFJD3.JMBPCDFFAIA.Add(eKIHNDPNNNP4);
			}
			FJFCNJHFGLO.Camps.Add(fCLLMKKDFJD3);
		}
		LEADNIFHFPD.BFDANJGANNM(FJFCNJHFGLO, EDJELCBNMHO);
		GKFGOGOINOH.Clear();
		KPGMIPEDLLD(new DNJBEJGCEKM(0u, -1000001, null));
	}

	protected virtual void IHNICLNKPGL()
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			FJFCNJHFGLO = new StageBattle();
			FJFCNJHFGLO.Id = BitConverter.ToInt64(Guid.NewGuid().ToByteArray(), 0);
			FJFCNJHFGLO.StcStageId = PLIAKPIMEOB.IHCHOJFOAAJ;
			FJFCNJHFGLO.StageClass = (INMIOHIAHLM)PLIAKPIMEOB.BDJMJJMOJBK;
			FJFCNJHFGLO.RandomSeed = DateTimeOffset.Now.ToUnixTimeSeconds();
			FJFCNJHFGLO.Side = DFPALOMGKIL.Player1;
			FJFCNJHFGLO.UserSides[Singleton<AccountNetCmdHandler>.Instance.GetUID()] = DFPALOMGKIL.Player1;
			LEADNIFHFPD.BFDANJGANNM(FJFCNJHFGLO, (StageOther)null);
			BFNMHCFDELN = JNPLIJFMHMB.eEmbattle;
		}
		else
		{
			Singleton<MFLIDGNAOFD>.Instance.CIPPLHGGIMD(PLIAKPIMEOB.IHCHOJFOAAJ, JJPFELPADHE, BPGBGHNBPBI);
		}
	}

	protected unsafe virtual void JEECCCJOABN(Action LBMGENDDBAI)
	{
		DOIAAKIFOEE.CDOEENKJAPJ();
		LEADNIFHFPD.PCFIINPLMKD.IJNIAEPFPLK(LEADNIFHFPD.AKKOFPMMLNN);
		if (((ENDPDEKKAJM)new GHFHPHDBMKO(FFHMEDHDOCG.AFCJHBHEIOE())).KHKKDBDAEGM(out NBCRecorder JEBLCNHOKLF))
		{
			LJLLGHNNJOP(JEBLCNHOKLF, LBMGENDDBAI);
			return;
		}
		LBMGENDDBAI?.Invoke();
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(305), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, (object o) =>
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*OpCode not supported: DebugBreak*/;
			if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = null;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	[CompilerGenerated]
	private void EHDEOEACMIB()
	{
		KDEGLMCLHJP++;
	}

	private void BMPDLIFDLDE()
	{
		LEADNIFHFPD.BFDANJGANNM(IPMBEIANCGP, BPGBGHNBPBI);
		FMACPHOOEBB();
		EFPAFAJKLJK();
	}

	public override void GCOIBHGFMOC()
	{
		ALFCODKNEDA();
		KHGBPEGKANO?.GCOIBHGFMOC();
		MFAGHMKKPBB?.Clear();
		MFAGHMKKPBB = null;
		Singleton<HAMNFKMOPPG>.Instance.GCOIBHGFMOC();
		base.GCOIBHGFMOC();
	}

	private void JIGIJDBDOJJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		int num = (int)IHIJNGMLPPK.PGLIFEADPLM;
		LoggerHelper.Info($"收到 start stage 消息, ret code 为 {num}");
		if (num == -1000001)
		{
			BFNMHCFDELN = JNPLIJFMHMB.eEmbattle;
		}
		if (BPGBGHNBPBI != null && BPGBGHNBPBI.Guild != null)
		{
			LEADNIFHFPD.AKKOFPMMLNN.EEJDOMEICDN.MOBOAONGKPB = BPGBGHNBPBI.Guild.MFLABPHCKND;
			LEADNIFHFPD.AKKOFPMMLNN.EEJDOMEICDN.LKDMCCOBCAC = BPGBGHNBPBI.Guild.MFLABPHCKND;
		}
	}

	public override void PPBPGJPKPJB()
	{
		base.PPBPGJPKPJB();
		if (Singleton<HAMNFKMOPPG>.Instance.IGKOOOOOGKO)
		{
			BFNMHCFDELN = JNPLIJFMHMB.eCutSceneShow;
			Singleton<HAMNFKMOPPG>.Instance.OIFHJCBGEOI = true;
			CriWareAudioController.IHFGPPKGHDL(AIHNDAKLADB: true);
		}
		else if (!IIFBGFFANJH)
		{
			BPIGNNOPBEM();
		}
	}

	protected override void FKMNHDAJJEB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		base.FKMNHDAJJEB(IHIJNGMLPPK);
		ALFCODKNEDA();
	}

	protected virtual void JMKPNDIKBPI()
	{
		DOIAAKIFOEE.CDOEENKJAPJ();
		if (!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton) && PLIAKPIMEOB.PAPJDGEPNMB == 12)
		{
			IReadOnlyList<PHKICOOEBGF> mJBCLIGOCKL = Singleton<MFLIDGNAOFD>.Instance.MCIBMOFBCPM(PLIAKPIMEOB);
			DJIOFOCGBIM(mJBCLIGOCKL, null);
			return;
		}
		BFNMHCFDELN = JNPLIJFMHMB.eEmbattle;
		KHGBPEGKANO.BPIGNNOPBEM(PLIAKPIMEOB, MEFJMGAHFDG, GGOAFPJADHM, this, MELHJAGDAJC);
		Singleton<BACPBJAAMDE>.Instance.KMBGIGKJHGD();
		JDBOEGLHBBG.IMEHFOJFKKB.GOOEOHILBAO();
		if (!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
		{
			return;
		}
		Singleton<JPNCPBHPNLA>.Instance.GDEDAMDAILN(PLIAKPIMEOB.BJHIGAPDGBP);
		JMDNKJLKGOD.Clear();
		foreach (EOICOPLMKAL item in Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL)
		{
			EANOBKBEAIO eANOBKBEAIO = new EANOBKBEAIO();
			FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP eKIHNDPNNNP = new FCLLMKKDFJD.ALMJDIMLMKA.EKIHNDPNNNP();
			eKIHNDPNNNP.AFALBEJNOGK = new LLFAEHDEFDG();
			item.DHANAGEHHOM.JPDMBBLKAOK = new CEAEFDODDFO.HDOKLJCEFMP.FBMMGAMDBOK();
			item.DHANAGEHHOM.JPDMBBLKAOK.CNJPLDLMLKO = Singleton<KOBBPNOHLFJ>.Instance.HGDIFEELNNH(item.DHANAGEHHOM.HOHEFNPLCLH).LNFLJEKNLOI;
			eKIHNDPNNNP.AFALBEJNOGK.JKOHLEAJKCF = item.DHANAGEHHOM;
			eKIHNDPNNNP.AFALBEJNOGK.GOKKPHDNOII = new GHAIJHLMINJ();
			if (item.DMJJIOJFMPI != null)
			{
				eKIHNDPNNNP.AFALBEJNOGK.GOKKPHDNOII.PJOFGPJCPND.Add(item.DMJJIOJFMPI.IHCHOJFOAAJ);
			}
			PropertyData dataById = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(item.KHPNDKKKENF.FOFDDIEMHCJ);
			eKIHNDPNNNP.AFALBEJNOGK.GOKKPHDNOII.PJOFGPJCPND.AddRange(item.AIKMAMJMDAH.DOBLPHAOLEE);
			eKIHNDPNNNP.AFALBEJNOGK.OPPJLAANDMD = new Property();
			eKIHNDPNNNP.AFALBEJNOGK.FIBJGOPMPBK = new LFDNCDBCDAB();
			eKIHNDPNNNP.AFALBEJNOGK.OCCGECDCILC = new LFDNCDBCDAB();
			foreach (DevelopProperty value in Enum.GetValues(typeof(DevelopProperty)))
			{
				PropertyInfo property = typeof(PropertyData).GetProperty(value.ToString());
				if (property != null)
				{
					eKIHNDPNNNP.AFALBEJNOGK.FIBJGOPMPBK.OPPJLAANDMD[(int)value] = (int)Convert.ChangeType(property.GetValue(dataById), typeof(int));
				}
			}
			KBEBLHEANKM.DNCLHCFKLDJ(dataById, eKIHNDPNNNP.AFALBEJNOGK.OPPJLAANDMD);
			eANOBKBEAIO.DOHHHKIDDEJ = eKIHNDPNNNP;
			eANOBKBEAIO.GJMGAIDGFAA = item.KHPNDKKKENF.GPCLGILBBBI.ToList();
			eANOBKBEAIO.CFHEFFFFADK = item.AIKMAMJMDAH.IGCAOGEPHKF.ToList();
			JMDNKJLKGOD.Add(item.OMPKIALFHKL, eANOBKBEAIO);
		}
	}

	public NPJHBDMNFLC(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		IIFBGFFANJH = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("BattleReconnect")) ?? false;
		OMMLMKKFKGF = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("BattleRestart")) ?? false;
		FGPHCHIIGJA = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("Restart")) ?? false;
		JLGHNHGPALI = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("BattleReplay")) ?? false;
		IPMBEIANCGP = (StageBattle)IAFDJEGAPCB.JOKJKBCBJAG("SLGRestartCurrentStage");
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton) && IAFDJEGAPCB.JOKJKBCBJAG("OfflineEnemyData") != null)
		{
			CLMNCJLHFJK = (Dictionary<uint, HFMDMMDOOMO>)IAFDJEGAPCB.JOKJKBCBJAG("OfflineEnemyData");
		}
		LEADNIFHFPD = CEKBLCKNGPI(IIFBGFFANJH);
		HJOMJBKODMC();
		if (JLGHNHGPALI)
		{
			LEADNIFHFPD?.FAJGLFIGNEJ(KAPDDFHCLLF.IsReplay);
		}
		if (JJPFELPADHE && LEADNIFHFPD?.AKKOFPMMLNN?.EEJDOMEICDN != null && EIDNMJOFNFF.PCBDPMJFDGN(PLIAKPIMEOB))
		{
			LEADNIFHFPD.AKKOFPMMLNN.EEJDOMEICDN.OGCHGEFJNFI = true;
		}
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
		PNINMOINHIB = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
		KHGBPEGKANO = new LFALJOKFAAA();
		KHGBPEGKANO.JLAFDOJILFM(PLIAKPIMEOB, GGOAFPJADHM);
		LoggerHelper.Info("battle scene onenter, stage type:" + (IPJEBGDPLAL)PLIAKPIMEOB.PAPJDGEPNMB);
		INNEPKDCCGK lBAGFFMFJLC = LEADNIFHFPD.EMLACPILNKI();
		JDMEAEJNFII(lBAGFFMFJLC);
		Singleton<HAMNFKMOPPG>.Instance.LPGHBBNLIFA(DMLAAAJAFLL, IIFBGFFANJH);
		BFNMHCFDELN = JNPLIJFMHMB.eLoading;
	}

	private uint EBGNGOGPDFO(HNOIJIAPLAD PLIAKPIMEOB, KIGIFPPMDJM MHOMGIADNBB)
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JCKJOJMCEDB)
		{
			return 1u;
		}
		if (PLIAKPIMEOB == null)
		{
			return 1u;
		}
		if (MHOMGIADNBB == null)
		{
			return 1u;
		}
		return (uint)MHOMGIADNBB.DNODFMAFGGN + PLIAKPIMEOB.BDJMJJMOJBK;
	}
}
