using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TBattle_behaviortree_message
{
	public int id { get; private set; }

	public LangString message { get; private set; }
}
