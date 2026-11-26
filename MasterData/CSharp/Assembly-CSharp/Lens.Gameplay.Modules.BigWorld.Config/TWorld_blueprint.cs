using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Config.Base;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class TWorld_blueprint : ITable
{
	public int id { get; private set; }

	public string path { get; private set; }

	public LangString displayName { get; private set; }

	public Dictionary<string, MyFloat> param { get; private set; }

	public Dictionary<string, string> stringParam { get; private set; }

	public int collisionType { get; private set; }
}
