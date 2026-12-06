using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CharacterLookAt : AVG3DCommandWithDelayBase
{
	public string characterName;

	public string targetName;

	public float lookAtSpeed;

	public AVG3DCommand_CharacterLookAt()
	{
		type = CBIEFGFGEBK.CharacterLookAt;
	}
}
