using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_BlackScreen : AVG3DCommandBase
{
	public float fadeInDuration;

	public float blackScreenDuration;

	public float fadeOutDuration;

	public AVG3DCommand_BlackScreen()
	{
		type = CBIEFGFGEBK.BlackScreen;
	}
}
