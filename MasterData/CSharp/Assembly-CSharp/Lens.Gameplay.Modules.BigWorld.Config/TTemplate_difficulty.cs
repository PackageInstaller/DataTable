using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TTemplate_difficulty
{
	public int id { get; private set; }

	public int difficulty { get; private set; }

	public int type { get; private set; }

	public int level { get; private set; }

	public int baseAttribute { get; private set; }
}
