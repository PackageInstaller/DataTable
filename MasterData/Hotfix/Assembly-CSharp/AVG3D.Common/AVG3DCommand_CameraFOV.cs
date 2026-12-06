using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CameraFOV : AVG3DCommandBase
{
	[DLELPAOKBDO("视野角度")]
	public float fov;

	public AVG3DCommand_CameraFOV()
	{
		type = CBIEFGFGEBK.CameraFOV;
	}
}
