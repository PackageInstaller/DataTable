using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandActorSelectSkill : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024uGA;

	[CompilerGenerated]
	private SkillTypeEnum _0024UGA;

	[CompilerGenerated]
	private int _0024vGA;

	[CompilerGenerated]
	private bool _0024VGA;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024uGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uGA = value;
		}
	}

	public SkillTypeEnum SkillType
	{
		[CompilerGenerated]
		get
		{
			return _0024UGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024UGA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024vGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024vGA = value;
		}
	}

	public bool IsSelect
	{
		[CompilerGenerated]
		get
		{
			return _0024VGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024VGA = value;
		}
	}

	public RawBattleCommandActorSelectSkill(ControllerId p1, int p2, SkillTypeEnum p3, int p4, bool p5)
		: base(p1, BattleCommandType.SelectSkill)
	{
		ActorId = p2;
		SkillType = p3;
		SkillId = p4;
		IsSelect = p5;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} ActorId:{ActorId} SkillId:{SkillId} SkillType:{SkillType}, IsSelect:{IsSelect}";
	}
}
