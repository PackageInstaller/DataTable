using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWorld_spawner : ITable
{
	public int id { get; private set; }

	public string name { get; private set; }

	public string note { get; private set; }

	public int type { get; private set; }

	public float scale { get; private set; }

	public int objectType { get; private set; }

	public int resourceId { get; private set; }

	public List<List<int>> spawnerReborn { get; private set; }

	public int weight { get; private set; }

	public int worldDifficultyObjLevel { get; private set; }

	public string bevTree { get; private set; }

	public Dictionary<string, string> bevTreeParam { get; private set; }

	public int defaultTrigger { get; private set; }

	public int worldObj { get; private set; }

	public int property { get; private set; }

	public int system { get; private set; }

	public int interactive { get; private set; }

	public int alignNavMesh { get; private set; }

	public int aiTree { get; private set; }

	public float disappearTime { get; private set; }

	public int blueprint { get; private set; }

	public List<int> interactOps { get; private set; }

	public List<List<string>> interactParams { get; private set; }

	public float objHeight { get; private set; }
}
