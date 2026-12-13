using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterAchievementInfo
{
	[CompilerGenerated]
	private int _0024lCA;

	[CompilerGenerated]
	private bool _0024LCA;

	[CompilerGenerated]
	private bool _0024mCA;

	[CompilerGenerated]
	private int _0024MCA;

	[CompilerGenerated]
	private int _0024nCA;

	public int AchievementId
	{
		[CompilerGenerated]
		get
		{
			return _0024lCA;
		}
		[CompilerGenerated]
		set
		{
			_0024lCA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024LCA;
		}
		[CompilerGenerated]
		set
		{
			_0024LCA = value;
		}
	}

	public bool IsGetReward
	{
		[CompilerGenerated]
		get
		{
			return _0024mCA;
		}
		[CompilerGenerated]
		set
		{
			_0024mCA = value;
		}
	}

	public int Progress
	{
		[CompilerGenerated]
		get
		{
			return _0024MCA;
		}
		[CompilerGenerated]
		set
		{
			_0024MCA = value;
		}
	}

	public int ParentAchievementId
	{
		[CompilerGenerated]
		get
		{
			return _0024nCA;
		}
		[CompilerGenerated]
		set
		{
			_0024nCA = value;
		}
	}

	public CharacterAchievementInfo _0024Pgb()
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
