using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class GBOPGKBJMFI : NNOCOMOKKFG
{
	public enum AFFGBMCACNC
	{
		Gm,
		Online
	}

	[CompilerGenerated]
	private sealed class HNGKEDKKKCP
	{
		public GBOPGKBJMFI _003C_003E4__this;

		public MLNLDKKCBGJ param;

		public HNGKEDKKKCP()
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

		internal void IABOOFIINEO()
		{
			_003C_003E4__this.BJABODABJCD?.MMHJNNBJLDB(KJEECLPKBHF.GOKKJAGNFPK.NewRound, "StartNewMatch");
			KMPIGDNPEMK.NJDDJGIDLEJ(param, ref _003C_003E4__this.BODOHBFIMKO);
		}
	}

	[CompilerGenerated]
	private sealed class FPNMGILPFKP
	{
		public GBOPGKBJMFI _003C_003E4__this;

		public MLNLDKKCBGJ param;

		public FPNMGILPFKP()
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

		internal void FCFGLIOGAPP()
		{
			_003C_003E4__this.BJABODABJCD?.MMHJNNBJLDB(KJEECLPKBHF.GOKKJAGNFPK.NewRound, "StartGameAuto");
			KMPIGDNPEMK.OHOENKEEHCI(param, ref _003C_003E4__this.BODOHBFIMKO);
		}
	}

	[CompilerGenerated]
	private sealed class NBIPNMPCBHC
	{
		public GBOPGKBJMFI _003C_003E4__this;

		public Action startAction;

		internal void JGCDCEJIPGA(bool hasReconnect)
		{
			try
			{
				if (hasReconnect)
				{
					_003C_003E4__this.BPHCOKMGLMD();
				}
				else
				{
					startAction?.Invoke();
				}
			}
			finally
			{
				_003C_003E4__this.OBLADIIPJCI();
			}
		}

		public NBIPNMPCBHC()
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

	[CompilerGenerated]
	private sealed class KGIHJAEKKJK
	{
		public GBOPGKBJMFI _003C_003E4__this;

		public string reason;

		internal void JDIKFBKLAOA()
		{
			_003C_003E4__this.OPFIBFMBKAB?.NIJCKENBIHJ("EndRound:" + reason);
		}

		public KGIHJAEKKJK()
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

	public NAOGBCEJCKK CEHFLNFNONE = new NAOGBCEJCKK();

	[CompilerGenerated]
	private AFFGBMCACNC ONGLEBABHDG__BackingField = AFFGBMCACNC.Online;

	private ACKKGDBNILK.ECOLPDOIOAG BODOHBFIMKO;

	private float KALODELAPCC = float.NegativeInfinity;

	private const float PEOAAMBLMBC = 60f;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF PHJHIMEPEBH;

	private ACKKGDBNILK.ECOLPDOIOAG EKMKLPOCIIJ;

	private float ONMEDFJKLOF;

	[CompilerGenerated]
	private KJEECLPKBHF DBDMCHPAIBL__BackingField;

	[CompilerGenerated]
	private BBIDFHMKJJI FPDGEOPLMHF__BackingField;

	private Action HMEBCNGEBFI;

	public AFFGBMCACNC JLKAOBMDGLP
	{
		[CompilerGenerated]
		get
		{
			return ONGLEBABHDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ONGLEBABHDG__BackingField = value;
		}
	}

	public KJEECLPKBHF BJABODABJCD
	{
		[CompilerGenerated]
		get
		{
			return DBDMCHPAIBL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBDMCHPAIBL__BackingField = value;
		}
	}

	public BBIDFHMKJJI OPFIBFMBKAB
	{
		[CompilerGenerated]
		get
		{
			return FPDGEOPLMHF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FPDGEOPLMHF__BackingField = value;
		}
	}

	public bool GIGCLHIKGGH => HMEBCNGEBFI != null;

	public bool LOGHHNCCMLE
	{
		get
		{
			if (BODOHBFIMKO != null)
			{
				return BODOHBFIMKO.ONLPMPFPNBC;
			}
			return true;
		}
	}

	private static void ADOMLJMMKBI(string LOFOELMBDBM, Action CLJAGNNBCDP)
	{
		try
		{
			CLJAGNNBCDP();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovRound] EndRound 收口异常 step={LOFOELMBDBM}\n{arg}");
		}
	}

	private void IOMGICOFFHN(object BPNAMLNEDMJ)
	{
		if (FBKABNKFJIC())
		{
			JJAAEHGJFOB(EDABJLJPCOI.ExitTypeForce);
		}
	}

	protected override void OONPKLNIDAK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010004u, HHFNGELGKNK);
		EJAHFHGOHKA("Destroy");
		BJABODABJCD?.BGEOHDGJPOC();
		OPFIBFMBKAB?.BGEOHDGJPOC();
	}

	public void JPHEIGGPILC(ulong FGGOFDJBDKM, uint DHIALHLNLFH, bool MJDKBAOGCLE, bool HGDLMCMFDFH)
	{
		BJABODABJCD?.MMHJNNBJLDB(KJEECLPKBHF.GOKKJAGNFPK.NewRound, $"StartBigTeleport room={FGGOFDJBDKM} map={DHIALHLNLFH}");
		KMPIGDNPEMK.JPHEIGGPILC(FGGOFDJBDKM, DHIALHLNLFH, ref BODOHBFIMKO, MJDKBAOGCLE, HGDLMCMFDFH);
	}

	public override void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1010004u, HHFNGELGKNK);
		BJABODABJCD = new KJEECLPKBHF(this);
		BJABODABJCD.LPGHBBNLIFA();
		OPFIBFMBKAB = new BBIDFHMKJJI(this);
		OPFIBFMBKAB.LPGHBBNLIFA();
	}

	public bool AOHFOJDMJNC(DHIAMOMOGMN MKEEPLMCHFD, Action<DHIAMOMOGMN> LMDNMDKLLFO)
	{
		if (BODOHBFIMKO != null && !BODOHBFIMKO.ONLPMPFPNBC && !BODOHBFIMKO.CHKNEHEFAIH)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
			BODOHBFIMKO.AOHFOJDMJNC(MKEEPLMCHFD, LMDNMDKLLFO);
			return true;
		}
		return false;
	}

	public void BPHCOKMGLMD()
	{
		BJABODABJCD?.MMHJNNBJLDB(KJEECLPKBHF.GOKKJAGNFPK.NewRound, "ReconnectDarKovGameFromLobby");
		KMPIGDNPEMK.BPHCOKMGLMD(ref BODOHBFIMKO);
	}

	private void IMMFMAMBMIG()
	{
		EJAHFHGOHKA("Reacquire");
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance?.MGCENNJICGN();
		if (mCCHHLJGDBF != null)
		{
			mCCHHLJGDBF.OOCBIHBMDFA();
			PHJHIMEPEBH = mCCHHLJGDBF;
			EKMKLPOCIIJ = null;
			ONMEDFJKLOF = Time.realtimeSinceStartup + 60f;
		}
	}

	private void BKNCHHPEPNN()
	{
		Action hMEBCNGEBFI = HMEBCNGEBFI;
		HMEBCNGEBFI = null;
		if (hMEBCNGEBFI == null)
		{
			return;
		}
		try
		{
			hMEBCNGEBFI();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchManager] scene load begin hook failed\n{arg}");
		}
	}

	public void IMLKELKHNCB(MLNLDKKCBGJ BLBAOLKJKLI, bool GJAIBGFACOO = false)
	{
		FPNMGILPFKP CS_0024_003C_003E8__locals5 = new FPNMGILPFKP();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.param = BLBAOLKJKLI;
		OKADGPLDOFB(Debug_QuickEntrance.ANGKPCAGFAK, () =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.BJABODABJCD?.MMHJNNBJLDB(KJEECLPKBHF.GOKKJAGNFPK.NewRound, "StartGameAuto");
			KMPIGDNPEMK.OHOENKEEHCI(CS_0024_003C_003E8__locals5.param, ref CS_0024_003C_003E8__locals5._003C_003E4__this.BODOHBFIMKO);
		}, GJAIBGFACOO);
	}

	public void BKILEADIBEB()
	{
		CEHFLNFNONE = new NAOGBCEJCKK();
	}

	public void MEBNIBHHBJA(AFFGBMCACNC GDOKHMHOCKH)
	{
		JLKAOBMDGLP = GDOKHMHOCKH;
	}

	public void BEAFNHJJJIL(MLNLDKKCBGJ BLBAOLKJKLI)
	{
		HNGKEDKKKCP CS_0024_003C_003E8__locals5 = new HNGKEDKKKCP();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.param = BLBAOLKJKLI;
		OKADGPLDOFB(AFFGBMCACNC.Online, () =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.BJABODABJCD?.MMHJNNBJLDB(KJEECLPKBHF.GOKKJAGNFPK.NewRound, "StartNewMatch");
			KMPIGDNPEMK.NJDDJGIDLEJ(CS_0024_003C_003E8__locals5.param, ref CS_0024_003C_003E8__locals5._003C_003E4__this.BODOHBFIMKO);
		});
	}

	public void JJAAEHGJFOB(EDABJLJPCOI PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BJABODABJCD?.NDBOBPBLEBJ(PAPJDGEPNMB);
		KMPIGDNPEMK.JJAAEHGJFOB(PAPJDGEPNMB, ref BODOHBFIMKO, JJKNCOLEFOO);
	}

	public void MLMGDJNHOIH()
	{
		if (BJABODABJCD == null || BJABODABJCD.MMHJNNBJLDB(KJEECLPKBHF.GOKKJAGNFPK.ContinueRound, "ReconnectDarKovGame"))
		{
			OPFIBFMBKAB?.IMDACMEBAHI();
			KMPIGDNPEMK.MLMGDJNHOIH(ref BODOHBFIMKO);
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		BJABODABJCD?.Update();
		OPFIBFMBKAB?.Update();
		KMPGCHBCJAJ();
	}

	internal void AGKGJJDGDNP(string MOCNOCHBIGD)
	{
		EJAHFHGOHKA("SessionAbort");
		if (BODOHBFIMKO != null && !BODOHBFIMKO.ONLPMPFPNBC)
		{
			BODOHBFIMKO.DEOLKPJOOIJ();
		}
		KAIODCAECCC("SessionAbort:" + MOCNOCHBIGD);
	}

	private void EJAHFHGOHKA(string MOCNOCHBIGD)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF pHJHIMEPEBH = PHJHIMEPEBH;
		if (pHJHIMEPEBH != null)
		{
			PHJHIMEPEBH = null;
			EKMKLPOCIIJ = null;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info("[DarKovMatchManager] Enter unblock reason=" + MOCNOCHBIGD);
			}
			pHJHIMEPEBH.NBGDMGDLJHG();
		}
	}

	private void OBLADIIPJCI()
	{
		if (PHJHIMEPEBH != null)
		{
			if (BODOHBFIMKO == null || BODOHBFIMKO.ONLPMPFPNBC)
			{
				EJAHFHGOHKA("NoLauncher");
			}
			else
			{
				EKMKLPOCIIJ = BODOHBFIMKO;
			}
		}
	}

	public void KECHHHBLPAB(MLNLDKKCBGJ BLBAOLKJKLI)
	{
		MEBNIBHHBJA(AFFGBMCACNC.Online);
		BJABODABJCD?.MMHJNNBJLDB(KJEECLPKBHF.GOKKJAGNFPK.NewRound, "StartNewMatchDirect");
		KMPIGDNPEMK.NJDDJGIDLEJ(BLBAOLKJKLI, ref BODOHBFIMKO);
	}

	public bool FBKABNKFJIC()
	{
		if (CEHFLNFNONE != null)
		{
			return CEHFLNFNONE.HMBOKDKBACH != 0;
		}
		return false;
	}

	private void KMPGCHBCJAJ()
	{
		if (PHJHIMEPEBH != null)
		{
			if (Time.realtimeSinceStartup >= ONMEDFJKLOF)
			{
				LoggerHelper.Error($"[DarKovMatchManager] Enter block timeout after {60f}s, force unblock. dispatched={EKMKLPOCIIJ != null}");
				EJAHFHGOHKA("Timeout");
			}
			else if (EKMKLPOCIIJ != null && (EKMKLPOCIIJ.ONLPMPFPNBC || EKMKLPOCIIJ != BODOHBFIMKO))
			{
				EJAHFHGOHKA("LauncherEnd");
			}
		}
	}

	public bool CIKEBGHPHMG()
	{
		if (CEHFLNFNONE?.BDFOCHGIHLA != null)
		{
			return CEHFLNFNONE.BDFOCHGIHLA.IDCDOBMGOKG != 0;
		}
		return false;
	}

	public void KAIODCAECCC(string MOCNOCHBIGD)
	{
		KGIHJAEKKJK CS_0024_003C_003E8__locals5 = new KGIHJAEKKJK();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.reason = MOCNOCHBIGD;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info("[DarKovRound] EndRound reason=" + CS_0024_003C_003E8__locals5.reason);
		}
		ADOMLJMMKBI("StageFinish", () =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.OPFIBFMBKAB?.NIJCKENBIHJ("EndRound:" + CS_0024_003C_003E8__locals5.reason);
		});
		ADOMLJMMKBI("DarKovOperationProxy", () =>
		{
			JCFBEKBMEJI.MPGEIDLHJKK?.KAIODCAECCC();
		});
		ADOMLJMMKBI("DarKovSystemProxy", () =>
		{
			JCFBEKBMEJI.LKCFPHANMLN?.KAIODCAECCC();
		});
	}

	private void OKADGPLDOFB(AFFGBMCACNC GDOKHMHOCKH, Action ODJAKNCIFKK, bool GJAIBGFACOO = false)
	{
		NBIPNMPCBHC CS_0024_003C_003E8__locals6 = new NBIPNMPCBHC();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.startAction = ODJAKNCIFKK;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup - KALODELAPCC < 2f)
		{
			return;
		}
		KALODELAPCC = realtimeSinceStartup;
		MEBNIBHHBJA(GDOKHMHOCKH);
		if (GJAIBGFACOO)
		{
			IMMFMAMBMIG();
		}
		DOGIIFOGEPL dOGIIFOGEPL = JCFBEKBMEJI.OOLHEJBIILA;
		if (dOGIIFOGEPL == null)
		{
			try
			{
				CS_0024_003C_003E8__locals6.startAction?.Invoke();
				return;
			}
			finally
			{
				OBLADIIPJCI();
			}
		}
		dOGIIFOGEPL.KLJELBOAECG((bool hasReconnect) =>
		{
			try
			{
				if (hasReconnect)
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.BPHCOKMGLMD();
				}
				else
				{
					CS_0024_003C_003E8__locals6.startAction?.Invoke();
				}
			}
			finally
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.OBLADIIPJCI();
			}
		});
	}

	public void DHCFPIPKANJ(Action KDCDDHOLFNO)
	{
		HMEBCNGEBFI = KDCDDHOLFNO;
	}

	public void CCAMHONPADN()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1010012u, null);
		BJABODABJCD?.CBGJPBOAIHI();
		BKNCHHPEPNN();
		EJAHFHGOHKA("SceneLoadBegin");
		AKPGGEHLCNM.KOLGJBJEHHL();
		ICCLKILKKGL.IMEHFOJFKKB.OOPBDGGGELK(CEHFLNFNONE?.BDFOCHGIHLA?.IDCDOBMGOKG ?? 0, CEHFLNFNONE?.FGJEIPOIONN);
		Singleton<FBMILMFLJFI>.Instance.HPMMMIJOOGF(CEHFLNFNONE);
	}

	private void HHFNGELGKNK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ICCLKILKKGL.IMEHFOJFKKB.LDHBGEHDNCK();
		CEHFLNFNONE?.MNAJGOGIHFO(null, "DarKovMatchManager.OnLeaveDarKovGame");
	}
}
