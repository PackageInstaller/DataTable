using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TBattle
{
	public int id { get; private set; }

	public LangString name { get; private set; }

	public List<string> opening { get; private set; }

	public int canRiding { get; private set; }

	public int noEscape { get; private set; }

	public string battleFsm { get; private set; }
}
