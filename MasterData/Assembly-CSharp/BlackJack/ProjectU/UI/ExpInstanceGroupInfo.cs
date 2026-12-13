using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class ExpInstanceGroupInfo : UnchartedGroupInfo
{
	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_ExpInstance;

	public override int id => 0;

	public override string name => ConfigDataUtils._0024nGb(StringTableId.StringTableId_ExpInstanceTitle);

	public override bool canTeamWork => true;

	public void Init()
	{
		isOpened = true;
		foreach (KeyValuePair<int, ConfigDataExpInstanceLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExpInstanceLevelInfo())
		{
			ConfigDataExpInstanceLevelInfo value = item.Value;
			ExpInstanceInfo expInstanceInfo = new ExpInstanceInfo();
			expInstanceInfo.Init(value);
			AddItem(expInstanceInfo);
		}
		itemInfoList.Sort(UnchartedGroupItemInfo.SortByLevel);
	}
}
