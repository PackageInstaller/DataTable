using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CharacterOff : AVG3DCommandWithDelayBase
{
	public string characterName;

	public AVG3DCommand_CharacterOff()
	{
		type = CBIEFGFGEBK.CharacterOff;
	}
}
