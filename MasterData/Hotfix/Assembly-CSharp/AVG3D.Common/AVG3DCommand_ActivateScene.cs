using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ActivateScene : AVG3DCommandWithDelayBase
{
	[DLELPAOKBDO("场景名称")]
	public string sceneName;

	public AVG3DCommand_ActivateScene()
	{
		type = CBIEFGFGEBK.ActivateScene;
	}
}
