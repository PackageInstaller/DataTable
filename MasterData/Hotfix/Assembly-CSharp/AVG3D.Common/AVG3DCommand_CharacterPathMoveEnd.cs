using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CharacterPathMoveEnd : AVG3DCommandWithDelayBase
{
	public string characterName = "";

	public uint gunId;

	public AVG3DCommand_CharacterPathMoveEnd()
	{
		type = CBIEFGFGEBK.CharacterPathMoveEnd;
	}
}
