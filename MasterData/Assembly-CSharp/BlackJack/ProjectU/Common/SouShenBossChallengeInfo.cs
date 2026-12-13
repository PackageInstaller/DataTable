using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBossChallengeInfo
{
	[CompilerGenerated]
	private bool _0024erA;

	[CompilerGenerated]
	private bool _0024ErA;

	[CompilerGenerated]
	private int _0024frA;

	[CompilerGenerated]
	private ConfigDataSouShenBossChallengeInfo _0024FrA;

	public int Id => BossChallengeInfoConf.ID;

	public List<int> UnlockConds => BossChallengeInfoConf.UnlockCondition;

	public List<int> DisplayConds => BossChallengeInfoConf.DisplayUnlockConds;

	public bool CanDisplay
	{
		[CompilerGenerated]
		get
		{
			return _0024erA;
		}
		[CompilerGenerated]
		set
		{
			_0024erA = value;
		}
	}

	public bool Unlocked
	{
		[CompilerGenerated]
		get
		{
			return _0024ErA;
		}
		[CompilerGenerated]
		set
		{
			_0024ErA = value;
		}
	}

	public int DamageMax
	{
		[CompilerGenerated]
		get
		{
			return _0024frA;
		}
		[CompilerGenerated]
		set
		{
			_0024frA = value;
		}
	}

	public ConfigDataSouShenBossChallengeInfo BossChallengeInfoConf
	{
		[CompilerGenerated]
		get
		{
			return _0024FrA;
		}
		[CompilerGenerated]
		set
		{
			_0024FrA = value;
		}
	}

	public SouShenBossChallengeInfo(int _1, bool _1 = false, int _1 = 0)
	{
		BossChallengeInfoConf = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(_1);
		Unlocked = _1;
		DamageMax = _1;
	}

	public bool _0024qLb(int _1)
	{
		if (BossChallengeInfoConf.UnlockCondition.Count == 0)
		{
			return false;
		}
		return BossChallengeInfoConf.UnlockCondition.Contains(_1);
	}
}
