using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_FurnituresIgnoreRaycastHide : AVG3DCommandBase
{
	public List<uint> furnitureIds = new List<uint>();

	public bool ignoreRaycastHide = true;

	public AVG3DCommand_FurnituresIgnoreRaycastHide()
	{
		type = CBIEFGFGEBK.FurnituresIgnoreRaycastHide;
	}
}
