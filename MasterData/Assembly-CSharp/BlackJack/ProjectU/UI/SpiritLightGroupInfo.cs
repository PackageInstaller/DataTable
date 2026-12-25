using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SpiritLightGroupInfo : UnchartedGroupInfo
{
	public ConfigDataSpiritLightInfo config;

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_SpiritLight;

	public override int id => config.ID;

	public override string name => config.Desc;

	public override bool canTeamWork => true;

	public void Init(ConfigDataSpiritLightInfo p1)
	{
		config = p1;
		for (int i = 0; i < p1.LevelList.Count; i++)
		{
			int p2 = p1.LevelList.get_Item(i);
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(p2);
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
