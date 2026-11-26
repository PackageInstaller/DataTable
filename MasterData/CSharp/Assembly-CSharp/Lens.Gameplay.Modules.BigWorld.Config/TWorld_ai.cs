using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWorld_ai : ITable
{
	public int id { get; private set; }

	public string des { get; private set; }

	public string path { get; private set; }

	public Dictionary<int, int> subTrees { get; private set; }

	public Dictionary<string, MyFloat> paramFloat { get; private set; }

	public Dictionary<string, string> paramStr { get; private set; }

	public Dictionary<string, int> paramInt { get; private set; }

	public Dictionary<string, bool> paramBool { get; private set; }
}
