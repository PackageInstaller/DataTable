using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStargazingStepInfo
{
	[CompilerGenerated]
	private int _0024NCA;

	public int Level;

	public int StepId
	{
		[CompilerGenerated]
		get
		{
			return _0024NCA;
		}
		[CompilerGenerated]
		set
		{
			_0024NCA = value;
		}
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is CharacterStargazingStepInfo characterStargazingStepInfo))
		{
			return false;
		}
		if (StepId != characterStargazingStepInfo.StepId || Level != characterStargazingStepInfo.Level)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static CharacterStargazingStepInfo _0024rgb(int _1)
	{
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		return new CharacterStargazingStepInfo
		{
			StepId = _1,
			Level = configDataCharacterStargazingStepInfo.LevelNum
		};
	}

	public bool _0024Rgb()
	{
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(StepId);
		if (configDataCharacterStargazingStepInfo == null)
		{
			return false;
		}
		return Level >= configDataCharacterStargazingStepInfo.LevelNum;
	}
}
