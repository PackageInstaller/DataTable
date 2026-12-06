using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov.Cutscene;
using UnityEngine;

public sealed class MADPHEKFNMM : JJLHGCCHEDD, LKNPLACOLKF
{
	[CompilerGenerated]
	private sealed class EMIOHAEMLEP
	{
		public INDCODIBHHM triggers;

		public uint triggerId;

		public uint cutsceneId;

		public uint generation;

		public EMIOHAEMLEP()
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

		internal void DNLMGPBENAF(KAJAAOODPAK result)
		{
			triggers.BPGKBKBCKNO(triggerId, cutsceneId, generation, result.MBMLJOOEFPO || result.PPLCAPLIDOF || result.MAAHNFPPCKM == IHNJFIOKOIH.Skipped);
		}
	}

	[CompilerGenerated]
	private sealed class NAMOJIEKMEA
	{
		public MADPHEKFNMM _003C_003E4__this;

		public MNEBNGBPJIN request;

		public Action<KAJAAOODPAK> onEnd;

		public NAMOJIEKMEA()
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

		internal void FEHKHEHEMHH()
		{
			_003C_003E4__this.HJIACGGHNHO(request, onEnd);
		}
	}

	[CompilerGenerated]
	private sealed class JANPDMNGOPG
	{
		public MADPHEKFNMM _003C_003E4__this;

		public OFKOAKFOKKD owner;

		public JANPDMNGOPG()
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

		internal void FMMJJIDNNAJ(KAJAAOODPAK result)
		{
			_003C_003E4__this.CJJNMABLJDH(owner, result);
		}
	}

	private readonly GOPOGOKHPNO DAKGGOMMBMA = new GOPOGOKHPNO();

	private readonly ALABFMGOAKL BIIHJFAMMPD = new ALABFMGOAKL();

	private bool BFNBIFGAAOH;

	private readonly FADFKMOAJAG FMNOMPBBPPA = new FADFKMOAJAG();

	private readonly NACICFNIJMH MBFPJIJCHEO = new NACICFNIJMH();

	private readonly DGAKHINIGEH ANGPGCKJFIB = new DGAKHINIGEH();

	private readonly GPFDBMIOHIG PHNLBPCLGFL = new GPFDBMIOHIG();

	private readonly FMBCEMEDAGJ KEHJPLNHJON = new FMBCEMEDAGJ();

	private readonly GHIJMPGMFLP NLDBJBHGBKC = new GHIJMPGMFLP();

	private readonly CDLHMDKHJHI BNNFLLHOEBA = new CDLHMDKHJHI();

	private OFKOAKFOKKD NADDCLNHPDK;

	private DarKovCutsceneWatchdog LMBFDIFIFPL;

	private Action<KAJAAOODPAK> FJGBIHCFNDB;

	private readonly JOKEEIFCBEA CAKPHHDHLKC = new JOKEEIFCBEA();

	private readonly Queue<Action> GDLALBIMCMC = new Queue<Action>();

	private int MDOMPLJBKJH;

	private bool LOPIAIPFIMD;

	private INDCODIBHHM FAGBAKPPMAP;

	private GMFPCIJEOHH EAGKMJGGBAA;

	private JLIMJEELNFH PMENKMAIEBE;

	[CompilerGenerated]
	private GKJPHLPDMDH CNNMBGHLEOM__BackingField;

	public GKJPHLPDMDH BEKIFDIIKJM
	{
		[CompilerGenerated]
		get
		{
			return CNNMBGHLEOM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CNNMBGHLEOM__BackingField = value;
		}
	}

	internal JOKEEIFCBEA DBLGDPELFAF => CAKPHHDHLKC;

	public static MADPHEKFNMM IMEHFOJFKKB => PMOPOAMOAHO.KKEFBKJAOGA<MADPHEKFNMM>();

	public override bool PNGDGPHKMAF => true;

	internal GOPOGOKHPNO DKLPJMNLBPA => DAKGGOMMBMA;

	internal FADFKMOAJAG LFNEJHCPPCK => FMNOMPBBPPA;

	internal NACICFNIJMH PEGMPOECNFA => MBFPJIJCHEO;

	internal GPFDBMIOHIG GBAFDLKBEDP => PHNLBPCLGFL;

	internal CDLHMDKHJHI BMBPHIMICFM => BNNFLLHOEBA;

	internal OFKOAKFOKKD EPMGGJIIBHF => NADDCLNHPDK;

	private EEFIHPPLCOE NEBODKGPJLG => EEFIHPPLCOE.Cutscene;

