using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBossChallengeInfo
{
	[CompilerGenerated]
	private bool _0024ORA;

	[CompilerGenerated]
	private bool _0024pRA;

	[CompilerGenerated]
	private int _0024PRA;

	[CompilerGenerated]
	private ConfigDataSouShenBossChallengeInfo _0024qRA;

	public int Id => BossChallengeInfoConf.ID;

	public List<int> UnlockConds => BossChallengeInfoConf.UnlockCondition;

	public List<int> DisplayConds => BossChallengeInfoConf.DisplayUnlockConds;

	public bool CanDisplay
	{
		[CompilerGenerated]
		get
		{
			return _0024ORA;
		}
		[CompilerGenerated]
		set
		{
			_0024ORA = value;
		}
	}

	public bool Unlocked
	{
		[CompilerGenerated]
		get
		{
			return _0024pRA;
		}
		[CompilerGenerated]
		set
		{
			_0024pRA = value;
		}
	}

	public int DamageMax
	{
		[CompilerGenerated]
		get
		{
			return _0024PRA;
		}
		[CompilerGenerated]
		set
		{
			_0024PRA = value;
		}
	}

	public ConfigDataSouShenBossChallengeInfo BossChallengeInfoConf
	{
		[CompilerGenerated]
		get
		{
			return _0024qRA;
		}
		[CompilerGenerated]
		set
		{
			_0024qRA = value;
		}
	}

	public SouShenBossChallengeInfo(int _1, bool _1 = false, int _1 = 0)
	{
		BossChallengeInfoConf = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(_1);
		Unlocked = _1;
		DamageMax = _1;
	}

	public bool _0024TLb(int _1)
	{
		if (BossChallengeInfoConf.UnlockCondition.Count == 0)
		{
			return false;
		}
		return BossChallengeInfoConf.UnlockCondition.Contains(_1);
	}
}
