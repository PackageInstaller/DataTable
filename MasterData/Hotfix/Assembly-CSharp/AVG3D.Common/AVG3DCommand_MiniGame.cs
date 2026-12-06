using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_MiniGame : AVG3DCommandBase
{
	public AVG3DCommand_MiniGame()
	{
		type = CBIEFGFGEBK.MiniGame;
	}
}
