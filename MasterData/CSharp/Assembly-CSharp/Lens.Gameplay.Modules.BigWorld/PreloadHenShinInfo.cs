using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PreloadHenShinInfo
{
	public int enemyId = -1;

	public List<string> stateNames = new List<string>();

	public PreloadHenShinInfo Clone()
	{
		return new PreloadHenShinInfo
		{
			enemyId = enemyId,
			stateNames = new List<string>(stateNames)
		};
	}
}
