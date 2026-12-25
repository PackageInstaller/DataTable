using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandConnectStatusUpdate : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private bool _0024ehA;

	public bool IsConnected
	{
		[CompilerGenerated]
		get
		{
			return _0024ehA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ehA = value;
		}
	}

	public RawBattleCommandConnectStatusUpdate(ControllerId p1, bool p2)
		: base(p1, BattleCommandType.ConnectStatusUpdate)
	{
		IsConnected = p2;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} IsConnected:{IsConnected} ";
	}
}
