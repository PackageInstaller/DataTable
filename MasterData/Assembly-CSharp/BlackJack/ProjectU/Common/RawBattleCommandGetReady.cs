using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandGetReady : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private long _0024nGA;

	public long GetReadyTime
	{
		[CompilerGenerated]
		get
		{
			return _0024nGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024nGA = value;
		}
	}

	public RawBattleCommandGetReady(ControllerId _1, long _1)
		: base(_1, BattleCommandType.GetReady)
	{
		GetReadyTime = _1;
	}

	public void _0024CIb(long _1)
	{
		GetReadyTime = _1;
	}
}
