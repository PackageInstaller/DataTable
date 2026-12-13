using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandRemoveReInforceActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024bhA;

	[CompilerGenerated]
	private int _0024BhA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024bhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bhA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024BhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BhA = value;
		}
	}

	public RawBattleCommandRemoveReInforceActorInFormation(ControllerId _1, int _1, int _1)
		: base(_1, BattleCommandType.RemoveReInforceActorInFormation)
	{
		CharId = _1;
		SkillId = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} CharId:{CharId} SkillId:{SkillId}";
	}
}
