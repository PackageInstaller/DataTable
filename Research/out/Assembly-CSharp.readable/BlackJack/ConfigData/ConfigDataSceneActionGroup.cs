using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class ConfigDataSceneActionGroup
{
	public ConfigDataBattleSceneActionGroup ConfigSceneActionGroup;

	public List<ConfigDataBattleSceneActionInfo> TriggerSceneActionList = new List<ConfigDataBattleSceneActionInfo>();

	public int Weight;
}
