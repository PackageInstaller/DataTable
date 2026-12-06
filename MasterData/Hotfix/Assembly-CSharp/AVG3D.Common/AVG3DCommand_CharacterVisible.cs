using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CharacterVisible : AVG3DCommandWithDelayBase
{
	public List<string> characterNames = new List<string>();

	public bool visible;

	public AVG3DCommand_CharacterVisible()
	{
		type = CBIEFGFGEBK.CharacterVisible;
	}
}
