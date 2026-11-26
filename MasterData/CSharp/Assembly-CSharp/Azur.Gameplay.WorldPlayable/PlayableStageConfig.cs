using System;

namespace Azur.Gameplay.WorldPlayable;

[Serializable]
public class PlayableStageConfig
{
	public int id;

	public string name;

	public string comment;

	public int stageType;

	public float maxDuration;

	public float minDuration;

	public bool enableBlackMask;

	public float blackMaskFadeTime;

	public EBuiltinStageType builtinStageType
	{
		get
		{
			return (EBuiltinStageType)stageType;
		}
		set
		{
			stageType = (int)value;
		}
	}
}
