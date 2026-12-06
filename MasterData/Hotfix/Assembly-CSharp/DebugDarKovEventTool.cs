using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using Sirenix.OdinInspector;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class DebugDarKovEventTool : DarKovMonoDebugBase<DebugDarKovEventTool>
{
	[CompilerGenerated]
	private sealed class OEAHNJALJIE
	{
		public DebugDarKovEventTool _003C_003E4__this;

		public uint state;

		public bool changed;

		internal void HLJLFJBBJBG(NOIBENINIII entity)
		{
			if (entity == null || entity.DECAHODEMEC != _003C_003E4__this.extractionPointInstanceId)
			{
				return;
			}
			CGKHNJMOKCF eECLMFDFDOC = entity.EECLMFDFDOC;
			if (eECLMFDFDOC != null && eECLMFDFDOC.AKFBPHIKGDJ?.JDPLBAMGNAN == 4)
			{
				uint value = entity.EFNIKCHMADF?.CAALNAJGKJO ?? 0;
				if (!_003C_003E4__this.FJIKNEMEEOL.ContainsKey(entity.DECAHODEMEC))
				{
					_003C_003E4__this.FJIKNEMEEOL.Add(entity.DECAHODEMEC, value);
				}
				entity.EFNIKCHMADF?.KLGHMKENOCC(state);
				changed = true;
			}
		}

		public OEAHNJALJIE()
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
	private sealed class IBHFEBFGMCA
	{
		public List<ValueDropdownItem<uint>> options;

		internal void JJDAFKAPLCE(NOIBENINIII entity)
		{
			CMPEJBMILLI cMPEJBMILLI = entity?.EECLMFDFDOC?.AKFBPHIKGDJ;
			if (cMPEJBMILLI != null && cMPEJBMILLI.JDPLBAMGNAN == 4)
			{
				string arg = cMPEJBMILLI.LOFOELMBDBM?.EFBNCCHMFCE;
				options.Add(new ValueDropdownItem<uint>($"Inst:{entity.DECAHODEMEC} | Cfg:{cMPEJBMILLI.IHCHOJFOAAJ} | {arg}", entity.DECAHODEMEC));
			}
		}

		public IBHFEBFGMCA()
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

	private const string NGHHBEKGBID = "运行状态";

	private const string HHAIHGJHEJM = "全局事件操作";

	private const string PINFNJLLJIH = "Sp事件操作";

	private const string EFNIDONONHD = "Sp事件地图链路模拟（新增）";

	private const string IMGLKHOBCFM = "高级地图事件批次模拟";

	private const string HLPHKPPFJIM = "信号屏蔽辅助";

	public bool autoRefresh = true;

	public float refreshInterval = 1f;

	public string runtimeStatusText = "点击\"刷新事件状态\"查看";

	public string lastOperation = "-";

	public uint globalEventId;

	public uint SpEventId;

	public long globalExecuteTimestampMs;

	public long SpExecuteTimestampMs;

	public uint SpSyncState;

	public uint mapSimulationSpState;

	public ulong mapEventRuntimeId = 1uL;

	public bool usePlayerPosition = true;

	public Vector3 playerPositionOffset = new Vector3(20f, 0f, 0f);

	public Vector3 fixedWorldPosition;

	public float radiusMeters = 30f;

	public float durationSeconds = 180f;

	public uint extractionPointInstanceId;

	private float LPPPAEJFEJG;

	private long PPGAPOICKML;

	private readonly Dictionary<uint, uint> FJIKNEMEEOL = new Dictionary<uint, uint>();

	private readonly Dictionary<uint, uint> JMJMAEFIHLH = new Dictionary<uint, uint>();

	private void ECILBBJJHOO()
	{
		KMEDJMONJII(1u);
	}

	[CompilerGenerated]
	private void ALBBFMEHJIG(NOIBENINIII DKCCIKDMMLJ)
	{
		if (DKCCIKDMMLJ != null && FJIKNEMEEOL.TryGetValue(DKCCIKDMMLJ.DECAHODEMEC, out var value))
		{
			DKCCIKDMMLJ.EFNIKCHMADF?.KLGHMKENOCC(value);
		}
	}

	private static long EOFNAOEFNHK(long FHAENCLEIBF)
	{
		if (FHAENCLEIBF > 0)
		{
			return FHAENCLEIBF;
		}
		if (DMAIBPDOCDD.LIIIFJKJDEC != null)
		{
			return DMAIBPDOCDD.LIIIFJKJDEC.LHBHOPPFPMG();
		}
		return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
	}

	private void NKGAGMAALEN()
	{
		long num = EOFNAOEFNHK(0L);
		if (PPGAPOICKML <= 0)
		{
			PPGAPOICKML = num;
		}
		IKBJCEBJJOC(PCGHKMEOLNH: true, LEMAOACPFLG: false, PPGAPOICKML, IEOLLOAGEIH(num));
	}

	private IEnumerable<ValueDropdownItem<uint>> JPJEHPKFFLE()
	{
		IBHFEBFGMCA CS_0024_003C_003E8__locals3 = new IBHFEBFGMCA();
		CS_0024_003C_003E8__locals3.options = new List<ValueDropdownItem<uint>>();
		DMAIBPDOCDD.FFKGBEPHKJP?.AGJJILOMFML((NOIBENINIII entity) =>
		{
			CMPEJBMILLI cMPEJBMILLI = entity?.EECLMFDFDOC?.AKFBPHIKGDJ;
			if (cMPEJBMILLI != null && cMPEJBMILLI.JDPLBAMGNAN == 4)
			{
				string arg = cMPEJBMILLI.LOFOELMBDBM?.EFBNCCHMFCE;
				CS_0024_003C_003E8__locals3.options.Add(new ValueDropdownItem<uint>($"Inst:{entity.DECAHODEMEC} | Cfg:{cMPEJBMILLI.IHCHOJFOAAJ} | {arg}", entity.DECAHODEMEC));
			}
		});
		return CS_0024_003C_003E8__locals3.options;
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void AFNNHNOJOCO()
	{
		long num = EOFNAOEFNHK(0L);
		if (PPGAPOICKML <= 0)
		{
			PPGAPOICKML = num;
		}
		IKBJCEBJJOC(PCGHKMEOLNH: false, LEMAOACPFLG: false, PPGAPOICKML, IEOLLOAGEIH(num));
	}

	private void DKDDDFJCEOA()
	{
		PPGAPOICKML = EOFNAOEFNHK(0L);
		IKBJCEBJJOC(PCGHKMEOLNH: false, LEMAOACPFLG: false, PPGAPOICKML, IEOLLOAGEIH(PPGAPOICKML));
	}

	private void IFMPIPDEJOM()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			BCLHOEEIHEF.GNJDMBIIEBN(SpEventId, SpSyncState);
			lastOperation = $"已发送Sp状态同步 ID={SpEventId} 状态={SpSyncState}";
			AECAENJPEOE();
		}
	}

	private void DCHLEGABLLF()
	{
		if (FJIKNEMEEOL.Count > 0)
		{
			DMAIBPDOCDD.FFKGBEPHKJP?.AGJJILOMFML((NOIBENINIII DKCCIKDMMLJ) =>
			{
				if (DKCCIKDMMLJ != null && FJIKNEMEEOL.TryGetValue(DKCCIKDMMLJ.DECAHODEMEC, out var value))
				{
					DKCCIKDMMLJ.EFNIKCHMADF?.KLGHMKENOCC(value);
				}
			});
		}
		LPIDFFJBKED lPIDFFJBKED = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.BBFLBABAMJG;
		if (lPIDFFJBKED != null)
		{
			foreach (KeyValuePair<uint, uint> item in JMJMAEFIHLH)
			{
				if (lPIDFFJBKED.AMAABGFEOPB(item.Key, out var HLABJKKJEDK))
				{
					HLABJKKJEDK.BFNMHCFDELN = item.Value;
					lPIDFFJBKED.EMIPHNEDBMN(HLABJKKJEDK);
				}
			}
		}
		FJIKNEMEEOL.Clear();
		JMJMAEFIHLH.Clear();
	}

	private IEnumerable<ValueDropdownItem<uint>> EKFGCNHCAME()
	{
		StcTableDataMap<MCAGIBFCIKN> stcTableDataMap = LKPKEOCIFAI.KJJPCHFDJJA;
		if (stcTableDataMap == null)
		{
			yield break;
		}
		stcTableDataMap.ForcePreLoadAll();
		List<MCAGIBFCIKN> list = stcTableDataMap.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			MCAGIBFCIKN mCAGIBFCIKN = list.get_Item(i);
			if (mCAGIBFCIKN != null)
			{
				string arg = mCAGIBFCIKN.OBDIMOACNBE?.EFBNCCHMFCE;
				yield return new ValueDropdownItem<uint>($"{mCAGIBFCIKN.IHCHOJFOAAJ} - {arg}", mCAGIBFCIKN.IHCHOJFOAAJ);
			}
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "事件调试工具";
	}

	private void IEOCLALMOII()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			bool flag = BCLHOEEIHEF.GGJPANFKGBJ(globalEventId);
			lastOperation = (flag ? $"已删除全局事件 ID={globalEventId}" : $"删除失败：全局事件 ID={globalEventId} 不在可触发列表");
			AECAENJPEOE();
		}
	}

	private void JIIGALPHKJC()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			BCLHOEEIHEF.IOJNHIFBOHL(SpEventId);
			lastOperation = $"已添加Sp事件 ID={SpEventId}";
			AECAENJPEOE();
		}
	}

	private void AECAENJPEOE()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			long num = EOFNAOEFNHK(0L);
			runtimeStatusText = BCLHOEEIHEF.GDLDBMAMLOI(num);
			lastOperation = $"刷新成功，时间戳={num}";
		}
	}

	private void INIEKEOFCNH()
	{
		LMPEDABGEMK.EFGJEDPMABF($"1#GMSpEvent@{SpEventId}");
		lastOperation = $"已请求服务端触发 Sp事件 ID={SpEventId}，等待房间更新回流";
	}

	private void MGICHIKNOOM()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			OCPBENPFMNN(SpEventId);
			long num = EOFNAOEFNHK(SpExecuteTimestampMs);
			if (BCLHOEEIHEF.KINCDMGNILN(SpEventId, num, GCKFLKDCNLF: true))
			{
				lastOperation = $"已执行Sp事件 ID={SpEventId} 时间戳={num}";
				AECAENJPEOE();
			}
		}
	}

	private void OCPBENPFMNN(uint EBIKBKEKOHI)
	{
		LMPEDABGEMK.EFGJEDPMABF($"1#GMPoiEvent@{EBIKBKEKOHI}");
	}

	private void PDCOAPBAGBN()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			long num = EOFNAOEFNHK(globalExecuteTimestampMs);
			bool flag = BCLHOEEIHEF.NKGPPEPGPFG(globalEventId, num);
			lastOperation = (flag ? $"已执行全局事件 ID={globalEventId} 时间戳={num}" : $"执行失败：全局事件 ID={globalEventId} 不可触发");
			AECAENJPEOE();
		}
	}

	private void DDIAOKAIMEL()
	{
		IHACHOCHLGM(241u);
	}

	private void EHKEFAJLGBC()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			bool flag = BCLHOEEIHEF.GNJDMBIIEBN(SpEventId, mapSimulationSpState);
			lastOperation = (flag ? $"已模拟现网SpEventUpdate ID={SpEventId} 状态={mapSimulationSpState}" : $"模拟现网SpEventUpdate失败 ID={SpEventId} 状态={mapSimulationSpState}");
			AECAENJPEOE();
		}
	}

	private void IHACHOCHLGM(uint DCNCKLOKFJM)
	{
		OEAHNJALJIE CS_0024_003C_003E8__locals12 = new OEAHNJALJIE();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.state = DCNCKLOKFJM;
		if (extractionPointInstanceId == 0)
		{
			lastOperation = "请先填写撤离点实例ID";
			return;
		}
		CS_0024_003C_003E8__locals12.changed = false;
		DMAIBPDOCDD.FFKGBEPHKJP?.AGJJILOMFML((NOIBENINIII entity) =>
		{
			if (entity != null && entity.DECAHODEMEC == CS_0024_003C_003E8__locals12._003C_003E4__this.extractionPointInstanceId)
			{
				CGKHNJMOKCF eECLMFDFDOC = entity.EECLMFDFDOC;
				if (eECLMFDFDOC != null && eECLMFDFDOC.AKFBPHIKGDJ?.JDPLBAMGNAN == 4)
				{
					uint value = entity.EFNIKCHMADF?.CAALNAJGKJO ?? 0;
					if (!CS_0024_003C_003E8__locals12._003C_003E4__this.FJIKNEMEEOL.ContainsKey(entity.DECAHODEMEC))
					{
						CS_0024_003C_003E8__locals12._003C_003E4__this.FJIKNEMEEOL.Add(entity.DECAHODEMEC, value);
					}
					entity.EFNIKCHMADF?.KLGHMKENOCC(CS_0024_003C_003E8__locals12.state);
					CS_0024_003C_003E8__locals12.changed = true;
				}
			}
		});
		LPIDFFJBKED lPIDFFJBKED = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.BBFLBABAMJG;
		if (lPIDFFJBKED != null && lPIDFFJBKED.AMAABGFEOPB(extractionPointInstanceId, out var HLABJKKJEDK))
		{
			if (!JMJMAEFIHLH.ContainsKey(extractionPointInstanceId))
			{
				JMJMAEFIHLH.Add(extractionPointInstanceId, HLABJKKJEDK.BFNMHCFDELN);
			}
			HLABJKKJEDK.BFNMHCFDELN = CS_0024_003C_003E8__locals12.state;
			lPIDFFJBKED.EMIPHNEDBMN(HLABJKKJEDK);
			CS_0024_003C_003E8__locals12.changed = true;
		}
		lastOperation = (CS_0024_003C_003E8__locals12.changed ? $"撤离点 {extractionPointInstanceId} 已切换状态 {CS_0024_003C_003E8__locals12.state}" : $"未找到撤离点实例 {extractionPointInstanceId}");
	}

	private void CMGHKBPOABN()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			BCLHOEEIHEF.IGNEKOHJHKE(globalEventId);
			lastOperation = $"已添加全局事件 ID={globalEventId}";
			AECAENJPEOE();
		}
	}

	private void ENIPOMEOILL()
	{
		DCHLEGABLLF();
		lastOperation = "已恢复信号屏蔽测试前状态";
	}

	private bool AGHCFLFOIFK(out BOHFIBKEJLH BCLHOEEIHEF)
	{
		BCLHOEEIHEF = DMAIBPDOCDD.EEHCBCKHNHE;
		if (BCLHOEEIHEF == null)
		{
			lastOperation = "事件管理器未初始化";
		}
		return BCLHOEEIHEF != null;
	}

	private void AHPKCHCHAGL()
	{
		KMEDJMONJII(0u);
	}

	private void IKBJCEBJJOC(bool PCGHKMEOLNH, bool LEMAOACPFLG, long DCAIGDIEIEG, long CFFELPIAMMG)
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			DarKovMapEventSyncBatch darKovMapEventSyncBatch = new DarKovMapEventSyncBatch
			{
				Revision = BCLHOEEIHEF.KNKONBBCAKN + 1,
				IsFullSnapshot = PCGHKMEOLNH
			};
			if (LEMAOACPFLG)
			{
				darKovMapEventSyncBatch.RemovedRuntimeIds.Add(mapEventRuntimeId);
			}
			else
			{
				darKovMapEventSyncBatch.ActiveEntries.Add(new DarKovMapEventSyncEntry
				{
					RuntimeId = mapEventRuntimeId,
					EventId = SpEventId,
					WorldPosition = OMJHBKNKOLO(),
					RadiusMeters = radiusMeters,
					StartTimeMs = DCAIGDIEIEG,
					EndTimeMs = CFFELPIAMMG
				});
			}
			BCLHOEEIHEF.EOLPLOOGOHM(darKovMapEventSyncBatch);
			lastOperation = $"已模拟地图事件协议 Revision={darKovMapEventSyncBatch.Revision} Full={PCGHKMEOLNH} Remove={LEMAOACPFLG}";
			AECAENJPEOE();
		}
	}

	private void NNDFABPKAOO()
	{
		IHACHOCHLGM(204u);
	}

	private long IEOLLOAGEIH(long LMAPLFANBNG)
	{
		if (!(durationSeconds > 0f))
		{
			return 0L;
		}
		return LMAPLFANBNG + (long)(durationSeconds * 1000f);
	}

	private void CPCJLKGMLDB()
	{
		long num = EOFNAOEFNHK(0L);
		IKBJCEBJJOC(PCGHKMEOLNH: false, LEMAOACPFLG: false, (PPGAPOICKML > 0) ? PPGAPOICKML : (num - 1000), num - 1);
	}

	private Vector3 OMJHBKNKOLO()
	{
		if (!usePlayerPosition)
		{
			return fixedWorldPosition;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return fixedWorldPosition;
		}
		return nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI + playerPositionOffset;
	}

	private void FHJMDAMIDNB()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			bool flag = BCLHOEEIHEF.CEIHDAOLFBF(SpEventId);
			lastOperation = (flag ? $"已删除Sp事件 ID={SpEventId}" : $"删除失败：Sp事件 ID={SpEventId} 不在可触发列表");
			AECAENJPEOE();
		}
	}

	private void OnDisable()
	{
		DCHLEGABLLF();
	}

	private void KMEDJMONJII(uint DCNCKLOKFJM)
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			bool flag = BCLHOEEIHEF.GNJDMBIIEBN(SpEventId, DCNCKLOKFJM);
			lastOperation = (flag ? $"已模拟现网SpEventUpdate ID={SpEventId} 状态={DCNCKLOKFJM}" : $"模拟现网SpEventUpdate失败 ID={SpEventId} 状态={DCNCKLOKFJM}");
			AECAENJPEOE();
		}
	}

	private void Update()
	{
		if (autoRefresh && !(Time.unscaledTime < LPPPAEJFEJG))
		{
			LPPPAEJFEJG = Time.unscaledTime + Mathf.Max(0.2f, refreshInterval);
			AECAENJPEOE();
		}
	}

	private void OMFMKABEPPE()
	{
		IKBJCEBJJOC(PCGHKMEOLNH: false, LEMAOACPFLG: true, 0L, 0L);
	}
}
