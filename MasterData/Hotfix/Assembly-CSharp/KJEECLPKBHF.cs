using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarKov.UI;
using GF2.Message;
using LogEngine;
using StaticTable;
using UnityEngine;

public class KJEECLPKBHF
{
	public enum NBLHMBIEFOM
	{
		Idle,
		Entering,
		Playing,
		Leaving
	}

	public enum GOKKJAGNFPK
	{
		NewRound,
		ContinueRound
	}

	[CompilerGenerated]
	private sealed class DMHGIHMAHLK
	{
		public KJEECLPKBHF _003C_003E4__this;

		public string reason;

		public DMHGIHMAHLK()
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

		internal void GEKCMHNCPBL()
		{
			_003C_003E4__this.AGFOOEIJDHF.AGKGJJDGDNP(reason);
		}

		internal void LFKPGNEOKJO()
		{
			_003C_003E4__this.AGFOOEIJDHF.CEHFLNFNONE?.MNAJGOGIHFO(null, "DarKovSessionGuard.Abort:" + reason);
		}
	}

	[CompilerGenerated]
	private sealed class CJDMECCKIBG
	{
		public bool owned;

		public Func<DBIADKJGBHE, bool> dispatch;

		public DBIADKJGBHE finished;

		internal void NBIIMFCCGMP()
		{
			owned = dispatch(finished);
		}

		public CJDMECCKIBG()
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
	private sealed class KPAPFLDDILF
	{
		public Func<DBIADKJGBHE, bool> dispatch;

		public DBIADKJGBHE finished;

		internal void MINIKOLBJAM()
		{
			dispatch(finished);
		}

		public KPAPFLDDILF()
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

	private const float EPIIFCIOJJA = 60f;

	private const float EJEOMIOFHJG = 300f;

	private const float EPIAHEAKPGC = 60f;

	private const float GMJEMHFNKHE = 30f;

	private const float KKPIMGBECHK = 2f;

	private readonly GBOPGKBJMFI AGFOOEIJDHF;

	private NBLHMBIEFOM GEGHENLENEF;

	private string NMCMALLOGID = string.Empty;

	private float JPAODJHPMJL;

	private float MAKFAMALHKH;

	private bool HHCPCPAAGKO;

	private string CGNJILMDHND = string.Empty;

	private float PPNDPMPCNMG = -1f;

	private float GODNMDKFAKL;

	private bool HFIFAGMGKJG;

	private bool GLNFHPBAJAJ;

	private bool NLMBIJFIBBC;

	private DBIADKJGBHE BLGEJMJCEJA;

	private Func<DBIADKJGBHE, bool> KDLPLPMEJPM;

	private bool LLNMKDFLGCP;

	private bool KFKICFHLOLD;

	public NBLHMBIEFOM NAJGOAKOHFA => GEGHENLENEF;

	public bool GKPEALKAGGN
	{
		get
		{
			if (GEGHENLENEF == NBLHMBIEFOM.Leaving)
			{
				return HFIFAGMGKJG;
			}
			return false;
		}
	}

	public bool KAIFIAHFFKI => PPNDPMPCNMG >= 0f;

	public void DELBKDPHOLP(string CLJAGNNBCDP)
	{
		if (GEGHENLENEF == NBLHMBIEFOM.Entering)
		{
			CGNJILMDHND = CLJAGNNBCDP;
			MAKFAMALHKH = 0f;
		}
	}

	private static void PGGCKFLLAJG(string LOFOELMBDBM, Action CLJAGNNBCDP)
	{
		try
		{
			CLJAGNNBCDP();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovSession] step failed step={LOFOELMBDBM}\n{arg}");
		}
	}

