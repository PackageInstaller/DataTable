using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

[Serializable]
public class GMConfigCapture
{
	public string m_time;

	public List<ConfigDataLoadSaveData> m_configDataLoadSaveDataList;

	public static GMConfigCapture Create(List<ConfigDataLoadInfo> _1)
	{
		GMConfigCapture gMConfigCapture = new GMConfigCapture();
		gMConfigCapture.m_time = DateTime.Now.ToString("yyyy_MMdd_HHmm_ss");
		if (_1 == null)
		{
			return null;
		}
		gMConfigCapture.m_configDataLoadSaveDataList = new List<ConfigDataLoadSaveData>();
		foreach (ConfigDataLoadInfo item in _1)
		{
			gMConfigCapture.m_configDataLoadSaveDataList.Add(new ConfigDataLoadSaveData
			{
				ConfigName = item.ConfigName,
				AllConfigNum = item.AllConfigNum,
				AllLoadedConfigNum = item.AllLoadedConfigNum,
				UsedConfigNum = item.UsedConfigNum,
				AllAssetNum = item.AllAssetNum,
				LoadedAssetNum = item.LoadedAssetNum
			});
		}
		return gMConfigCapture;
	}

	public List<ConfigDataLoadInfo> ToLoadInfoList()
	{
		List<ConfigDataLoadInfo> list = new List<ConfigDataLoadInfo>();
		if (m_configDataLoadSaveDataList == null)
		{
			return null;
		}
		foreach (ConfigDataLoadSaveData configDataLoadSaveData in m_configDataLoadSaveDataList)
		{
			ConfigDataLoadInfo configDataLoadInfo = new ConfigDataLoadInfo();
			configDataLoadInfo.FromSaveData(configDataLoadSaveData);
			list.Add(configDataLoadInfo);
		}
		return list;
	}
}
