using System;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWorld_resource : ITable
{
	public int id { get; private set; }

	public string name { get; private set; }

	public string resPath { get; private set; }

	public int unitId { get; private set; }
}
