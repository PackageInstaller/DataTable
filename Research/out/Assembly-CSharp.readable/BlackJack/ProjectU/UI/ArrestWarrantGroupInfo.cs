using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantGroupInfo : UnchartedGroupInfo
{
	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_ArrestWarrant;

	public override int id => 0;

	public override string name => string.Empty;

	public void Init()
	{
		isOpened = true;
		foreach (KeyValuePair<int, ConfigDataArrestWarrantLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArrestWarrantLevelInfo())
		{
			ConfigDataArrestWarrantLevelInfo value = item.Value;
			ArrestWarrantInfo arrestWarrantInfo = new ArrestWarrantInfo();
			arrestWarrantInfo.Init(value);
			AddItem(arrestWarrantInfo);
		}
		itemInfoList.Sort(UnchartedGroupItemInfo.SortByLevel);
	}
}
