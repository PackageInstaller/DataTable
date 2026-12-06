using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF.DarKov.AVG;
using Newtonsoft.Json.Linq;
using UnityEngine;

public sealed class OCFCBBLHGHM
{
	public const string JAGNPEMKNIH = "Assets/Config/Darkov/AVG/Graph";

	public const string OCMIFJNMIMM = "Assets/Config/Darkov/AVG/Json";

	public const string FBHAOLLLKPD = "Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json";

	private DarKovAVGIndex GBFDGLCHEBG;

	private static readonly HashSet<string> BBJMHLGPFIJ = new HashSet<string>(StringComparer.Ordinal) { "id", "pauseOriginalBgm", "entryPageId", "pages" };

	private static readonly HashSet<string> JONCKFOEMDD = new HashSet<string>(StringComparer.Ordinal) { "items" };

	private static readonly HashSet<string> PBBPHLKBMHE = new HashSet<string>(StringComparer.Ordinal) { "id", "jsonPath" };

	private readonly Dictionary<string, DarKovAVGIndexItem> EALAOHDEEPI = new Dictionary<string, DarKovAVGIndexItem>(StringComparer.OrdinalIgnoreCase);

	internal static bool ENNFCEDKHKE(string BHOGADKFOCF, string MCKHOKCGENJ, string LCBCNCIICMD, out DarKovAVGScenario NMLOGDNDIPP, out string PGJKIKKCAPJ)
	{
		NMLOGDNDIPP = null;
		PGJKIKKCAPJ = string.Empty;
		try
		{
			JObject jObject = JObject.Parse(MCKHOKCGENJ);
			if (!DLJMKIHLGJA(jObject, BBJMHLGPFIJ, out var CKPEICFGMPO))
			{
				PGJKIKKCAPJ = "AVG JSON 包含不支持的顶层字段 field=" + CKPEICFGMPO + ", path=" + LCBCNCIICMD;
				return false;
			}
			if (jObject.TryGetValue("pauseOriginalBgm", out var value) && value.Type != JTokenType.Boolean)
			{
				PGJKIKKCAPJ = "AVG JSON pauseOriginalBgm 必须为 bool, path=" + LCBCNCIICMD;
				return false;
			}
			NMLOGDNDIPP = jObject.ToObject<DarKovAVGScenario>();
		}
		catch (Exception arg)
		{
			PGJKIKKCAPJ = $"AVG JSON 解析失败 path={LCBCNCIICMD}\n{arg}";
			return false;
		}
		if (NMLOGDNDIPP == null)
		{
			PGJKIKKCAPJ = "AVG JSON 解析结果为空 path=" + LCBCNCIICMD;
			return false;
		}
		if (string.IsNullOrWhiteSpace(NMLOGDNDIPP.id))
		{
			PGJKIKKCAPJ = "AVG JSON id 为空 path=" + LCBCNCIICMD;
			return false;
		}
		string text = NMLOGDNDIPP.id.Trim();
		if (!string.Equals(text, BHOGADKFOCF, StringComparison.OrdinalIgnoreCase))
		{
			PGJKIKKCAPJ = "AVG JSON id 不匹配 index=" + BHOGADKFOCF + ", json=" + text + ", path=" + LCBCNCIICMD;
			return false;
		}
		NMLOGDNDIPP.id = text;
		if (NMLOGDNDIPP.pages == null || NMLOGDNDIPP.pages.Count == 0)
		{
			PGJKIKKCAPJ = "AVG JSON pages 为空 id=" + BHOGADKFOCF + ", path=" + LCBCNCIICMD;
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (DarKovAVGPage page in NMLOGDNDIPP.pages)
		{
			if (page == null || string.IsNullOrWhiteSpace(page.pageId))
			{
				PGJKIKKCAPJ = "AVG JSON 存在无效 Page id=" + BHOGADKFOCF + ", path=" + LCBCNCIICMD;
				return false;
			}
			page.pageId = page.pageId.Trim();
			if (!hashSet.Add(page.pageId))
			{
				PGJKIKKCAPJ = "AVG JSON 存在重复 Page ID pageId=" + page.pageId + ", id=" + BHOGADKFOCF + ", path=" + LCBCNCIICMD;
				return false;
			}
		}
		NMLOGDNDIPP.entryPageId = NMLOGDNDIPP.entryPageId?.Trim();
		if (string.IsNullOrWhiteSpace(NMLOGDNDIPP.entryPageId) || !hashSet.Contains(NMLOGDNDIPP.entryPageId))
		{
			PGJKIKKCAPJ = "AVG JSON 入口 Page 无效 entryPageId=" + (NMLOGDNDIPP.entryPageId ?? string.Empty) + ", id=" + BHOGADKFOCF + ", path=" + LCBCNCIICMD;
			return false;
		}
		return true;
	}

	private static bool DLJMKIHLGJA(JObject IMBDBDFDNLH, HashSet<string> AFHHNPJENNA, out string CKPEICFGMPO)
	{
		CKPEICFGMPO = string.Empty;
		foreach (JProperty item in IMBDBDFDNLH.Properties())
		{
			if (!AFHHNPJENNA.Contains(item.Name))
			{
				CKPEICFGMPO = item.Name;
				return false;
			}
		}
		return true;
	}

	private static string HGBAGGNJMMM(JKMKOLJIIGG MJPPEOAKJFE)
	{
		AccountNetCmdHandler accountNetCmdHandler = Singleton<AccountNetCmdHandler>.Instance;
		if (accountNetCmdHandler != null && accountNetCmdHandler.FMGODIJHCAL == 0 && !string.IsNullOrWhiteSpace(MJPPEOAKJFE.GPEKJDPNFKE))
		{
			return MJPPEOAKJFE.GPEKJDPNFKE.Trim();
		}
		return MJPPEOAKJFE.PGOIBKFGLIA?.Trim();
	}

	public bool FMPODOCCAND(out string PGJKIKKCAPJ)
	{
		GBFDGLCHEBG = null;
		EALAOHDEEPI.Clear();
		return APHOBJKIEPC(out PGJKIKKCAPJ);
	}

	private static bool PDDHFNGLDJB(string LJOKKHADJFE, out string EFAOABPGIJN, out string PGJKIKKCAPJ)
	{
		EFAOABPGIJN = null;
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			PGJKIKKCAPJ = "AVG JSON 路径为空";
			return false;
		}
		string text = null;
		try
		{
			if (DMAIBPDOCDD.OMONKOHHOCG != null)
			{
				TextAsset textAsset = PBBDCHLHEGL.EOOJPPCBNLE<TextAsset>(LJOKKHADJFE);
				if (textAsset != null)
				{
					EFAOABPGIJN = textAsset.text;
					PBBDCHLHEGL.DEAGFOOGAHP(textAsset);
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			text = ex.Message;
		}
		PGJKIKKCAPJ = (string.IsNullOrEmpty(text) ? ("AVG JSON 加载失败 path=" + LJOKKHADJFE) : ("AVG JSON 加载失败 path=" + LJOKKHADJFE + ", resourceError=" + text));
		return false;
	}

	public bool NCHMKAODIHA(string BHOGADKFOCF, out DarKovAVGScenario NMLOGDNDIPP, out string PGJKIKKCAPJ)
	{
		NMLOGDNDIPP = null;
		PGJKIKKCAPJ = string.Empty;
		if (!APHOBJKIEPC(out PGJKIKKCAPJ))
		{
			return false;
		}
		BHOGADKFOCF = BHOGADKFOCF?.Trim();
		if (string.IsNullOrEmpty(BHOGADKFOCF))
		{
			PGJKIKKCAPJ = "AVG 剧情 ID 为空";
			return false;
		}
		if (!EALAOHDEEPI.TryGetValue(BHOGADKFOCF, out var value) || value == null)
		{
			PGJKIKKCAPJ = "找不到 AVG 索引配置 id=" + BHOGADKFOCF;
			return false;
		}
		return NCHMKAODIHA(BHOGADKFOCF, value, out NMLOGDNDIPP, out PGJKIKKCAPJ);
	}

	private static bool NCHMKAODIHA(string BHOGADKFOCF, DarKovAVGIndexItem OIAPNLFMIFI, out DarKovAVGScenario NMLOGDNDIPP, out string PGJKIKKCAPJ)
	{
		NMLOGDNDIPP = null;
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrEmpty(OIAPNLFMIFI.jsonPath))
		{
			PGJKIKKCAPJ = "AVG 索引 jsonPath 为空 id=" + BHOGADKFOCF;
			return false;
		}
		if (!PDDHFNGLDJB(OIAPNLFMIFI.jsonPath, out var EFAOABPGIJN, out PGJKIKKCAPJ))
		{
			return false;
		}
		return ENNFCEDKHKE(BHOGADKFOCF, EFAOABPGIJN, OIAPNLFMIFI.jsonPath, out NMLOGDNDIPP, out PGJKIKKCAPJ);
	}

	private bool APHOBJKIEPC(out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (GBFDGLCHEBG != null)
		{
			return true;
		}
		if (!PDDHFNGLDJB("Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json", out var EFAOABPGIJN, out PGJKIKKCAPJ))
		{
			return false;
		}
		try
		{
			JObject jObject = JObject.Parse(EFAOABPGIJN);
			if (!DLJMKIHLGJA(jObject, JONCKFOEMDD, out var CKPEICFGMPO))
			{
				PGJKIKKCAPJ = "AVG 索引包含不支持的顶层字段 field=" + CKPEICFGMPO + ", path=Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json";
				return false;
			}
			if (!(jObject.get_Item("items") is JArray jArray))
			{
				PGJKIKKCAPJ = "AVG 索引 items 为空或格式错误 path=Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json";
				return false;
			}
			foreach (JToken item in jArray)
			{
				if (!(item is JObject iMBDBDFDNLH))
				{
					PGJKIKKCAPJ = "AVG 索引存在格式错误的 Item path=Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json";
					return false;
				}
				if (!DLJMKIHLGJA(iMBDBDFDNLH, PBBPHLKBMHE, out CKPEICFGMPO))
				{
					PGJKIKKCAPJ = "AVG 索引项包含不支持的字段 field=" + CKPEICFGMPO + ", path=Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json";
					return false;
				}
			}
			GBFDGLCHEBG = jObject.ToObject<DarKovAVGIndex>();
		}
		catch (Exception arg)
		{
			PGJKIKKCAPJ = string.Format("AVG 索引解析失败 path={0}\n{1}", "Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json", arg);
			return false;
		}
		if (GBFDGLCHEBG == null)
		{
			PGJKIKKCAPJ = "AVG 索引解析结果为空 path=Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json";
			return false;
		}
		EALAOHDEEPI.Clear();
		if (GBFDGLCHEBG.items == null)
		{
			GBFDGLCHEBG.items = new List<DarKovAVGIndexItem>();
		}
		foreach (DarKovAVGIndexItem item2 in GBFDGLCHEBG.items)
		{
			if (item2 != null)
			{
				string text = item2.id?.Trim();
				if (string.IsNullOrWhiteSpace(text))
				{
					PGJKIKKCAPJ = "AVG 索引中存在 id 为空的配置 path=Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json";
					GBFDGLCHEBG = null;
					EALAOHDEEPI.Clear();
					return false;
				}
				if (string.IsNullOrWhiteSpace(item2.jsonPath))
				{
					PGJKIKKCAPJ = "AVG 索引中 jsonPath 为空 id=" + text + ", path=Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json";
					GBFDGLCHEBG = null;
					EALAOHDEEPI.Clear();
					return false;
				}
				if (EALAOHDEEPI.ContainsKey(text))
				{
					PGJKIKKCAPJ = "AVG 索引中存在重复 id=" + text + ", path=Assets/Config/Darkov/AVG/Json/DarkovAVGIndex.json";
					GBFDGLCHEBG = null;
					EALAOHDEEPI.Clear();
					return false;
				}
				item2.id = text;
				EALAOHDEEPI.Add(text, item2);
			}
		}
		return true;
	}

	public bool NCHMKAODIHA(uint KANBFHACCCK, out DarKovAVGScenario NMLOGDNDIPP, out string PGJKIKKCAPJ)
	{
		NMLOGDNDIPP = null;
		PGJKIKKCAPJ = string.Empty;
		JKMKOLJIIGG dataById;
		try
		{
			dataById = LKPKEOCIFAI.FHCMALIINBI.GetDataById(KANBFHACCCK, ignoreEmpty: true);
		}
		catch (Exception arg)
		{
			PGJKIKKCAPJ = $"新暗区AVG Plot 表加载失败 avgId={KANBFHACCCK}\n{arg}";
			return false;
		}
		if (dataById == null)
		{
			PGJKIKKCAPJ = $"es_avg_plot 中找不到 avgId={KANBFHACCCK}";
			return false;
		}
		string text = HGBAGGNJMMM(dataById);
		if (string.IsNullOrWhiteSpace(text))
		{
			PGJKIKKCAPJ = $"es_avg_plot 的剧情 ID 为空 avgId={KANBFHACCCK}";
			return false;
		}
		if (!NCHMKAODIHA(text, out NMLOGDNDIPP, out PGJKIKKCAPJ))
		{
			PGJKIKKCAPJ = $"新暗区AVG 加载失败 avgId={KANBFHACCCK}, plotId={text}: {PGJKIKKCAPJ}";
			return false;
		}
		return true;
	}
}
