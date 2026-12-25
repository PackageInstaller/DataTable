using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterAchievementInfo
{
	[CompilerGenerated]
	private int _0024gdA;

	[CompilerGenerated]
	private bool _0024GdA;

	[CompilerGenerated]
	private bool _0024hdA;

	[CompilerGenerated]
	private int _0024HdA;

	[CompilerGenerated]
	private int _0024idA;

	public int AchievementId
	{
		[CompilerGenerated]
		get
		{
			return _0024gdA;
		}
		[CompilerGenerated]
		set
		{
			_0024gdA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024GdA;
		}
		[CompilerGenerated]
		set
		{
			_0024GdA = value;
		}
	}

	public bool IsGetReward
	{
		[CompilerGenerated]
		get
		{
			return _0024hdA;
		}
		[CompilerGenerated]
		set
		{
			_0024hdA = value;
		}
	}

	public int Progress
	{
		[CompilerGenerated]
		get
		{
			return _0024HdA;
		}
		[CompilerGenerated]
		set
		{
			_0024HdA = value;
		}
	}

	public int ParentAchievementId
	{
		[CompilerGenerated]
		get
		{
			return _0024idA;
		}
		[CompilerGenerated]
		set
		{
			_0024idA = value;
		}
	}

	public CharacterAchievementInfo _0024yGb()
	{
		return new CharacterAchievementInfo
		{
			AchievementId = AchievementId,
			IsCompleted = IsCompleted,
			IsGetReward = IsGetReward,
			Progress = Progress,
			ParentAchievementId = ParentAchievementId
		};
	}
}
