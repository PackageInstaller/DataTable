using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbyssChallengeRoundGlobalInfo
{
	[CompilerGenerated]
	private int _0024Cy;

	[CompilerGenerated]
	private bool _0024dy;

	[CompilerGenerated]
	private int _0024Dy;

	[CompilerGenerated]
	private int _0024ey;

	[CompilerGenerated]
	private List<int> _0024Ey;

	[CompilerGenerated]
	private Dictionary<int, int> _0024fy;

	[CompilerGenerated]
	private Dictionary<int, int> _0024Fy;

	[CompilerGenerated]
	private int _0024gy;

	[CompilerGenerated]
	private int _0024Gy;

	[CompilerGenerated]
	private List<AbyssChallengePosEffectInfo> _0024hy;

	[CompilerGenerated]
	private DateTime _0024Hy;

	[CompilerGenerated]
	private DateTime _0024iy;

	[CompilerGenerated]
	private int _0024Iy;

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024Cy;
		}
		[CompilerGenerated]
		set
		{
			_0024Cy = value;
		}
	}

	public bool IsLoopReset
	{
		[CompilerGenerated]
		get
		{
			return _0024dy;
		}
		[CompilerGenerated]
		set
		{
			_0024dy = value;
		}
	}

	public int FirstHalfConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024Dy;
		}
		[CompilerGenerated]
		set
		{
			_0024Dy = value;
		}
	}

	public int FirstBattlePoolId
	{
		[CompilerGenerated]
		get
		{
			return _0024ey;
		}
		[CompilerGenerated]
		set
		{
			_0024ey = value;
		}
	}

	public List<int> FirstRandomEffectIds
	{
		[CompilerGenerated]
		get
		{
			return _0024Ey;
		}
		[CompilerGenerated]
		set
		{
			_0024Ey = value;
		}
	}

	public Dictionary<int, int> AchievementRandomEffects
	{
		[CompilerGenerated]
		get
		{
			return _0024fy;
		}
		[CompilerGenerated]
		set
		{
			_0024fy = value;
		}
	}

	public Dictionary<int, int> FirstHalfRandomEffects
	{
		[CompilerGenerated]
		get
		{
			return _0024Fy;
		}
		[CompilerGenerated]
		set
		{
			_0024Fy = value;
		}
	}

	public int SecondHalfConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024gy;
		}
		[CompilerGenerated]
		set
		{
			_0024gy = value;
		}
	}

	public int SecondBattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024Gy;
		}
		[CompilerGenerated]
		set
		{
			_0024Gy = value;
		}
	}

	public List<AbyssChallengePosEffectInfo> SecondPosEffects
	{
		[CompilerGenerated]
		get
		{
			return _0024hy;
		}
		[CompilerGenerated]
		set
		{
			_0024hy = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024Hy;
		}
		[CompilerGenerated]
		set
		{
			_0024Hy = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024iy;
		}
		[CompilerGenerated]
		set
		{
			_0024iy = value;
		}
	}

	public int RankTypeP1
	{
		[CompilerGenerated]
		get
		{
			return _0024Iy;
		}
		[CompilerGenerated]
		set
		{
			_0024Iy = value;
		}
	}

	public AbyssChallengeRoundGlobalInfo()
	{
		FirstRandomEffectIds = new List<int>();
		AchievementRandomEffects = new Dictionary<int, int>();
		FirstHalfRandomEffects = new Dictionary<int, int>();
		SecondPosEffects = new List<AbyssChallengePosEffectInfo>();
		StartTime = DateTime.MinValue;
		EndTime = DateTime.MinValue;
	}

	public AbyssChallengeRoundGlobalInfo _0024eeb()
	{
		AbyssChallengeRoundGlobalInfo abyssChallengeRoundGlobalInfo = new AbyssChallengeRoundGlobalInfo
		{
			Round = Round,
			IsLoopReset = IsLoopReset,
			FirstHalfConfId = FirstHalfConfId,
			FirstBattlePoolId = FirstBattlePoolId,
			SecondHalfConfId = SecondHalfConfId,
			SecondBattleSceneId = SecondBattleSceneId,
			StartTime = StartTime,
			EndTime = EndTime,
			RankTypeP1 = RankTypeP1
		};
		abyssChallengeRoundGlobalInfo.FirstRandomEffectIds.AddRange(FirstRandomEffectIds);
		foreach (KeyValuePair<int, int> achievementRandomEffect in AchievementRandomEffects)
		{
			abyssChallengeRoundGlobalInfo.AchievementRandomEffects.set_Item(achievementRandomEffect.Key, achievementRandomEffect.Value);
		}
		foreach (KeyValuePair<int, int> firstHalfRandomEffect in FirstHalfRandomEffects)
		{
			abyssChallengeRoundGlobalInfo.FirstHalfRandomEffects.set_Item(firstHalfRandomEffect.Key, firstHalfRandomEffect.Value);
		}
		foreach (AbyssChallengePosEffectInfo secondPosEffect in SecondPosEffects)
		{
			AbyssChallengePosEffectInfo item = new AbyssChallengePosEffectInfo
			{
				Sign = secondPosEffect.Sign,
				Career = secondPosEffect.Career
			};
			abyssChallengeRoundGlobalInfo.SecondPosEffects.Add(item);
		}
		return abyssChallengeRoundGlobalInfo;
	}

	public void _0024Eeb(AbyssChallengeRoundGlobalInfo p1)
	{
		Round = p1.Round;
		IsLoopReset = p1.IsLoopReset;
		FirstHalfConfId = p1.FirstHalfConfId;
		FirstBattlePoolId = p1.FirstBattlePoolId;
		SecondHalfConfId = p1.SecondHalfConfId;
		SecondBattleSceneId = p1.SecondBattleSceneId;
		StartTime = p1.StartTime;
		EndTime = p1.EndTime;
		RankTypeP1 = p1.RankTypeP1;
		FirstRandomEffectIds.AddRange(p1.FirstRandomEffectIds);
		foreach (KeyValuePair<int, int> achievementRandomEffect in p1.AchievementRandomEffects)
		{
			AchievementRandomEffects.set_Item(achievementRandomEffect.Key, achievementRandomEffect.Value);
		}
		foreach (KeyValuePair<int, int> firstHalfRandomEffect in p1.FirstHalfRandomEffects)
		{
			FirstHalfRandomEffects.set_Item(firstHalfRandomEffect.Key, firstHalfRandomEffect.Value);
		}
		foreach (AbyssChallengePosEffectInfo secondPosEffect in p1.SecondPosEffects)
		{
			AbyssChallengePosEffectInfo item = new AbyssChallengePosEffectInfo
			{
				Sign = secondPosEffect.Sign,
				Career = secondPosEffect.Career
			};
			SecondPosEffects.Add(item);
		}
	}
}
