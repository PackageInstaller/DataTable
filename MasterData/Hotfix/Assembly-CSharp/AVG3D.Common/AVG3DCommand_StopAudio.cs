using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_StopAudio : AVG3DCommandWithDelayBase
{
	[NMGMFFGCAHB]
	public string groupName;

	[DLELPAOKBDO("音频名称")]
	public string audioName;

	[DLELPAOKBDO("淡出时间")]
	public float fadeOutTime;

	public AVG3DCommand_StopAudio()
	{
		type = CBIEFGFGEBK.StopAudio;
	}
}
