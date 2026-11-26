using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWorld_event : ITable
{
	public int id { get; private set; }

	public string desc { get; private set; }

	public int worldMapID { get; private set; }

	public int triggerType { get; private set; }

	public List<List<int>> conditionID { get; private set; }

	public int checkCD { get; private set; }

	public int refreshCD { get; private set; }

	public int probability { get; private set; }

	public int weight { get; private set; }

	public int stepCount { get; private set; }

	public int blueprintID { get; private set; }

	public List<int> dropID { get; private set; }

	public int overtime { get; private set; }

	public List<List<int>> resetGroupState { get; private set; }

	public List<List<int>> resetSingleState { get; private set; }

	public List<List<string>> checkPostion { get; private set; }

	public List<float> position { get; private set; }

	public List<List<int>> targetGroupId { get; private set; }

	public List<int> targetWorldMapId { get; private set; }
}
