using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class DelayBattleEventTrigger : BattleEventTrigger
{
	[CompilerGenerated]
	private int _0024Zv;

	[CompilerGenerated]
	private int _0024aV;

	public int TriggerTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024Zv;
		}
		[CompilerGenerated]
		private set
		{
			_0024Zv = value;
		}
	}

	public int TriggerTimePoint
	{
		[CompilerGenerated]
		get
		{
			return _0024aV;
		}
		[CompilerGenerated]
		private set
		{
			_0024aV = value;
		}
	}

	public DelayBattleEventTrigger(ConfigDataBattleEventTriggerInfo _1, int _1, int _1)
		: base(_1)
	{
		TriggerTurn = _1;
		TriggerTimePoint = _1;
	}
}
