using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class DelayBattleEventTrigger : BattleEventTrigger
{
	[CompilerGenerated]
	private int _0024OV;

	[CompilerGenerated]
	private int _0024pV;

	public int TriggerTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024OV;
		}
		[CompilerGenerated]
		private set
		{
			_0024OV = value;
		}
	}

	public int TriggerTimePoint
	{
		[CompilerGenerated]
		get
		{
			return _0024pV;
		}
		[CompilerGenerated]
		private set
		{
			_0024pV = value;
		}
	}

	public DelayBattleEventTrigger(ConfigDataBattleEventTriggerInfo p1, int p2, int p3)
		: base(p1)
	{
		TriggerTurn = p2;
		TriggerTimePoint = p3;
	}
}
