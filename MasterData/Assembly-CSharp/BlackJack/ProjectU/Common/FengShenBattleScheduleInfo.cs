using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenBattleScheduleInfo
{
	[CompilerGenerated]
	private readonly int _0024sfA;

	[CompilerGenerated]
	private int _0024SfA;

	[CompilerGenerated]
	private int _0024tfA;

	public ConfigDataFengShenEffectInfo EffectConfig => ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(EffectId);

	public int EffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024sfA;
		}
	}

	public int EffectGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024SfA;
		}
		[CompilerGenerated]
		set
		{
			_0024SfA = value;
		}
	}

	public int AssistId => EffectConfig.P1;

	public int LifeTime
	{
		[CompilerGenerated]
		get
		{
			return _0024tfA;
		}
		[CompilerGenerated]
		set
		{
			_0024tfA = value;
		}
	}

	public FengShenBattleScheduleInfo(int _1)
	{
		_0024sfA = _1;
		LifeTime = EffectConfig.P2;
		if (LifeTime <= 0)
		{
			LifeTime = 1;
		}
	}

	public bool _0024CHb()
	{
		return LifeTime > 0;
	}
}
