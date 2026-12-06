using System.Collections.Generic;
using UnityEngine;

namespace Utage;

public class AdvChapterSettingData : ScriptableObject
{
	[SerializeField]
	private List<StringGrid> settingList = new List<StringGrid>();

	public List<StringGrid> SettingList => settingList;

	public void InitializeChapterSettings(AdvSettingDataManager settingDataManager)
	{
		foreach (StringGrid setting in settingList)
		{
			AdvSheetParser.FindSettingData(settingDataManager, setting.SheetName)?.ParseGrid(setting);
		}
		foreach (StringGrid setting2 in settingList)
		{
			AdvSheetParser.FindSettingData(settingDataManager, setting2.SheetName)?.BootInit(settingDataManager);
		}
	}
}
