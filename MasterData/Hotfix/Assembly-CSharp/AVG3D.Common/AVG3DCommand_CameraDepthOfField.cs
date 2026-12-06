using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CameraDepthOfField : AVG3DCommandBase
{
	[DLELPAOKBDO("对焦距离")]
	public float focusDistance;

	[DLELPAOKBDO("焦距")]
	public float focalLength;

	[DLELPAOKBDO("光圈")]
	public float aperture;

	public AVG3DCommand_CameraDepthOfField()
	{
		type = CBIEFGFGEBK.CameraDepthOfField;
	}
}
