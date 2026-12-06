using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ChangeAudioVolume : AVG3DCommandWithDelayBase
{
	[NMGMFFGCAHB]
	public string groupName;

	[DLELPAOKBDO("音频名称")]
	public string audioName;

	[DLELPAOKBDO("变化时间")]
	public float fadeTime = 2f;

	[DLELPAOKBDO("音量")]
	public float volume = 1f;

	public AVG3DCommand_ChangeAudioVolume()
	{
		type = CBIEFGFGEBK.ChangeAudioVolume;
	}
}
