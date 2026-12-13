using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenAchievementTypeInfo
{
	[CompilerGenerated]
	private SouShenAchieveType _0024cRA;

	[CompilerGenerated]
	private int _0024CRA;

	[CompilerGenerated]
	private bool _0024dRA;

	public SouShenAchieveType AchievementType
	{
		[CompilerGenerated]
		get
		{
			return _0024cRA;
		}
		[CompilerGenerated]
		set
		{
			_0024cRA = value;
		}
	}

	public int AchievementPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024CRA;
		}
		[CompilerGenerated]
		set
		{
			_0024CRA = value;
		}
	}

	public bool IsRewardGained
	{
		[CompilerGenerated]
		get
		{
			return _0024dRA;
		}
		[CompilerGenerated]
		set
		{
			_0024dRA = value;
		}
	}
}
