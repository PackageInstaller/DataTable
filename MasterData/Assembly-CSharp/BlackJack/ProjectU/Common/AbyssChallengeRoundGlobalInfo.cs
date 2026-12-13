using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbyssChallengeRoundGlobalInfo
{
	[CompilerGenerated]
	private int _0024jX;

	[CompilerGenerated]
	private bool _0024JX;

	[CompilerGenerated]
	private int _0024kX;

	[CompilerGenerated]
	private int _0024KX;

	[CompilerGenerated]
	private List<int> _0024lX;

	[CompilerGenerated]
	private Dictionary<int, int> _0024LX;

	[CompilerGenerated]
	private Dictionary<int, int> _0024mX;

	[CompilerGenerated]
	private int _0024MX;

	[CompilerGenerated]
	private int _0024nX;

	[CompilerGenerated]
	private List<AbyssChallengePosEffectInfo> _0024NX;

	[CompilerGenerated]
	private DateTime _0024oX;

	[CompilerGenerated]
	private DateTime _0024OX;

	[CompilerGenerated]
	private int _0024pX;

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024jX;
		}
		[CompilerGenerated]
		set
		{
			_0024jX = value;
		}
	}

	public bool IsLoopReset
	{
		[CompilerGenerated]
		get
		{
			return _0024JX;
		}
		[CompilerGenerated]
		set
		{
			_0024JX = value;
		}
	}

	public int FirstHalfConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024kX;
		}
		[CompilerGenerated]
		set
		{
			_0024kX = value;
		}
	}

	public int FirstBattlePoolId
	{
		[CompilerGenerated]
		get
		{
			return _0024KX;
		}
		[CompilerGenerated]
		set
		{
			_0024KX = value;
		}
	}

	public List<int> FirstRandomEffectIds
	{
		[CompilerGenerated]
		get
		{
			return _0024lX;
		}
		[CompilerGenerated]
		set
		{
			_0024lX = value;
		}
	}

	public Dictionary<int, int> AchievementRandomEffects
	{
		[CompilerGenerated]
		get
		{
			return _0024LX;
		}
		[CompilerGenerated]
		set
		{
			_0024LX = value;
		}
	}

	public Dictionary<int, int> FirstHalfRandomEffects
	{
		[CompilerGenerated]
		get
		{
			return _0024mX;
		}
		[CompilerGenerated]
		set
		{
			_0024mX = value;
		}
	}

	public int SecondHalfConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024MX;
		}
		[CompilerGenerated]
		set
		{
			_0024MX = value;
		}
	}

	public int SecondBattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024nX;
		}
		[CompilerGenerated]
		set
		{
			_0024nX = value;
		}
	}

	public List<AbyssChallengePosEffectInfo> SecondPosEffects
	{
		[CompilerGenerated]
		get
		{
			return _0024NX;
		}
		[CompilerGenerated]
		set
		{
			_0024NX = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024oX;
		}
		[CompilerGenerated]
		set
		{
			_0024oX = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OX;
		}
		[CompilerGenerated]
		set
		{
			_0024OX = value;
		}
	}

	public int RankTypeP1
	{
		[CompilerGenerated]
		get
		{
			return _0024pX;
		}
		[CompilerGenerated]
		set
		{
			_0024pX = value;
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

	public AbyssChallengeRoundGlobalInfo _0024xdb()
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

	public void _0024Xdb(AbyssChallengeRoundGlobalInfo _1)
	{
		Round = _1.Round;
		IsLoopReset = _1.IsLoopReset;
		FirstHalfConfId = _1.FirstHalfConfId;
		FirstBattlePoolId = _1.FirstBattlePoolId;
		SecondHalfConfId = _1.SecondHalfConfId;
		SecondBattleSceneId = _1.SecondBattleSceneId;
		StartTime = _1.StartTime;
		EndTime = _1.EndTime;
		RankTypeP1 = _1.RankTypeP1;
		FirstRandomEffectIds.AddRange(_1.FirstRandomEffectIds);
		foreach (KeyValuePair<int, int> achievementRandomEffect in _1.AchievementRandomEffects)
		{
			AchievementRandomEffects.set_Item(achievementRandomEffect.Key, achievementRandomEffect.Value);
		}
		foreach (KeyValuePair<int, int> firstHalfRandomEffect in _1.FirstHalfRandomEffects)
		{
			FirstHalfRandomEffects.set_Item(firstHalfRandomEffect.Key, firstHalfRandomEffect.Value);
		}
		foreach (AbyssChallengePosEffectInfo secondPosEffect in _1.SecondPosEffects)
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
