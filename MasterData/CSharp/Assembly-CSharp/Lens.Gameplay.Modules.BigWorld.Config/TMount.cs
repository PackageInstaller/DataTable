using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TMount
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public List<int> moveType { get; private set; }

	public LangString moveDesc { get; private set; }

	public LangString desc { get; private set; }

	public int rarity { get; private set; }

	public string controlConfig { get; private set; }

	public List<string> icon { get; private set; }

	public float move_speed { get; private set; }

	public float fast_move_speed { get; private set; }

	public float acceleration { get; private set; }

	public float deceleration { get; private set; }

	public float max_fly_distance { get; private set; }

	public float landing_distance { get; private set; }

	public int collisionType { get; private set; }

	public List<float> sprint_cd { get; private set; }
}
