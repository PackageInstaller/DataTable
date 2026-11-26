using System;
using System.Collections.Generic;

namespace Azur.Gameplay.PlayerModule;

[Serializable]
public class StarProbDetail
{
	public bool hidden;

	public string text;

	public List<ProbDetailObject> objects;
}
