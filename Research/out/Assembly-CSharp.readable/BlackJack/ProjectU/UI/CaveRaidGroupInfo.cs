using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class CaveRaidGroupInfo : UnchartedGroupInfo
{
	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_Mountain;

	public override int id => 0;

	public override string name => string.Empty;

	public void Init()
	{
		isOpened = true;
		foreach (KeyValuePair<int, ConfigDataMountainInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMountainInfo())
		{
			ConfigDataMountainInfo value = item.Value;
			CaveRaidInfo caveRaidInfo = new CaveRaidInfo();
			caveRaidInfo.Init(value);
			AddItem(caveRaidInfo);
		}
		itemInfoList.Sort(UnchartedGroupItemInfo.SortByLevel);
	}
}
