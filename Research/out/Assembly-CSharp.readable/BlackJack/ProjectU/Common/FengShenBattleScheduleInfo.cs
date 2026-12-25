using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenBattleScheduleInfo
{
	[CompilerGenerated]
	private readonly int _0024nFA;

	[CompilerGenerated]
	private int _0024NFA;

	[CompilerGenerated]
	private int _0024oFA;

	public ConfigDataFengShenEffectInfo EffectConfig => ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(EffectId);

	public int EffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024nFA;
		}
	}

	public int EffectGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024NFA;
		}
		[CompilerGenerated]
		set
		{
			_0024NFA = value;
		}
	}

	public int AssistId => EffectConfig.P1;

	public int LifeTime
	{
		[CompilerGenerated]
		get
		{
			return _0024oFA;
		}
		[CompilerGenerated]
		set
		{
			_0024oFA = value;
		}
	}

	public FengShenBattleScheduleInfo(int p1)
	{
		_0024nFA = p1;
		LifeTime = EffectConfig.P2;
		if (LifeTime <= 0)
		{
			LifeTime = 1;
		}
	}

	public bool _0024lib()
	{
		return LifeTime > 0;
	}
}
