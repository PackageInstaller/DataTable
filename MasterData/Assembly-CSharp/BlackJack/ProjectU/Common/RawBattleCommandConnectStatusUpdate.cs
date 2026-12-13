using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandConnectStatusUpdate : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private bool _0024mGA;

	public bool IsConnected
	{
		[CompilerGenerated]
		get
		{
			return _0024mGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024mGA = value;
		}
	}

	public RawBattleCommandConnectStatusUpdate(ControllerId _1, bool _1)
		: base(_1, BattleCommandType.ConnectStatusUpdate)
	{
		IsConnected = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} IsConnected:{IsConnected} ";
	}
}
