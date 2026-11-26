using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TFormation_arrangement
{
	public int id { get; private set; }

	public int formationType { get; private set; }

	public Dictionary<string, int> formationParam { get; private set; }
}
