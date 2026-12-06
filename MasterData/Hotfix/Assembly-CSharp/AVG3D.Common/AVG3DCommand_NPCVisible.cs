using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_NPCVisible : AVG3DCommandWithDelayBase
{
	public List<string> npcNames = new List<string>();

	public bool visible;

	public AVG3DCommand_NPCVisible()
	{
		type = CBIEFGFGEBK.NPCVisible;
	}
}
