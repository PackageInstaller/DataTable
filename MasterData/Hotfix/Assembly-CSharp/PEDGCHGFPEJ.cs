using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.BattleRecorder;
using GF2.Message;
using ProtoObject;
using UnityEngine;

public class PEDGCHGFPEJ : NLJMIDDLAFP, HLACNAGOBOE
{
	[CompilerGenerated]
	private sealed class MBCNPFBKNGF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0006: Stack underflow*/ >= (long)(ulong)checked((long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0006: Stack underflow*/ >= (long)(ulong)checked((long)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MBCNPFBKNGF(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				float num = 2f;
				CinemachineBrain cinemachineBrain = JEDDCELOEPH.GMLDMELEHEO();
				if (cinemachineBrain != null)
				{
					cinemachineBrain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseIn, num);
				}
				_003C_003E2__current = new WaitForSeconds(num);
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				JEDDCELOEPH.CEHCBAIKIII();
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	protected LFALJOKFAAA KHGBPEGKANO;

	protected readonly bool IIFBGFFANJH;

	protected int KDEGLMCLHJP = 1;

	private MICJOAPKCJA BALLFFFCLNA;

	private long KAPBKFAFMLD = -1L;

	private int AIBGDOIOLCL;

	public readonly int DNFLJBBMKBJ;

	private bool APEMLIHJEPH;

	private bool IHCAHADMINO;

	private HPBHOCGIEOL GPCOHNIKBBL;

	public LFALJOKFAAA OCCCBMACGKD => KHGBPEGKANO;

	public MICJOAPKCJA MICJOAPKCJA => BALLFFFCLNA;

	public bool KOLEDHCJDPL => IHCAHADMINO;

	public override void HOKBKJCEMDF()
	{
		base.HOKBKJCEMDF();
		AHAAMCOLMLL();
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(600u, JIGIJDBDOJJ);
		Singleton<MessageSystemEx>.Instance.AddListener(541u, KPGMIPEDLLD);
		Singleton<MessageSystemEx>.Instance.AddListener(672u, ECPMPKNEJGB);
		Singleton<MessageSystemEx>.Instance.AddListener(667u, DCHGEPBFOJN);
		LPODCIIGHID.LAJFHCIHOJL<FLDPFBJNJOL>(AFKDMDMGOAJ.MsgScDarkZoneInternalEnd, DLMGPCLCIID, FPDPCLKGMJF.DarkZone);
	}

	protected void BPIGNNOPBEM()
	{
		BFNMHCFDELN = JNPLIJFMHMB.eEmbattle;
		KHGBPEGKANO.PABOFCGHKCI(PLIAKPIMEOB, BALLFFFCLNA, this);
	}

	[CompilerGenerated]
	private void CILELHBPLAB(Action EKKHGACDHMG, bool GODGGLGHBJI)
	{
		if (IIFBGFFANJH)
		{
			JEECCCJOABN();
		}
		else
		{
			IPNCPAEOHNE();
		}
		HNPDKPBBNJF.CKHGCCLDHFA("预部署界面前");
	}

	private void DLMGPCLCIID(FLDPFBJNJOL DCAPJGFNDFA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101140u, false);
	}

	public void DJIOFOCGBIM(IReadOnlyList<PHKICOOEBGF> MJBCLIGOCKL, BJKCBLHBPGJ[] APLHFKABIOE)
	{
		EHPBLKONKNC(MJBCLIGOCKL);
		List<string> list = new List<string>();
		for (int i = 0; i < MJBCLIGOCKL.Count; i++)
		{
			list.Add("commonskill_Transfer_01_Down");
		}
		Singleton<INILNBIPACN>.Instance.DJCMMCOFOPJ<EFHAFGNGNDK>(list);
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(600u, JIGIJDBDOJJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(541u, KPGMIPEDLLD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(672u, ECPMPKNEJGB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(667u, DCHGEPBFOJN);
		LPODCIIGHID.GGBAEPMBPOH<FLDPFBJNJOL>(AFKDMDMGOAJ.MsgScDarkZoneInternalEnd, DLMGPCLCIID, FPDPCLKGMJF.DarkZone);
	}

	public void BKCNMKPBKKB()
	{
		if (GDJBHJCHADH != null)
		{
			Singleton<MFLIDGNAOFD>.Instance.EGHACGOKGOJ(GDJBHJCHADH.ILFMDHCHEIA, GDJBHJCHADH.HPMLIOLJFFH, GDJBHJCHADH.GLOIKPNOPKP, GDJBHJCHADH.HAGDNPJEBKE, GDJBHJCHADH.MAAHNFPPCKM, GDJBHJCHADH.OOPCDMFNNIE);
		}
	}

	private void JIGIJDBDOJJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((int)IHIJNGMLPPK.PGLIFEADPLM == -1000001)
		{
			BFNMHCFDELN = JNPLIJFMHMB.eEmbattle;
		}
	}

	private bool PKENINAGHIC(SLGInfo HLPFBCFMBNI)
	{
		return HLPFBCFMBNI.DefendCase switch
		{
			SLGInfo.DefendOneofCase.DefendUser => DebugCenter.Instance.DarkZonePlayMode.Equals(GGKJNKLDCAO.SLG_SINGLEROUND_ROLE), 
			SLGInfo.DefendOneofCase.Monster => NLOKAAFENBE.AHBKKJKMKOM(HLPFBCFMBNI.Monster.MonsterId) == 1, 
			_ => false, 
		};
	}

	protected void EHPBLKONKNC(IReadOnlyList<PHKICOOEBGF> MJBCLIGOCKL)
	{
		BFNMHCFDELN = JNPLIJFMHMB.eStart;
		LPODCIIGHID.LAJFHCIHOJL<KIBHDMLOEJF>(AFKDMDMGOAJ.MsgScStageReady, DCHBPMBCMGD, FPDPCLKGMJF.DarkZone);
		HDFMLNKODNM(MJBCLIGOCKL);
	}

	private void AHAAMCOLMLL()
	{
		if (MEPEGIKJGCD == null)
		{
			MEPEGIKJGCD = new JEDDCELOEPH();
			MEPEGIKJGCD.LPGHBBNLIFA(LEADNIFHFPD.EMLACPILNKI(), PLIAKPIMEOB, MNMDFEKCDNE, Singleton<OGNDAJIEOHA>.Instance.DCPOKIOEPFN, MGIFEAFGHJH: true, MNFFBNLMJNO: true);
		}
	}

	[IteratorStateMachine(typeof(MBCNPFBKNGF))]
	private IEnumerator HDLMHBFOBIN()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MBCNPFBKNGF(0);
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
		case JNPLIJFMHMB.eEmbattle:
		case JNPLIJFMHMB.Reconnecting:
		case JNPLIJFMHMB.eUpdate:
			EINLJKCLLCC.IBMHAOFCNAA();
			AAIPLOHGODN();
			HNMCGPHDKCP();
			break;
		case JNPLIJFMHMB.eEnd:
			HNMCGPHDKCP();
			break;
		case JNPLIJFMHMB.eInit:
		case JNPLIJFMHMB.eCutSceneShow:
		case JNPLIJFMHMB.eStart:
			break;
		}
	}

	protected override void FFBIIDJJBHB()
	{
		DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.DDFFPKBKAHM(JDHFEOIGKOI.InDzBattleWithNeedNet);
		Singleton<BPKKMBMFOFD>.Instance.GJHMPMOHEGO();
	}

	public PEDGCHGFPEJ(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB, MICJOAPKCJA HEFEFCDHPBD)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		BALLFFFCLNA = HEFEFCDHPBD;
		DNFLJBBMKBJ = HEFEFCDHPBD.IDCDOBMGOKG;
		GPCOHNIKBBL = HPBHOCGIEOL.None;
		IIFBGFFANJH = ((bool?)IAFDJEGAPCB.JOKJKBCBJAG("BattleReconnect")) ?? false;
		KAPBKFAFMLD = ((long?)IAFDJEGAPCB.JOKJKBCBJAG("BattleRandomSeed")) ?? (-1);
		APEMLIHJEPH = PKENINAGHIC(HEFEFCDHPBD.HLPFBCFMBNI);
		IHCAHADMINO = !KNOHAFAPDHF.GJOKPCGDMIF();
		AIBGDOIOLCL = (int)NLOKAAFENBE.GLMOGDNEHOM(HEFEFCDHPBD.HLPFBCFMBNI.Monster.MonsterId);
		LEADNIFHFPD = AMGKKDDDBIE(APEMLIHJEPH, DMLAAAJAFLL, HEFEFCDHPBD, AIBGDOIOLCL);
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzOxygenActive))
		{
			GPCOHNIKBBL |= HPBHOCGIEOL.UseOxygen;
		}
		LEADNIFHFPD.EEJDOMEICDN.JOCFKPDAEEJ = GPCOHNIKBBL;
		LEADNIFHFPD.EEJDOMEICDN.DPKJJNNCKKH = DMAIBPDOCDD.BNNAOFANOEO.NCCDKHJAJDH;
		HJOMJBKODMC();
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
		PNINMOINHIB = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
		KHGBPEGKANO = new LFALJOKFAAA();
		KHGBPEGKANO.JLAFDOJILFM(PLIAKPIMEOB, GGOAFPJADHM);
		MHNEHCBEKIE(HEFEFCDHPBD);
		BFNMHCFDELN = JNPLIJFMHMB.eLoading;
		DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.HHMAJHLPDKB(JDHFEOIGKOI.InDzBattleWithNeedNet);
	}

	protected override void FEOCDAPELPG()
	{
		base.FEOCDAPELPG();
		FMACPHOOEBB();
	}

	public override void GCOIBHGFMOC()
	{
		DebugCenter.Instance.KPEIFOJEGOH();
		BFNMHCFDELN = JNPLIJFMHMB.eRelease;
		ALFCODKNEDA();
		KHGBPEGKANO?.GCOIBHGFMOC();
		base.GCOIBHGFMOC();
		GC.Collect();
	}

	private void DCHBPMBCMGD(KIBHDMLOEJF BPNAMLNEDMJ)
	{
		LPODCIIGHID.GGBAEPMBPOH<KIBHDMLOEJF>(AFKDMDMGOAJ.MsgScStageReady, DCHBPMBCMGD, FPDPCLKGMJF.DarkZone);
		BFNMHCFDELN = JNPLIJFMHMB.eStart;
		EFPAFAJKLJK();
		AHAAMCOLMLL();
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(HDLMHBFOBIN(), PNIGEEBGDNO: true);
	}

	public void HDFMLNKODNM(IReadOnlyList<PHKICOOEBGF> MJBCLIGOCKL)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(301004u, PLIAKPIMEOB.BJHIGAPDGBP);
		KHGBPEGKANO.KBJEEOMGKAI();
		Singleton<MFLIDGNAOFD>.Instance.ECGAKGMMKLK(MJBCLIGOCKL);
	}

	private void DCHGEPBFOJN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		StageBattle stageBattle = (StageBattle)IHIJNGMLPPK.PGLIFEADPLM;
		if (stageBattle != null && stageBattle.StcStageId != 0)
		{
			INNEPKDCCGK iNNEPKDCCGK = LEADNIFHFPD.EMLACPILNKI();
			if (iNNEPKDCCGK.EEJDOMEICDN.GJPJLECLPHJ.BJHIGAPDGBP != stageBattle.StcStageId)
			{
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(stageBattle.StcStageId);
				iNNEPKDCCGK.EEJDOMEICDN.GJPJLECLPHJ = dataById;
				LEADNIFHFPD.EEJDOMEICDN.GJPJLECLPHJ = dataById;
			}
		}
	}

	protected override void HJDIOOGMHAB(PCOILLAMMGA FKPAKAAAKIA, DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(714u, null);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(0, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void MHNEHCBEKIE(MICJOAPKCJA HEFEFCDHPBD)
	{
		MLGCBFDMNPA mLGCBFDMNPA = LEADNIFHFPD.EMLACPILNKI() as MLGCBFDMNPA;
		int aIBGDOIOLCL = AIBGDOIOLCL;
		mLGCBFDMNPA.EEJDOMEICDN.GFCHIFCNDHF = aIBGDOIOLCL;
		mLGCBFDMNPA.EEJDOMEICDN.GJPJLECLPHJ = PLIAKPIMEOB;
		mLGCBFDMNPA.NKGFNBPBCGI<JPIBEPHOMCD>().Init(mLGCBFDMNPA);
		mLGCBFDMNPA.NKGFNBPBCGI<HFHPGDOKJOH>().GKPOKNNDMFJ();
		GEOBAEMHBHB gEOBAEMHBHB = mLGCBFDMNPA.NKGFNBPBCGI<GEOBAEMHBHB>();
		gEOBAEMHBHB.Init(mLGCBFDMNPA);
		gEOBAEMHBHB.HNFPCBAKEAC(HEFEFCDHPBD);
	}

	protected unsafe override void FMACPHOOEBB()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000a: Invalid comparison between I4 and Unknown
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ <= ((int[])/*Error near IL_0004: Stack underflow*/)[checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			if (5 >= (int)/*Error near IL_0008: ldloca 55 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ <= 4)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0018: Stack underflow*/ <= (nint)(*(IntPtr*)(nint)(/*Error near IL_0012: Stack underflow*/ * /*Error near IL_0012: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_0024: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_001d: Stack underflow*/ > /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001d: Read out of bounds.*/;
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(PLIAKPIMEOB.IHCHOJFOAAJ);
		if (oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0 || Singleton<AccountNetCmdHandler>.Instance.PPBJMIGBHAO(PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.EMBATTLE_BEFORE))
		{
			KECMOMBLHJL.MJCGJPPMLNB(PLIAKPIMEOB.IHCHOJFOAAJ, POAGNKEACJG.EMBATTLE_BEFORE, (Action EKKHGACDHMG, bool GODGGLGHBJI) =>
			{
				if (IIFBGFFANJH)
				{
					JEECCCJOABN();
				}
				else
				{
					IPNCPAEOHNE();
				}
				HNPDKPBBNJF.CKHGCCLDHFA("预部署界面前");
			});
		}
		else
		{
			CILELHBPLAB(null, GODGGLGHBJI: false);
		}
	}

	private void KPGMIPEDLLD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = (int)IHIJNGMLPPK.PGLIFEADPLM;
		_ = -1000001;
	}

	public override void PPBPGJPKPJB()
	{
		base.PPBPGJPKPJB();
		BPIGNNOPBEM();
	}

	protected override void FKMNHDAJJEB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		base.FKMNHDAJJEB(IHIJNGMLPPK);
		ALFCODKNEDA();
	}

	public override int CNPBKPOBKKB()
	{
		if (DOIAAKIFOEE.GNCOLGJOLCJ())
		{
			return 100;
		}
		switch (KDEGLMCLHJP)
		{
		case 1:
			LODIPHHGMFE.CNPBKPOBKKB(PLIAKPIMEOB, BNFDLPKJGHE);
			Singleton<BACPBJAAMDE>.Instance.CKJMPBMDOBD();
			Singleton<IMMEAJFCEDG>.Instance.CKJMPBMDOBD();
			KDEGLMCLHJP++;
			return 20;
		case 2:
			Singleton<KOOODOBOGBA>.Instance.EBBLDIHOAAK(LODPNJFOIBN.UIDarkZoneEmbattlePanel);
			PKFDEHGGJHI();
			KDEGLMCLHJP++;
			return 30;
		case 3:
			KDEGLMCLHJP++;
			return 40;
		default:
			return 100;
		}
	}

	private void JEECCCJOABN()
	{
		LEADNIFHFPD.PCFIINPLMKD.IJNIAEPFPLK(LEADNIFHFPD.AKKOFPMMLNN);
		GHFHPHDBMKO gHFHPHDBMKO = new GHFHPHDBMKO(FFHMEDHDOCG.AFCJHBHEIOE());
		StageBattle stageBattle = null;
		if (((ENDPDEKKAJM)gHFHPHDBMKO).KHKKDBDAEGM(out NBCRecorder JEBLCNHOKLF))
		{
			stageBattle = JEBLCNHOKLF.StageInto;
		}
		if (stageBattle != null && KAPBKFAFMLD == stageBattle.RandomSeed)
		{
			Singleton<OGNDAJIEOHA>.Instance.KBJEEOMGKAI();
			LJLLGHNNJOP(JEBLCNHOKLF, null);
			JEDDCELOEPH.CEHCBAIKIII();
			Singleton<MessageSystemEx>.Instance.SendMessage(110088u, JEBLCNHOKLF);
		}
		else
		{
			IPNCPAEOHNE();
		}
	}
}
