using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace Utage;

public class AdvImportScenariosCreator
{
	public const string BuildResourcesPath = "Assets/Utage/BuildResources/";

	public const string AdvBookAssetPathMappingSOPath = "Assets/Utage/BuildResources/AdvBookAssetPathMappingSO.asset";

	private const string DefaultAdvBookAssetPath = "Assets/Utage/BuildResources/Adv.book.asset";

	private const string DefaultAdvChapterSettingDataPath = "Assets/Utage/BuildResources/Adv.setting.asset";

	private static AdvImportScenarios s_Scenarios;

	private static List<Object> s_Assets;

	public static AdvImportScenarios Create(string[] plotIds)
	{
		if (s_Assets == null)
		{
			s_Assets = new List<Object>(8);
		}
		s_Scenarios = ScriptableObject.CreateInstance<AdvImportScenarios>();
		AdvChapterData advChapterData = ScriptableObject.CreateInstance<AdvChapterData>();
		AddAdvBookAsset(advChapterData);
		AddPlotBookAssets(plotIds, advChapterData);
		AddAdvSettingAsset(advChapterData);
		s_Scenarios.AddChapter(advChapterData);
		s_Scenarios.name = "自动生成的配置文件";
		return s_Scenarios;
	}

	private static void AddAdvSettingAsset(AdvChapterData advChapterData)
	{
		AdvChapterSettingData advChapterSettingData = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AdvChapterSettingData>("Assets/Utage/BuildResources/Adv.setting.asset");
		advChapterData.SetSettingData(advChapterSettingData);
		RecordAsset(advChapterSettingData);
	}

	private static void AddPlotBookAssets(string[] plotIds, AdvChapterData advChapterData)
	{
		AdvBookAssetPathMappingSO advBookAssetPathMappingSO = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AdvBookAssetPathMappingSO>("Assets/Utage/BuildResources/AdvBookAssetPathMappingSO.asset");
		foreach (string text in plotIds)
		{
			string plotPath = advBookAssetPathMappingSO.GetPlotPath(text);
			AdvImportBook advImportBook = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AdvImportBook>(plotPath);
			if (advImportBook != null)
			{
				advChapterData.DataList.Add(advImportBook);
				RecordAsset(advImportBook);
			}
			else
			{
				LoggerHelper.Error("[AVG] 加载剧情片段失败！ plotId=" + text + " path=" + plotPath);
			}
		}
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(advBookAssetPathMappingSO);
	}

	private static void AddAdvBookAsset(AdvChapterData advChapterData)
	{
		AdvImportBook advImportBook = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<AdvImportBook>("Assets/Utage/BuildResources/Adv.book.asset");
		advChapterData.DataList.Add(advImportBook);
		RecordAsset(advImportBook);
	}

	private static void RecordAsset(Object asset)
	{
		s_Assets.Add(asset);
	}

	public static void UnloadAssets()
	{
		if (s_Assets != null)
		{
			foreach (Object s_Asset in s_Assets)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(s_Asset);
			}
			s_Assets.Clear();
		}
		if (s_Scenarios != null)
		{
			Object.DestroyImmediate(s_Scenarios);
			s_Scenarios = null;
		}
	}

	public AdvImportScenariosCreator()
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
