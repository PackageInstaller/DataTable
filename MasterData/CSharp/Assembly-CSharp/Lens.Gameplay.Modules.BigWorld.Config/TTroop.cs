using System;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TTroop
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public int rank { get; private set; }

	public int nation { get; private set; }

	public int soldierId { get; private set; }

	public int cost { get; private set; }

	public int unitNum { get; private set; }

	public int preId { get; private set; }

	public int gold { get; private set; }

	public int position { get; private set; }

	public int positionPriority { get; private set; }
}
