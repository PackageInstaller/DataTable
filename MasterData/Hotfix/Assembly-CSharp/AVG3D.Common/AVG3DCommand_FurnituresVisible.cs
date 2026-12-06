using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_FurnituresVisible : AVG3DCommandWithDelayBase
{
	public List<uint> furnitureIds = new List<uint>();

	public bool visible;

	public AVG3DCommand_FurnituresVisible()
	{
		type = CBIEFGFGEBK.FurnituresVisible;
	}
}
