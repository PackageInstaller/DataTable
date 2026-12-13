using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandActorSelectSkill : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024cGA;

	[CompilerGenerated]
	private SkillTypeEnum _0024CGA;

	[CompilerGenerated]
	private int _0024dGA;

	[CompilerGenerated]
	private bool _0024DGA;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024cGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024cGA = value;
		}
	}

	public SkillTypeEnum SkillType
	{
		[CompilerGenerated]
		get
		{
			return _0024CGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024CGA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024dGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024dGA = value;
		}
	}

	public bool IsSelect
	{
		[CompilerGenerated]
		get
		{
			return _0024DGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024DGA = value;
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
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} ActorId:{ActorId} SkillId:{SkillId} SkillType:{SkillType}, IsSelect:{IsSelect}";
	}
}
