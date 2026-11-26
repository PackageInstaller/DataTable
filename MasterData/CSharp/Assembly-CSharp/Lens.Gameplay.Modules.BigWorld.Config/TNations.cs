using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TNations
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public long icon { get; private set; }
}
