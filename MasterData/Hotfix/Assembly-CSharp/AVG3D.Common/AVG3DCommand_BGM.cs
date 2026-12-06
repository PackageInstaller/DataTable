using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_BGM : AVG3DCommandWithDelayBase
{
	public string bgmName;

	public float fadeInDuration;

	public float volume;

	public AVG3DCommand_BGM()
	{
		type = CBIEFGFGEBK.BGM;
	}
}
