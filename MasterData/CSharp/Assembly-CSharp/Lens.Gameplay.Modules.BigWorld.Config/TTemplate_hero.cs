using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TTemplate_hero
{
	public int id { get; private set; }

	public int ascension { get; private set; }

	public int star { get; private set; }

	public int level { get; private set; }

	public int baseAttribute { get; private set; }
}
