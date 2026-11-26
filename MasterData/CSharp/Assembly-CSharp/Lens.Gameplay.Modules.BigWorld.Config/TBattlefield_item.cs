using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TBattlefield_item
{
	public int id { get; private set; }

	public string path { get; private set; }

	public LangString displayName { get; private set; }

	public Dictionary<string, MyFloat> param { get; private set; }

	public Dictionary<string, string> stringParam { get; private set; }

	public Dictionary<int, int> skillList { get; private set; }

	public List<string> skillBytesPath { get; private set; }

	public Dictionary<string, string> modelParam { get; private set; }

	public Dictionary<string, string> FxParam { get; private set; }

	public bool lockCheck { get; private set; }

	public bool aiLockCheck { get; private set; }

	public bool risingDamageText { get; private set; }

	public bool independenceRisingDamageText { get; private set; }

	public bool barrier { get; private set; }

	public bool CanBeAttacked { get; private set; }

	public int collisionType { get; private set; }

	public int element { get; private set; }
}
