using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandGetReady : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private long _0024fhA;

	public long GetReadyTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024fhA = value;
		}
	}

	public RawBattleCommandGetReady(ControllerId p1, long p2)
		: base(p1, BattleCommandType.GetReady)
	{
		GetReadyTime = p2;
	}

	public void _0024Ijb(long p1)
	{
		GetReadyTime = p1;
	}
}
