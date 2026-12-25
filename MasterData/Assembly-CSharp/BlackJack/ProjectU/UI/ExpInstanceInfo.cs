using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class ExpInstanceInfo : UnchartedDailyGroupItemInfo
{
	public ConfigDataExpInstanceLevelInfo config;

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_ExpInstance;

	public override int id => config.ID;

	public override string name => config.Name;

	public override int level => config.MonsterLevel;

	public override int energyCost => config.EnergySuccess;

	public override int normalDrop => config.DropId;

	public override int firstDrop => config.FirstRewardDropId;

	public override int dailyDrop => config.DailyDropId;

	public override int newbeeDrop => config.NoviceSpeedReward;

	public override int battleSceneId => config.BattleSceneId;

	public override int raidBuffId => config.Buff.GetValueSafely(0, 0);

	public override int openedLevel => config.OpenPlayerLevel;

	public void Init(ConfigDataExpInstanceLevelInfo p1)
	{
		config = p1;
	}
}
