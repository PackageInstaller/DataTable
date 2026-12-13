using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class CreateLifeInfo : UnchartedDailyGroupItemInfo
{
	public ConfigDataCreateLifeLevelInfo config;

	public override GameFunctionType funcType => GameFunctionType.GameFunctionType_CreateLife;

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

	public void Init(ConfigDataCreateLifeLevelInfo _1)
	{
		config = _1;
	}
}
