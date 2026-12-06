using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Darkov.Common;
using Darkov.Runtime;
using LogEngine;
using UnityEngine;

public class BKMDJICAOOE : KIKJAOJAJON
{
	[CompilerGenerated]
	private readonly bool BKLCCNCIPPO__BackingField = true;

	private DarkovLevelConfigSO OBLIJIEEEGL;

	private readonly EFNFHMFKCPJ APBKEOIENCE = new EFNFHMFKCPJ();

	private DDHEBFNDPKP BINDOIILLCE;

	private readonly List<ILJHDKHNLJC> BLOIFBJIKBI = new List<ILJHDKHNLJC>();

	[CompilerGenerated]
	private uint JOLADJGKGJN__BackingField;

	[CompilerGenerated]
	private int CALBILGEIPM__BackingField = -1;

	private DarkovLevelConfigSO FHKOBFLMIHK;

	private DarkovPlayerSpawnPointConfig MCLCPNNMHOA;

	private BNDOBNBJFBP BLKAOHOJGOI;

	public override bool CCMOBHOJGFE
	{
		[CompilerGenerated]
		get
		{
			return BKLCCNCIPPO__BackingField;
		}
	}

	private CGOHJJNPBKN EMGCJCDHJNF => BINDOIILLCE?.EBEJKKGNNME;

	public uint ILBMFDOIADL
	{
		[CompilerGenerated]
		get
		{
			return JOLADJGKGJN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOLADJGKGJN__BackingField = value;
		}
	}

	public int BJHDNLKHMDJ
	{
		[CompilerGenerated]
		get
		{
			return CALBILGEIPM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CALBILGEIPM__BackingField = value;
		}
	}

	public LFFFNDMKMHG JGGPMECKAIE => BINDOIILLCE?.PKEHECLMGCE;

	internal DDHEBFNDPKP AHHCAKFFEEB => BINDOIILLCE;

	public DarkovLevelConfigSO PIKDDJCMPNB => OBLIJIEEEGL;

	public bool KNHKBOCGGOO(uint DONIJOKCEHD, out ILJHDKHNLJC DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		ANFACHCBHDH("TryGetEnemyGroup", DONIJOKCEHD);
		if (EMGCJCDHJNF != null)
		{
			return EMGCJCDHJNF.KHFEOOMCFBP(DONIJOKCEHD, out DMLAAAJAFLL);
		}
		return false;
	}

	public void CCNLBHKBFHA(string AOOKDDNLFPK, uint MKCJOCBBDMM, string DKMPBDOFJNA)
	{
		APBKEOIENCE.MDHIJMLKKEN(AOOKDDNLFPK, ILBMFDOIADL + ":" + BJHDNLKHMDJ + ":" + MKCJOCBBDMM, DKMPBDOFJNA);
	}

