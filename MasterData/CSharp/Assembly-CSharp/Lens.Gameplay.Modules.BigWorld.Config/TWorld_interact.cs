using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWorld_interact : ITable
{
	public int id { get; private set; }

	public string desc { get; private set; }

	public string icon { get; private set; }

	public float enterInteractRange { get; private set; }

	public float leaveInteractRange { get; private set; }

	public List<List<int>> enterInteractCond { get; private set; }

	public List<List<string>> enterInteractAction { get; private set; }

	public List<List<int>> leaveInteractCond { get; private set; }

	public List<List<string>> leaveInteractAction { get; private set; }

	public string interactSE { get; private set; }
}
