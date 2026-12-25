using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantInfo : UnchartedDailyGroupItemInfo
{
	public ConfigDataArrestWarrantLevelInfo config;

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_ArrestWarrant;

	public override int id => config.ID;

	public override string name => config.Name;

	public override int level => config.MonsterLevel;

	public override int energyCost => config.EnergySuccess;

	public override int normalDrop => 0;

	public override int firstDrop => 0;

	public override int dailyDrop => 0;

	public override int newbeeDrop => config.NoviceSpeedReward;

	public override int battleSceneId => config.BattleSceneId;

	public override int raidBuffId => 0;

	public override int openedLevel => config.OpenPlayerLevel;

	public void Init(ConfigDataArrestWarrantLevelInfo p1)
	{
		config = p1;
	}
}
