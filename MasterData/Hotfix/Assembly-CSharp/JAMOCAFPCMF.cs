using System;
using System.Runtime.CompilerServices;
using GF.DarKov.LevelFlow;

public sealed class JAMOCAFPCMF
{
	[CompilerGenerated]
	private sealed class BHBPEAHIHDE
	{
		public JAMOCAFPCMF _003C_003E4__this;

		public uint flowId;

		public uint mapId;

		public Action<KAJAAOODPAK> onEnd;

		internal void LIJDLBAFNJL(KAJAAOODPAK result)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] opening end id={result.BBMEMCDLKCO} reason={result.MAAHNFPPCKM} err={result.HCACLDKOOCC}");
			}
			_003C_003E4__this.OEODMEPOGOH(flowId, mapId, result.MAAHNFPPCKM);
			if (onEnd != null)
			{
				onEnd(result);
			}
		}

		public BHBPEAHIHDE()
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

	private readonly DMKPIGEOJHI EFININNHPHK;

	private DarKovLevelFlowData MKCHKHBICAJ;

	private BLHGIGHMEFO KOLPGLCICCN;

	private EPPILKFCACI FOJHPLNKHLF;

	private LOBAECJLGKH NHHOOKNLIMG = new JFPFONJLHJH();

	private int HNFEGACGPKF = -1;

	private bool CIAKIKCNICB;

	private bool GPAOOEGEJJF;

	private bool AAKNKHOPFGN;

	private bool FJABNKPNFFM;

	private bool JLMDOGJLHFF;

	public bool PKDGPAJBEAC => CIAKIKCNICB;

	public int NPLAJJKJPOK => HNFEGACGPKF;

	public DarKovLevelStopData DLDPGBEIKFD
	{
		get
		{
			if (MKCHKHBICAJ == null || HNFEGACGPKF < 0 || HNFEGACGPKF >= MKCHKHBICAJ.stops.Count)
			{
				return null;
			}
			return MKCHKHBICAJ.stops.get_Item(HNFEGACGPKF);
		}
	}

	public bool EIKHMKOLEKL
	{
		get
		{
			if (CIAKIKCNICB && MKCHKHBICAJ != null && HNFEGACGPKF >= 0)
			{
				return HNFEGACGPKF == MKCHKHBICAJ.stops.Count - 1;
			}
			return false;
		}
	}

	public bool AJBMGBLPEIP
	{
		get
		{
			if (CIAKIKCNICB)
			{
				return GPAOOEGEJJF;
			}
			return false;
		}
	}

	public bool OEBOHEICPPB
	{
		get
		{
			if (CIAKIKCNICB && MKCHKHBICAJ != null)
			{
				return EFININNHPHK.HDHMNLCCAAO(MKCHKHBICAJ, HNFEGACGPKF);
			}
			return false;
		}
	}

	public event Action EGONCPCKBKH;

	public bool DDDNMACACNL(bool OMLFDMBPECE)
	{
		if (!AAKNKHOPFGN)
		{
			if (AJBMGBLPEIP & OMLFDMBPECE)
			{
				return !OEBOHEICPPB;
			}
			return false;
		}
		return true;
	}

	public void FNFBBMJFNOP()
	{
		FJABNKPNFFM = false;
	}

	public void JNEPHOCKMOL(int JFDBEBMJNEE)
	{
		if (CIAKIKCNICB && MKCHKHBICAJ != null && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < MKCHKHBICAJ.stops.Count)
		{
			HNFEGACGPKF = JFDBEBMJNEE;
			JLMDOGJLHFF = false;
			DarKovLevelStopData darKovLevelStopData = MKCHKHBICAJ.stops.get_Item(JFDBEBMJNEE);
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] gotoStop index={JFDBEBMJNEE} mapId={darKovLevelStopData.mapId} cutsceneId={darKovLevelStopData.openingCutsceneId}");
			}
			if (FOJHPLNKHLF != null)
			{
				FOJHPLNKHLF.BKKIOOPFPOI(JFDBEBMJNEE);
			}
			if (KOLPGLCICCN != null)
			{
				KOLPGLCICCN.CKCGGIJPCEO(darKovLevelStopData, JFDBEBMJNEE);
			}
		}
	}

	public void OEJBBFGOMIJ(BLHGIGHMEFO PIEJCMLCBBL, EPPILKFCACI LLBCNNLMBAH)
	{
		BACFGFJGMAP();
		KOLPGLCICCN = PIEJCMLCBBL;
		FOJHPLNKHLF = LLBCNNLMBAH;
		if (FOJHPLNKHLF != null && CIAKIKCNICB)
		{
			FOJHPLNKHLF.EDCPCIDKIPD += FEOABHFLGLL;
			FOJHPLNKHLF.BKKIOOPFPOI(HNFEGACGPKF);
			GPAOOEGEJJF = true;
		}
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] attachHost running={CIAKIKCNICB} stopIndex={HNFEGACGPKF} attached={GPAOOEGEJJF}");
		}
	}

	private void FEOABHFLGLL(int KHBKALDNBCJ)
	{
		if (CIAKIKCNICB && KHBKALDNBCJ == HNFEGACGPKF)
		{
			JLDEADOIBLM();
		}
	}

	public void LBABNBMEFHP()
	{
		BACFGFJGMAP();
		MKCHKHBICAJ = null;
		HNFEGACGPKF = -1;
		CIAKIKCNICB = false;
		JLMDOGJLHFF = false;
	}

	public void JLDEADOIBLM()
	{
		if (!CIAKIKCNICB || MKCHKHBICAJ == null)
		{
			return;
		}
		EFININNHPHK.KPGHJBAGKMD(DLDPGBEIKFD);
		int num = HNFEGACGPKF + 1;
		if (num >= MKCHKHBICAJ.stops.Count)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow);
			bool jLMDOGJLHFF = JLMDOGJLHFF;
			uint flowId = MKCHKHBICAJ.flowId;
			LBABNBMEFHP();
			if (jLMDOGJLHFF)
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[LevelFlow] no next stop while settlement hidden flow={flowId}" + "(没有后续站点,送回大厅)");
				EGONCPCKBKH?.Invoke();
			}
		}
		else
		{
			JNEPHOCKMOL(num);
		}
	}

	private void LNPNCHKFMOC(Action<KAJAAOODPAK> AAFICHJBFAP)
	{
		if (AAFICHJBFAP == null)
		{
			return;
		}
		KAJAAOODPAK obj = new KAJAAOODPAK
		{
			BBMEMCDLKCO = 0u,
			MAAHNFPPCKM = IHNJFIOKOIH.Skipped,
			EIDGGGEBAME = 0f,
			HCACLDKOOCC = string.Empty
		};
		try
		{
			AAFICHJBFAP(obj);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[LevelFlow] opening callback failed: {arg}");
		}
	}

	public void GNNHMPKAMLA(int JFDBEBMJNEE)
	{
		if (CIAKIKCNICB && MKCHKHBICAJ != null && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < MKCHKHBICAJ.stops.Count)
		{
			HNFEGACGPKF = JFDBEBMJNEE;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] syncStopIndex index={JFDBEBMJNEE} mapId={MKCHKHBICAJ.stops.get_Item(JFDBEBMJNEE).mapId}");
			}
			if (FOJHPLNKHLF != null)
			{
				FOJHPLNKHLF.BKKIOOPFPOI(JFDBEBMJNEE);
			}
		}
	}

	private void OEODMEPOGOH(uint MOFINOEMDNB, uint DHIALHLNLFH, IHNJFIOKOIH MOCNOCHBIGD)
	{
		if (MOFINOEMDNB != 0 && (MOCNOCHBIGD == IHNJFIOKOIH.Completed || MOCNOCHBIGD == IHNJFIOKOIH.Skipped))
		{
			NHHOOKNLIMG.HLHCCPFOKEO(MOFINOEMDNB, DHIALHLNLFH);
		}
	}

	public void ODDOHPEHCDF()
	{
		if (AJBMGBLPEIP)
		{
			JLMDOGJLHFF = true;
		}
	}

	private void NIKLHDMDOCD(DarKovLevelStopData OAFLBHNHBCL)
	{
		if (OAFLBHNHBCL == null)
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] opening enter running={CIAKIKCNICB} stopIndex={HNFEGACGPKF} stop=null");
			}
			return;
		}
		bool flag = MKCHKHBICAJ != null && NHHOOKNLIMG.IFCHGHOONKM(MKCHKHBICAJ.flowId, OAFLBHNHBCL.mapId);
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] opening enter running={CIAKIKCNICB} stopIndex={HNFEGACGPKF}" + $" mapId={OAFLBHNHBCL.mapId} cutsceneId={OAFLBHNHBCL.openingCutsceneId}" + $" playOpening={OAFLBHNHBCL.playOpening} onlyFirstTime={OAFLBHNHBCL.onlyFirstTime} opened={flag}");
		}
	}

	public void IBLBOIFPAPN(bool BMOHPPJLGFH)
	{
		AAKNKHOPFGN = BMOHPPJLGFH;
	}

	public void ODGCIDHODOG(LOBAECJLGKH AOEIKJKPOFL)
	{
		NHHOOKNLIMG = AOEIKJKPOFL ?? new JHBFKLEBHLO();
	}

	private bool NBGNIKCAECF(DarKovLevelStopData OAFLBHNHBCL)
	{
		if (!OAFLBHNHBCL.playOpening || OAFLBHNHBCL.openingCutsceneId == 0)
		{
			return false;
		}
		if (!OAFLBHNHBCL.onlyFirstTime)
		{
			return true;
		}
		if (MKCHKHBICAJ != null)
		{
			return !NHHOOKNLIMG.IFCHGHOONKM(MKCHKHBICAJ.flowId, OAFLBHNHBCL.mapId);
		}
		return true;
	}

	public void IDMFHJFJAGE()
	{
		FJABNKPNFFM = true;
	}

	public void MHGHPJNGJJK(DarKovLevelFlowData CMNDEBBHFHG, BLHGIGHMEFO PIEJCMLCBBL, EPPILKFCACI LLBCNNLMBAH)
	{
		if (CMNDEBBHFHG == null || CMNDEBBHFHG.stops.Count == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[LevelFlow] start ignored, flow empty");
			return;
		}
		int num = EFININNHPHK.NKOCNEDMPNE(CMNDEBBHFHG);
		if (num >= CMNDEBBHFHG.stops.Count)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow);
			return;
		}
		LBABNBMEFHP();
		MKCHKHBICAJ = CMNDEBBHFHG;
		KOLPGLCICCN = PIEJCMLCBBL;
		FOJHPLNKHLF = LLBCNNLMBAH;
		CIAKIKCNICB = true;
		HNFEGACGPKF = -1;
		if (FOJHPLNKHLF != null)
		{
			FOJHPLNKHLF.EDCPCIDKIPD += FEOABHFLGLL;
		}
		JNEPHOCKMOL(num);
	}

	public bool NNCIHCIJIDJ()
	{
		bool fJABNKPNFFM = FJABNKPNFFM;
		FJABNKPNFFM = false;
		return fJABNKPNFFM;
	}

	public JAMOCAFPCMF(DMKPIGEOJHI DEFOAMHMDLH)
	{
		EFININNHPHK = DEFOAMHMDLH ?? new DMKPIGEOJHI();
	}

	public void BACFGFJGMAP()
	{
		if (FOJHPLNKHLF != null)
		{
			FOJHPLNKHLF.EDCPCIDKIPD -= FEOABHFLGLL;
			FOJHPLNKHLF.DANNJKEKLGK();
		}
		KOLPGLCICCN = null;
		FOJHPLNKHLF = null;
		GPAOOEGEJJF = false;
	}

	public void EOKPEDGDFEN(Action<KAJAAOODPAK> AAFICHJBFAP = null)
	{
		BHBPEAHIHDE CS_0024_003C_003E8__locals12 = new BHBPEAHIHDE();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.onEnd = AAFICHJBFAP;
		DarKovLevelStopData darKovLevelStopData = DLDPGBEIKFD;
		NIKLHDMDOCD(darKovLevelStopData);
		if (darKovLevelStopData == null || !NBGNIKCAECF(darKovLevelStopData))
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[CutsceneProbe] opening skipped, see enter line for inputs");
			}
			LNPNCHKFMOC(CS_0024_003C_003E8__locals12.onEnd);
			return;
		}
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[LevelFlow] play opening failed, cutscene system missing");
			LNPNCHKFMOC(CS_0024_003C_003E8__locals12.onEnd);
			return;
		}
		MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
		{
			BBMEMCDLKCO = darKovLevelStopData.openingCutsceneId,
			DGFNHEKFACP = darKovLevelStopData.canSkip,
			IMGJCKONECM = null
		};
		CS_0024_003C_003E8__locals12.flowId = ((MKCHKHBICAJ != null) ? MKCHKHBICAJ.flowId : 0u);
		CS_0024_003C_003E8__locals12.mapId = darKovLevelStopData.mapId;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] opening request id={FJOHFBDLKDH.BBMEMCDLKCO} mapId={CS_0024_003C_003E8__locals12.mapId} canSkip={FJOHFBDLKDH.DGFNHEKFACP}");
		}
		mADPHEKFNMM.PADJHECFOCO(in FJOHFBDLKDH, (KAJAAOODPAK result) =>
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] opening end id={result.BBMEMCDLKCO} reason={result.MAAHNFPPCKM} err={result.HCACLDKOOCC}");
			}
			CS_0024_003C_003E8__locals12._003C_003E4__this.OEODMEPOGOH(CS_0024_003C_003E8__locals12.flowId, CS_0024_003C_003E8__locals12.mapId, result.MAAHNFPPCKM);
			if (CS_0024_003C_003E8__locals12.onEnd != null)
			{
				CS_0024_003C_003E8__locals12.onEnd(result);
			}
		});
	}
}