	private bool HHMIKLEKMNJ
	{
		get
		{
			if (NADDCLNHPDK == null)
			{
				return GDLALBIMCMC.Count > 0;
			}
			return true;
		}
	}

	private bool DGHLLPACIFK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private string JDDFNGEEOJD => $"cutscene id={LMCOHIDCKJK} playing={GCKEKIHDCJN} queued={GDLALBIMCMC.Count}";

	public bool GCKEKIHDCJN
	{
		get
		{
			if (NADDCLNHPDK != null)
			{
				return NADDCLNHPDK.GCKEKIHDCJN;
			}
			return false;
		}
	}

	public uint LMCOHIDCKJK
	{
		get
		{
			if (NADDCLNHPDK == null)
			{
				return 0u;
			}
			return NADDCLNHPDK.BBMEMCDLKCO;
		}
	}

	public bool CPHCKPEJOIO
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((ushort[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/];
			/*Error near IL_0008: Unknown opcode: 0xB2*/;
		}
	}

	public bool GKONFHOIGOA
	{
		get
		{
			if (!LFNEJHCPPCK.JMPMDLNJKKJ)
			{
				if (NADDCLNHPDK != null)
				{
					return NADDCLNHPDK.GBIFBBCJBII;
				}
				return false;
			}
			return true;
		}
	}

	public FMKJNONMHDE MDKNMPBIGMI => DAKGGOMMBMA.IAHCIGPLCGI;

	public bool EMLBADKLGKB => BIIHJFAMMPD.LFCDCINBILJ;

	public float ABAPIPHCEKF => BIIHJFAMMPD.PHKAJCOCOMH;

	public bool GABIINNFGKN
	{
		get
		{
			if (NADDCLNHPDK != null)
			{
				return NADDCLNHPDK.GABIINNFGKN;
			}
			return false;
		}
	}

	public event Action<string> HJGMCKLGAOD;

