using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_SoundEffect : AVG3DCommandWithDelayBase
{
	public string groupName = "Se";

	public string soundEffectName;

	public float fadeInDuration;

	public float volume;

	public bool loop;

	public AVG3DCommand_SoundEffect()
	{
		type = CBIEFGFGEBK.SoundEffect;
	}
}
