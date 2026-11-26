using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWorld_enemy_group : ITable
{
	public int id { get; private set; }

	public string name { get; private set; }

	public List<int> enemyList { get; private set; }

	public List<int> enemyAI { get; private set; }

	public int appearCondition { get; private set; }

	public int displayCount { get; private set; }

	public int fillDisplayType { get; private set; }

	public int settleType { get; private set; }

	public int noEscape { get; private set; }

	public int canRiding { get; private set; }

	public int battleRadius { get; private set; }

	public string battleStartTimeline { get; private set; }

	public string battleEndTimeline { get; private set; }

	public int timeLimit { get; private set; }

	public int battleFsmType { get; private set; }
}
