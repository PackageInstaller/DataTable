using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_Camera : AVG3DCommandWithDelayBase
{
	public string cameraNodeName;

	public bool enableCameraPostProcessing;

	public string trackNodeName;

	public uint trackSpeed;

	public OAMNCHAEOIJ interpolationType;

	public float interpolationDuration;

	public bool useRelativeOffset;

	public AVG3DCommand_Camera()
	{
		type = CBIEFGFGEBK.Camera;
	}
}
