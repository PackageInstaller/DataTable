using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SpiritLightGroupInfo : UnchartedGroupInfo
{
	public ConfigDataSpiritLightInfo config;

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_SpiritLight;

	public override int id => config.ID;

	public override string name => config.Desc;

	public override bool canTeamWork => true;

	public void Init(ConfigDataSpiritLightInfo _1)
	{
		config = _1;
		for (int i = 0; i < _1.LevelList.Count; i++)
		{
			int num = _1.LevelList.get_Item(i);
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(num);
			if (configDataSpiritLightLevelInfo != null)
			{
				SpiritLightInfo spiritLightInfo = new SpiritLightInfo();
				spiritLightInfo.Init(configDataSpiritLightLevelInfo);
				AddItem(spiritLightInfo);
			}
		}
		itemInfoList.Sort(UnchartedGroupItemInfo.SortByLevel);
	}
}
