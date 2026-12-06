using System.Collections.Generic;
using DayNightWeather;
using Sirenix.OdinInspector;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class DebugDarKovWeatherTool : DarKovMonoDebugBase<DebugDarKovWeatherTool>
{
	private const string NGHHBEKGBID = "运行状态";

	private const string HOAHCJOGIEM = "天气操作";

	public bool autoRefresh = true;

	public float refreshInterval = 1f;

	public string runtimeStatusText = "点击\"刷新天气状态\"查看";

	public string lastOperation = "-";

	public uint selectedWeatherId;

	public float transitionDuration = 2f;

	public bool forceFindController;

	public bool forceUpdateGI;

	private float LPPPAEJFEJG;

	public override string NFOHNMBCPAM()
	{
		return "天气测试";
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Read out of bounds.*/;
	}

	private static string PPCGGEMBFAP(NNPMFOJLHLO BCLHOEEIHEF)
	{
		uint num = ((BCLHOEEIHEF.HJAJDIOHKIK > 0) ? ((uint)BCLHOEEIHEF.HJAJDIOHKIK) : 0u);
		BBEOHKGEHIK bBEOHKGEHIK = ((num != 0) ? LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(num) : null);
		string text = ((bBEOHKGEHIK != null) ? MHLDHDJBHAC(bBEOHKGEHIK) : "无");
		string text2 = (BCLHOEEIHEF.JNLCCJBLOKD(out var PAPJDGEPNMB) ? PAPJDGEPNMB.ToString() : "未解析");
		string text3 = (LEOLGBIICDK() ? "已找到" : "未找到");
		string text4 = ((BCLHOEEIHEF.DEIAPNMAGPP == GPEEPGPCJOE.RegionalPresentation) ? ("区域天气表现 / " + BCLHOEEIHEF.HDBBJLCGMIL) : "全局昼夜");
		return $"全局天气ID: {BCLHOEEIHEF.DNAAJGKFCMN}\n" + $"有效天气ID: {BCLHOEEIHEF.HJAJDIOHKIK}\n" + "当前天气: " + text + "\nDarkovWeatherType: " + text2 + "\n表现上下文: " + text4 + "\n" + $"游戏时间: {BCLHOEEIHEF.AIIEFCPAAPD:00}:{BCLHOEEIHEF.KMMKCHBBEIL:00}\n" + "DayNightWeatherController: " + text3;
	}

	private ValueDropdownList<uint> GAIAKOLIIJA()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		LKPKEOCIFAI.NDGDFFJEIHB.ForcePreLoadAll();
		List<BBEOHKGEHIK> list = new List<BBEOHKGEHIK>(LKPKEOCIFAI.NDGDFFJEIHB.GetList());
		list.Sort((BBEOHKGEHIK a, BBEOHKGEHIK b) =>
		{
			if (a == null && b == null)
			{
				return 0;
			}
			if (a == null)
			{
				return 1;
			}
			return (b == null) ? (-1) : a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ);
		});
		for (int num = 0; num < list.Count; num++)
		{
			BBEOHKGEHIK bBEOHKGEHIK = list.get_Item(num);
			if (bBEOHKGEHIK != null)
			{
				valueDropdownList.Add(MHLDHDJBHAC(bBEOHKGEHIK), bBEOHKGEHIK.IHCHOJFOAAJ);
			}
		}
		if (selectedWeatherId == 0)
		{
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				if (list.get_Item(num2) != null)
				{
					selectedWeatherId = list.get_Item(num2).IHCHOJFOAAJ;
					break;
				}
			}
		}
		return valueDropdownList;
	}

	private void PNNHEFIGJMD()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			runtimeStatusText = PPCGGEMBFAP(BCLHOEEIHEF);
			lastOperation = "天气状态刷新成功";
		}
	}

	private static string MHLDHDJBHAC(BBEOHKGEHIK NKFOCBOOFJP)
	{
		if (NKFOCBOOFJP == null)
		{
			return "Invalid Weather";
		}
		string text = ((NKFOCBOOFJP.LOFOELMBDBM != null) ? NKFOCBOOFJP.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			text = "-";
		}
		string text2 = (string.IsNullOrEmpty(NKFOCBOOFJP.KDOFGHLOOCC) ? "-" : NKFOCBOOFJP.KDOFGHLOOCC);
		string text3 = (NKFOCBOOFJP.AAFNCIOBILO ? "极端" : "普通");
		return $"{NKFOCBOOFJP.IHCHOJFOAAJ} | {text} | {text2} | {text3}";
	}

	private static bool LEOLGBIICDK()
	{
		DayNightWeatherController[] array = Object.FindObjectsOfType<DayNightWeatherController>();
		if (array == null || array.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				return true;
			}
		}
		return false;
	}

	private void Update()
	{
		if (autoRefresh && !(Time.unscaledTime < LPPPAEJFEJG))
		{
			LPPPAEJFEJG = Time.unscaledTime + Mathf.Max(0.2f, refreshInterval);
			PNNHEFIGJMD();
		}
	}

	private static string PFBNPPKOIJI(BBEOHKGEHIK NKFOCBOOFJP, bool EFHMJJFMLDD, float HIAHDOHAHNB)
	{
		string text = MHLDHDJBHAC(NKFOCBOOFJP);
		string text2 = ((HIAHDOHAHNB > 0f) ? $"，过渡时间{HIAHDOHAHNB:0.##}秒" : "，瞬切");
		if (!EFHMJJFMLDD)
		{
			return "天气状态已写入：" + text + text2 + "；场景未找到DayNightWeatherController，等待后续加载/刷新应用";
		}
		return "已切换天气：" + text + text2;
	}

	private void GIJFLHPIKMJ()
	{
		if (AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			bool flag = BCLHOEEIHEF.CGDPJCOCJNH(forceFindController, forceUpdateGI);
			lastOperation = (flag ? "当前天气重新应用成功" : "当前天气重新应用失败，请检查场景Controller/Profile");
			runtimeStatusText = PPCGGEMBFAP(BCLHOEEIHEF);
		}
	}

	private bool AGHCFLFOIFK(out NNPMFOJLHLO BCLHOEEIHEF)
	{
		BCLHOEEIHEF = DMAIBPDOCDD.NLLDHFAACJG;
		if (BCLHOEEIHEF == null)
		{
			lastOperation = "天气管理器未初始化";
			runtimeStatusText = lastOperation;
		}
		return BCLHOEEIHEF != null;
	}

	private void OJEEDAMIHNN()
	{
		if (!AGHCFLFOIFK(out var BCLHOEEIHEF))
		{
			return;
		}
		if (selectedWeatherId == 0)
		{
			lastOperation = "天气表ID非法，无法切换";
			return;
		}
		BBEOHKGEHIK dataById = LKPKEOCIFAI.NDGDFFJEIHB.GetDataById(selectedWeatherId);
		if (dataById == null)
		{
			lastOperation = $"天气表ID不存在，weatherId={selectedWeatherId}";
			runtimeStatusText = PPCGGEMBFAP(BCLHOEEIHEF);
			return;
		}
		bool eFHMJJFMLDD = LEOLGBIICDK();
		float hIAHDOHAHNB = Mathf.Max(0f, transitionDuration);
		bool flag = BCLHOEEIHEF.NIJFJFAMGAF(selectedWeatherId, forceFindController, forceUpdateGI, hIAHDOHAHNB);
		lastOperation = (flag ? PFBNPPKOIJI(dataById, eFHMJJFMLDD, hIAHDOHAHNB) : $"切换失败，weatherId={selectedWeatherId}");
		runtimeStatusText = PPCGGEMBFAP(BCLHOEEIHEF);
	}
}
