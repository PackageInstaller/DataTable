using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class DelegateDistrictInfo
{
	public DistrictType type;

	public ConfigDataDistrictInfo configInfo;

	public ConfigDataPrestigeLevelInfo prestigeInfo;

	public int prestigeValue;

	public bool isLocked;

	public List<ConfigDataDelegateMissionInfo> missionList = new List<ConfigDataDelegateMissionInfo>();

	public Dictionary<int, List<ItemInfo>> previewMap = new Dictionary<int, List<ItemInfo>>();

	public bool hasPrestige => configInfo.HasPrestige;

	public bool HasLimitTime
	{
		get
		{
			if (configInfo != null)
			{
				return configInfo.DistrictSortId != 0;
			}
			return false;
		}
	}

	public void RefreshState()
	{
		isLocked = !GameStaticVar.gamePlayer._0024lyD(type);
		missionList.Clear();
		SetPrestige(GameStaticVar.gamePlayer._0024KyD(type), GameStaticVar.gamePlayer._0024kyD(type));
		foreach (KeyValuePair<int, ConfigDataDelegateMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDelegateMissionInfo())
		{
			if (item.Value.District == type)
			{
				missionList.Add(item.Value);
			}
		}
	}

	public void SetPrestige(PrestigeLevel p1, int p2)
	{
		prestigeValue = p2;
		foreach (KeyValuePair<int, ConfigDataPrestigeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPrestigeLevelInfo())
		{
			if (item.Value.PrestigeLevel == p1)
			{
				prestigeInfo = item.Value;
				break;
			}
		}
	}
}