	public override void LPGHBBNLIFA()
	{
		NAOGBCEJCKK cEHFLNFNONE = DMAIBPDOCDD.MHLBKMBMMJI.CEHFLNFNONE;
		uint num = ((cEHFLNFNONE.HJIANIHGBOK != 0) ? cEHFLNFNONE.HJIANIHGBOK : cEHFLNFNONE.AIFCEJLKKGL);
		int num2 = cEHFLNFNONE.LAJMAGHPHGK;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace))
		{
			LoggerHelper.Info($"[DarkovLevelConfigTrace] Init module={GetHashCode()}, requestedLevel={num}, requestedDifficulty={num2}, {GMFOFKGOLML()}");
		}
		BINDOIILLCE = new DDHEBFNDPKP(APBKEOIENCE);
		if (num == 0)
		{
			OIABGGFHNCL("Init:NoLevelContext");
		}
		else
		{
			LOMOKNBHPMN(num, num2, "Init");
		}
	}

	public DarkovPlayerSpawnPointConfig GIOBHAJFLIB()
	{
		NAOGBCEJCKK nAOGBCEJCKK = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE;
		BNDOBNBJFBP bNDOBNBJFBP = nAOGBCEJCKK?.CPKBPLNJJAK?.BEGGJMADLDC;
		if (bNDOBNBJFBP == null)
		{
			return null;
		}
		if (MCLCPNNMHOA != null && BLKAOHOJGOI == bNDOBNBJFBP)
		{
			return MCLCPNNMHOA;
		}
		MCLCPNNMHOA = new DarkovPlayerSpawnPointConfig
		{
			spawnId = (nAOGBCEJCKK.BDFOCHGIHLA?.JCBJDOENKDJ ?? 0),
			position = NBFEICPABGC.GHLNHNCEAKO(bNDOBNBJFBP),
			rotationY = Mathf.RoundToInt(NBFEICPABGC.NFPCDELAPBH(bNDOBNBJFBP))
		};
		BLKAOHOJGOI = bNDOBNBJFBP;
		return MCLCPNNMHOA;
	}

	public bool GECBELECNKF(uint MAPBNAFHLBB, out EJACPDCIOIE DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		if (EMGCJCDHJNF != null)
		{
			return EMGCJCDHJNF.GECBELECNKF(MAPBNAFHLBB, out DMLAAAJAFLL);
		}
		return false;
	}

	public List<DarkovMonsterSpawnResult> AACKOHIJEHO()
	{
		return new OFCLPLNCHCJ().LDFKJDNCGOK(OBLIJIEEEGL);
	}

	public List<DarkovMapRegionConfig> GMBCKJNLNFL()
	{
		List<DarkovMapRegionConfig> list = new List<DarkovMapRegionConfig>();
		if (ILBMFDOIADL == 0)
		{
			return list;
		}
		NFEFFNDIAAF dataById = LKPKEOCIFAI.AJNEPAOHMIE.GetDataById(ILBMFDOIADL, ignoreEmpty: true);
		if (dataById == null)
		{
			return list;
		}
		List<JGJMOJADGNK> list2 = new List<JGJMOJADGNK>();
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			JGJMOJADGNK dataById2 = LKPKEOCIFAI.MNIKJEGMELM.GetDataById(item, ignoreEmpty: true);
			if (dataById2 != null && dataById2.KJCIKGFCDEP == ILBMFDOIADL)
			{
				list2.Add(dataById2);
			}
		}
		list2.Sort((JGJMOJADGNK left, JGJMOJADGNK right) =>
		{
			int num = left.IEHIOEDNFAH.CompareTo(right.IEHIOEDNFAH);
			return (num == 0) ? left.BJHIGAPDGBP.CompareTo(right.BJHIGAPDGBP) : num;
		});
		foreach (JGJMOJADGNK item2 in list2)
		{
			list.Add(new DarkovMapRegionConfig
			{
				regionId = item2.BJHIGAPDGBP,
				displayName = (item2.MOLMKCBPIAH?.EFBNCCHMFCE ?? string.Empty),
				sceneMin = new Vector2((float)item2.ABACMPAIAJP / 100f, (float)item2.DAMGCEGIPPF / 100f),
				sceneSize = new Vector2((float)item2.AGOEPICCEOO / 100f, (float)item2.CHPHGIJNKKB / 100f),
				mapSpritePath = item2.JEJNADDGAPN,
				zoomMin = (float)item2.HILCOLJHMNG,
				zoomDefault = (float)item2.EDLKPEIPPIG,
				zoomMax = (float)item2.DOLOKNHEMDK,
				minimapScale = (float)item2.MFBCNFCGABP,
				displayType = (HAKPNEIAJMI)item2.ELIAOKFHDEB,
				renderWidth = item2.MMCCJHILIME
			});
		}
		return list;
	}

	public List<DarkovInteractiveObjectRuntimeData> EMKLINHILAL()
	{
		return new IHICKINAPGK().KJLGDIJNJHI(OBLIJIEEEGL);
	}

	public void OIABGGFHNCL(string MOCNOCHBIGD = "Unknown")
	{
		NCBDFCMCBID(0u, 0, "Unload:" + MOCNOCHBIGD);
	}

	public bool CDAKGOPMCLH(uint FJLPDJOIEAI, out POOIFAGGJFC DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		ANFACHCBHDH("TryGetPoi", FJLPDJOIEAI);
		if (EMGCJCDHJNF != null)
		{
			return EMGCJCDHJNF.CDAKGOPMCLH(FJLPDJOIEAI, out DMLAAAJAFLL);
		}
		return false;
	}

	private void ANFACHCBHDH(string BCGBGNEEECD, uint IHCHOJFOAAJ)
	{
		if (EMGCJCDHJNF == null)
		{
			APBKEOIENCE.MDHIJMLKKEN("resolver-unavailable", BCGBGNEEECD, $"[DarkovLevelConfigTrace] Query started without depot resolver, query={BCGBGNEEECD}, id={IHCHOJFOAAJ}, module={GetHashCode()}, currentLevel={ILBMFDOIADL}, currentDifficulty={BJHDNLKHMDJ}, {GMFOFKGOLML()}");
		}
		else if (ILBMFDOIADL == 0)
		{
			APBKEOIENCE.MDHIJMLKKEN("query-at-zero-level", BCGBGNEEECD, $"[DarkovLevelConfigTrace] Query started while runtime tables are at zero level, query={BCGBGNEEECD}, id={IHCHOJFOAAJ}, module={GetHashCode()}, currentDifficulty={BJHDNLKHMDJ}, {GMFOFKGOLML()}");
		}
	}

	public bool MJEBBHGHNOP(uint IHCHOJFOAAJ, out EPDHJBBJMGM DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		ANFACHCBHDH("TryGetNpc", IHCHOJFOAAJ);
		if (EMGCJCDHJNF != null)
		{
			return EMGCJCDHJNF.MJEBBHGHNOP(IHCHOJFOAAJ, out DMLAAAJAFLL);
		}
		return false;
	}

	public bool CEHAHEPPPCC(out LFFFNDMKMHG DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		if (BINDOIILLCE != null)
		{
			return BINDOIILLCE.CEHAHEPPPCC(out DMLAAAJAFLL);
		}
		return false;
	}

	public bool CJLDOHGJLDH(uint FJLPDJOIEAI, out EJACPDCIOIE DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		ANFACHCBHDH("TryGetEnemy", FJLPDJOIEAI);
		if (EMGCJCDHJNF != null)
		{
			return EMGCJCDHJNF.CJLDOHGJLDH(FJLPDJOIEAI, out DMLAAAJAFLL);
		}
		return false;
	}

	public IReadOnlyList<ILJHDKHNLJC> DEEACBNFBMG()
	{
		if (EMGCJCDHJNF == null)
		{
			return BLOIFBJIKBI;
		}
		return EMGCJCDHJNF.DEEACBNFBMG();
	}

	public bool OAJDAOJGFIB(uint FJLPDJOIEAI, out PIIIMEHPPGB DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		ANFACHCBHDH("TryGetInteract", FJLPDJOIEAI);
		if (EMGCJCDHJNF != null)
		{
			return EMGCJCDHJNF.OAJDAOJGFIB(FJLPDJOIEAI, out DMLAAAJAFLL);
		}
		return false;
	}

	public bool DGBJEHOGCGJ(uint FJLPDJOIEAI, out JNFBKJPCBLG DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		ANFACHCBHDH("TryGetPatrolPath", FJLPDJOIEAI);
		if (EMGCJCDHJNF != null)
		{
			return EMGCJCDHJNF.DGBJEHOGCGJ(FJLPDJOIEAI, out DMLAAAJAFLL);
		}
		return false;
	}

	public override void NIJCKENBIHJ()
	{
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace);
		OBLIJIEEEGL = null;
		FHKOBFLMIHK = null;
		MCLCPNNMHOA = null;
		BLKAOHOJGOI = null;
		ILBMFDOIADL = 0u;
		BJHDNLKHMDJ = -1;
		BINDOIILLCE?.NIJCKENBIHJ();
		BINDOIILLCE = null;
		BLOIFBJIKBI.Clear();
		APBKEOIENCE.NIJCKENBIHJ();
	}

	public void LOMOKNBHPMN(uint NAJIIMOICOE, int CNIAKPFKFJF, string MOCNOCHBIGD = "Unknown")
	{
		if (NAJIIMOICOE == 0)
		{
			LoggerHelper.Error($"[DarkovLevelConfigTrace] LoadForLevel rejected: levelId is 0 (caller lost the level identity, use Unload to unload) reason={MOCNOCHBIGD}, module={GetHashCode()}, difficulty={CNIAKPFKFJF}, {GMFOFKGOLML()}");
		}
		else
		{
			NCBDFCMCBID(NAJIIMOICOE, CNIAKPFKFJF, MOCNOCHBIGD);
		}
	}

	private void NCBDFCMCBID(uint NAJIIMOICOE, int CNIAKPFKFJF, string MOCNOCHBIGD)
	{
		bool flag = ILBMFDOIADL != NAJIIMOICOE;
		bool flag2 = BJHDNLKHMDJ != CNIAKPFKFJF;
		bool flag3 = NAJIIMOICOE != 0 && FHKOBFLMIHK == null;
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace))
		{
			LoggerHelper.Info($"[DarkovLevelConfigTrace] Refresh requested reason={MOCNOCHBIGD}, module={GetHashCode()}, oldLevel={ILBMFDOIADL}, oldDifficulty={BJHDNLKHMDJ}, newLevel={NAJIIMOICOE}, newDifficulty={CNIAKPFKFJF}, levelChanged={flag}, difficultyChanged={flag2}, rootConfigMissing={flag3}, {GMFOFKGOLML()}");
		}
		if (BINDOIILLCE != null && !flag && !flag2 && !flag3)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace);
			return;
		}
		if (flag | flag3)
		{
			if (NAJIIMOICOE == 0)
			{
				FHKOBFLMIHK = null;
			}
			else
			{
				string text = FFHMEDHDOCG.GLPMJJNAPLI(NAJIIMOICOE);
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelFlow);
				FHKOBFLMIHK = PBBDCHLHEGL.EOOJPPCBNLE<DarkovLevelConfigSO>(text);
				if (FHKOBFLMIHK == null)
				{
					LoggerHelper.Error($"[DarkovLevelConfigTrace] Root config load failed reason={MOCNOCHBIGD}, level={NAJIIMOICOE}, difficulty={CNIAKPFKFJF}, path={text}, module={GetHashCode()}, {GMFOFKGOLML()}");
				}
			}
		}
		OBLIJIEEEGL = ((FHKOBFLMIHK != null) ? (FHKOBFLMIHK.CBOMAEANBCB((uint)CNIAKPFKFJF) ?? FHKOBFLMIHK) : null);
		MCLCPNNMHOA = null;
		BLKAOHOJGOI = null;
		ILBMFDOIADL = NAJIIMOICOE;
		BJHDNLKHMDJ = CNIAKPFKFJF;
		APBKEOIENCE.NIJCKENBIHJ();
		BLOIFBJIKBI.Clear();
		if (BINDOIILLCE == null)
		{
			BINDOIILLCE = new DDHEBFNDPKP(APBKEOIENCE);
		}
		if (NAJIIMOICOE == 0)
		{
			BINDOIILLCE.NIJCKENBIHJ();
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace);
			return;
		}
		bool flag4 = BINDOIILLCE.OOBMAFNFHCM(NAJIIMOICOE, CNIAKPFKFJF);
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace))
		{
			LoggerHelper.Info($"[DarkovLevelConfigTrace] Refresh completed reason={MOCNOCHBIGD}, module={GetHashCode()}, level={ILBMFDOIADL}, difficulty={BJHDNLKHMDJ}, rootConfigReady={FHKOBFLMIHK != null}, levelConfigReady={OBLIJIEEEGL != null}, stageReady={flag4}, enemyGroupCount={EMGCJCDHJNF.DEEACBNFBMG().Count}, {GMFOFKGOLML()}");
		}
	}

	public List<DarkovMapNameConfig> IEDMLJOAFPB()
	{
		List<DarkovMapNameConfig> list = new List<DarkovMapNameConfig>();
		if (ILBMFDOIADL == 0)
		{
			return list;
		}
		FEMPBNLHIPE dataById = LKPKEOCIFAI.JFICEEFNPLF.GetDataById(ILBMFDOIADL, ignoreEmpty: true);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			BPHOCOGDIAA dataById2 = LKPKEOCIFAI.BJNMOAAAENL.GetDataById(item, ignoreEmpty: true);
			if (dataById2 != null && dataById2.KJCIKGFCDEP == ILBMFDOIADL)
			{
				list.Add(new DarkovMapNameConfig
				{
					id = dataById2.BJHIGAPDGBP,
					regionId = dataById2.JMDOGCNAFMP,
					nameType = (MGKNOFPIMFF)dataById2.HODOGMMDILM,
					name = (dataById2.MOLMKCBPIAH?.EFBNCCHMFCE ?? string.Empty),
					worldPosition = new Vector2((float)dataById2.CMGDJDCOBPC / 100f, (float)dataById2.CHOFOKAMPCI / 100f)
				});
			}
		}
		list.Sort((DarkovMapNameConfig left, DarkovMapNameConfig right) => left.id.CompareTo(right.id));
		return list;
	}

	public bool DNENLBEBKHP(uint IHCHOJFOAAJ, out POOIFAGGJFC DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		if (EMGCJCDHJNF != null)
		{
			return EMGCJCDHJNF.DNENLBEBKHP(IHCHOJFOAAJ, out DMLAAAJAFLL);
		}
		return false;
	}

	public bool KEDIMNPNALH(uint OPKGGMEDAML, out PIIIMEHPPGB DMLAAAJAFLL)
	{
		DMLAAAJAFLL = null;
		if (EMGCJCDHJNF != null)
		{
			return EMGCJCDHJNF.KEDIMNPNALH(OPKGGMEDAML, out DMLAAAJAFLL);
		}
		return false;
	}

	private static string GMFOFKGOLML()
	{
		NAOGBCEJCKK nAOGBCEJCKK = DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE;
		GDMJGFANEAM gDMJGFANEAM = nAOGBCEJCKK?.BDFOCHGIHLA;
		return $"roomId={gDMJGFANEAM?.IDCDOBMGOKG ?? 0}, roomMapId={gDMJGFANEAM?.OBABGIKACIM ?? 0}, roomDifficulty={gDMJGFANEAM?.MMDABBJGEAC ?? 0}, targetMapId={nAOGBCEJCKK?.HJIANIHGBOK ?? 0}, sceneMapId={nAOGBCEJCKK?.AIFCEJLKKGL ?? 0}, frame={Time.frameCount}, realtime={Time.realtimeSinceStartup:F3}";
	}
}
