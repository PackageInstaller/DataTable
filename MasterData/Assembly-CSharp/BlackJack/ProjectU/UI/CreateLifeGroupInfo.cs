using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class CreateLifeGroupInfo : UnchartedGroupInfo
{
	public ConfigDataCreateLifeInfo config;

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_CreateLife;

	public override int id => config.ID;

	public override string name => config.Desc;

	public override bool canTeamWork => true;

	public void Init(ConfigDataCreateLifeInfo _1)
	{
		config = _1;
		for (int i = 0; i < _1.LevelList.Count; i++)
		{
			int num = _1.LevelList.get_Item(i);
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(num);
			if (configDataCreateLifeLevelInfo != null)
			{
				CreateLifeInfo createLifeInfo = new CreateLifeInfo();
				createLifeInfo.Init(configDataCreateLifeLevelInfo);
				AddItem(createLifeInfo);
			}
		}
		itemInfoList.Sort(UnchartedGroupItemInfo.SortByLevel);
	}
}
