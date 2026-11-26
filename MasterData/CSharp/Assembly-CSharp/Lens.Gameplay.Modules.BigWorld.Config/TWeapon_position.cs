using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWeapon_position
{
	public int id { get; private set; }

	public Dictionary<int, int> stateParameter { get; private set; }

	public Dictionary<int, int> stateParameterWorld { get; private set; }

	public Dictionary<string, int> stateParameterBattle { get; private set; }

	public List<string> slot { get; private set; }

	public List<List<float>> slot_pos { get; private set; }

	public List<List<float>> slot_rotate { get; private set; }

	public List<string> slot_follow { get; private set; }

	public float scale { get; private set; }
}
