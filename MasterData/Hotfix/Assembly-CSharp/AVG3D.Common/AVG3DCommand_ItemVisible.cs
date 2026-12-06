using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ItemVisible : AVG3DCommandBase
{
	public List<uint> itemIds = new List<uint>();

	public bool visible;

	public AVG3DCommand_ItemVisible()
	{
		type = CBIEFGFGEBK.ItemVisible;
	}
}
