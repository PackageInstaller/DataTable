using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterStargazingStepInfo
{
	[CompilerGenerated]
	private int _0024FdA;

	public int Level;

	public int StepId
	{
		[CompilerGenerated]
		get
		{
			return _0024FdA;
		}
		[CompilerGenerated]
		set
		{
			_0024FdA = value;
		}
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is CharacterStargazingStepInfo characterStargazingStepInfo))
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

	public static CharacterStargazingStepInfo _0024xGb(int p1)
	{
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p1);
		return new CharacterStargazingStepInfo
		{
			StepId = p1,
			Level = configDataCharacterStargazingStepInfo.LevelNum
		};
	}

	public bool _0024XGb()
	{
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(StepId);
		if (configDataCharacterStargazingStepInfo == null)
		{
			return false;
		}
		return Level >= configDataCharacterStargazingStepInfo.LevelNum;
	}
}
