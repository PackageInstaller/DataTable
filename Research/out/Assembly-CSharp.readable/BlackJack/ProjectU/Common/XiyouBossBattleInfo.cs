using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class XiyouBossBattleInfo
{
	[CompilerGenerated]
	private int _0024FxA;

	[CompilerGenerated]
	private ConfigDataXiyouBossChallengeInfo _0024gxA;

	public int Id => BossConf.ID;

	public int DamageMax
	{
		[CompilerGenerated]
		get
		{
			return _0024FxA;
		}
		[CompilerGenerated]
		set
		{
			_0024FxA = value;
		}
	}

	public ConfigDataXiyouBossChallengeInfo BossConf
	{
		[CompilerGenerated]
		get
		{
			return _0024gxA;
		}
		[CompilerGenerated]
		private set
		{
			_0024gxA = value;
		}
	}

	public XiyouBossBattleInfo(int p1, int p2 = 0)
	{
		BossConf = ConfigDataLoader.Instance.GetConfigDataXiyouBossChallengeInfo(p1);
		DamageMax = p2;
	}

	public int _0024vNb()
	{
		return BossConf.UnlockDays;
	}
}
