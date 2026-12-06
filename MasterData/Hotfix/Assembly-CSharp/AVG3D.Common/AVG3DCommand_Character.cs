using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_Character : AVG3DCommandWithDelayBase
{
	public string characterName;

	public AnimationParam[] animationParams;

	public DAKFKHMHMGB[] expressionParams;

	public string movePathNodeName;

	public uint trackSpeed;

	public uint gunId;

	public AVG3DCommand_Character()
	{
		type = CBIEFGFGEBK.Character;
	}
}
