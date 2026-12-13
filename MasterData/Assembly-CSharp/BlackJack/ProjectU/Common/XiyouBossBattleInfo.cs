using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouBossBattleInfo
{
	[CompilerGenerated]
	private int _0024kWA;

	[CompilerGenerated]
	private ConfigDataXiyouBossChallengeInfo _0024KWA;

	public int Id => BossConf.ID;

	public int DamageMax
	{
		[CompilerGenerated]
		get
		{
			return _0024kWA;
		}
		[CompilerGenerated]
		set
		{
			_0024kWA = value;
		}
	}

	public ConfigDataXiyouBossChallengeInfo BossConf
	{
		[CompilerGenerated]
		get
		{
			return _0024KWA;
		}
		[CompilerGenerated]
		private set
		{
			_0024KWA = value;
		}
	}

	public XiyouBossBattleInfo(int _1, int _1 = 0)
	{
		BossConf = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(_1);
		DamageMax = _1;
	}

	public int _0024pnb()
	{
		return BossConf.UnlockDays;
	}
}
