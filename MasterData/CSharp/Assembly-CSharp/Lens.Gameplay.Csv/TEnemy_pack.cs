using System;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Csv;

[Serializable]
public class TEnemy_pack : ITable
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public int enemyId { get; private set; }

	public int levelPolicy { get; private set; }

	public int levelParameter { get; private set; }

	public int slotTag { get; private set; }
}
