using System.Text;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class DebugDarKovStreamingLoader : DarKovMonoDebugBase<DebugDarKovStreamingLoader>
{
	private const string NNDGIGLCFHM = "模式与开关";

	private const string OOCKMMDCDHB = "圈层半径";

	private const string MFLKDOGCIAH = "移动方向预取";

	private const string FPLIPIGKFJE = "相机视锥";

	private const string LEFOOGHOKBL = "类型 / 体积权重";

	private const string PBMLBFNHCBM = "调度节奏与预算";

	private const string PNLDJFHAHMI = "首屏与超时";

	private const string FCENCFBLNOD = "v2 新增 (Asset-only / Grid)";

	private const string CGHNFFKBHFD = "远景底模片 FarView";

	private const string EMNAPCFCJOI = "日志";

	private const string HEEHJNMDELJ = "运行时操作";

	private const string DBNCPKGGHBH = "运行时统计 (只读)";

	private const string GKCCLPCAIAN = "Gizmos 可视化";

	public float RequiredRadius;

	public float RequiredRadiusMultiplier;

	public float NearRadius;

	public float PreloadRadius;

	public float UnloadRadius;

	public float RingSize;

	public float PositionDirtyDistance;

	public bool EnableDirectionPreload;

	public float DirectionPreloadDistance;

	public float DirectionWeight;

	public bool EnableCameraFrustumWeight;

	public float CameraFrustumWeight;

	public float LargeObjectExtent;

	public float HugeObjectExtent;

	public float LargeObjectWeight;

	public float HugeObjectWeight;

	public float StructureWeight;

	public float FloorWeight;

	public float ColliderWeight;

	public float CoverWeight;

	public float NormalWeight;

	public float DetailWeight;

	public float LogicUpdateInterval;

	public int MaxScheduleCountPerTick;

	public int InitialScheduleCountPerTick;

	public int InstantiatePriorityLevels;

	public float InitialReadyTimeoutSeconds;

	public float InstanceCacheSeconds;

	public bool EnableAssetOnlyPreload;

	public float SpatialCellSize;

	public float LargeResidentExtent;

	public bool EnableFarView;

	public float FarViewHysteresis;

	public float FarViewExitDelaySeconds;

	public bool EnableStatisticsLog;

	public bool EnableVisualization;

	public bool DrawReferencePoint = true;

	public bool DrawRadiusBands = true;

	public bool DrawDirectionCenter = true;

	public bool DrawLabels = true;

	public float ReferenceMarkerRadius = 0.5f;

	public Color ReferencePointColor = new Color(0.2f, 0.9f, 1f, 0.95f);

	public Color RequiredColor = new Color(1f, 0.2f, 0.2f, 0.95f);

	public Color NearColor = new Color(0.2f, 1f, 0.4f, 0.95f);

	public Color PreloadColor = new Color(1f, 0.92f, 0.16f, 0.95f);

	public Color UnloadColor = new Color(0.4f, 0.4f, 0.4f, 0.95f);

	public Color DirectionColor = new Color(0.2f, 0.8f, 1f, 0.95f);

	public float FarViewMarkerRadius = 3f;

	public Color FarViewColor = new Color(0.7f, 0.7f, 0.7f, 0.95f);

	public Color FarViewCurrentColor = new Color(1f, 0.5f, 0.1f, 0.95f);

	[JDIMOFDFJIA]
	private string NICAIBOEDHD = "(未连接到运行中的 Loader)";

	public bool EnableAutoStatsRefresh;

	[Range(0.5f, 5f)]
	public float StatsRefreshIntervalSeconds = 1f;

	private float KBJGDJHBNIK;

	private static readonly StringBuilder OLGPPDJJPGN = new StringBuilder(512);

	public string OGPJACPMOIE
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	private void JBEAJEIFAPC()
	{
		PDOCNHDPILG.DLPJCGHFIBL("仅编辑器 / DEV 包可用");
	}

	private void JKLDNCONOIK()
	{
		PCHOFADHCDA pCHOFADHCDA = PCHOFADHCDA.CAPOIBMIJAF;
		pCHOFADHCDA.BDOIKGFFFLP();
		EHBLEEEGNAL(pCHOFADHCDA);
	}

	private void FCPPINJALGC()
	{
		PCHOFADHCDA pCHOFADHCDA = PCHOFADHCDA.CAPOIBMIJAF;
		KLCGCMMHDBJ(pCHOFADHCDA);
		pCHOFADHCDA.BDOIKGFFFLP();
		EAIEEOHHJBA()?.FHFPDOEHGDH(pCHOFADHCDA);
	}

	private void DIALDEPOHLN()
	{
		LMKKCDJKOON(PCHOFADHCDA.EPBGECLOGCC());
	}

	private void FOJLFGJLPNM()
	{
		LMKKCDJKOON(PCHOFADHCDA.CEIAHNBKOLO());
	}

	private void COAFBGALFCM()
	{
		LMKKCDJKOON(PCHOFADHCDA.MFAENMGAOEH());
	}

	private void Update()
	{
		if (EnableVisualization || EnableAutoStatsRefresh)
		{
			KBJGDJHBNIK += Time.unscaledDeltaTime;
			if (KBJGDJHBNIK >= StatsRefreshIntervalSeconds)
			{
				KBJGDJHBNIK = 0f;
				PMHJLIHOLBI();
			}
		}
	}

	private void OnEnable()
	{
		JKLDNCONOIK();
	}

	private void NGGHLBFPIPL()
	{
		PMHJLIHOLBI();
		Debug.Log("[DarKovStreamingDebug]\n" + NICAIBOEDHD);
	}

	private static BCJCHKGBMGH EAIEEOHHJBA()
	{
		return DMAIBPDOCDD.AHNKOAKJDGL?.CCGGEBOOMEB;
	}

	private void OnDrawGizmos()
	{
	}

	private void LMKKCDJKOON(PCHOFADHCDA AIHIBIFENJL)
	{
		if (AIHIBIFENJL != null)
		{
			EHBLEEEGNAL(AIHIBIFENJL);
		}
	}

	private void IBMNNHGCKHP(Vector3 OEKBDIEELED, float KKLLNAOJDIL, Color DEMILDDLMBN)
	{
		_ = 0f;
	}

	private void PMHJLIHOLBI()
	{
		BCJCHKGBMGH bCJCHKGBMGH = EAIEEOHHJBA();
		if (bCJCHKGBMGH == null)
		{
			NICAIBOEDHD = "(未连接到运行中的 Loader)";
			return;
		}
		AHJFIFHOBFH MJCKAFAFJCH = default;
		bCJCHKGBMGH.AKPEIMDHBOJ(ref MJCKAFAFJCH);
		NICAIBOEDHD = AEMEDOCJMIJ(MJCKAFAFJCH);
	}

	private void EHBLEEEGNAL(PCHOFADHCDA EPCMFJADIGC)
	{
		RequiredRadius = EPCMFJADIGC.DACDGHHHBFB;
		NearRadius = EPCMFJADIGC.LMMJDOEDDBL;
		PreloadRadius = EPCMFJADIGC.KCNEIIEAOEI;
		UnloadRadius = EPCMFJADIGC.ECBOJLBLJJI;
		RingSize = EPCMFJADIGC.OBKMGCFHMFP;
		PositionDirtyDistance = EPCMFJADIGC.GFJAMDFNMIK;
		RequiredRadiusMultiplier = EPCMFJADIGC.NJBILIOGGHC;
		EnableDirectionPreload = EPCMFJADIGC.BBMMJDHADMD;
		DirectionPreloadDistance = EPCMFJADIGC.FKAFIHEHCJN;
		DirectionWeight = EPCMFJADIGC.FDKGMOPLBLI;
		EnableCameraFrustumWeight = EPCMFJADIGC.BMILIDLDNPI;
		CameraFrustumWeight = EPCMFJADIGC.CLCHEJAAAIG;
		LargeObjectExtent = EPCMFJADIGC.BJBJHIPFHJO;
		HugeObjectExtent = EPCMFJADIGC.OOFDJCCMBPG;
		LargeObjectWeight = EPCMFJADIGC.ABAAPMLMIHI;
		HugeObjectWeight = EPCMFJADIGC.OANALOKBIDG;
		StructureWeight = EPCMFJADIGC.PBNGONAEAEO;
		FloorWeight = EPCMFJADIGC.ONNDHCMEBKB;
		ColliderWeight = EPCMFJADIGC.MCFJMCIJNCN;
		CoverWeight = EPCMFJADIGC.JEMELJPBAAJ;
		NormalWeight = EPCMFJADIGC.GPLPMDJIAFP;
		DetailWeight = EPCMFJADIGC.JILIFJKLMCL;
		LogicUpdateInterval = EPCMFJADIGC.FGIMKIABEOC;
		MaxScheduleCountPerTick = EPCMFJADIGC.CJKBJEDOJDM;
		InitialScheduleCountPerTick = EPCMFJADIGC.LGFPEAEBOJA;
		InstantiatePriorityLevels = 5;
		InitialReadyTimeoutSeconds = EPCMFJADIGC.IKJHCIGIHIM;
		InstanceCacheSeconds = EPCMFJADIGC.CMKCHAGNHIB;
		EnableAssetOnlyPreload = EPCMFJADIGC.IBAJIGMAAML;
		SpatialCellSize = EPCMFJADIGC.OFHPKNLKEOE;
		LargeResidentExtent = EPCMFJADIGC.NMMDHEDLJOM;
		EnableFarView = EPCMFJADIGC.OJBBLNOMGBL;
		FarViewHysteresis = EPCMFJADIGC.HAENONDPOBG;
		FarViewExitDelaySeconds = EPCMFJADIGC.FKAMNHJKJNM;
		EnableStatisticsLog = EPCMFJADIGC.JODOCLCJALO;
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		return FBBHDKMEKOM.加载与性能;
	}

	public override string NFOHNMBCPAM()
	{
		return "动态流式加载调试";
	}

	private void KLCGCMMHDBJ(PCHOFADHCDA EPCMFJADIGC)
	{
		EPCMFJADIGC.DACDGHHHBFB = RequiredRadius;
		EPCMFJADIGC.LMMJDOEDDBL = NearRadius;
		EPCMFJADIGC.KCNEIIEAOEI = PreloadRadius;
		EPCMFJADIGC.ECBOJLBLJJI = UnloadRadius;
		EPCMFJADIGC.OBKMGCFHMFP = RingSize;
		EPCMFJADIGC.GFJAMDFNMIK = PositionDirtyDistance;
		EPCMFJADIGC.NJBILIOGGHC = RequiredRadiusMultiplier;
		EPCMFJADIGC.BBMMJDHADMD = EnableDirectionPreload;
		EPCMFJADIGC.FKAFIHEHCJN = DirectionPreloadDistance;
		EPCMFJADIGC.FDKGMOPLBLI = DirectionWeight;
		EPCMFJADIGC.BMILIDLDNPI = EnableCameraFrustumWeight;
		EPCMFJADIGC.CLCHEJAAAIG = CameraFrustumWeight;
		EPCMFJADIGC.BJBJHIPFHJO = LargeObjectExtent;
		EPCMFJADIGC.OOFDJCCMBPG = HugeObjectExtent;
		EPCMFJADIGC.ABAAPMLMIHI = LargeObjectWeight;
		EPCMFJADIGC.OANALOKBIDG = HugeObjectWeight;
		EPCMFJADIGC.PBNGONAEAEO = StructureWeight;
		EPCMFJADIGC.ONNDHCMEBKB = FloorWeight;
		EPCMFJADIGC.MCFJMCIJNCN = ColliderWeight;
		EPCMFJADIGC.JEMELJPBAAJ = CoverWeight;
		EPCMFJADIGC.GPLPMDJIAFP = NormalWeight;
		EPCMFJADIGC.JILIFJKLMCL = DetailWeight;
		EPCMFJADIGC.FGIMKIABEOC = LogicUpdateInterval;
		EPCMFJADIGC.CJKBJEDOJDM = MaxScheduleCountPerTick;
		EPCMFJADIGC.LGFPEAEBOJA = InitialScheduleCountPerTick;
		EPCMFJADIGC.IKJHCIGIHIM = InitialReadyTimeoutSeconds;
		EPCMFJADIGC.CMKCHAGNHIB = InstanceCacheSeconds;
		EPCMFJADIGC.IBAJIGMAAML = EnableAssetOnlyPreload;
		EPCMFJADIGC.OFHPKNLKEOE = SpatialCellSize;
		EPCMFJADIGC.NMMDHEDLJOM = LargeResidentExtent;
		EPCMFJADIGC.OJBBLNOMGBL = EnableFarView;
		EPCMFJADIGC.HAENONDPOBG = FarViewHysteresis;
		EPCMFJADIGC.FKAMNHJKJNM = FarViewExitDelaySeconds;
		EPCMFJADIGC.JODOCLCJALO = EnableStatisticsLog;
	}

	private static string AEMEDOCJMIJ(AHJFIFHOBFH HFEMJJCELEG)
	{
		OLGPPDJJPGN.Length = 0;
		if (!HFEMJJCELEG.HMCAMIAPLCE)
		{
			return "(快照无数据)";
		}
		OLGPPDJJPGN.AppendFormat("Total:{0}  RequiredStatic:{1}  LargeResidents:{2}\n", HFEMJJCELEG.BIJLDPCOGLH, HFEMJJCELEG.BBKFACLHOBH, HFEMJJCELEG.IPFODHNFGJN);
		OLGPPDJJPGN.AppendFormat("Init Pending:{0}/{1}  Failed:{2}  Progress:{3:P1}  Finished:{4}  LogicUpdate:{5}\n", HFEMJJCELEG.CBCKODKELJN, HFEMJJCELEG.LFECHDKIKDD, HFEMJJCELEG.LIKOMCJGMDP, HFEMJJCELEG.FGOPMHOJBGD, HFEMJJCELEG.BFLBNOIMDFM, HFEMJJCELEG.IEAPFODOKHA);
		OLGPPDJJPGN.AppendFormat("Reference:{0}  LastMove:{1}  CellSize:{2:F1}\n", HFEMJJCELEG.AKCPDKEOGAG, HFEMJJCELEG.EEPKOGKJDFH, HFEMJJCELEG.BGEJNLCOECM);
		OLGPPDJJPGN.AppendFormat("Status  None:{0} Wait:{1} Loading:{2} Loaded:{3} Inst:{4} Failed:{5}\n", HFEMJJCELEG.AAMFBNJMPAG, HFEMJJCELEG.FMMLGKACLBF, HFEMJJCELEG.ABIGIEHBGJD, HFEMJJCELEG.EGHNLCHPHJP, HFEMJJCELEG.KDKBCAJKHPJ, HFEMJJCELEG.BGNLHPHGNAM);
		OLGPPDJJPGN.AppendFormat("Phase   Required:{0} Near:{1} Preload:{2} Dormant:{3}\n", HFEMJJCELEG.EGJEOBJDCMG, HFEMJJCELEG.BBLCKIHFJEE, HFEMJJCELEG.BJCKEHAKHLB, HFEMJJCELEG.MFKEBIIBHPI);
		OLGPPDJJPGN.AppendFormat("Intent  AssetOnly:{0} Instance:{1}\n", HFEMJJCELEG.BBHDLDLEFFI, HFEMJJCELEG.EAEOEMFDAME);
		OLGPPDJJPGN.AppendFormat("FarView Levels:{0} Pieces:{1} Current:{2} Inst:{3}/{4}\n", HFEMJJCELEG.EMPGPADDAMM, HFEMJJCELEG.PEHPMBAOIII, (HFEMJJCELEG.CPDIAMEADBM >= 0) ? HFEMJJCELEG.EECEBNOGNGC.ToString("F1") : "none", HFEMJJCELEG.LOBHKNIADBL, HFEMJJCELEG.NEEJCMAMHFB);
		OLGPPDJJPGN.Append("\n[Pipeline]\n");
		OLGPPDJJPGN.AppendFormat("LoadQueue:{0}  InstantiateQueue:{1}  PostSetup:{2}  DitherFadePending:{3}  LightmapPending:{4}\n", HFEMJJCELEG.LMGOOHPPNLG, HFEMJJCELEG.INGOBMOFANG, HFEMJJCELEG.KANCDGEIBDK, HFEMJJCELEG.BOEEOIMDMDP, HFEMJJCELEG.KNGEHBCFEGD ? "Y" : "N");
		OLGPPDJJPGN.AppendFormat("Active:{0}  InFlight:{1}/{2}  LRU:{3}  NoCacheReleasing:{4}\n", HFEMJJCELEG.IENACMIICNA, HFEMJJCELEG.CFEHAJFEIDC, HFEMJJCELEG.JEJHKJBNPOP, HFEMJJCELEG.ALJAPMAJIOC, HFEMJJCELEG.CFDGIMCJBDM);
		OLGPPDJJPGN.Append("\n[Lightmap]\n");
		OLGPPDJJPGN.AppendFormat("Loaded:{0}/{1}  IndexOffset:{2}  ShadowOffNoLightmap:{3}\n", HFEMJJCELEG.LAOGGJGEHFA, HFEMJJCELEG.LFNMCPCPABI, HFEMJJCELEG.KGJFNEDFNKD, HFEMJJCELEG.AECCPIHGJMB);
		OLGPPDJJPGN.Append("\n[Throughput / sec]\n");
		OLGPPDJJPGN.AppendFormat("Load:{0:F1}  Instantiate:{1:F1}  Release:{2:F1}\n", HFEMJJCELEG.OCDIPKIIMPC, HFEMJJCELEG.ILHDKHKBLBD, HFEMJJCELEG.NFMGEFABBBC);
		OLGPPDJJPGN.Append("\n[Frame Budget]\n");
		float num = ((HFEMJJCELEG.ECKFILEEOAE > 0f) ? (HFEMJJCELEG.JJGFGCFCBBK / HFEMJJCELEG.ECKFILEEOAE * 100f) : 0f);
		OLGPPDJJPGN.AppendFormat("_AsyncProcess Last:{0:F2}ms / Budget:{1:F1}ms  ({2:F0}%)", HFEMJJCELEG.JJGFGCFCBBK, HFEMJJCELEG.ECKFILEEOAE, num);
		return OLGPPDJJPGN.ToString();
	}
}
