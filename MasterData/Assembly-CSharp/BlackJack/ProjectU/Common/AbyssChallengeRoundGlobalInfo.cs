using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbyssChallengeRoundGlobalInfo
{
	[CompilerGenerated]
	private int _0024mX;

	[CompilerGenerated]
	private bool _0024MX;

	[CompilerGenerated]
	private int _0024nX;

	[CompilerGenerated]
	private int _0024NX;

	[CompilerGenerated]
	private List<int> _0024oX;

	[CompilerGenerated]
	private Dictionary<int, int> _0024OX;

	[CompilerGenerated]
	private Dictionary<int, int> _0024pX;

	[CompilerGenerated]
	private int _0024PX;

	[CompilerGenerated]
	private int _0024qX;

	[CompilerGenerated]
	private List<AbyssChallengePosEffectInfo> _0024QX;

	[CompilerGenerated]
	private DateTime _0024rX;

	[CompilerGenerated]
	private DateTime _0024RX;

	[CompilerGenerated]
	private int _0024sX;

	public int Round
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

	public bool IsLoopReset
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

	public int FirstHalfConfId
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

	public int FirstBattlePoolId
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

	public List<int> FirstRandomEffectIds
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

	public Dictionary<int, int> AchievementRandomEffects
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

	public Dictionary<int, int> FirstHalfRandomEffects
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

	public int SecondHalfConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024PX;
		}
		[CompilerGenerated]
		set
		{
			_0024PX = value;
		}
	}

	public int SecondBattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024qX;
		}
		[CompilerGenerated]
		set
		{
			_0024qX = value;
		}
	}

	public List<AbyssChallengePosEffectInfo> SecondPosEffects
	{
		[CompilerGenerated]
		get
		{
			return _0024QX;
		}
		[CompilerGenerated]
		set
		{
			_0024QX = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024rX;
		}
		[CompilerGenerated]
		set
		{
			_0024rX = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024RX;
		}
		[CompilerGenerated]
		set
		{
			_0024RX = value;
		}
	}

	public int RankTypeP1
	{
		[CompilerGenerated]
		get
		{
			return _0024sX;
		}
		[CompilerGenerated]
		set
		{
			_0024sX = value;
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

	public AbyssChallengeRoundGlobalInfo _0024Ydb()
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

	public void _0024zdb(AbyssChallengeRoundGlobalInfo _1)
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
