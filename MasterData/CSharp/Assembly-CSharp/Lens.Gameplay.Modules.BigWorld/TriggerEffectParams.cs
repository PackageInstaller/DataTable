using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class TriggerEffectParams
{
	public string className;

	public List<int> customParam = new List<int>();

	public List<string> customString = new List<string>();

	public List<MyFloat> customFloat = new List<MyFloat>();
}
