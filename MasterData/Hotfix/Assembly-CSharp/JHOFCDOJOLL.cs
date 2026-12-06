using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.MiniGame.Fitness;
using Lobby.World;
using UnityEngine;

public class JHOFCDOJOLL : JEGPBOODPDA
{
	[CompilerGenerated]
	private sealed class IJIMHAAFGFO
	{
		public JHOFCDOJOLL _003C_003E4__this;

		public Action onSelected;

		public IJIMHAAFGFO()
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

		internal void NBIDLAFFCHK(bool isSupportLeft)
		{
			if (isSupportLeft)
			{
				_003C_003E4__this.GGLDBOPHEGO = DEKMCBGGKNC.P1;
			}
			else
			{
				_003C_003E4__this.GGLDBOPHEGO = DEKMCBGGKNC.P2;
			}
			_003C_003E4__this.CGDFHEFIKMH = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.SupportChrSelected, null, null);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBAJNFKKENH() is CEFCAHJJAIO cEFCAHJJAIO)
			{
				cEFCAHJJAIO.CMDAMDOAEMA((isSupportLeft ? _003C_003E4__this.PMDMAKOOEAB : _003C_003E4__this.HHDHFABNKLP)?.transform);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
			onSelected?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class BJEANMDPLEL
	{
		public DEKMCBGGKNC location;

		public uint gun_id;

		public uint clothes_id;

		public uint config_id;

		public JHOFCDOJOLL _003C_003E4__this;

		public BJEANMDPLEL()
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

		internal void EGNOKNBPFOB(GameObject go)
		{
			BenchCharacter benchCharacter = go.AddComponent<BenchCharacter>();
			benchCharacter.MKOJLJMCPPG(location, gun_id, clothes_id, config_id);
			if (location == DEKMCBGGKNC.P1)
			{
				_003C_003E4__this.PBPEJANPNLF = benchCharacter;
				_003C_003E4__this.ILLCLJALIEK(_003C_003E4__this.PBPEJANPNLF, location);
			}
			else
			{
				_003C_003E4__this.PPOOFHHEHBF = benchCharacter;
				_003C_003E4__this.ILLCLJALIEK(_003C_003E4__this.PPOOFHHEHBF, location);
			}
			_003C_003E4__this.ALFAKBMKKDN();
		}
	}

	[CompilerGenerated]
	private sealed class KBDLHGOJJIO
	{
		public Action countdownCallback;

		public KBDLHGOJJIO()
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

		internal void CDEOGOHHHOO()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, countdownCallback);
		}
	}

	public BenchCharacter PBPEJANPNLF;

	public BenchCharacter PPOOFHHEHBF;

	private GameObject PMDMAKOOEAB;

	private GameObject HHDHFABNKLP;

	public Animator NKCHBDFPMMA;

	public Animator IADNOJDKBDF;

	private bool GCHKNCJKMBB;

	private float AGIFHJDLHEG;

	private float EPPMNKGOPCA = 1f;

	private float DECEEEKKNKB = 1f;

	private readonly Dictionary<Animator, float> NPEJNCJNGDE = new Dictionary<Animator, float>();

	private bool OOEBDMABPOJ;

	public DEKMCBGGKNC GGLDBOPHEGO;

	[CompilerGenerated]
	private float OOFGFHEFHJE__BackingField;

	private float LCPEGFDOJBI;

	public static readonly string PMIMGMNDPCG = "Icon_GymMain_BenchPress";

	private bool CGDFHEFIKMH;

	public override GameObject NHFPOLCKGMJ => PMDMAKOOEAB;

	public override ELCLECKEIGP.BBPACABGNMM NCOMDIFMKLO
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public BenchCharacter IPGKPECGDBN
	{
		get
		{
			if (GGPKDNJFKHM != IHGPNMHCOND.PvE)
			{
				return HKKIIKGABKH(GGLDBOPHEGO);
			}
			return PBPEJANPNLF;
		}
	}

	public DEKMCBGGKNC BNCOOMDJNDA
	{
		get
		{
			if (GGPKDNJFKHM != IHGPNMHCOND.PvE && GGLDBOPHEGO != DEKMCBGGKNC.P1)
			{
				return DEKMCBGGKNC.P2;
			}
			return DEKMCBGGKNC.P1;
		}
	}

	public float FFIJJHHEPPH
	{
		[CompilerGenerated]
		get
		{
			return OOFGFHEFHJE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOFGFHEFHJE__BackingField = value;
		}
	}

	public bool DLOAANEBBBJ => CGDFHEFIKMH;

	public bool DHFBAPLFJBF()
	{
		if (JLJPLNKNJLE != HNHIDOKIEJN.Playing || GCHKNCJKMBB)
		{
			return false;
		}
		BenchCharacter benchCharacter = IPGKPECGDBN;
		if (benchCharacter == null || !benchCharacter.DIEJKKBHFAI || !benchCharacter.KGJLKJALOBH)
		{
			return false;
		}
		if (GGPKDNJFKHM != IHGPNMHCOND.PvE)
		{
			if (GGPKDNJFKHM == IHGPNMHCOND.Spectate)
			{
				return benchCharacter.CPCMHAGKIFJ;
			}
			return false;
		}
		return true;
	}

	private void PCKFJDFJMGN(DEKMCBGGKNC CIFGCLAPDHI, Animator NBKBOIHLIDO)
	{
		NBKBOIHLIDO.speed = ((CIFGCLAPDHI == DEKMCBGGKNC.P1) ? EPPMNKGOPCA : DECEEEKKNKB);
	}

	public void ILLCLJALIEK(BenchCharacter KNKKOKLLMCC, DEKMCBGGKNC CIFGCLAPDHI)
	{
		string text = ((Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male) ? "CommanderMale" : "CommanderFemale");
		if (!KNKKOKLLMCC.IsCommander)
		{
			text = HOMJKCMHFCE.NMLFEMACNPN(LKPKEOCIFAI.CJPJOENAHLN.GetDataById(KNKKOKLLMCC.NpcSkinId).DHHOFLAJEIH).FPGEFLMBLHH;
		}
		string lJOKKHADJFE = "Assets/ArtsResource/MNgame/MNgame_bench/Object/Lobby_Fitness_barbellA/" + text + "/" + text + "_Animator.overrideController";
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(lJOKKHADJFE);
		if (runtimeAnimatorController != null)
		{
			switch (CIFGCLAPDHI)
			{
			case DEKMCBGGKNC.P1:
				NKCHBDFPMMA.runtimeAnimatorController = runtimeAnimatorController;
				NKCHBDFPMMA.SetBool("isCommander", KNKKOKLLMCC.IsCommander);
				break;
			case DEKMCBGGKNC.P2:
				IADNOJDKBDF.runtimeAnimatorController = runtimeAnimatorController;
				IADNOJDKBDF.SetBool("isCommander", value: false);
				break;
			}
		}
	}

	private Animator ANBOLNEBPFA(DEKMCBGGKNC CIFGCLAPDHI)
	{
		if (CIFGCLAPDHI != DEKMCBGGKNC.P1)
		{
			return IADNOJDKBDF;
		}
		return NKCHBDFPMMA;
	}

	public bool MHGIPCADLMD()
	{
		return LLOPIMFAIPN(BenchCharacter.MABLODDFJLD.Left);
	}

	private void KAAPFKEDFBE(BenchCharacter KNKKOKLLMCC)
	{
		if (KNKKOKLLMCC.IsCommander)
		{
			MEONECIEOAI(KNKKOKLLMCC);
		}
		else
		{
			FJPDEGLGFDD(KNKKOKLLMCC, CIHHGPHALDA(1.25f, KNKKOKLLMCC.ECHJNOAGCNF));
		}
		PJHMCFBAKIC(KNKKOKLLMCC, "playStart");
	}

	private void NMEMCMGMHDE(BenchCharacter KNKKOKLLMCC, string ADFAFGDMBLM = "playSuccess")
	{
		FJPDEGLGFDD(KNKKOKLLMCC, CIHHGPHALDA(1.4f, KNKKOKLLMCC.ECHJNOAGCNF));
		PJHMCFBAKIC(KNKKOKLLMCC, ADFAFGDMBLM);
	}

	public override void IDAINAPMENK(Action EFEFGECBFIA, bool AKIAFKAPCIP = true)
	{
		IJIMHAAFGFO CS_0024_003C_003E8__locals8 = new IJIMHAAFGFO();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.onSelected = EFEFGECBFIA;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymSelectChrDialog, new MDCBDLNMMKO.GDAFODPOOAE((bool isSupportLeft) =>
		{
			if (isSupportLeft)
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.GGLDBOPHEGO = DEKMCBGGKNC.P1;
			}
			else
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.GGLDBOPHEGO = DEKMCBGGKNC.P2;
			}
			CS_0024_003C_003E8__locals8._003C_003E4__this.CGDFHEFIKMH = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.SupportChrSelected, null, null);
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBAJNFKKENH() is CEFCAHJJAIO cEFCAHJJAIO)
			{
				cEFCAHJJAIO.CMDAMDOAEMA((isSupportLeft ? CS_0024_003C_003E8__locals8._003C_003E4__this.PMDMAKOOEAB : CS_0024_003C_003E8__locals8._003C_003E4__this.HHDHFABNKLP)?.transform);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
			CS_0024_003C_003E8__locals8.onSelected?.Invoke();
		}));
	}

	private static void CKLMDPKMNEO(Animator DPKKOIOBJKH, string ADFAFGDMBLM)
	{
		if (!(DPKKOIOBJKH == null) && !(DPKKOIOBJKH.runtimeAnimatorController == null))
		{
			DPKKOIOBJKH.ResetTrigger(ADFAFGDMBLM);
			DPKKOIOBJKH.SetTrigger(ADFAFGDMBLM);
		}
	}

	public unsafe override void BNBHFBPAMNB()
	{
		KBDLHGOJJIO CS_0024_003C_003E8__locals3 = new KBDLHGOJJIO();
		if (JLJPLNKNJLE == HNHIDOKIEJN.None || PBPEJANPNLF == null || PPOOFHHEHBF == null)
		{
			return;
		}
		CFEPGPEJAGG(BFHPNFMMFLN: false);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBAJNFKKENH() is CEFCAHJJAIO cEFCAHJJAIO)
		{
			cEFCAHJJAIO.KAIGKLBFGFE();
		}
		if (GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			CGDFHEFIKMH = false;
		}
		PBPEJANPNLF.HBGHGKJEBNF();
		PPOOFHHEHBF.HBGHGKJEBNF();
		IFPCFGGADGF(NKCHBDFPMMA, EPPMNKGOPCA);
		IFPCFGGADGF(IADNOJDKBDF, DECEEEKKNKB);
		PAFJKKIFBFI();
		LCPEGFDOJBI = 0f;
		FFIJJHHEPPH = NBNIDKMHOMD.JHJBAOOLLJJ.ECFDHNNDIKC;
		GCHKNCJKMBB = false;
		AGIFHJDLHEG = 0f;
		JLJPLNKNJLE = HNHIDOKIEJN.Countdown;
		Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.OnRestartGame, null, null);
		CS_0024_003C_003E8__locals3.countdownCallback = () =>
		{
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if ((int)/*Error near IL_0004: Stack underflow*/ != *(sbyte*)4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ < /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = /*Error near IL_000d: Stack underflow*/+ unchecked(/*Error near IL_000c: Stack underflow*/ - /*Error near IL_000c: Stack underflow*/);
				/*Error near IL_000d: Unknown opcode: 0xE7*/;
			}
		};
		if (GGPKDNJFKHM == IHGPNMHCOND.Spectate)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			IDAINAPMENK(() =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, CS_0024_003C_003E8__locals3.countdownCallback);
			}, AKIAFKAPCIP: false);
		}
		else
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, CS_0024_003C_003E8__locals3.countdownCallback);
		}
	}

	public void LLCFHNLCHIG()
	{
		LCPEGFDOJBI = 0f;
		FFIJJHHEPPH = NBNIDKMHOMD.JHJBAOOLLJJ.ECFDHNNDIKC;
		GCHKNCJKMBB = false;
		AGIFHJDLHEG = 0f;
		IFPCFGGADGF(NKCHBDFPMMA, EPPMNKGOPCA);
		IFPCFGGADGF(IADNOJDKBDF, DECEEEKKNKB);
		GLJOBHJMCMF(PBPEJANPNLF);
		GLJOBHJMCMF(PPOOFHHEHBF);
		PBPEJANPNLF?.LLCFHNLCHIG();
		PPOOFHHEHBF?.LLCFHNLCHIG();
		JLJPLNKNJLE = HNHIDOKIEJN.Playing;
		IAGGCAPNPMF(PBPEJANPNLF);
		IAGGCAPNPMF(PPOOFHHEHBF);
	}

	private void IKPOCJIJLJA()
	{
		if (JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			NBNIDKMHOMD.LGLMMKLNLPD();
			return;
		}
		Singleton<NBNIDKMHOMD>.Instance.NCOMDIFMKLO = NCOMDIFMKLO;
		JLJPLNKNJLE = HNHIDOKIEJN.Initing;
		Singleton<NBNIDKMHOMD>.Instance.MPHGMDIGINK();
		JCPLGJHIHGF = new GameObject("LobbyFitnessBenchGame");
		PMDMAKOOEAB = NBNIDKMHOMD.EEFILFIGFMP(NCOMDIFMKLO, JCPLGJHIHGF.transform, DEKMCBGGKNC.P1);
		NKCHBDFPMMA = PMDMAKOOEAB.GetComponent<Animator>();
		if (NKCHBDFPMMA != null)
		{
			EPPMNKGOPCA = NKCHBDFPMMA.speed;
		}
		HHDHFABNKLP = NBNIDKMHOMD.EEFILFIGFMP(NCOMDIFMKLO, JCPLGJHIHGF.transform, DEKMCBGGKNC.P2);
		IADNOJDKBDF = HHDHFABNKLP.GetComponent<Animator>();
		if (IADNOJDKBDF != null)
		{
			DECEEEKKNKB = IADNOJDKBDF.speed;
		}
		if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			ENIFOJOPJDM();
			JIENJHBHCPN(DEKMCBGGKNC.P2);
		}
		else
		{
			JIENJHBHCPN(DEKMCBGGKNC.P1);
			JIENJHBHCPN(DEKMCBGGKNC.P2);
		}
	}

	public void FOOKKMHOLDA()
	{
		LBDNPGCCDOH(BenchCharacter.MABLODDFJLD.Right);
	}

	[CompilerGenerated]
	private void ALBAJDGFGIK(GameObject PJIBLJBPEAO)
	{
		PBPEJANPNLF = PJIBLJBPEAO.AddComponent<BenchCharacter>();
		PBPEJANPNLF.FGNKFNPEHPL();
		ILLCLJALIEK(PBPEJANPNLF, DEKMCBGGKNC.P1);
		ALFAKBMKKDN();
	}

	private static float CIHHGPHALDA(float KGNFDBJFALH, float EDJOGENADOJ)
	{
		if (!(EDJOGENADOJ > Mathf.Epsilon))
		{
			return 1f;
		}
		return KGNFDBJFALH / EDJOGENADOJ;
	}

	public void PAFJKKIFBFI()
	{
		_ = GGPKDNJFKHM;
		_ = 1;
	}

	private void BEIINPNAOKO()
	{
		NLMCIKOMFNK = null;
		OLAPMDEDFHL = null;
		PBPEJANPNLF = null;
		PPOOFHHEHBF = null;
		PMDMAKOOEAB = null;
		HHDHFABNKLP = null;
		NKCHBDFPMMA = null;
		IADNOJDKBDF = null;
		GCHKNCJKMBB = false;
		AGIFHJDLHEG = 0f;
		EPPMNKGOPCA = 1f;
		DECEEEKKNKB = 1f;
		NPEJNCJNGDE.Clear();
		OOEBDMABPOJ = false;
		CGDFHEFIKMH = false;
	}

	public override void LNDPINBLLDM()
	{
		if (JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			NBNIDKMHOMD.ABJHICLFNEM();
			Singleton<NBNIDKMHOMD>.Instance.HIKIPANDFNI();
			CFEPGPEJAGG(BFHPNFMMFLN: false);
			JLJPLNKNJLE = HNHIDOKIEJN.None;
			if (PBPEJANPNLF != null)
			{
				PBPEJANPNLF.JJAOIBHCNFJ();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PBPEJANPNLF.gameObject);
				PBPEJANPNLF = null;
			}
			if (PPOOFHHEHBF != null)
			{
				PPOOFHHEHBF.JJAOIBHCNFJ();
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PPOOFHHEHBF.gameObject);
				PPOOFHHEHBF = null;
			}
			if (PMDMAKOOEAB != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PMDMAKOOEAB);
				PMDMAKOOEAB = null;
			}
			if (HHDHFABNKLP != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HHDHFABNKLP);
				HHDHFABNKLP = null;
			}
			NKCHBDFPMMA = null;
			IADNOJDKBDF = null;
			if (JCPLGJHIHGF != null)
			{
				UnityEngine.Object.Destroy(JCPLGJHIHGF);
				JCPLGJHIHGF = null;
			}
			NPEJNCJNGDE.Clear();
			OOEBDMABPOJ = false;
			GCHKNCJKMBB = false;
			LCPEGFDOJBI = 0f;
			AGIFHJDLHEG = 0f;
			FFIJJHHEPPH = 0f;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGymMainPanel);
			CGBMGEDJEOK.GIHGGCIHBLK(30143);
			NBNIDKMHOMD.LGLMMKLNLPD(1f);
		}
	}

	private void JBIBBJMAOLN(BenchCharacter KNKKOKLLMCC, string ADFAFGDMBLM)
	{
		MEONECIEOAI(KNKKOKLLMCC);
		PJHMCFBAKIC(KNKKOKLLMCC, ADFAFGDMBLM);
	}

	public void FHNANLIFJDM()
	{
		LBDNPGCCDOH(BenchCharacter.MABLODDFJLD.Left);
	}

	private void AIEMEICNOEM(BenchCharacter KNKKOKLLMCC, bool LKAHMMGPCIF, float PHLIBECGKMO)
	{
		if (!(KNKKOKLLMCC == null))
		{
			BenchCharacter.BCLAMBNBHFH pLDNADKNAIA = (LKAHMMGPCIF ? KNKKOKLLMCC.DHIBHHJDLNL(PHLIBECGKMO) : KNKKOKLLMCC.KDHGKJHDPLI(PHLIBECGKMO));
			BAAHOEKPAPE(KNKKOKLLMCC, pLDNADKNAIA);
		}
	}

	private void GLJOBHJMCMF(BenchCharacter KNKKOKLLMCC)
	{
		if (!(KNKKOKLLMCC == null))
		{
			bool dOPNDNCHIAB = GGPKDNJFKHM == IHGPNMHCOND.Spectate && KNKKOKLLMCC.ActiveLocation == GGLDBOPHEGO;
			KNKKOKLLMCC.BFIMFLGAOEP(dOPNDNCHIAB);
		}
	}

	private void ALFAKBMKKDN()
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.Initing && !(PBPEJANPNLF == null) && !(PPOOFHHEHBF == null))
		{
			NBNIDKMHOMD.OEECHHOMKMC(this);
		}
	}

	private void ENIFOJOPJDM()
	{
		GameObject pMDMAKOOEAB = PMDMAKOOEAB;
		NBNIDKMHOMD.CMGBJAIPCCG(NCOMDIFMKLO, NBNIDKMHOMD.JADONKPCMIH, 0u, pMDMAKOOEAB.transform, (GameObject PJIBLJBPEAO) =>
		{
			PBPEJANPNLF = PJIBLJBPEAO.AddComponent<BenchCharacter>();
			PBPEJANPNLF.FGNKFNPEHPL();
			ILLCLJALIEK(PBPEJANPNLF, DEKMCBGGKNC.P1);
			ALFAKBMKKDN();
		});
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		if (JLJPLNKNJLE == HNHIDOKIEJN.None)
		{
			return;
		}
		if (JLJPLNKNJLE == HNHIDOKIEJN.Playing)
		{
			float deltaTime = Time.deltaTime;
			LCPEGFDOJBI += deltaTime;
			if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
			{
				AIEMEICNOEM(PBPEJANPNLF, LKAHMMGPCIF: false, deltaTime);
			}
			else
			{
				AIEMEICNOEM(PBPEJANPNLF, LKAHMMGPCIF: true, deltaTime);
			}
			AIEMEICNOEM(PPOOFHHEHBF, LKAHMMGPCIF: true, deltaTime);
			FFIJJHHEPPH = Mathf.Max(0f, (float)NBNIDKMHOMD.JHJBAOOLLJJ.ECFDHNNDIKC - LCPEGFDOJBI);
			if (FFIJJHHEPPH <= 0f)
			{
				OLFGIFGBBLJ();
			}
		}
		else if (JLJPLNKNJLE == HNHIDOKIEJN.KillShow)
		{
			AGIFHJDLHEG += Time.deltaTime;
			if (AGIFHJDLHEG >= 6f)
			{
				BFAOGNLPNCA();
			}
		}
	}

	private void MEONECIEOAI(BenchCharacter KNKKOKLLMCC)
	{
		KNKKOKLLMCC.MEONECIEOAI();
		LCEODGOPPOF(KNKKOKLLMCC.ActiveLocation);
	}

	public override void BFAOGNLPNCA()
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.KillShow)
		{
			JLJPLNKNJLE = HNHIDOKIEJN.Win;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
			uint num = ((PBPEJANPNLF != null) ? PBPEJANPNLF.OOPCDMFNNIE : 0u);
			uint num2 = ((PPOOFHHEHBF != null) ? PPOOFHHEHBF.OOPCDMFNNIE : 0u);
			if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
			{
				bool flag = num > num2;
				uint gLMHFKJLMDP = ((PPOOFHHEHBF != null) ? PPOOFHHEHBF.NpcId : 0u);
				ADIKKCHCGNJ.OPMIKGLCGGL lCHDHKPOFMB = new ADIKKCHCGNJ.OPMIKGLCGGL(ELCLECKEIGP.BBPACABGNMM.Bench, NAJIIMOICOE, AHLGHOCIAHN: false, flag, gLMHFKJLMDP, num);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymSettlementDialog, lCHDHKPOFMB);
				Singleton<ELCLECKEIGP>.Instance.PJALCGICFCL(DGONGLMBHNI.Normal, NAJIIMOICOE, flag, num);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GymMiniGamesLog, null, new KFAJHNKBLPC(Singleton<ELCLECKEIGP>.Instance.OKGGAIJMDKK, 3u, NAJIIMOICOE, flag ? 1u : 2u, 0u, 0u, num, num2));
			}
			else
			{
				bool flag2 = GGLDBOPHEGO == DEKMCBGGKNC.P1;
				BenchCharacter benchCharacter = (flag2 ? PBPEJANPNLF : PPOOFHHEHBF);
				uint num3 = (flag2 ? num : num2);
				uint num4 = (flag2 ? num2 : num);
				bool flag3 = num3 > num4;
				uint num5 = ((benchCharacter != null) ? benchCharacter.NpcId : 0u);
				ADIKKCHCGNJ.OPMIKGLCGGL lCHDHKPOFMB2 = new ADIKKCHCGNJ.OPMIKGLCGGL(ELCLECKEIGP.BBPACABGNMM.Bench, NAJIIMOICOE, AHLGHOCIAHN: true, flag3, num5, num3);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGymSettlementDialog, lCHDHKPOFMB2);
				Singleton<ELCLECKEIGP>.Instance.PJALCGICFCL(DGONGLMBHNI.Witness, NAJIIMOICOE, flag3, num3);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GymMiniGamesLog, null, new KFAJHNKBLPC(Singleton<ELCLECKEIGP>.Instance.OKGGAIJMDKK, 3u, NAJIIMOICOE, flag3 ? 1u : 2u, 1u, num5, num3, num4));
			}
		}
	}

	private void JIENJHBHCPN(DEKMCBGGKNC CIFGCLAPDHI)
	{
		BJEANMDPLEL CS_0024_003C_003E8__locals32 = new BJEANMDPLEL();
		CS_0024_003C_003E8__locals32.location = CIFGCLAPDHI;
		CS_0024_003C_003E8__locals32._003C_003E4__this = this;
		uint num = 0u;
		CS_0024_003C_003E8__locals32.clothes_id = 0u;
		CS_0024_003C_003E8__locals32.gun_id = 0u;
		CS_0024_003C_003E8__locals32.config_id = 0u;
		if (GGPKDNJFKHM == IHGPNMHCOND.PvE)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLMCIKOMFNK.NFNNCOGKONI);
			CS_0024_003C_003E8__locals32.clothes_id = NLMCIKOMFNK.NFNNCOGKONI;
			num = dataById.DHHOFLAJEIH;
			CS_0024_003C_003E8__locals32.gun_id = NLMCIKOMFNK.KOPEKKOAHAD;
			CS_0024_003C_003E8__locals32.config_id = NLMCIKOMFNK.EHPGDGCOFFM;
		}
		else if (CS_0024_003C_003E8__locals32.location == DEKMCBGGKNC.P1)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(OLAPMDEDFHL.KENHNJAEDFL);
			CS_0024_003C_003E8__locals32.clothes_id = OLAPMDEDFHL.KENHNJAEDFL;
			num = dataById2.DHHOFLAJEIH;
			CS_0024_003C_003E8__locals32.gun_id = OLAPMDEDFHL.PEFIKOHHFCA;
			CS_0024_003C_003E8__locals32.config_id = OLAPMDEDFHL.JIEJEGEBNDJ;
		}
		else
		{
			OOEDOMCFFAM dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(OLAPMDEDFHL.MMKJDGLHHMH);
			CS_0024_003C_003E8__locals32.clothes_id = OLAPMDEDFHL.MMKJDGLHHMH;
			num = dataById3.DHHOFLAJEIH;
			CS_0024_003C_003E8__locals32.gun_id = OLAPMDEDFHL.LHHDFCELKMB;
			CS_0024_003C_003E8__locals32.config_id = OLAPMDEDFHL.PHDLJEFEJFD;
		}
		if (num == 0)
		{
			return;
		}
		GameObject gameObject = ((CS_0024_003C_003E8__locals32.location == DEKMCBGGKNC.P1) ? PMDMAKOOEAB : HHDHFABNKLP);
		NBNIDKMHOMD.CMGBJAIPCCG(NCOMDIFMKLO, CS_0024_003C_003E8__locals32.gun_id, CS_0024_003C_003E8__locals32.clothes_id, gameObject.transform, (GameObject go) =>
		{
			BenchCharacter benchCharacter = go.AddComponent<BenchCharacter>();
			benchCharacter.MKOJLJMCPPG(CS_0024_003C_003E8__locals32.location, CS_0024_003C_003E8__locals32.gun_id, CS_0024_003C_003E8__locals32.clothes_id, CS_0024_003C_003E8__locals32.config_id);
			if (CS_0024_003C_003E8__locals32.location == DEKMCBGGKNC.P1)
			{
				CS_0024_003C_003E8__locals32._003C_003E4__this.PBPEJANPNLF = benchCharacter;
				CS_0024_003C_003E8__locals32._003C_003E4__this.ILLCLJALIEK(CS_0024_003C_003E8__locals32._003C_003E4__this.PBPEJANPNLF, CS_0024_003C_003E8__locals32.location);
			}
			else
			{
				CS_0024_003C_003E8__locals32._003C_003E4__this.PPOOFHHEHBF = benchCharacter;
				CS_0024_003C_003E8__locals32._003C_003E4__this.ILLCLJALIEK(CS_0024_003C_003E8__locals32._003C_003E4__this.PPOOFHHEHBF, CS_0024_003C_003E8__locals32.location);
			}
			CS_0024_003C_003E8__locals32._003C_003E4__this.ALFAKBMKKDN();
		});
	}

	private void KKIMDCHNLHB(BenchCharacter KNKKOKLLMCC)
	{
		if (!(KNKKOKLLMCC == null))
		{
			KNKKOKLLMCC.NPJHIOGNEFB();
			Animator dPKKOIOBJKH = ANBOLNEBPFA(KNKKOKLLMCC.ActiveLocation);
			LCEODGOPPOF(KNKKOKLLMCC.ActiveLocation);
			HKLLLNAMLLM(dPKKOIOBJKH);
			CKLMDPKMNEO(dPKKOIOBJKH, "playEnd");
		}
	}

	private void IAGGCAPNPMF(BenchCharacter KNKKOKLLMCC)
	{
		if (KNKKOKLLMCC != null && !KNKKOKLLMCC.IsCommander)
		{
			KAAPFKEDFBE(KNKKOKLLMCC);
		}
	}

	public override void PDIIIKCIFBB(IHGPNMHCOND FBEMKFCFKCF, uint NAJIIMOICOE)
	{
		if (JLJPLNKNJLE != HNHIDOKIEJN.None)
		{
			return;
		}
		if (FBEMKFCFKCF == IHGPNMHCOND.PvE)
		{
			MJMMGICIOHO dataById = LKPKEOCIFAI.CKGGLKEHLCH.GetDataById(NAJIIMOICOE);
			if (dataById == null)
			{
				return;
			}
			BEIINPNAOKO();
			NLMCIKOMFNK = dataById;
		}
		else
		{
			IPGHLHANMKG dataById2 = LKPKEOCIFAI.HPFLCALNDPE.GetDataById(NAJIIMOICOE);
			if (dataById2 == null)
			{
				return;
			}
			BEIINPNAOKO();
			OLAPMDEDFHL = dataById2;
		}
		NBNIDKMHOMD.ABJHICLFNEM();
		GGPKDNJFKHM = FBEMKFCFKCF;
		base.NAJIIMOICOE = NAJIIMOICOE;
		PAFJKKIFBFI();
		IKPOCJIJLJA();
	}

	private static bool GGLNLJHIDJA(BenchCharacter.BCLAMBNBHFH PLDNADKNAIA, BenchCharacter.BCLAMBNBHFH MBAAGKLBEDO)
	{
		return (PLDNADKNAIA & MBAAGKLBEDO) != 0;
	}

	private bool BKIJIBGKADN()
	{
		if (GGPKDNJFKHM == IHGPNMHCOND.PvE && JLJPLNKNJLE == HNHIDOKIEJN.Playing && !GCHKNCJKMBB && PBPEJANPNLF != null)
		{
			return PBPEJANPNLF.DIEJKKBHFAI;
		}
		return false;
	}

	private void LBDNPGCCDOH(BenchCharacter.MABLODDFJLD JHFANBOIACB)
	{
		if (BKIJIBGKADN())
		{
			BAAHOEKPAPE(PBPEJANPNLF, PBPEJANPNLF.FOIEJLFAOEF(JHFANBOIACB));
		}
	}

	public bool CAIJFMJFFHO()
	{
		return LLOPIMFAIPN(BenchCharacter.MABLODDFJLD.Right);
	}

	private void LCEODGOPPOF(DEKMCBGGKNC CIFGCLAPDHI)
	{
		Animator animator = ANBOLNEBPFA(CIFGCLAPDHI);
		if (!(animator == null))
		{
			PCKFJDFJMGN(CIFGCLAPDHI, animator);
			if (animator.runtimeAnimatorController != null)
			{
				animator.SetFloat("liftSpeed", 1f);
			}
		}
	}

	public override void CGCIJAFOEMM()
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.Playing)
		{
			JLJPLNKNJLE = HNHIDOKIEJN.Pause;
			CFEPGPEJAGG(BFHPNFMMFLN: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: true);
		}
	}

	private void BAAHOEKPAPE(BenchCharacter KNKKOKLLMCC, BenchCharacter.BCLAMBNBHFH PLDNADKNAIA)
	{
		if (KNKKOKLLMCC == null || PLDNADKNAIA == BenchCharacter.BCLAMBNBHFH.None)
		{
			return;
		}
		if (GGLNLJHIDJA(PLDNADKNAIA, BenchCharacter.BCLAMBNBHFH.LiftStarted))
		{
			KAAPFKEDFBE(KNKKOKLLMCC);
		}
		if (GGLNLJHIDJA(PLDNADKNAIA, BenchCharacter.BCLAMBNBHFH.LiftSecondHalfStarted))
		{
			NMEMCMGMHDE(KNKKOKLLMCC);
		}
		if (GGLNLJHIDJA(PLDNADKNAIA, BenchCharacter.BCLAMBNBHFH.LiftFailed))
		{
			JBIBBJMAOLN(KNKKOKLLMCC, "playFail");
		}
		if (GGLNLJHIDJA(PLDNADKNAIA, BenchCharacter.BCLAMBNBHFH.QteStarted))
		{
			KNKKOKLLMCC.KNMFCMEBLPC(KNKKOKLLMCC.CFIILEICLIP == BenchCharacter.MABLODDFJLD.Left);
			JBIBBJMAOLN(KNKKOKLLMCC, "startQte");
		}
		if (GGLNLJHIDJA(PLDNADKNAIA, BenchCharacter.BCLAMBNBHFH.QteFailed))
		{
			KNKKOKLLMCC.OLJFNHFKLOB();
			JBIBBJMAOLN(KNKKOKLLMCC, "failQte");
		}
		if (GGLNLJHIDJA(PLDNADKNAIA, BenchCharacter.BCLAMBNBHFH.QteSucceeded))
		{
			KNKKOKLLMCC.OLJFNHFKLOB();
			if (KNKKOKLLMCC.IsCommander)
			{
				JBIBBJMAOLN(KNKKOKLLMCC, "successQte");
			}
			else
			{
				NMEMCMGMHDE(KNKKOKLLMCC, "successQte");
			}
		}
		if (GGLNLJHIDJA(PLDNADKNAIA, BenchCharacter.BCLAMBNBHFH.LiftCompleted))
		{
			if (KNKKOKLLMCC.IsCommander)
			{
				JBIBBJMAOLN(KNKKOKLLMCC, "playSuccess");
			}
			else
			{
				MEONECIEOAI(KNKKOKLLMCC);
			}
		}
	}

	private BenchCharacter HKKIIKGABKH(DEKMCBGGKNC CIFGCLAPDHI)
	{
		if (CIFGCLAPDHI != DEKMCBGGKNC.P1)
		{
			return PPOOFHHEHBF;
		}
		return PBPEJANPNLF;
	}

	private static void HKLLLNAMLLM(Animator DPKKOIOBJKH)
	{
		if (!(DPKKOIOBJKH == null) && !(DPKKOIOBJKH.runtimeAnimatorController == null))
		{
			DPKKOIOBJKH.ResetTrigger("playStart");
			DPKKOIOBJKH.ResetTrigger("playSuccess");
			DPKKOIOBJKH.ResetTrigger("playFail");
			DPKKOIOBJKH.ResetTrigger("startQte");
			DPKKOIOBJKH.ResetTrigger("failQte");
			DPKKOIOBJKH.ResetTrigger("successQte");
			DPKKOIOBJKH.ResetTrigger("playEnd");
		}
	}

	private void CFEPGPEJAGG(bool BFHPNFMMFLN)
	{
		if (OOEBDMABPOJ == BFHPNFMMFLN)
		{
			return;
		}
		if (BFHPNFMMFLN)
		{
			NPEJNCJNGDE.Clear();
			if (JCPLGJHIHGF != null)
			{
				Animator[] componentsInChildren = JCPLGJHIHGF.GetComponentsInChildren<Animator>(includeInactive: true);
				foreach (Animator animator in componentsInChildren)
				{
					if (!(animator == null))
					{
						NPEJNCJNGDE.set_Item(animator, animator.speed);
						animator.speed = 0f;
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<Animator, float> item in NPEJNCJNGDE)
			{
				if (item.Key != null)
				{
					item.Key.speed = item.Value;
				}
			}
			NPEJNCJNGDE.Clear();
		}
		OOEBDMABPOJ = BFHPNFMMFLN;
	}

	[CompilerGenerated]
	private void LCELEJPAFBG()
	{
		CFEPGPEJAGG(BFHPNFMMFLN: false);
		JLJPLNKNJLE = HNHIDOKIEJN.Playing;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
	}

	private void OLFGIFGBBLJ()
	{
		if (!GCHKNCJKMBB)
		{
			GCHKNCJKMBB = true;
			FFIJJHHEPPH = 0f;
			AGIFHJDLHEG = 0f;
			JLJPLNKNJLE = HNHIDOKIEJN.KillShow;
			KKIMDCHNLHB(PBPEJANPNLF);
			KKIMDCHNLHB(PPOOFHHEHBF);
		}
	}

	private bool LLOPIMFAIPN(BenchCharacter.MABLODDFJLD JHFANBOIACB)
	{
		if (!DHFBAPLFJBF())
		{
			return false;
		}
		BenchCharacter benchCharacter = IPGKPECGDBN;
		BenchCharacter.BCLAMBNBHFH pLDNADKNAIA = ((GGPKDNJFKHM == IHGPNMHCOND.Spectate) ? benchCharacter.OAHENJAAGFI(JHFANBOIACB) : benchCharacter.LLOPIMFAIPN(JHFANBOIACB));
		BAAHOEKPAPE(benchCharacter, pLDNADKNAIA);
		if (!GGLNLJHIDJA(pLDNADKNAIA, BenchCharacter.BCLAMBNBHFH.QtePressed))
		{
			return GGLNLJHIDJA(pLDNADKNAIA, BenchCharacter.BCLAMBNBHFH.QteSucceeded);
		}
		return true;
	}

	private static void IFPCFGGADGF(Animator DPKKOIOBJKH, float ODGFMPHHFOE)
	{
		if (DPKKOIOBJKH == null)
		{
			return;
		}
		DPKKOIOBJKH.speed = ODGFMPHHFOE;
		HKLLLNAMLLM(DPKKOIOBJKH);
		if (!(DPKKOIOBJKH.runtimeAnimatorController == null))
		{
			DPKKOIOBJKH.SetFloat("liftSpeed", 1f);
			DPKKOIOBJKH.Play("Base Layer.idle", 0, 0f);
			if (DPKKOIOBJKH.isActiveAndEnabled)
			{
				DPKKOIOBJKH.Update(0f);
			}
		}
	}

	public override void JOLEDCPEHGK()
	{
		if (JLJPLNKNJLE == HNHIDOKIEJN.Pause)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
			JLJPLNKNJLE = HNHIDOKIEJN.Countdown2;
			Action content = () =>
			{
				CFEPGPEJAGG(BFHPNFMMFLN: false);
				JLJPLNKNJLE = HNHIDOKIEJN.Playing;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(HONPPNLECMP.BeginCountdown, null, content);
		}
	}

	private void FJPDEGLGFDD(BenchCharacter KNKKOKLLMCC, float GMLNMKJCLGK)
	{
		KNKKOKLLMCC.FJPDEGLGFDD(GMLNMKJCLGK);
		Animator animator = ANBOLNEBPFA(KNKKOKLLMCC.ActiveLocation);
		if (!(animator == null) && !(animator.runtimeAnimatorController == null))
		{
			PCKFJDFJMGN(KNKKOKLLMCC.ActiveLocation, animator);
			animator.SetFloat("liftSpeed", Mathf.Max(0f, GMLNMKJCLGK));
		}
	}

	private void PJHMCFBAKIC(BenchCharacter KNKKOKLLMCC, string ADFAFGDMBLM)
	{
		KNKKOKLLMCC.PJHMCFBAKIC(ADFAFGDMBLM);
		CKLMDPKMNEO(ANBOLNEBPFA(KNKKOKLLMCC.ActiveLocation), ADFAFGDMBLM);
	}
}
