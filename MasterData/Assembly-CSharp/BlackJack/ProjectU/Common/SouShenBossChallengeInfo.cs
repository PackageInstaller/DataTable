using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBossChallengeInfo
{
	[CompilerGenerated]
	private bool _0024HsA;

	[CompilerGenerated]
	private bool _0024isA;

	[CompilerGenerated]
	private int _0024IsA;

	[CompilerGenerated]
	private ConfigDataSouShenBossChallengeInfo _0024jsA;

	public int Id => BossChallengeInfoConf.ID;

	public List<int> UnlockConds => BossChallengeInfoConf.UnlockCondition;

	public List<int> DisplayConds => BossChallengeInfoConf.DisplayUnlockConds;

	public bool CanDisplay
	{
		[CompilerGenerated]
		get
		{
			return _0024HsA;
		}
		[CompilerGenerated]
		set
		{
			_0024HsA = value;
		}
	}

	public bool Unlocked
	{
		[CompilerGenerated]
		get
		{
			return _0024isA;
		}
		[CompilerGenerated]
		set
		{
			_0024isA = value;
		}
	}

	public int DamageMax
	{
		[CompilerGenerated]
		get
		{
			return _0024IsA;
		}
		[CompilerGenerated]
		set
		{
			_0024IsA = value;
		}
	}

	public ConfigDataSouShenBossChallengeInfo BossChallengeInfoConf
	{
		[CompilerGenerated]
		get
		{
			return _0024jsA;
		}
		[CompilerGenerated]
		set
		{
			_0024jsA = value;
		}
	}

	public SouShenBossChallengeInfo(int p1, bool p2 = false, int p3 = 0)
	{
		BossChallengeInfoConf = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(p1);
		Unlocked = p2;
		DamageMax = p3;
	}

	public bool _0024Zmb(int p1)
	{
		if (BossChallengeInfoConf.UnlockCondition.Count == 0)
		{
			return false;
		}
		return BossChallengeInfoConf.UnlockCondition.Contains(p1);
	}
}
