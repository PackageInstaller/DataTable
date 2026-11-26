using System.Collections.Generic;

namespace Gameplay.Modules.BigWorld;

public class BattleDebugEntityData
{
	public int entityID;

	public BattleDebugTransformData transformData = new BattleDebugTransformData();

	public Dictionary<string, object> dataPropertyDic = new Dictionary<string, object>();

	public BattleDebugAnimatorData animatorData = new BattleDebugAnimatorData();
}
