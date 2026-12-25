using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandFormationConfirm : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private long _0024TGA;

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024TGA;
		}
		[CompilerGenerated]
		set
		{
			_0024TGA = value;
		}
	}

	public RawBattleCommandFormationConfirm(ControllerId p1)
		: base(p1, BattleCommandType.FormationConfirm)
	{
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()}";
	}
}
