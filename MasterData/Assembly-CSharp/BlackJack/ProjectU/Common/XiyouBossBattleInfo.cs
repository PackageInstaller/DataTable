using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouBossBattleInfo
{
	[CompilerGenerated]
	private int _0024tUA;

	[CompilerGenerated]
	private ConfigDataXiyouBossChallengeInfo _0024TUA;

	public int Id => BossConf.ID;

	public int DamageMax
	{
		[CompilerGenerated]
		get
		{
			return _0024tUA;
		}
		[CompilerGenerated]
		set
		{
			_0024tUA = value;
		}
	}

	public ConfigDataXiyouBossChallengeInfo BossConf
	{
		[CompilerGenerated]
		get
		{
			return _0024TUA;
		}
		[CompilerGenerated]
		private set
		{
			_0024TUA = value;
		}
	}

	public XiyouBossBattleInfo(int _1, int _1 = 0)
	{
		BossConf = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(_1);
		DamageMax = _1;
	}

	public int _0024Lnb()
	{
		return BossConf.UnlockDays;
	}
}
