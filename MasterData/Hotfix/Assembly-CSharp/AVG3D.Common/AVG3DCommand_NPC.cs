using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_NPC : AVG3DCommandWithDelayBase
{
	public string npcName;

	public AnimationParam[] animationParams;

	public uint npcId;

	public AVG3DCommand_NPC()
	{
		type = CBIEFGFGEBK.NPC;
	}
}
