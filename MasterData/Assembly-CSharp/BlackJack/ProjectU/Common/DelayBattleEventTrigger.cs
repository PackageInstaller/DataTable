using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class DelayBattleEventTrigger : BattleEventTrigger
{
	[CompilerGenerated]
	private int _0024cV;

	[CompilerGenerated]
	private int _0024CV;

	public int TriggerTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024cV;
		}
		[CompilerGenerated]
		private set
		{
			_0024cV = value;
		}
	}

	public int TriggerTimePoint
	{
		[CompilerGenerated]
		get
		{
			return _0024CV;
		}
		[CompilerGenerated]
		private set
		{
			_0024CV = value;
		}
	}

	public DelayBattleEventTrigger(ConfigDataBattleEventTriggerInfo _1, int _1, int _1)
		: base(_1)
	{
		TriggerTurn = _1;
		TriggerTimePoint = _1;
	}
}
