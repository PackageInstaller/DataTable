using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CameraNoise : AVG3DCommandBase
{
	[DLELPAOKBDO("相机名称")]
	public string cameraNodeName;

	[DLELPAOKBDO("支点偏移 X")]
	public float pivotOffsetX;

	[DLELPAOKBDO("支点偏移 Y")]
	public float pivotOffsetY;

	[DLELPAOKBDO("支点偏移 Z")]
	public float pivotOffsetZ;

	[DLELPAOKBDO("频率增益")]
	public float frequencyGain = 1f;

	[DLELPAOKBDO("振幅增益")]
	public float amplitudeGain = 1f;

	public AVG3DCommand_CameraNoise()
	{
		type = CBIEFGFGEBK.CameraNoise;
	}
}
