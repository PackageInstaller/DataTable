using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_BlackScreenProgress : AVG3DCommandBase
{
	[DLELPAOKBDO("loading动画类型")]
	public GJKELFNADJN.BFIKAEIDBMH loadingAnimType;

	[DLELPAOKBDO("进度总时长")]
	public float totalDuration;

	public AVG3DCommand_BlackScreenProgress()
	{
		type = CBIEFGFGEBK.BlackScreenProgress;
	}
}