	private static void OFNAJJBIIAP(Action<KAJAAOODPAK> JJKNCOLEFOO, uint IHCHOJFOAAJ, IHNJFIOKOIH MOCNOCHBIGD, string PGJKIKKCAPJ)
	{
		if (JJKNCOLEFOO == null)
		{
			return;
		}
		KAJAAOODPAK obj = new KAJAAOODPAK
		{
			BBMEMCDLKCO = IHCHOJFOAAJ,
			MAAHNFPPCKM = MOCNOCHBIGD,
			EIDGGGEBAME = 0f,
			HCACLDKOOCC = PGJKIKKCAPJ
		};
		try
		{
			JJKNCOLEFOO(obj);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] immediate callback failed id={IHCHOJFOAAJ}: {arg}");
		}
	}

	private void EFAKAIMMFHI(in CFAJBBPKGDM KIEJJIILIIG)
	{
		EMIOHAEMLEP CS_0024_003C_003E8__locals19 = new EMIOHAEMLEP();
		CS_0024_003C_003E8__locals19.triggers = FAGBAKPPMAP;
		if (KIEJJIILIIG.APDEAGJFCDI != HLLKLCIIBHM.Enter || CS_0024_003C_003E8__locals19.triggers == null || !CS_0024_003C_003E8__locals19.triggers.MIOJALEJGLP(KIEJJIILIIG.NKADKGAMLLJ, out CS_0024_003C_003E8__locals19.cutsceneId))
		{
			return;
		}
		CS_0024_003C_003E8__locals19.triggerId = KIEJJIILIIG.NKADKGAMLLJ;
		CS_0024_003C_003E8__locals19.generation = CS_0024_003C_003E8__locals19.triggers.GHHHANEOLEF;
		if (NADDCLNHPDK != null)
		{
			CS_0024_003C_003E8__locals19.triggers.BPGKBKBCKNO(CS_0024_003C_003E8__locals19.triggerId, CS_0024_003C_003E8__locals19.cutsceneId, CS_0024_003C_003E8__locals19.generation, GAHDKALPEHO: false);
			return;
		}
		CS_0024_003C_003E8__locals19.triggers.DMKAOIACCIN(CS_0024_003C_003E8__locals19.triggerId, out var PLBJLNMMDCI);
		MNEBNGBPJIN FJOHFBDLKDH = new MNEBNGBPJIN
		{
			BBMEMCDLKCO = CS_0024_003C_003E8__locals19.cutsceneId,
			DGFNHEKFACP = true,
			GAOCGIAIMNH = JCFBEKBMEJI.DALEECININJ?.BEGEIBGHMGH(CS_0024_003C_003E8__locals19.triggerId),
			IMGJCKONECM = new IHONKHPGNMB
			{
				AGJAOKPOMFG = KIEJJIILIIG.EGPOKHLBGIN,
				EPAKOPAEEKK = PLBJLNMMDCI,
				BHNCBFAMHMH = BEKIFDIIKJM
			}
		};
		PADJHECFOCO(in FJOHFBDLKDH, (KAJAAOODPAK result) =>
		{
			CS_0024_003C_003E8__locals19.triggers.BPGKBKBCKNO(CS_0024_003C_003E8__locals19.triggerId, CS_0024_003C_003E8__locals19.cutsceneId, CS_0024_003C_003E8__locals19.generation, result.MBMLJOOEFPO || result.PPLCAPLIDOF || result.MAAHNFPPCKM == IHNJFIOKOIH.Skipped);
		});
	}

	[CompilerGenerated]
	private void KLHIMPHBJFP()
	{
		FMNOMPBBPPA.GCOIBHGFMOC(0.5f);
	}

	private void HJIACGGHNHO(MNEBNGBPJIN FJOHFBDLKDH, Action<KAJAAOODPAK> AAFICHJBFAP)
	{
		JANPDMNGOPG CS_0024_003C_003E8__locals7 = new JANPDMNGOPG();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (LOPIAIPFIMD)
		{
			OFNAJJBIIAP(AAFICHJBFAP, FJOHFBDLKDH.BBMEMCDLKCO, IHNJFIOKOIH.Error, "System released");
			return;
		}
		if (FJOHFBDLKDH.BBMEMCDLKCO == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] play ignored, id=0");
			OFNAJJBIIAP(AAFICHJBFAP, FJOHFBDLKDH.BBMEMCDLKCO, IHNJFIOKOIH.Error, "id is 0");
			return;
		}
		OFKOAKFOKKD nADDCLNHPDK = NADDCLNHPDK;
		if (nADDCLNHPDK != null)
		{
			nADDCLNHPDK.CMDIPCEEPHO(HPJBDJAJMHL.Replaced);
			nADDCLNHPDK.GCOIBHGFMOC();
		}
		if (DAKGGOMMBMA.CPHCKPEJOIO)
		{
			GDJFKOEJAHC();
			if (DAKGGOMMBMA.CPHCKPEJOIO)
			{
				OFNAJJBIIAP(AAFICHJBFAP, FJOHFBDLKDH.BBMEMCDLKCO, IHNJFIOKOIH.Error, "Previous takeover release is incomplete");
				return;
			}
		}
		if (!ANGPGCKJFIB.KLFOPOFAHDH(FJOHFBDLKDH.BBMEMCDLKCO, out var DMLAAAJAFLL, out var PGJKIKKCAPJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] load failed id={FJOHFBDLKDH.BBMEMCDLKCO} err={PGJKIKKCAPJ}");
			GDJFKOEJAHC();
			OFNAJJBIIAP(AAFICHJBFAP, FJOHFBDLKDH.BBMEMCDLKCO, IHNJFIOKOIH.Error, PGJKIKKCAPJ);
			return;
		}
		FJGBIHCFNDB = AAFICHJBFAP;
		CS_0024_003C_003E8__locals7.owner = new OFKOAKFOKKD(this);
		NADDCLNHPDK = CS_0024_003C_003E8__locals7.owner;
		BFNBIFGAAOH = false;
		try
		{
			DAKGGOMMBMA.IOKPMFPGKGB(DMLAAAJAFLL.showMouseCursor ? HKELMGOHKCH.UI : HKELMGOHKCH.Cinematic);
			EMCNHEBDBNI(FMKJNONMHDE.Hud | FMKJNONMHDE.PlayerInput | FMKJNONMHDE.Crosshair | FMKJNONMHDE.MoveBypass);
			if (DMLAAAJAFLL.freezeWorld)
			{
				DAKGGOMMBMA.ICLMDPFBHJI(BLABJCPABPH: true, out PGJKIKKCAPJ);
			}
			KFJOMGCNCNC(DMLAAAJAFLL);
			CS_0024_003C_003E8__locals7.owner.PADJHECFOCO(DMLAAAJAFLL, in FJOHFBDLKDH, (KAJAAOODPAK result) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.CJJNMABLJDH(CS_0024_003C_003E8__locals7.owner, result);
			});
		}
		catch (Exception ex)
		{
			CJJNMABLJDH(CS_0024_003C_003E8__locals7.owner, new KAJAAOODPAK
			{
				BBMEMCDLKCO = FJOHFBDLKDH.BBMEMCDLKCO,
				MAAHNFPPCKM = IHNJFIOKOIH.Error,
				HCACLDKOOCC = ex.Message
			});
		}
	}

	public void PADJHECFOCO(in MNEBNGBPJIN FJOHFBDLKDH, Action<KAJAAOODPAK> AAFICHJBFAP = null)
	{
		NAMOJIEKMEA CS_0024_003C_003E8__locals6 = new NAMOJIEKMEA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.onEnd = AAFICHJBFAP;
		CS_0024_003C_003E8__locals6.request = FJOHFBDLKDH;
		GDLALBIMCMC.Enqueue(() =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.HJIACGGHNHO(CS_0024_003C_003E8__locals6.request, CS_0024_003C_003E8__locals6.onEnd);
		});
		JEHADCELHOA();
	}

	public void DEKDPDMLLGF(float NCAKKBGLALN)
	{
		BIIHJFAMMPD.LAGBBMAFNCB(NCAKKBGLALN);
	}

	private void JEHADCELHOA()
	{
		if (MDOMPLJBKJH != 0)
		{
			return;
		}
		while (GDLALBIMCMC.Count > 0)
		{
			Action action = GDLALBIMCMC.Dequeue();
			MDOMPLJBKJH++;
			try
			{
				action();
			}
			finally
			{
				MDOMPLJBKJH--;
			}
		}
	}

	public override void LPGHBBNLIFA()
	{
		LOPIAIPFIMD = false;
		LMBFDIFIFPL = DarKovCutsceneWatchdog.NGHCOKBEAEJ();
		LMBFDIFIFPL.LKHDEPDIMGF();
		LMBFDIFIFPL.OnTick = BEHLLAEBELL;
		LMBFDIFIFPL.OnLateTick = NFEHNLEFFAN;
		LMBFDIFIFPL.OnSweep = OPBLCHGDCLG;
		LMBFDIFIFPL.OnAbortRequest = MHGENJJPAJE;
		LMBFDIFIFPL.IsTakingOverProvider = () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((ushort[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/];
			/*Error near IL_0008: Unknown opcode: 0xB2*/;
		};
		KLOHKBBOIGP();
		PMENKMAIEBE = JLIMJEELNFH.IMEHFOJFKKB;
		PMENKMAIEBE?.HBADCEFODGB(this);
	}

	private static void KFJOMGCNCNC(DarKovCutsceneData DMLAAAJAFLL)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < DMLAAAJAFLL.tracks.Count; i++)
		{
			DarKovCutsceneTrackData darKovCutsceneTrackData = DMLAAAJAFLL.tracks.get_Item(i);
			if (darKovCutsceneTrackData != null)
			{
				num += darKovCutsceneTrackData.marks.Count;
				if (darKovCutsceneTrackData.trackKey != "Screen" && darKovCutsceneTrackData.trackKey != "Flow")
				{
					num2 += darKovCutsceneTrackData.marks.Count;
				}
			}
		}
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] play started id={DMLAAAJAFLL.id} name={DMLAAAJAFLL.name}" + $" duration={DMLAAAJAFLL.duration} freezeWorld={DMLAAAJAFLL.freezeWorld}" + $" cast={DMLAAAJAFLL.cast.Count} tracks={DMLAAAJAFLL.tracks.Count} marks={num}" + $" visualMarks={num2} nativePrefab={DMLAAAJAFLL.nativePrefabPath}");
		}
		if (DMLAAAJAFLL.cast.Count == 0 && num2 == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[CutsceneProbe] cutscene {DMLAAAJAFLL.id} has no visible content, only blackout/wait");
		}
	}

	public void GAHMCNPJAPG()
	{
		DAKGGOMMBMA.GAHMCNPJAPG();
	}

	public void EMCNHEBDBNI(FMKJNONMHDE BIHOOBHOMMJ)
	{
		DAKGGOMMBMA.KIOMHMGBHLJ(BIHOOBHOMMJ);
	}

	private void OPBLCHGDCLG()
	{
		GBMPFCJKPDP();
	}

	public void DNGKFEIIPPF(float GBCDHGCNHLD)
	{
		OFKOAKFOKKD nADDCLNHPDK = NADDCLNHPDK;
		if (nADDCLNHPDK != null && nADDCLNHPDK.GABIINNFGKN && GBCDHGCNHLD > 0f && !float.IsInfinity(GBCDHGCNHLD))
		{
			float num = Mathf.Min(GBCDHGCNHLD, 0.1f);
			BIIHJFAMMPD.OKLKJLAPMGP(num);
			FMNOMPBBPPA.OKLKJLAPMGP(num);
			nADDCLNHPDK.DNGKFEIIPPF(num);
		}
	}

	internal void NEALGGMHEGI(string LLBCNNLMBAH)
	{
		if (string.IsNullOrEmpty(LLBCNNLMBAH))
		{
			return;
		}
		Action<string> action = HJGMCKLGAOD;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story))
		{
			_ = action?.GetInvocationList().Length;
		}
		if (action == null)
		{
			return;
		}
		try
		{
			action(LLBCNNLMBAH);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] signal handler failed, signal={LLBCNNLMBAH}: {arg}");
		}
	}

	public void FANBMNGPLKC()
	{
		if (NADDCLNHPDK != null)
		{
			NADDCLNHPDK.FANBMNGPLKC();
		}
	}

	public void GCMBALLGABB(FMKJNONMHDE BIHOOBHOMMJ)
	{
		DAKGGOMMBMA.IGFLGMJLGBD(BIHOOBHOMMJ);
	}

	public void IMCEAAIMCFL()
	{
		if (NADDCLNHPDK != null)
		{
			NADDCLNHPDK.IMCEAAIMCFL();
		}
	}

	internal FBEDOLCPBAC IEJBFGDOLPC(OFKOAKFOKKD AGFOOEIJDHF, bool BLABJCPABPH, out string PGJKIKKCAPJ)
	{
		if (NADDCLNHPDK != AGFOOEIJDHF)
		{
			PGJKIKKCAPJ = "Stale battle freeze owner";
			return FBEDOLCPBAC.Failed;
		}
		if (!BLABJCPABPH && (CAKPHHDHLKC.LKHEGHDHKDB || FMNOMPBBPPA.JMPMDLNJKKJ || AGFOOEIJDHF.GBIFBBCJBII))
		{
			PGJKIKKCAPJ = "Restore battle view, camera and fade before releasing battle freeze";
			return FBEDOLCPBAC.Failed;
		}
		if (!BLABJCPABPH && (!FMNOMPBBPPA.HMODLKIMCFE || !BIIHJFAMMPD.LFCDCINBILJ || BIIHJFAMMPD.PHKAJCOCOMH > 0f))
		{
			PGJKIKKCAPJ = string.Empty;
			return FBEDOLCPBAC.Pending;
		}
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (BLABJCPABPH && !ANONFFFAHIH.PIGFPGOIMDG(CBDAOOCJGCJ.Cutscene) && nOIBENINIII != null)
		{
			if (nOIBENINIII.HPMHAMDGPII != null)
			{
				default(GEBJIEOECGK).ANAKHIOHHFB(nOIBENINIII);
			}
			if (!ANONFFFAHIH.EJCBMNDMHIE && ((nOIBENINIII.FLOFFJEJKGL != null && nOIBENINIII.FLOFFJEJKGL.JCEDNLBIDHC) || (nOIBENINIII.LJLGPNJMHOH != null && (nOIBENINIII.LJLGPNJMHOH.AEAAHEHJNPH == BCLMLNALJEE.Roll || nOIBENINIII.LJLGPNJMHOH.AEAAHEHJNPH == BCLMLNALJEE.Walk || nOIBENINIII.LJLGPNJMHOH.AEAAHEHJNPH == BCLMLNALJEE.Run))))
			{
				PGJKIKKCAPJ = string.Empty;
				return FBEDOLCPBAC.Pending;
			}
		}
		if (!BLABJCPABPH)
		{
			DAKGGOMMBMA.NEJFBBBFDCM(FMKJNONMHDE.Hud | FMKJNONMHDE.PlayerInput | FMKJNONMHDE.Crosshair | FMKJNONMHDE.MoveBypass);
			if ((DAKGGOMMBMA.IAHCIGPLCGI & ~FMKJNONMHDE.WorldFreeze) != 0)
			{
				PGJKIKKCAPJ = "Battle input/HUD restoration failed";
				return FBEDOLCPBAC.Failed;
			}
		}
		return DAKGGOMMBMA.ICLMDPFBHJI(BLABJCPABPH, out PGJKIKKCAPJ);
	}

	private void KLOHKBBOIGP()
	{
		INDCODIBHHM iNDCODIBHHM = INDCODIBHHM.CPBCCELOMJJ;
		if (iNDCODIBHHM != FAGBAKPPMAP)
		{
			FAGBAKPPMAP?.MODICEEOPPK(EAGKMJGGBAA);
			FAGBAKPPMAP = iNDCODIBHHM;
			if (EAGKMJGGBAA == null)
			{
				EAGKMJGGBAA = EFAKAIMMFHI;
			}
			FAGBAKPPMAP?.BKLNOBHICGJ(EAGKMJGGBAA);
		}
	}

	internal void HMFLIBPAAIG(HashSet<NOIBENINIII> FHEGIPDKCIE, int AANGEOLLIJA, bool JBLOLKENCKC)
	{
		KEHJPLNHJON.KHHAIAPMDAF(FHEGIPDKCIE, AANGEOLLIJA);
		if (FHEGIPDKCIE == null)
		{
			return;
		}
		NOIBENINIII nOIBENINIII = ((PHLALMOHEID.NJDAHKKCOKB != null) ? PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL : null);
		foreach (NOIBENINIII item in FHEGIPDKCIE)
		{
			if (JBLOLKENCKC || nOIBENINIII == null || item != nOIBENINIII)
			{
				KEHJPLNHJON.OIKBIILKIED(item);
			}
		}
	}

	public override void GCOIBHGFMOC()
	{
		LOPIAIPFIMD = true;
		BFNBIFGAAOH = false;
		PMENKMAIEBE?.GNCHLMIOCBK(this);
		PMENKMAIEBE = null;
		FAGBAKPPMAP?.MODICEEOPPK(EAGKMJGGBAA);
		FAGBAKPPMAP = null;
		BEKIFDIIKJM = null;
		uint iHCHOJFOAAJ = LMCOHIDCKJK;
		LMBFDIFIFPL = null;
		OLMLKPHMFJF(DarKovCutsceneWatchdog.GCCMABMJBBD, "watchdogDestroy");
		if (NADDCLNHPDK != null)
		{
			OFKOAKFOKKD nADDCLNHPDK = NADDCLNHPDK;
			NADDCLNHPDK = null;
			OLMLKPHMFJF(nADDCLNHPDK.GCOIBHGFMOC, "directorRelease");
		}
		Action<KAJAAOODPAK> fJGBIHCFNDB = FJGBIHCFNDB;
		FJGBIHCFNDB = null;
		OLMLKPHMFJF(MBFPJIJCHEO.GCOIBHGFMOC, "avgAwaiter");
		OLMLKPHMFJF(FMNOMPBBPPA.LNFFJAEMNND, "cameraRig");
		OLMLKPHMFJF(CAKPHHDHLKC.KCCFLHAEGFG, "battleView");
		OLMLKPHMFJF(KEHJPLNHJON.KCCFLHAEGFG, "castHider");
		OLMLKPHMFJF(NLDBJBHGBKC.OEAKDHDOBMI, "streamFocus");
		OLMLKPHMFJF(EPFPDAONLEL, "worldFreeze");
		OLMLKPHMFJF(DAKGGOMMBMA.KGMHJINBNED, "takeover");
		OLMLKPHMFJF(BIIHJFAMMPD.GCOIBHGFMOC, "fade");
		OLMLKPHMFJF(ANGPGCKJFIB.NIJCKENBIHJ, "loader");
		OLMLKPHMFJF(PHNLBPCLGFL.NIJCKENBIHJ, "anchorLibrary");
		HJGMCKLGAOD = null;
		OFNAJJBIIAP(fJGBIHCFNDB, iHCHOJFOAAJ, IHNJFIOKOIH.Aborted, "system released");
	}

	private void NFEHNLEFFAN()
	{
		if (NADDCLNHPDK != null)
		{
			NADDCLNHPDK.BECDHHLDAPL();
		}
	}

	public void APFLKGPIMOB()
	{
		DAKGGOMMBMA.APFLKGPIMOB();
	}

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
	}

	private void CJJNMABLJDH(OFKOAKFOKKD AGFOOEIJDHF, KAJAAOODPAK PLDNADKNAIA)
	{
		if (NADDCLNHPDK != AGFOOEIJDHF)
		{
			return;
		}
		MDOMPLJBKJH++;
		try
		{
			EOICMOGNJDF(PLDNADKNAIA);
		}
		finally
		{
			MDOMPLJBKJH--;
			JEHADCELHOA();
		}
	}

	private void EPFPDAONLEL()
	{
		DAKGGOMMBMA.ICLMDPFBHJI(BLABJCPABPH: false, out var _);
	}

	internal FBEDOLCPBAC AMADCKAGDCM(out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (!ANONFFFAHIH.CEAMMALAAJH(CBDAOOCJGCJ.Cutscene) || !BIIHJFAMMPD.LFCDCINBILJ)
		{
			return FBEDOLCPBAC.Pending;
		}
		if (BIIHJFAMMPD.PHKAJCOCOMH < 1f)
		{
			PGJKIKKCAPJ = "Battle encounter actions require a fully black screen";
			return FBEDOLCPBAC.Failed;
		}
		return FBEDOLCPBAC.Succeeded;
	}

	public void EKELMLFAEFL()
	{
		if (NADDCLNHPDK != null)
		{
			NADDCLNHPDK.EKELMLFAEFL();
		}
	}

	private void MHGENJJPAJE(HPJBDJAJMHL IMJEPJKHLDA)
	{
		ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] abort requested by watchdog, source={IMJEPJKHLDA}");
		MDOMPLJBKJH++;
		try
		{
			NADDCLNHPDK?.CMDIPCEEPHO(IMJEPJKHLDA);
			if (NADDCLNHPDK == null)
			{
				DAKGGOMMBMA.CLGIGBJFFBF();
				BIIHJFAMMPD.LAGBBMAFNCB(0f);
			}
		}
		finally
		{
			MDOMPLJBKJH--;
			JEHADCELHOA();
		}
	}

	public void HODFOHABHAM(float IEELGIJIDAL, float GBCDHGCNHLD)
	{
		BIIHJFAMMPD.HODFOHABHAM(IEELGIJIDAL, GBCDHGCNHLD);
	}

	private void BEHLLAEBELL(float MDIJHOFAPFM)
	{
		KLOHKBBOIGP();
		bool cJMCEMLEGAH = GABIINNFGKN || (NADDCLNHPDK != null && NADDCLNHPDK.OPJKMJMELKB);
		DAKGGOMMBMA.OKLKJLAPMGP(MDIJHOFAPFM, cJMCEMLEGAH);
		float mDIJHOFAPFM = (GABIINNFGKN ? 0f : Mathf.Min(MDIJHOFAPFM, 0.1f));
		BIIHJFAMMPD.OKLKJLAPMGP(mDIJHOFAPFM);
		FMNOMPBBPPA.OKLKJLAPMGP(mDIJHOFAPFM);
		MBFPJIJCHEO.OKLKJLAPMGP(MDIJHOFAPFM);
		OFKOAKFOKKD nADDCLNHPDK = NADDCLNHPDK;
		if (nADDCLNHPDK != null)
		{
			if (CAKPHHDHLKC.LKHEGHDHKDB && DMAIBPDOCDD.DFEEPCCOFGG != null && !DMAIBPDOCDD.DFEEPCCOFGG.BCCHCLDFHNE())
			{
				nADDCLNHPDK.HKJMBHGKHNA("Unclassified effect appeared during battle cutscene");
			}
			else
			{
				nADDCLNHPDK.Update(MDIJHOFAPFM);
			}
		}
	}

	public override void NHLCAJHFPLF()
	{
	}

	internal void LBMEHMLLPGF(Vector3 PLBJLNMMDCI)
	{
		NLDBJBHGBKC.DKFGGMGIDHM(PLBJLNMMDCI);
	}

	public void GDJFKOEJAHC()
	{
		if (NADDCLNHPDK != null)
		{
			NADDCLNHPDK.CMDIPCEEPHO(HPJBDJAJMHL.External);
		}
		else
		{
			DAKGGOMMBMA.GCOIBHGFMOC();
		}
	}

	private void EOICMOGNJDF(KAJAAOODPAK PLDNADKNAIA)
	{
		Action<KAJAAOODPAK> fJGBIHCFNDB = FJGBIHCFNDB;
		FJGBIHCFNDB = null;
		if (NADDCLNHPDK != null)
		{
			OFKOAKFOKKD nADDCLNHPDK = NADDCLNHPDK;
			NADDCLNHPDK = null;
			OLMLKPHMFJF(nADDCLNHPDK.GCOIBHGFMOC, "directorRelease");
		}
		OLMLKPHMFJF(MBFPJIJCHEO.GCOIBHGFMOC, "avgAwaiter");
		OLMLKPHMFJF(() =>
		{
			FMNOMPBBPPA.GCOIBHGFMOC(0.5f);
		}, "cameraRig");
		OLMLKPHMFJF(CAKPHHDHLKC.KCCFLHAEGFG, "battleView");
		OLMLKPHMFJF(KEHJPLNHJON.KCCFLHAEGFG, "castHider");
		OLMLKPHMFJF(NLDBJBHGBKC.OEAKDHDOBMI, "streamFocus");
		OLMLKPHMFJF(GDJFKOEJAHC, "takeover");
		OLMLKPHMFJF(EPFPDAONLEL, "worldFreeze");
		if (PLDNADKNAIA.MAAHNFPPCKM == IHNJFIOKOIH.Aborted || PLDNADKNAIA.MAAHNFPPCKM == IHNJFIOKOIH.Error || PLDNADKNAIA.MAAHNFPPCKM == IHNJFIOKOIH.Timeout)
		{
			OLMLKPHMFJF(() =>
			{
				BIIHJFAMMPD.LAGBBMAFNCB(0f);
			}, "fadeClear");
		}
		else
		{
			BFNBIFGAAOH = BIIHJFAMMPD.PHKAJCOCOMH > 0f;
		}
		if (fJGBIHCFNDB == null)
		{
			return;
		}
		try
		{
			fJGBIHCFNDB(PLDNADKNAIA);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] play callback failed id={PLDNADKNAIA.BBMEMCDLKCO}: {arg}");
		}
	}

	public void JMFEDLNECDO(FMKJNONMHDE BIHOOBHOMMJ)
	{
		DAKGGOMMBMA.NEJFBBBFDCM(BIHOOBHOMMJ);
	}

	[CompilerGenerated]
	private void POCKGGBNMNN()
	{
		BIIHJFAMMPD.LAGBBMAFNCB(0f);
	}

	public void CMDIPCEEPHO(HPJBDJAJMHL IMJEPJKHLDA)
	{
		if (NADDCLNHPDK != null)
		{
			NADDCLNHPDK.CMDIPCEEPHO(IMJEPJKHLDA);
		}
		else if (BFNBIFGAAOH)
		{
			BFNBIFGAAOH = false;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] abort releases handed-over fade alpha={BIIHJFAMMPD.PHKAJCOCOMH:F2} source={IMJEPJKHLDA}");
			}
			BIIHJFAMMPD.LAGBBMAFNCB(0f);
		}
	}

	[CompilerGenerated]
	private bool AGHEPHADBAJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((ushort[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/];
		/*Error near IL_0008: Unknown opcode: 0xB2*/;
	}

	public bool GBMPFCJKPDP()
	{
		bool flag = DAKGGOMMBMA.DOCBLJPFFLF(NADDCLNHPDK == null);
		if (flag && NADDCLNHPDK != null)
		{
			NADDCLNHPDK.CMDIPCEEPHO(HPJBDJAJMHL.Watchdog);
		}
		return flag;
	}

	public string KBDOGMLBANG()
	{
		return DAKGGOMMBMA.KBDOGMLBANG();
	}

	public override void PAKCEIGMFDA()
	{
	}

	internal FBEDOLCPBAC KKOFCNIFBON(OFKOAKFOKKD AGFOOEIJDHF, bool KGLHBNLBMMA, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (NADDCLNHPDK != AGFOOEIJDHF)
		{
			PGJKIKKCAPJ = "Stale battle visibility owner";
			return FBEDOLCPBAC.Failed;
		}
		if (!KGLHBNLBMMA && DMAIBPDOCDD.DFEEPCCOFGG != null && !DMAIBPDOCDD.DFEEPCCOFGG.BCCHCLDFHNE())
		{
			PGJKIKKCAPJ = "Battle effects must declare their source before hiding";
			return FBEDOLCPBAC.Failed;
		}
		if (!KGLHBNLBMMA && !ANONFFFAHIH.CEAMMALAAJH(CBDAOOCJGCJ.Cutscene))
		{
			PGJKIKKCAPJ = "Battle visibility requires acknowledged Cutscene freeze";
			return FBEDOLCPBAC.Failed;
		}
		CAKPHHDHLKC.FCHGPGONDMM(AGFOOEIJDHF, KGLHBNLBMMA);
		return FBEDOLCPBAC.Succeeded;
	}

	private static void OLMLKPHMFJF(Action EKKHGACDHMG, string FGFDEEDIBAO)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			EKKHGACDHMG();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] release step {FGFDEEDIBAO} failed: {arg}");
		}
	}

	public void HGDALGEFPNM()
	{
		ANGPGCKJFIB.NIJCKENBIHJ();
		PHNLBPCLGFL.NIJCKENBIHJ();
	}
}
