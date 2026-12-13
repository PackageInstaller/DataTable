using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandRemoveReInforceActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024yGA;

	[CompilerGenerated]
	private int _0024YGA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024yGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024yGA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024YGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YGA = value;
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
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} CharId:{CharId} SkillId:{SkillId}";
	}
}
