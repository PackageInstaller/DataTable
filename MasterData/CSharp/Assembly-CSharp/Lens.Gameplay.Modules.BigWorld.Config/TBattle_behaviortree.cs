using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TBattle_behaviortree
{
	public int id { get; private set; }

	public string behaviorTree { get; private set; }

	public string kiboBehaviorTree { get; private set; }

	public Dictionary<int, int> subTrees { get; private set; }

	public Dictionary<string, MyFloat> paramFloat { get; private set; }

	public Dictionary<string, string> paramStr { get; private set; }

	public Dictionary<string, int> paramInt { get; private set; }

	public Dictionary<string, bool> paramBool { get; private set; }
}
