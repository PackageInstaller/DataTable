using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ReplaceSceneObject : AVG3DCommandWithDelayBase
{
	[DLELPAOKBDO("源物件名")]
	public string SourceItemName;

	[DLELPAOKBDO("目标物件名")]
	public string TargetItemName;

	public AVG3DCommand_ReplaceSceneObject()
	{
		type = CBIEFGFGEBK.ReplaceSceneObject;
	}
}
