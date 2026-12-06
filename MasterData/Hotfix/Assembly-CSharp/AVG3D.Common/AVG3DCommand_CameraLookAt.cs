using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CameraLookAt : AVG3DCommandBase
{
	[DLELPAOKBDO("模型名称")]
	public string modelName;

	[DLELPAOKBDO("节点名称")]
	public string nodeName;

	public AVG3DCommand_CameraLookAt()
	{
		type = CBIEFGFGEBK.CameraLookAt;
	}
}
