using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenAchievementTypeInfo
{
	[CompilerGenerated]
	private SouShenAchieveType _0024MsA;

	[CompilerGenerated]
	private int _0024nsA;

	[CompilerGenerated]
	private bool _0024NsA;

	public SouShenAchieveType AchievementType
	{
		[CompilerGenerated]
		get
		{
			return _0024MsA;
		}
		[CompilerGenerated]
		set
		{
			_0024MsA = value;
		}
	}

	public int AchievementPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024nsA;
		}
		[CompilerGenerated]
		set
		{
			_0024nsA = value;
		}
	}

	public bool IsRewardGained
	{
		[CompilerGenerated]
		get
		{
			return _0024NsA;
		}
		[CompilerGenerated]
		set
		{
			_0024NsA = value;
		}
	}
}
