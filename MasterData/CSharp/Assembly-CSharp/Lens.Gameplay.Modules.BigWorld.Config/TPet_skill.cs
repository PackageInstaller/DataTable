using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TPet_skill
{
	public int id { get; private set; }

	public int petId { get; private set; }

	public LangString name { get; private set; }

	public int petLevel { get; private set; }

	public int skillLevel { get; private set; }
}
