using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandActorSelectSkill : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024zgA;

	[CompilerGenerated]
	private SkillTypeEnum _0024ZgA;

	[CompilerGenerated]
	private int _0024aGA;

	[CompilerGenerated]
	private bool _0024AGA;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024zgA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zgA = value;
		}
	}

	public SkillTypeEnum SkillType
	{
		[CompilerGenerated]
		get
		{
			return _0024ZgA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZgA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024aGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024aGA = value;
		}
	}

	public bool IsSelect
	{
		[CompilerGenerated]
		get
		{
			return _0024AGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024AGA = value;
		}
	}

	public RawBattleCommandActorSelectSkill(ControllerId _1, int _1, SkillTypeEnum _1, int _1, bool _1)
		: base(_1, BattleCommandType.SelectSkill)
	{
		ActorId = _1;
		SkillType = _1;
		SkillId = _1;
		IsSelect = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} ActorId:{ActorId} SkillId:{SkillId} SkillType:{SkillType}, IsSelect:{IsSelect}";
	}
}
