using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharacterAchievementInfo
{
	[CompilerGenerated]
	private int _0024oCA;

	[CompilerGenerated]
	private bool _0024OCA;

	[CompilerGenerated]
	private bool _0024pCA;

	[CompilerGenerated]
	private int _0024PCA;

	[CompilerGenerated]
	private int _0024qCA;

	public int AchievementId
	{
		[CompilerGenerated]
		get
		{
			return _0024oCA;
		}
		[CompilerGenerated]
		set
		{
			_0024oCA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024OCA;
		}
		[CompilerGenerated]
		set
		{
			_0024OCA = value;
		}
	}

	public bool IsGetReward
	{
		[CompilerGenerated]
		get
		{
			return _0024pCA;
		}
		[CompilerGenerated]
		set
		{
			_0024pCA = value;
		}
	}

	public int Progress
	{
		[CompilerGenerated]
		get
		{
			return _0024PCA;
		}
		[CompilerGenerated]
		set
		{
			_0024PCA = value;
		}
	}

	public int ParentAchievementId
	{
		[CompilerGenerated]
		get
		{
			return _0024qCA;
		}
		[CompilerGenerated]
		set
		{
			_0024qCA = value;
		}
	}

	public CharacterAchievementInfo _0024sgb()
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