	public bool MMHJNNBJLDB(GOKKJAGNFPK KAAFGNGLFGL, string MOCNOCHBIGD)
	{
		if (KAAFGNGLFGL == GOKKJAGNFPK.ContinueRound && (GEGHENLENEF == NBLHMBIEFOM.Leaving || KFKICFHLOLD))
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info($"[DarKovSession] continue-round entry skipped reason={MOCNOCHBIGD} phase={GEGHENLENEF} settled={KFKICFHLOLD} phaseReason={NMCMALLOGID}");
			}
			return false;
		}
		ICIJJDOCOKE(NBLHMBIEFOM.Entering, MOCNOCHBIGD);
		KFKICFHLOLD = false;
		JPAODJHPMJL = 0f;
		MAKFAMALHKH = 0f;
		HHCPCPAAGKO = false;
		CGNJILMDHND = string.Empty;
		PJFAJBKNDEJ();
		APMLLPAPOLJ();
		return true;
	}

	private void JKGLPKNCILJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GEGHENLENEF == NBLHMBIEFOM.Entering)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info($"[DarKovSession] entered in {JPAODJHPMJL:F1}s");
			}
			ICIJJDOCOKE(NBLHMBIEFOM.Playing, "EnterGameProcessFinish");
			PJFAJBKNDEJ();
		}
	}

	private bool IEDPNHFLOAH()
	{
		CJDMECCKIBG CS_0024_003C_003E8__locals12 = new CJDMECCKIBG();
		CS_0024_003C_003E8__locals12.finished = BLGEJMJCEJA;
		CS_0024_003C_003E8__locals12.dispatch = KDLPLPMEJPM;
		if (CS_0024_003C_003E8__locals12.finished == null || CS_0024_003C_003E8__locals12.dispatch == null)
		{
			return false;
		}
		if (!NAOBIJKLBGP())
		{
			return false;
		}
		APMLLPAPOLJ();
		PGGCKFLLAJG("BlankView", () =>
		{
			(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as JDLIKLIDHNC)?.PPMACMCKKHI();
		});
		CS_0024_003C_003E8__locals12.owned = false;
		PGGCKFLLAJG("SettlementInPlace", () =>
		{
			CS_0024_003C_003E8__locals12.owned = CS_0024_003C_003E8__locals12.dispatch(CS_0024_003C_003E8__locals12.finished);
		});
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info($"[DarKovSession] settlement dispatched in place owned={CS_0024_003C_003E8__locals12.owned} stageId={CS_0024_003C_003E8__locals12.finished.GICFPAGICGE} reason={NMCMALLOGID} {EABCGDJGPAB()}");
		}
		LLNMKDFLGCP = CS_0024_003C_003E8__locals12.owned;
		return CS_0024_003C_003E8__locals12.owned;
	}

	private void PMMOGBKJEIP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GEGHENLENEF == NBLHMBIEFOM.Entering)
		{
			HHCPCPAAGKO = false;
			MAKFAMALHKH = 0f;
		}
	}

	public void FDCOCJEPAKK(string PLDNADKNAIA)
	{
		CMDIPCEEPHO("LauncherFailed:" + PLDNADKNAIA + " step=" + CGNJILMDHND);
	}

	public void GNPJDAHIBJJ()
	{
		if (PPNDPMPCNMG >= 0f && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info($"[DarKovSession] connection restored after {PPNDPMPCNMG:F1}s");
		}
		PPNDPMPCNMG = -1f;
	}

	public void CMDIPCEEPHO(string MOCNOCHBIGD, bool ACBNAICBKLB = true)
	{
		DMHGIHMAHLK CS_0024_003C_003E8__locals9 = new DMHGIHMAHLK();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.reason = MOCNOCHBIGD;
		if (GEGHENLENEF == NBLHMBIEFOM.Leaving)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info("[DarKovSession] abort ignored, already leaving. reason=" + CS_0024_003C_003E8__locals9.reason + " leavingReason=" + NMCMALLOGID);
			}
			return;
		}
		if (GEGHENLENEF == NBLHMBIEFOM.Idle)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info("[DarKovSession] abort ignored, session idle. reason=" + CS_0024_003C_003E8__locals9.reason + " idleReason=" + NMCMALLOGID);
			}
			return;
		}
		bool flag = ACBNAICBKLB && NLNLBMLNEPF();
		ICIJJDOCOKE(NBLHMBIEFOM.Leaving, CS_0024_003C_003E8__locals9.reason);
		GODNMDKFAKL = 0f;
		HFIFAGMGKJG = !flag;
		GLNFHPBAJAJ = false;
		NLMBIJFIBBC = false;
		LLNMKDFLGCP = false;
		PJFAJBKNDEJ();
		PGGCKFLLAJG("Launcher", () =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.AGFOOEIJDHF.AGKGJJDGDNP(CS_0024_003C_003E8__locals9.reason);
		});
		PGGCKFLLAJG("Cutscene", () =>
		{
			MADPHEKFNMM.IMEHFOJFKKB?.CMDIPCEEPHO(HPJBDJAJMHL.SessionAbort);
		});
		PGGCKFLLAJG("Network", () =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.ForceStopDarKov, null, null);
			Singleton<OLOPEGPBALI>.Instance.GHEBOBABACM();
		});
		PGGCKFLLAJG("Room", () =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.AGFOOEIJDHF.CEHFLNFNONE?.MNAJGOGIHFO(null, "DarKovSessionGuard.Abort:" + CS_0024_003C_003E8__locals9.reason);
		});
		if (flag)
		{
			PGGCKFLLAJG("Prompt", BHJEHJLKBBJ);
		}
	}

	private void AIBPBIANNPG(float PBJNMIALFIJ)
	{
		JPAODJHPMJL += PBJNMIALFIJ;
		if (!HHCPCPAAGKO)
		{
			MAKFAMALHKH += PBJNMIALFIJ;
		}
		if (MAKFAMALHKH > 60f)
		{
			CMDIPCEEPHO($"EnterStall:{MAKFAMALHKH:F0}s step={CGNJILMDHND}");
		}
		else if (JPAODJHPMJL > 300f)
		{
			CMDIPCEEPHO($"EnterTimeout:{JPAODJHPMJL:F0}s step={CGNJILMDHND} inSceneLoad={HHCPCPAAGKO}");
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1010007u, JKGLPKNCILJ);
		Singleton<MessageSystemEx>.Instance.AddListener(1010001u, PMMOGBKJEIP);
		Singleton<MessageSystemEx>.Instance.AddListener(NMGEPGLEION.DarKovLostServer, OGFLGFJFBHK);
		Singleton<MessageSystemEx>.Instance.AddListener(NMGEPGLEION.ReconnectAndLogin, ECFCLNFCCFC);
	}

	private void ECFCLNFCCFC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GNPJDAHIBJJ();
	}

	private void PJFAJBKNDEJ()
	{
		PPNDPMPCNMG = -1f;
	}

	private void FOKAMILNDJM(float PBJNMIALFIJ)
	{
		if (!HFIFAGMGKJG)
		{
			return;
		}
		GODNMDKFAKL += PBJNMIALFIJ;
		if (Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
		{
			JFPIMDKAANE();
			return;
		}
		IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
		if (!(lOADBBADNNB is JDLIKLIDHNC))
		{
			KKKKMPLCDGP(lOADBBADNNB);
		}
		else if (!GLNFHPBAJAJ)
		{
			GLNFHPBAJAJ = true;
			if (!IEDPNHFLOAH())
			{
				NMJCJMEFIHF();
			}
		}
		else
		{
			JFPIMDKAANE();
		}
	}

	public void CBGJPBOAIHI()
	{
		if (GEGHENLENEF == NBLHMBIEFOM.Entering)
		{
			HHCPCPAAGKO = true;
			MAKFAMALHKH = 0f;
		}
	}

	private void APMLLPAPOLJ()
	{
		BLGEJMJCEJA = null;
		KDLPLPMEJPM = null;
	}

	private void OGFLGFJFBHK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (GEGHENLENEF == NBLHMBIEFOM.Playing && !(PPNDPMPCNMG >= 0f))
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info("[DarKovSession] lost server, backstop started");
			}
			PPNDPMPCNMG = 0f;
		}
	}

	private string EABCGDJGPAB()
	{
		GDMJGFANEAM gDMJGFANEAM = AGFOOEIJDHF.CEHFLNFNONE?.BDFOCHGIHLA;
		JCKFIGDOFFE jCKFIGDOFFE = Singleton<OLOPEGPBALI>.Instance.KIBDCFHAHFG(OLOPEGPBALI.JIIHPOBAENM.Main);
		return $"roomId={gDMJGFANEAM?.IDCDOBMGOKG ?? 0} scene={Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB?.GetType().Name} " + $"loading={Singleton<FBMILMFLJFI>.Instance.FMHJDJFDLAA} mainAlive={jCKFIGDOFFE?.EDIPEPHAHKE() ?? false} " + $"enter={JPAODJHPMJL:F1}s step={CGNJILMDHND}";
	}

	private void AMOADIFMLAI(float PBJNMIALFIJ)
	{
		if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN && !(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC))
		{
			ICIJJDOCOKE(NBLHMBIEFOM.Idle, "LeftDarKovScene");
			PJFAJBKNDEJ();
		}
		else if (PPNDPMPCNMG >= 0f)
		{
			PPNDPMPCNMG += PBJNMIALFIJ;
			if (PPNDPMPCNMG > 60f)
			{
				CMDIPCEEPHO($"LostBackstop:{PPNDPMPCNMG:F0}s");
			}
		}
	}

	private void ICIJJDOCOKE(NBLHMBIEFOM GCJPMPHCKAN, string MOCNOCHBIGD)
	{
		if (GEGHENLENEF != GCJPMPHCKAN && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info($"[DarKovSession] phase {GEGHENLENEF} -> {GCJPMPHCKAN} reason={MOCNOCHBIGD}");
		}
		GEGHENLENEF = GCJPMPHCKAN;
		NMCMALLOGID = MOCNOCHBIGD;
	}

	private void BHJEHJLKBBJ()
	{
		DarKovCursor.OCFCFLOIGBC(this, HKELMGOHKCH.UI);
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(105L), null, FJIDILICLHP, null, -100, showCancelButton: false);
	}

	public void Update()
	{
		if (GEGHENLENEF == NBLHMBIEFOM.Idle)
		{
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		if (unscaledDeltaTime >= 2f)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
			return;
		}
		switch (GEGHENLENEF)
		{
		case NBLHMBIEFOM.Entering:
			AIBPBIANNPG(unscaledDeltaTime);
			break;
		case NBLHMBIEFOM.Playing:
			AMOADIFMLAI(unscaledDeltaTime);
			break;
		case NBLHMBIEFOM.Leaving:
			FOKAMILNDJM(unscaledDeltaTime);
			break;
		}
	}

	public bool EAFLKFDNPAG(DBIADKJGBHE BHEKFOOEJFF, Func<DBIADKJGBHE, bool> FDCNIHBPOAJ)
	{
		KFKICFHLOLD = true;
		if (GEGHENLENEF == NBLHMBIEFOM.Entering || GEGHENLENEF == NBLHMBIEFOM.Leaving)
		{
			BLGEJMJCEJA = BHEKFOOEJFF;
			KDLPLPMEJPM = FDCNIHBPOAJ;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info($"[DarKovSession] settlement deferred until loading released, phase={GEGHENLENEF} stageId={BHEKFOOEJFF?.GICFPAGICGE ?? 0}");
			}
			CMDIPCEEPHO("FinishedWhileEntering", ACBNAICBKLB: false);
			return true;
		}
		if (GEGHENLENEF == NBLHMBIEFOM.Playing)
		{
			ICIJJDOCOKE(NBLHMBIEFOM.Idle, "Finished");
			PJFAJBKNDEJ();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.DarKovRoundEnded, null, null);
		return false;
	}

	private void JFPIMDKAANE()
	{
		if (!LLNMKDFLGCP && !(GODNMDKFAKL <= 30f) && !NLMBIJFIBBC)
		{
			NLMBIJFIBBC = true;
			LoggerHelper.Error($"[DarKovSession] leave not finished in {GODNMDKFAKL:F0}s, retry ReturnMain. {EABCGDJGPAB()}");
			if (!Singleton<FBMILMFLJFI>.Instance.KJOAHIMOBKN)
			{
				NMJCJMEFIHF();
			}
		}
	}

	private static bool NLNLBMLNEPF()
	{
		if (!(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC))
		{
			return Singleton<FBMILMFLJFI>.Instance.FMHJDJFDLAA == OPAIOHOAACK.DarKov;
		}
		return true;
	}

	private static bool NAOBIJKLBGP()
	{
		return Singleton<OLOPEGPBALI>.Instance.KIBDCFHAHFG(OLOPEGPBALI.JIIHPOBAENM.Main)?.EDIPEPHAHKE() ?? false;
	}

	public void GCCOABPDAPJ(EDABJLJPCOI PAPJDGEPNMB)
	{
		if (GEGHENLENEF != NBLHMBIEFOM.Playing)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info($"[DarKovSession] server exit ignored, type={PAPJDGEPNMB} phase={GEGHENLENEF} reason={NMCMALLOGID}");
			}
		}
		else
		{
			CMDIPCEEPHO("ServerExit:" + PAPJDGEPNMB, ACBNAICBKLB: false);
		}
	}

	private void FJIDILICLHP(object BLBAOLKJKLI)
	{
		DarKovCursor.DPFEIGDGFFM(this);
		if (GEGHENLENEF == NBLHMBIEFOM.Leaving && !HFIFAGMGKJG)
		{
			HFIFAGMGKJG = true;
			GODNMDKFAKL = 0f;
		}
	}

	public KJEECLPKBHF(GBOPGKBJMFI AGFOOEIJDHF)
	{
		this.AGFOOEIJDHF = AGFOOEIJDHF;
	}

	private void KKKKMPLCDGP(IMHOCDOPHBO NKLOIHCAJOG)
	{
		KPAPFLDDILF CS_0024_003C_003E8__locals6 = new KPAPFLDDILF();
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			LoggerHelper.Info($"[DarKovSession] leave complete in {GODNMDKFAKL:F1}s scene={NKLOIHCAJOG?.GetType().Name} reason={NMCMALLOGID}");
		}
		ICIJJDOCOKE(NBLHMBIEFOM.Idle, "LeaveComplete");
		LLNMKDFLGCP = false;
		CS_0024_003C_003E8__locals6.finished = BLGEJMJCEJA;
		CS_0024_003C_003E8__locals6.dispatch = KDLPLPMEJPM;
		APMLLPAPOLJ();
		if (CS_0024_003C_003E8__locals6.finished != null && CS_0024_003C_003E8__locals6.dispatch != null && !(NKLOIHCAJOG is FKOFOGILLFP))
		{
			PGGCKFLLAJG("DeferredSettlement", () =>
			{
				CS_0024_003C_003E8__locals6.dispatch(CS_0024_003C_003E8__locals6.finished);
			});
		}
		PGGCKFLLAJG("LevelConfig", () =>
		{
			DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>()?.OIABGGFHNCL("DarKovSessionGuard.CompleteLeave");
		});
	}

	private void NMJCJMEFIHF()
	{
		if (NAOBIJKLBGP())
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
		}
		else
		{
			Singleton<AccountNetCmdHandler>.Instance.BPDEEIPELBJ();
		}
	}

	public void NDBOBPBLEBJ(EDABJLJPCOI PAPJDGEPNMB)
	{
		if (GEGHENLENEF != NBLHMBIEFOM.Leaving)
		{
			ICIJJDOCOKE(NBLHMBIEFOM.Idle, "ExitRequested:" + PAPJDGEPNMB);
			PJFAJBKNDEJ();
		}
	}

	public void BGEOHDGJPOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010007u, JKGLPKNCILJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010001u, PMMOGBKJEIP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.DarKovLostServer, OGFLGFJFBHK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.ReconnectAndLogin, ECFCLNFCCFC);
	}
}
