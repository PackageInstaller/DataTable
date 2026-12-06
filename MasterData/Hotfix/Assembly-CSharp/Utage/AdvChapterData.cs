using System.Collections.Generic;
using UnityEngine;

namespace Utage;

public class AdvChapterData : ScriptableObject
{
	[SerializeField]
	private string chapterName = "";

	[SerializeField]
	private List<AdvImportBook> dataList = new List<AdvImportBook>();

	[SerializeField]
	private AdvChapterSettingData settingData;

	public string ChapterName => chapterName;

	public List<AdvImportBook> DataList => dataList;

	public AdvChapterSettingData SettingData => settingData;

	public void Init(string name)
	{
		chapterName = name;
	}

	public void SetSettingData(AdvChapterSettingData data)
	{
		settingData = data;
	}

	public void BootInit(AdvSettingDataManager settingDataManager)
	{
		SettingData?.InitializeChapterSettings(settingDataManager);
	}

	public void AddScenario(Dictionary<string, AdvScenarioData> scenarioDataTbl)
	{
		foreach (AdvImportBook data in DataList)
		{
			if (data == null)
			{
				Debug.LogError(name + " 中，有book引用为空！请注意！");
				continue;
			}
			if (data.ImportGridList == null)
			{
				Debug.LogError("AddScenario book name = " + data.name + " ImportGridList is null ");
				continue;
			}
			foreach (AdvImportScenarioSheet importGrid in data.ImportGridList)
			{
				if (scenarioDataTbl.ContainsKey(importGrid.SheetName))
				{
					Debug.LogErrorFormat("{0} is already contains", importGrid.SheetName);
				}
				else
				{
					importGrid.InitLink();
					AdvScenarioData value = new AdvScenarioData(importGrid);
					scenarioDataTbl.Add(importGrid.SheetName, value);
				}
			}
		}
	}
}
