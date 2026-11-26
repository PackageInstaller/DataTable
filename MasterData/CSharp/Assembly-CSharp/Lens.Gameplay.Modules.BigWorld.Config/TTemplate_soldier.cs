using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TTemplate_soldier
{
	public int id { get; private set; }

	public int rank { get; private set; }

	public int level { get; private set; }

	public int baseAttribute { get; private set; }
}
