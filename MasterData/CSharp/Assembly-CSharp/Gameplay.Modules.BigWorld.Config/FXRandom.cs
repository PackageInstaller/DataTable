using System;
using System.Collections.Generic;

namespace Gameplay.Modules.BigWorld.Config;

[Serializable]
public class FXRandom
{
	public int ID;

	public List<FXRandomProperty> FXRandomProperties = new List<FXRandomProperty>();
}
