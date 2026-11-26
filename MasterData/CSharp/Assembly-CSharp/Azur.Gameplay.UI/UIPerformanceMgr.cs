using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Azur.Gameplay.UI;

public class UIPerformanceMgr
{
	public struct cacheCostData
	{
		public float cacheCreateCost;

		public float cachePreOpenCost;

		public float cacheOpenFlowCost;
	}

	private static UIPerformanceMgr instance;

	public bool IsCollecting;

	private List<UIPerformanceData> cacheData = new List<UIPerformanceData>();

	private Dictionary<int, cacheCostData> cacheDataDict = new Dictionary<int, cacheCostData>();

	private int uid;

	public static UIPerformanceMgr Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new UIPerformanceMgr();
			}
			return instance;
		}
	}

	public int CacheDataCount => cacheData.Count;

	public int GetNewUID()
	{
		return ++uid;
	}

	public void OpenUI(string uiName, float createCost, float preOpenCost, float openFlowCost)
	{
		if (!UIPerformanceCollecter.Instance.IsUiBeingMonitored(uiName))
		{
			int newUID = GetNewUID();
			cacheDataDict.set_Item(newUID, new cacheCostData
			{
				cacheCreateCost = createCost,
				cachePreOpenCost = preOpenCost,
				cacheOpenFlowCost = openFlowCost
			});
			UIPerformanceCollecter.Instance.StartTimer(uiName, newUID);
		}
	}

	public void CloseUI(string uiName)
	{
		UIPerformanceCollecter.Instance.Close(uiName);
	}

	public void ReleaseOpenCostCache(int uid)
	{
		cacheDataDict.Remove(uid);
	}

	public void SaveData(UIPerformanceData data)
	{
		if (cacheDataDict.TryGetValue(data.uid, out var value))
		{
			data.createCost = value.cacheCreateCost;
			data.preOpenCost = value.cachePreOpenCost;
			data.openFlowCost = value.cacheOpenFlowCost;
			cacheDataDict.Remove(data.uid);
		}
		else
		{
			data.createCost = 0f;
			data.preOpenCost = 0f;
			data.openFlowCost = 0f;
		}
		cacheData.Add(data);
	}

	public void ExportCsv(string path)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("UIName,UID,最低fps,平均fps,统计总时间,实例化耗时,preOpen逻辑耗时,点击到显示总时间");
		foreach (UIPerformanceData cacheDatum in cacheData)
		{
			stringBuilder.AppendLine($"{cacheDatum.uiName},{cacheDatum.uid},{cacheDatum.lowestFps},{cacheDatum.averageFps},{cacheDatum.duration},{cacheDatum.createCost},{cacheDatum.preOpenCost},{cacheDatum.openFlowCost}");
		}
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllText(path, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
	}

	public void AppendCsvRowsSince(int fromIndex, string path)
	{
		if (!string.IsNullOrEmpty(path) && fromIndex >= 0 && fromIndex < cacheData.Count)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = fromIndex; i < cacheData.Count; i++)
			{
				UIPerformanceData uIPerformanceData = cacheData.get_Item(i);
				stringBuilder.AppendLine($"{uIPerformanceData.uiName},{uIPerformanceData.uid},{uIPerformanceData.lowestFps},{uIPerformanceData.averageFps},{uIPerformanceData.duration},{uIPerformanceData.createCost},{uIPerformanceData.preOpenCost},{uIPerformanceData.openFlowCost}");
			}
			File.AppendAllText(path, stringBuilder.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
		}
	}

	public string GetSummaryText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("UIName,UID,最低fps,平均fps,统计总时间,实例化耗时,preOpen逻辑耗时,点击到显示总时间");
		foreach (UIPerformanceData cacheDatum in cacheData)
		{
			stringBuilder.AppendLine($"{cacheDatum.uiName},{cacheDatum.uid},{cacheDatum.lowestFps},{cacheDatum.averageFps},{cacheDatum.duration},{cacheDatum.createCost},{cacheDatum.preOpenCost},{cacheDatum.openFlowCost}");
		}
		return stringBuilder.ToString();
	}

	public void ClearData()
	{
		UIPerformanceCollecter.Instance.ClearData();
		cacheData.Clear();
		cacheDataDict.Clear();
	}
}
