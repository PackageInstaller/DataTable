using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenBattleScheduleInfo
{
	[CompilerGenerated]
	private readonly int _0024vfA;

	[CompilerGenerated]
	private int _0024VfA;

	[CompilerGenerated]
	private int _0024wfA;

	public ConfigDataFengShenEffectInfo EffectConfig => ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(EffectId);

	public int EffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024vfA;
		}
	}

	public int EffectGroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024VfA;
		}
		[CompilerGenerated]
		set
		{
			_0024VfA = value;
		}
	}

	public int AssistId => EffectConfig.P1;

	public int LifeTime
	{
		[CompilerGenerated]
		get
		{
			return _0024wfA;
		}
		[CompilerGenerated]
		set
		{
			_0024wfA = value;
		}
	}

	public FengShenBattleScheduleInfo(int _1)
	{
		_0024vfA = _1;
		LifeTime = EffectConfig.P2;
		if (LifeTime <= 0)
		{
			LifeTime = 1;
		}
	}

	public bool _0024fHb()
	{
		return LifeTime > 0;
	}
}
