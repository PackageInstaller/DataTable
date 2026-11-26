using System.Collections.Generic;

namespace Gameplay.Modules.BigWorld;

public class BattleDebugAnimatorData
{
	public Dictionary<string, object> animatorPropertyDic = new Dictionary<string, object>();

	public Dictionary<string, TransformData> transformDataDict = new Dictionary<string, TransformData>();
}
