using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovElementalGridTool : DarKovMonoDebugBase
{
	private sealed class KCBKEBIAIEA
	{
		public uint EEKPIJAHOFK;

		public uint LLBBONIKJLL;

		public string GFDNJKLMELG;

		public uint[] EMFGIIGBGMJ;

		public float ACCNBBKGIJF;

		public readonly List<PJIMKDHCPHB> JEPNCEMPIPJ = new List<PJIMKDHCPHB>();
	}

	private sealed class PJIMKDHCPHB
	{
		public uint LLBBONIKJLL;

		public string GFDNJKLMELG;

		public string MNLOBDNHMLN;

		public readonly List<APAIDLCGGIP> PJOFGPJCPND = new List<APAIDLCGGIP>();
	}

	private struct APAIDLCGGIP
	{
		public uint BOEJKPDMCBH;

		public double PEKNBPKFMBB;

		public double BBEMADFJCNO;

		public bool IOPBHEECAFM;

		public bool FKABIKJIPMD;
	}

	[Serializable]
	public class GridPanelItem
	{
		public uint Uid;

		public string Cell;

		public string Elements;

		public float RemainingLifetime;

		[Multiline(3)]
		public string Skills;

		[Multiline(2)]
		public string BuffIds;

		public GridPanelItem()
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

	[Serializable]
	public class InfusionPanelItem
	{
		public uint Uid;

		public uint GridId;

		public string Elements;

		public InfusionPanelItem()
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

	public static bool Log = false;

	private const string LFDPCPIOPNO = "存活地格";

	private const string BLFJNBMJOHB = "创建地格";

	private const string NNOABMEPPBB = "目标数据";

	private const float PDGOMNEMIDF = 0.1f;

	private const float NNDCMMCCCGH = 0.02f;

	private const BindingFlags EFNCIEPGHHG = BindingFlags.Instance | BindingFlags.NonPublic;

	private static readonly FieldInfo HPHBDDMBBFC = typeof(JEHKGONBNID).GetField("_elementalGrids", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo BIAJLPBODDE = typeof(JEHKGONBNID).GetField("_gridRemoveList", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo LEOKHBODJFN = typeof(JEHKGONBNID).GetField("_released", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo CILANOIAMAA = typeof(JEHKGONBNID.CGKCOENJNOC).GetField("_nextCastTimes", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo JDFGJHIMBKN = typeof(JEHKGONBNID.CGKCOENJNOC).GetField("_castOnce", BindingFlags.Instance | BindingFlags.NonPublic);

	[JDIMOFDFJIA]
	public List<GridPanelItem> GridItems = new List<GridPanelItem>();

	[JDIMOFDFJIA]
	public string GridStatus = "未进入局内";

	public bool AutoRefresh = true;

	public float RefreshInterval = 0.1f;

	public uint SourceInstanceId;

	[JDIMOFDFJIA]
	public string SourceSummary = "未选择";

	public uint CellId;

	public float Lifetime = 10f;

	public JJHIGFGHGMP Shape = JJHIGFGHGMP.Cylinder;

	public Vector3 Size = new Vector3(3f, 3f, 3f);

	public Vector3 Position;

	[JDIMOFDFJIA]
	public string SourceRecordSummary = "未选择释放者";

	[JDIMOFDFJIA]
	public string LastCreateResult = "-";

	public uint TargetInstanceId;

	[JDIMOFDFJIA]
	public string TargetSummary = "未选择";

	[JDIMOFDFJIA]
	public uint FinalGridUid;

	[JDIMOFDFJIA]
	public uint FinalCellId;

	[JDIMOFDFJIA]
	public uint Version;

	[JDIMOFDFJIA]
	public List<InfusionPanelItem> ElementalQueue = new List<InfusionPanelItem>();

	private readonly List<KCBKEBIAIEA> DEPBEJLIHBH = new List<KCBKEBIAIEA>();

	private readonly StringBuilder PNJOIIGLCOG = new StringBuilder();

	private readonly StringBuilder OJIELKLAHNK = new StringBuilder();

	private float LPPPAEJFEJG;

	public bool IKOMHAILGCD
	{
		get
		{
			return Log;
		}
		set
		{
			Log = value;
		}
	}

	private static string BCBPJGKCEGN(APAIDLCGGIP PAICNDDONKG)
	{
		if (!PAICNDDONKG.IOPBHEECAFM)
		{
			return $"{PAICNDDONKG.BOEJKPDMCBH}：未启动 / {PAICNDDONKG.BBEMADFJCNO:0.000}s";
		}
		if (PAICNDDONKG.BBEMADFJCNO == 0.0)
		{
			return string.Format("{0}：一次性：{1}", PAICNDDONKG.BOEJKPDMCBH, PAICNDDONKG.FKABIKJIPMD ? "调度机会已消耗" : "待调度");
		}
		return $"{PAICNDDONKG.BOEJKPDMCBH}：{PAICNDDONKG.PEKNBPKFMBB:0.000}s / {PAICNDDONKG.BBEMADFJCNO:0.000}s";
	}

	private void OnEnable()
	{
		LPPPAEJFEJG = 0f;
	}

	private void Update()
	{
		if (!OKAABAEADNC(out var _, out var PGJKIKKCAPJ))
		{
			if (GridStatus != PGJKIKKCAPJ || GridItems.Count > 0 || SourceInstanceId != 0 || TargetInstanceId != 0)
			{
				GOKIOKCCBHM(PGJKIKKCAPJ);
				EDCAJBPJDPO();
			}
			return;
		}
		if (AAHPDPFNMAP())
		{
			EDCAJBPJDPO();
		}
		if (AutoRefresh && !(Time.unscaledTime < LPPPAEJFEJG))
		{
			CPJBEGADIPP();
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "地格测试";
	}

	private void FLLMONOIHHD()
	{
		ODHFDAKGPLA();
		EDCAJBPJDPO();
	}

	private void OnDisable()
	{
		GOKIOKCCBHM("已停止刷新");
	}

	private static bool PGBHHJLLFHB()
	{
		if (Application.isPlaying)
		{
			return DMAIBPDOCDD.FDBKGLOJOMP?.KKKCENBMFKI != null;
		}
		return false;
	}

	private ValueDropdownList<uint> NGCGOMDIMFM()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		if (!PGBHHJLLFHB())
		{
			return valueDropdownList;
		}
		LKPKEOCIFAI.KHLABEMHJGP.ForcePreLoadAll();
		foreach (FMDHBBHPNCD item in LKPKEOCIFAI.KHLABEMHJGP.GetList())
		{
			valueDropdownList.Add($"{item.BJHIGAPDGBP}-{item.NBAIOLMDMDJ?.EFBNCCHMFCE}", item.BJHIGAPDGBP);
		}
		return valueDropdownList;
	}

	private void GOKIOKCCBHM(string PKLHLHFFCLD)
	{
		GridItems.Clear();
		DEPBEJLIHBH.Clear();
		PNJOIIGLCOG.Clear();
		OJIELKLAHNK.Clear();
		GridStatus = PKLHLHFFCLD;
		SourceInstanceId = 0u;
		TargetInstanceId = 0u;
		SourceSummary = "未选择";
		SourceRecordSummary = "未选择释放者";
		TargetSummary = "未选择";
		LastCreateResult = "-";
		LAFMLOBBBFO();
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private bool AAHPDPFNMAP()
	{
		bool flag = false;
		if (SourceInstanceId != 0 && !AMHABKANKPH(SourceInstanceId, out var _, out var PGJKIKKCAPJ))
		{
			flag = SourceSummary != PGJKIKKCAPJ;
			SourceSummary = PGJKIKKCAPJ;
			SourceRecordSummary = "未选择有效释放者";
		}
		if (TargetInstanceId != 0)
		{
			if (!AMHABKANKPH(TargetInstanceId, out var DKCCIKDMMLJ2, out var PGJKIKKCAPJ2))
			{
				flag |= TargetSummary != PGJKIKKCAPJ2 || ElementalQueue.Count > 0;
				LAFMLOBBBFO();
				TargetSummary = PGJKIKKCAPJ2;
			}
			else if (DKCCIKDMMLJ2.IJNFJPINLIL == null)
			{
				string text = HEODGCFIIHL.LCIMILLLHCL(DKCCIKDMMLJ2) + "；缺少 DarKovData_ElementalStain";
				flag |= TargetSummary != text || ElementalQueue.Count > 0;
				LAFMLOBBBFO();
				TargetSummary = text;
			}
		}
		return flag;
	}

	private static bool KHJMECKLPGG(Vector3 IMBDBDFDNLH)
	{
		if (KHJMECKLPGG(IMBDBDFDNLH.x) && KHJMECKLPGG(IMBDBDFDNLH.y))
		{
			return KHJMECKLPGG(IMBDBDFDNLH.z);
		}
		return false;
	}

	private static PJIMKDHCPHB OJMCAAPPPND(FMDHBBHPNCD OHOBGIGFMNL, JEHKGONBNID.CGKCOENJNOC DCNCKLOKFJM)
	{
		PJIMKDHCPHB pJIMKDHCPHB = new PJIMKDHCPHB
		{
			LLBBONIKJLL = OHOBGIGFMNL.BJHIGAPDGBP,
			GFDNJKLMELG = (OHOBGIGFMNL.NBAIOLMDMDJ?.EFBNCCHMFCE ?? string.Empty),
			MNLOBDNHMLN = OHOBGIGFMNL.OJAPPDNHOEN
		};
		double[] array = ((DCNCKLOKFJM == null) ? null : ((double[])CILANOIAMAA.GetValue(DCNCKLOKFJM)));
		bool[] array2 = ((DCNCKLOKFJM == null) ? null : ((bool[])JDFGJHIMBKN.GetValue(DCNCKLOKFJM)));
		if (DCNCKLOKFJM != null && (array == null || array2 == null || array.Length != OHOBGIGFMNL.BKKGNJFELDE.Count || array2.Length != OHOBGIGFMNL.BKKGNJFELDE.Count))
		{
			throw new InvalidOperationException("Grid skill timer length does not match config.");
		}
		for (int i = 0; i < OHOBGIGFMNL.BKKGNJFELDE.Count; i++)
		{
			uint num = ((i < OHOBGIGFMNL.HECKLMHMFAJ.Count) ? OHOBGIGFMNL.HECKLMHMFAJ[i] : 0u);
			pJIMKDHCPHB.PJOFGPJCPND.Add(new APAIDLCGGIP
			{
				BOEJKPDMCBH = OHOBGIGFMNL.BKKGNJFELDE[i],
				PEKNBPKFMBB = ((DCNCKLOKFJM == null || num == 0) ? 0.0 : Math.Max(0.0, array[i] - DCNCKLOKFJM.BPOANGDNLAK)),
				BBEMADFJCNO = (double)num / 1000.0,
				IOPBHEECAFM = (DCNCKLOKFJM != null),
				FKABIKJIPMD = (DCNCKLOKFJM != null && num == 0 && array2[i])
			});
		}
		return pJIMKDHCPHB;
	}

	private void MFONNFLJLEE()
	{
		if (!AMHABKANKPH(SourceInstanceId, out var DKCCIKDMMLJ, out var PGJKIKKCAPJ))
		{
			SourceSummary = PGJKIKKCAPJ;
			SourceRecordSummary = "未选择有效释放者";
		}
		else
		{
			SourceSummary = HEODGCFIIHL.LCIMILLLHCL(DKCCIKDMMLJ);
			SourceRecordSummary = $"SourceEntity / {DKCCIKDMMLJ.EJNJEKKMDMC}";
		}
	}

	private static string JPHOPFHELNP(uint[] BNCPNBFJPAG)
	{
		if (BNCPNBFJPAG != null && BNCPNBFJPAG.Length != 0)
		{
			return "[" + string.Join(", ", BNCPNBFJPAG) + "]";
		}
		return "[]";
	}

	private void LAFMLOBBBFO()
	{
		ElementalQueue.Clear();
		FinalGridUid = 0u;
		FinalCellId = 0u;
		Version = 0u;
	}

	private static bool OKAABAEADNC(out JEHKGONBNID HLIPHBIPNJE, out string PGJKIKKCAPJ)
	{
		HLIPHBIPNJE = null;
		if (!PGBHHJLLFHB())
		{
			PGJKIKKCAPJ = "未进入局内";
			return false;
		}
		HLIPHBIPNJE = PMOPOAMOAHO.KKEFBKJAOGA<JEHKGONBNID>();
		return HIGGDIMEPHN(HLIPHBIPNJE, out PGJKIKKCAPJ);
	}

	private ValueDropdownList<uint> HJMNDGKHAIC()
	{
		if (!PGBHHJLLFHB())
		{
			return new ValueDropdownList<uint>();
		}
		List<GAOIAFMJJNA> list = new List<GAOIAFMJJNA>();
		foreach (GAOIAFMJJNA value in Enum.GetValues(typeof(GAOIAFMJJNA)))
		{
			if (value != GAOIAFMJJNA.Count)
			{
				list.Add(value);
			}
		}
		return HEODGCFIIHL.IGKDFJBJCOP(list, true);
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	private static void EDCAJBPJDPO()
	{
	}

	private void CPJBEGADIPP()
	{
		LPPPAEJFEJG = Time.unscaledTime + HEBGLMOIGMP();
		if (!OKAABAEADNC(out var HLIPHBIPNJE, out var PGJKIKKCAPJ))
		{
			GOKIOKCCBHM(PGJKIKKCAPJ);
			EDCAJBPJDPO();
			return;
		}
		if (!KAELMJNGGKB(HLIPHBIPNJE, DEPBEJLIHBH, out PGJKIKKCAPJ))
		{
			GridItems.Clear();
			GridStatus = PGJKIKKCAPJ;
			MFONNFLJLEE();
			ODHFDAKGPLA();
			EDCAJBPJDPO();
			return;
		}
		GridItems.Clear();
		foreach (KCBKEBIAIEA item in DEPBEJLIHBH)
		{
			PNJOIIGLCOG.Clear();
			OJIELKLAHNK.Clear();
			foreach (PJIMKDHCPHB item2 in item.JEPNCEMPIPJ)
			{
				if (PNJOIIGLCOG.Length > 0)
				{
					PNJOIIGLCOG.AppendLine();
				}
				if (OJIELKLAHNK.Length > 0)
				{
					OJIELKLAHNK.AppendLine();
				}
				string value = $"{item2.LLBBONIKJLL}-{item2.GFDNJKLMELG}";
				PNJOIIGLCOG.AppendLine(value);
				if (item2.PJOFGPJCPND.Count == 0)
				{
					PNJOIIGLCOG.Append("无");
				}
				for (int i = 0; i < item2.PJOFGPJCPND.Count; i++)
				{
					if (i > 0)
					{
						PNJOIIGLCOG.AppendLine();
					}
					PNJOIIGLCOG.Append(BCBPJGKCEGN(item2.PJOFGPJCPND.get_Item(i)));
				}
				OJIELKLAHNK.Append(value).Append("：").Append(string.IsNullOrWhiteSpace(item2.MNLOBDNHMLN) ? "无" : item2.MNLOBDNHMLN);
			}
			GridItems.Add(new GridPanelItem
			{
				Uid = item.EEKPIJAHOFK,
				Cell = $"{item.LLBBONIKJLL}-{item.GFDNJKLMELG}",
				Elements = JPHOPFHELNP(item.EMFGIIGBGMJ),
				RemainingLifetime = item.ACCNBBKGIJF,
				Skills = PNJOIIGLCOG.ToString(),
				BuffIds = OJIELKLAHNK.ToString()
			});
		}
		GridStatus = $"当前存活地格：{GridItems.Count}";
		MFONNFLJLEE();
		ODHFDAKGPLA();
		EDCAJBPJDPO();
	}

	private static bool KAELMJNGGKB(JEHKGONBNID HLIPHBIPNJE, List<KCBKEBIAIEA> PLDNADKNAIA, out string PGJKIKKCAPJ)
	{
		PLDNADKNAIA.Clear();
		if (!HIGGDIMEPHN(HLIPHBIPNJE, out PGJKIKKCAPJ))
		{
			return false;
		}
		try
		{
			HashSet<JEHKGONBNID.GANMPPFLMLD> hashSet = (HashSet<JEHKGONBNID.GANMPPFLMLD>)HPHBDDMBBFC.GetValue(HLIPHBIPNJE);
			HashSet<JEHKGONBNID.GANMPPFLMLD> hashSet2 = (HashSet<JEHKGONBNID.GANMPPFLMLD>)BIAJLPBODDE.GetValue(HLIPHBIPNJE);
			foreach (JEHKGONBNID.GANMPPFLMLD item in hashSet)
			{
				if (item.ECPHDCOPOIK <= 0f || hashSet2.Contains(item))
				{
					continue;
				}
				KCBKEBIAIEA kCBKEBIAIEA = new KCBKEBIAIEA
				{
					EEKPIJAHOFK = item.EEKPIJAHOFK,
					LLBBONIKJLL = item.EEIHHPDOLBF,
					GFDNJKLMELG = (item.GDCICIPFPMJ?.NBAIOLMDMDJ?.EFBNCCHMFCE ?? string.Empty),
					EMFGIIGBGMJ = ((item.EMFGIIGBGMJ == null) ? new uint[0] : ((uint[])item.EMFGIIGBGMJ.Clone())),
					ACCNBBKGIJF = item.ECPHDCOPOIK
				};
				item.JEPNCEMPIPJ.TryGetValue(item.EEIHHPDOLBF, out var value);
				kCBKEBIAIEA.JEPNCEMPIPJ.Add(OJMCAAPPPND(item.GDCICIPFPMJ, value));
				foreach (JEHKGONBNID.CGKCOENJNOC value2 in item.JEPNCEMPIPJ.Values)
				{
					if (value2.AKFBPHIKGDJ.BJHIGAPDGBP != item.EEIHHPDOLBF)
					{
						kCBKEBIAIEA.JEPNCEMPIPJ.Add(OJMCAAPPPND(value2.AKFBPHIKGDJ, value2));
					}
				}
				kCBKEBIAIEA.JEPNCEMPIPJ.Sort((PJIMKDHCPHB a, PJIMKDHCPHB b) => a.LLBBONIKJLL.CompareTo(b.LLBBONIKJLL));
				PLDNADKNAIA.Add(kCBKEBIAIEA);
			}
			PLDNADKNAIA.Sort((KCBKEBIAIEA a, KCBKEBIAIEA b) => a.EEKPIJAHOFK.CompareTo(b.EEKPIJAHOFK));
			return true;
		}
		catch (Exception ex)
		{
			PLDNADKNAIA.Clear();
			PGJKIKKCAPJ = "读取地格数据失败：" + ex.GetType().Name + " / " + ex.Message;
			return false;
		}
	}

	private static bool BLMGCLCIOKB(out string PGJKIKKCAPJ)
	{
		if (HPHBDDMBBFC == null || HPHBDDMBBFC.FieldType != typeof(HashSet<JEHKGONBNID.GANMPPFLMLD>) || BIAJLPBODDE == null || BIAJLPBODDE.FieldType != typeof(HashSet<JEHKGONBNID.GANMPPFLMLD>) || LEOKHBODJFN == null || LEOKHBODJFN.FieldType != typeof(bool) || CILANOIAMAA == null || CILANOIAMAA.FieldType != typeof(double[]) || JDFGJHIMBKN == null || JDFGJHIMBKN.FieldType != typeof(bool[]))
		{
			PGJKIKKCAPJ = "ElementalGridSystem 字段不匹配，无法读取 Debug 数据";
			return false;
		}
		PGJKIKKCAPJ = null;
		return true;
	}

	private static bool HIGGDIMEPHN(JEHKGONBNID HLIPHBIPNJE, out string PGJKIKKCAPJ)
	{
		if (HLIPHBIPNJE == null)
		{
			PGJKIKKCAPJ = "ElementalGridSystem 不可用";
			return false;
		}
		if (!BLMGCLCIOKB(out PGJKIKKCAPJ))
		{
			return false;
		}
		try
		{
			if ((bool)LEOKHBODJFN.GetValue(HLIPHBIPNJE))
			{
				PGJKIKKCAPJ = "ElementalGridSystem 不可用";
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			PGJKIKKCAPJ = "读取地格状态失败：" + ex.GetType().Name + " / " + ex.Message;
			return false;
		}
	}

	private static bool AMHABKANKPH(uint BELEJMIPJMO, out NOIBENINIII DKCCIKDMMLJ, out string PGJKIKKCAPJ)
	{
		DKCCIKDMMLJ = null;
		if (!PGBHHJLLFHB())
		{
			PGJKIKKCAPJ = "未进入局内";
			return false;
		}
		if (!HEODGCFIIHL.JLJOLABANJN(BELEJMIPJMO, out DKCCIKDMMLJ, out PGJKIKKCAPJ))
		{
			return false;
		}
		if (DKCCIKDMMLJ.PCEENLDJAOB)
		{
			PGJKIKKCAPJ = $"实体已失效，InstanceId={BELEJMIPJMO}";
			DKCCIKDMMLJ = null;
			return false;
		}
		return true;
	}

	private void BMGANLGPHGO()
	{
		if (!OKAABAEADNC(out var HLIPHBIPNJE, out var PGJKIKKCAPJ) || !AMHABKANKPH(SourceInstanceId, out var DKCCIKDMMLJ, out PGJKIKKCAPJ))
		{
			LastCreateResult = PGJKIKKCAPJ;
			return;
		}
		if (CellId == 0 || LKPKEOCIFAI.KHLABEMHJGP.GetDataById(CellId) == null)
		{
			LastCreateResult = "请选择有效的 cellId";
			return;
		}
		if (!KHJMECKLPGG(Lifetime) || Lifetime <= 0f || !KHJMECKLPGG(Size) || Size.x <= 0f || !KHJMECKLPGG(Position))
		{
			LastCreateResult = "参数无效：数值必须有限，lifetime 和 size.x 必须大于 0";
			return;
		}
		List<BKLKBBMDOEK> hHKFHNHNIBE = new List<BKLKBBMDOEK>(1)
		{
			new BKLKBBMDOEK
			{
				DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity,
				PMFHNCIIDAG = DKCCIKDMMLJ.EJNJEKKMDMC
			}
		};
		HLIPHBIPNJE.IFEIFJNMEHF(CellId, Lifetime, Shape, Size, Position, DKCCIKDMMLJ, hHKFHNHNIBE);
		SourceSummary = HEODGCFIIHL.LCIMILLLHCL(DKCCIKDMMLJ);
		SourceRecordSummary = $"SourceEntity / {DKCCIKDMMLJ.EJNJEKKMDMC}";
		LastCreateResult = $"已提交创建：cellId={CellId}";
		LPPPAEJFEJG = 0f;
	}

	private void ODHFDAKGPLA()
	{
		LAFMLOBBBFO();
		if (!AMHABKANKPH(TargetInstanceId, out var DKCCIKDMMLJ, out var PGJKIKKCAPJ))
		{
			TargetSummary = PGJKIKKCAPJ;
			return;
		}
		TargetSummary = HEODGCFIIHL.LCIMILLLHCL(DKCCIKDMMLJ);
		IBEHPBKJDLP iJNFJPINLIL = DKCCIKDMMLJ.IJNFJPINLIL;
		if (iJNFJPINLIL == null)
		{
			TargetSummary += "；缺少 DarKovData_ElementalStain";
			return;
		}
		FinalGridUid = iJNFJPINLIL.PGNNHDMHAIK;
		FinalCellId = iJNFJPINLIL.IJDDKOAONGF;
		Version = iJNFJPINLIL.IAFJDOGNNLM;
		foreach (JEHKGONBNID.EEMJMMGAHFD item in iJNFJPINLIL.CDACENOOPMK)
		{
			ElementalQueue.Add(new InfusionPanelItem
			{
				Uid = item.EEKPIJAHOFK,
				GridId = item.BMIIGAFHLBN,
				Elements = JPHOPFHELNP(item.EMFGIIGBGMJ)
			});
		}
	}

	private void LHGDCLNJAGB()
	{
		if (AMHABKANKPH(SourceInstanceId, out var DKCCIKDMMLJ, out var _))
		{
			Position = DKCCIKDMMLJ.COAJIAIFHLN.NNIKPDKALCI;
		}
		MFONNFLJLEE();
		EDCAJBPJDPO();
	}

	private float HEBGLMOIGMP()
	{
		if (!KHJMECKLPGG(RefreshInterval) || RefreshInterval <= 0f)
		{
			RefreshInterval = 0.1f;
		}
		RefreshInterval = Mathf.Max(0.02f, RefreshInterval);
		return RefreshInterval;
	}
}
