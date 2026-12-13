using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandConnectStatusUpdate : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private bool _0024jGA;

	public bool IsConnected
	{
		[CompilerGenerated]
		get
		{
			return _0024jGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024jGA = value;
		}
	}

	public RawBattleCommandConnectStatusUpdate(ControllerId _1, bool _1)
		: base(_1, BattleCommandType.ConnectStatusUpdate)
	{
		IsConnected = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} IsConnected:{IsConnected} ";
	}
}
