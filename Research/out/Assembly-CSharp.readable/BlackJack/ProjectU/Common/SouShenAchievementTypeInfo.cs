using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenAchievementTypeInfo
{
	[CompilerGenerated]
	private SouShenAchieveType _0024FSA;

	[CompilerGenerated]
	private int _0024gSA;

	[CompilerGenerated]
	private bool _0024GSA;

	public SouShenAchieveType AchievementType
	{
		[CompilerGenerated]
		get
		{
			return _0024FSA;
		}
		[CompilerGenerated]
		set
		{
			_0024FSA = value;
		}
	}

	public int AchievementPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024gSA;
		}
		[CompilerGenerated]
		set
		{
			_0024gSA = value;
		}
	}

	public bool IsRewardGained
	{
		[CompilerGenerated]
		get
		{
			return _0024GSA;
		}
		[CompilerGenerated]
		set
		{
			_0024GSA = value;
		}
	}
}
