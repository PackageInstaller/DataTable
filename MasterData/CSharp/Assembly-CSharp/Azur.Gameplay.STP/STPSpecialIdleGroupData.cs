using System;
using System.Collections.Generic;

namespace Azur.Gameplay.STP;

[Serializable]
public class STPSpecialIdleGroupData
{
	public string idleName;

	public List<string> animationNames = new List<string>();
}
