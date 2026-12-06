using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class CGOHJJNPBKN
{
	private readonly EFNFHMFKCPJ APBKEOIENCE;

	private readonly Dictionary<uint, EJACPDCIOIE> NCBEIFMNBEK = new Dictionary<uint, EJACPDCIOIE>();

	private readonly Dictionary<uint, ILJHDKHNLJC> ADPLBLEKACL = new Dictionary<uint, ILJHDKHNLJC>();

	private readonly Dictionary<uint, PIIIMEHPPGB> AFAPKFLPLMM = new Dictionary<uint, PIIIMEHPPGB>();

	private readonly Dictionary<uint, POOIFAGGJFC> NOEPNPBGGMP = new Dictionary<uint, POOIFAGGJFC>();

	private readonly List<ILJHDKHNLJC> PEIJEKACJGG = new List<ILJHDKHNLJC>();

	private readonly HashSet<uint> NBPDPEKPHGF = new HashSet<uint>();

	private readonly HashSet<uint> KDJICCJMOKE = new HashSet<uint>();

	private readonly HashSet<uint> BCDCFOACNFL = new HashSet<uint>();

	private readonly HashSet<uint> AMDBJJAFIFH = new HashSet<uint>();

	[CompilerGenerated]
	private uint FMKBKPGDKFO__BackingField;

	[CompilerGenerated]
	private int BEEABECNFNP__BackingField;

	public uint KJCIKGFCDEP
	{
		[CompilerGenerated]
		get
		{
			return FMKBKPGDKFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FMKBKPGDKFO__BackingField = value;
		}
	}

	public int MMDABBJGEAC
	{
		[CompilerGenerated]
		get
		{
			return BEEABECNFNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BEEABECNFNP__BackingField = value;
		}
	}

	private void CLFGAHAFGFN(int CNIAKPFKFJF)
	{
		LKPKEOCIFAI.PGFOMEPKMGE.ForcePreLoadAll();
		List<PIIIMEHPPGB> list = LKPKEOCIFAI.PGFOMEPKMGE.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			PIIIMEHPPGB pIIIMEHPPGB = list.get_Item(i);
			if (pIIIMEHPPGB != null && pIIIMEHPPGB.CNIAKPFKFJF == CNIAKPFKFJF)
			{
				NLEOPDIDJNF(pIIIMEHPPGB);
			}
		}
		LKPKEOCIFAI.OKLICAKLHGF.ForcePreLoadAll();
		List<POOIFAGGJFC> list2 = LKPKEOCIFAI.OKLICAKLHGF.GetList();
		for (int j = 0; j < list2.Count; j++)
		{
			POOIFAGGJFC pOOIFAGGJFC = list2.get_Item(j);
			if (pOOIFAGGJFC != null && pOOIFAGGJFC.CNIAKPFKFJF == CNIAKPFKFJF)
			{
				DJIHDNMECNF(pOOIFAGGJFC);
			}
		}
	}

	public bool KEDIMNPNALH(uint OPKGGMEDAML, out PIIIMEHPPGB DMLAAAJAFLL)
	{
		if (BCDCFOACNFL.Contains(OPKGGMEDAML) || !AFAPKFLPLMM.TryGetValue(OPKGGMEDAML, out DMLAAAJAFLL))
		{
			JECDLIAGEDI("interact-depot-missing", OPKGGMEDAML, "IobjDepotV1 depot_id missing or ambiguous");
			DMLAAAJAFLL = null;
			return false;
		}
		return true;
	}

	public bool CJLDOHGJLDH(uint FJLPDJOIEAI, out EJACPDCIOIE DMLAAAJAFLL)
	{
		DMLAAAJAFLL = ((FJLPDJOIEAI != 0) ? LKPKEOCIFAI.OIGIOGAMABD.GetDataById(FJLPDJOIEAI, ignoreEmpty: true) : null);
		if (DMLAAAJAFLL == null)
		{
			JECDLIAGEDI("enemy-uid-missing", FJLPDJOIEAI, "EnemyDepotV1 uid missing");
			return false;
		}
		GCLKEIAIIJA("enemy-uid-difficulty", FJLPDJOIEAI, DMLAAAJAFLL.CNIAKPFKFJF);
		return true;
	}

	public bool GECBELECNKF(uint MAPBNAFHLBB, out EJACPDCIOIE DMLAAAJAFLL)
	{
		if (NBPDPEKPHGF.Contains(MAPBNAFHLBB) || !NCBEIFMNBEK.TryGetValue(MAPBNAFHLBB, out DMLAAAJAFLL))
		{
			JECDLIAGEDI("enemy-point-missing", MAPBNAFHLBB, "EnemyDepotV1 point_id missing or ambiguous");
			DMLAAAJAFLL = null;
			return false;
		}
		return true;
	}

	public bool DNENLBEBKHP(uint IHCHOJFOAAJ, out POOIFAGGJFC DMLAAAJAFLL)
	{
		if (AMDBJJAFIFH.Contains(IHCHOJFOAAJ) || !NOEPNPBGGMP.TryGetValue(IHCHOJFOAAJ, out DMLAAAJAFLL))
		{
			JECDLIAGEDI("poi-id-missing", IHCHOJFOAAJ, "PoiDepotV1 id missing");
			DMLAAAJAFLL = null;
			return false;
		}
		return true;
	}

	public bool DGBJEHOGCGJ(uint FJLPDJOIEAI, out JNFBKJPCBLG DMLAAAJAFLL)
	{
		DMLAAAJAFLL = ((FJLPDJOIEAI != 0) ? LKPKEOCIFAI.JLMKOJEBIAG.GetDataById(FJLPDJOIEAI, ignoreEmpty: true) : null);
		if (DMLAAAJAFLL == null)
		{
			JECDLIAGEDI("patrol-path-missing", FJLPDJOIEAI, "EnemyPatrolPathV1 uid missing");
			return false;
		}
		GCLKEIAIIJA("patrol-uid-difficulty", FJLPDJOIEAI, DMLAAAJAFLL.CNIAKPFKFJF);
		return true;
	}

	private void HBKBBLNHDDH(string AOOKDDNLFPK, uint JJHIEGJDPCP)
	{
		APBKEOIENCE.MDHIJMLKKEN(AOOKDDNLFPK, KJCIKGFCDEP + ":" + MMDABBJGEAC + ":" + JJHIEGJDPCP, $"Duplicate DepotV1 business key, level={KJCIKGFCDEP}, difficulty={MMDABBJGEAC}, key={JJHIEGJDPCP}.");
	}

	public bool CDAKGOPMCLH(uint FJLPDJOIEAI, out POOIFAGGJFC DMLAAAJAFLL)
	{
		DMLAAAJAFLL = ((FJLPDJOIEAI != 0) ? LKPKEOCIFAI.OKLICAKLHGF.GetDataById(FJLPDJOIEAI, ignoreEmpty: true) : null);
		if (DMLAAAJAFLL == null)
		{
			JECDLIAGEDI("poi-depot-missing", FJLPDJOIEAI, "PoiDepotV1 uid missing");
			return false;
		}
		GCLKEIAIIJA("poi-uid-difficulty", FJLPDJOIEAI, DMLAAAJAFLL.CNIAKPFKFJF);
		return true;
	}

	private void DJIHDNMECNF(POOIFAGGJFC MBGNAOPMGKG)
	{
		if (!AMDBJJAFIFH.Contains(MBGNAOPMGKG.IHCHOJFOAAJ))
		{
			if (NOEPNPBGGMP.ContainsKey(MBGNAOPMGKG.IHCHOJFOAAJ))
			{
				NOEPNPBGGMP.Remove(MBGNAOPMGKG.IHCHOJFOAAJ);
				AMDBJJAFIFH.Add(MBGNAOPMGKG.IHCHOJFOAAJ);
				HBKBBLNHDDH("poi-id-duplicate", MBGNAOPMGKG.IHCHOJFOAAJ);
			}
			else
			{
				NOEPNPBGGMP.Add(MBGNAOPMGKG.IHCHOJFOAAJ, MBGNAOPMGKG);
			}
		}
	}

	private void JECDLIAGEDI(string AOOKDDNLFPK, uint JJHIEGJDPCP, string MOCNOCHBIGD)
	{
		APBKEOIENCE.MDHIJMLKKEN(AOOKDDNLFPK, KJCIKGFCDEP + ":" + MMDABBJGEAC + ":" + JJHIEGJDPCP, $"{MOCNOCHBIGD}, level={KJCIKGFCDEP}, difficulty={MMDABBJGEAC}, key={JJHIEGJDPCP}.");
	}

	private void CKMDMGBMOOG(ILJHDKHNLJC MBGNAOPMGKG)
	{
		if (!KDJICCJMOKE.Contains(MBGNAOPMGKG.KCIPJFKDOHH))
		{
			if (ADPLBLEKACL.ContainsKey(MBGNAOPMGKG.KCIPJFKDOHH))
			{
				ADPLBLEKACL.Remove(MBGNAOPMGKG.KCIPJFKDOHH);
				KDJICCJMOKE.Add(MBGNAOPMGKG.KCIPJFKDOHH);
				HBKBBLNHDDH("enemy-group-duplicate", MBGNAOPMGKG.KCIPJFKDOHH);
			}
			else
			{
				ADPLBLEKACL.Add(MBGNAOPMGKG.KCIPJFKDOHH, MBGNAOPMGKG);
			}
		}
	}

	private void FBOLNAMLGDL()
	{
		NCBEIFMNBEK.Clear();
		ADPLBLEKACL.Clear();
		AFAPKFLPLMM.Clear();
		NOEPNPBGGMP.Clear();
		PEIJEKACJGG.Clear();
		NBPDPEKPHGF.Clear();
		KDJICCJMOKE.Clear();
		BCDCFOACNFL.Clear();
		AMDBJJAFIFH.Clear();
	}

	public void OOBMAFNFHCM(uint NAJIIMOICOE, int CNIAKPFKFJF)
	{
		FBOLNAMLGDL();
		KJCIKGFCDEP = NAJIIMOICOE;
		MMDABBJGEAC = CNIAKPFKFJF;
		if (NAJIIMOICOE == 0)
		{
			return;
		}
		LKPKEOCIFAI.OIGIOGAMABD.ForcePreLoadAll();
		List<EJACPDCIOIE> list = LKPKEOCIFAI.OIGIOGAMABD.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			EJACPDCIOIE eJACPDCIOIE = list.get_Item(i);
			if (eJACPDCIOIE != null && eJACPDCIOIE.CNIAKPFKFJF == CNIAKPFKFJF)
			{
				ALBDBAGEFJB(eJACPDCIOIE);
			}
		}
		LKPKEOCIFAI.BJHGNLEIOBN.ForcePreLoadAll();
		List<ILJHDKHNLJC> list2 = LKPKEOCIFAI.BJHGNLEIOBN.GetList();
		for (int j = 0; j < list2.Count; j++)
		{
			ILJHDKHNLJC iLJHDKHNLJC = list2.get_Item(j);
			if (iLJHDKHNLJC != null && iLJHDKHNLJC.CNIAKPFKFJF == CNIAKPFKFJF)
			{
				CKMDMGBMOOG(iLJHDKHNLJC);
			}
		}
		PEIJEKACJGG.AddRange(ADPLBLEKACL.Values);
		CLFGAHAFGFN(CNIAKPFKFJF);
	}

	public IReadOnlyList<ILJHDKHNLJC> DEEACBNFBMG()
	{
		return PEIJEKACJGG;
	}

	public bool OAJDAOJGFIB(uint FJLPDJOIEAI, out PIIIMEHPPGB DMLAAAJAFLL)
	{
		DMLAAAJAFLL = ((FJLPDJOIEAI != 0) ? LKPKEOCIFAI.PGFOMEPKMGE.GetDataById(FJLPDJOIEAI, ignoreEmpty: true) : null);
		if (DMLAAAJAFLL == null)
		{
			JECDLIAGEDI("interact-uid-missing", FJLPDJOIEAI, "IobjDepotV1 uid missing");
			return false;
		}
		GCLKEIAIIJA("interact-uid-difficulty", FJLPDJOIEAI, DMLAAAJAFLL.CNIAKPFKFJF);
		return true;
	}

	private void ALBDBAGEFJB(EJACPDCIOIE MBGNAOPMGKG)
	{
		if (!NBPDPEKPHGF.Contains(MBGNAOPMGKG.ALHBKKJKIEO))
		{
			if (NCBEIFMNBEK.ContainsKey(MBGNAOPMGKG.ALHBKKJKIEO))
			{
				NCBEIFMNBEK.Remove(MBGNAOPMGKG.ALHBKKJKIEO);
				NBPDPEKPHGF.Add(MBGNAOPMGKG.ALHBKKJKIEO);
				HBKBBLNHDDH("enemy-point-duplicate", MBGNAOPMGKG.ALHBKKJKIEO);
			}
			else
			{
				NCBEIFMNBEK.Add(MBGNAOPMGKG.ALHBKKJKIEO, MBGNAOPMGKG);
			}
		}
	}

	public CGOHJJNPBKN(EFNFHMFKCPJ EPHJHFBHEJD)
	{
		APBKEOIENCE = EPHJHFBHEJD;
	}

	public bool KHFEOOMCFBP(uint DONIJOKCEHD, out ILJHDKHNLJC DMLAAAJAFLL)
	{
		if (KDJICCJMOKE.Contains(DONIJOKCEHD) || !ADPLBLEKACL.TryGetValue(DONIJOKCEHD, out DMLAAAJAFLL))
		{
			JECDLIAGEDI("enemy-group-missing", DONIJOKCEHD, "EnemySpawnGroupV1 group_id missing or ambiguous");
			DMLAAAJAFLL = null;
			return false;
		}
		return true;
	}

	public void NIJCKENBIHJ()
	{
		KJCIKGFCDEP = 0u;
		MMDABBJGEAC = 0;
		FBOLNAMLGDL();
	}

	private void GCLKEIAIIJA(string AOOKDDNLFPK, uint FJLPDJOIEAI, int NOEIEFPJLLJ)
	{
		if (NOEIEFPJLLJ != MMDABBJGEAC)
		{
			APBKEOIENCE.MDHIJMLKKEN(AOOKDDNLFPK, KJCIKGFCDEP + ":" + MMDABBJGEAC + ":" + FJLPDJOIEAI, $"DepotV1 difficulty mismatch, level={KJCIKGFCDEP}, roomDifficulty={MMDABBJGEAC}, rowDifficulty={NOEIEFPJLLJ}, uid={FJLPDJOIEAI}.");
		}
	}

	public void FHMHLFDMDFH(uint NAJIIMOICOE, int CNIAKPFKFJF)
	{
		FBOLNAMLGDL();
		KJCIKGFCDEP = NAJIIMOICOE;
		MMDABBJGEAC = CNIAKPFKFJF;
		if (NAJIIMOICOE != 0)
		{
			CLFGAHAFGFN(CNIAKPFKFJF);
		}
	}

	private void NLEOPDIDJNF(PIIIMEHPPGB MBGNAOPMGKG)
	{
		if (!BCDCFOACNFL.Contains(MBGNAOPMGKG.DAIHIDLLBGH))
		{
			if (AFAPKFLPLMM.ContainsKey(MBGNAOPMGKG.DAIHIDLLBGH))
			{
				AFAPKFLPLMM.Remove(MBGNAOPMGKG.DAIHIDLLBGH);
				BCDCFOACNFL.Add(MBGNAOPMGKG.DAIHIDLLBGH);
				HBKBBLNHDDH("interact-depot-duplicate", MBGNAOPMGKG.DAIHIDLLBGH);
			}
			else
			{
				AFAPKFLPLMM.Add(MBGNAOPMGKG.DAIHIDLLBGH, MBGNAOPMGKG);
			}
		}
	}

	public bool MJEBBHGHNOP(uint FJLPDJOIEAI, out EPDHJBBJMGM DMLAAAJAFLL)
	{
		DMLAAAJAFLL = ((FJLPDJOIEAI != 0) ? LKPKEOCIFAI.LCGBPMMJMMP.GetDataById(FJLPDJOIEAI, ignoreEmpty: true) : null);
		if (DMLAAAJAFLL == null)
		{
			JECDLIAGEDI("npc-depot-missing", FJLPDJOIEAI, "NpcDepotV1 uid missing");
			return false;
		}
		GCLKEIAIIJA("npc-uid-difficulty", FJLPDJOIEAI, DMLAAAJAFLL.CNIAKPFKFJF);
		return true;
	}
}
