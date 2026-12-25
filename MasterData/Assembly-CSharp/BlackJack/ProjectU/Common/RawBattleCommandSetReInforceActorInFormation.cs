using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetReInforceActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024rhA;

	[CompilerGenerated]
	private int _0024RhA;

	[CompilerGenerated]
	private int _0024shA;

	[CompilerGenerated]
	private int _0024ShA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024rhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024rhA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024RhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024RhA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024shA;
		}
		[CompilerGenerated]
		private set
		{
			_0024shA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024ShA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ShA = value;
		}
	}

	public RawBattleCommandSetReInforceActorInFormation(ControllerId p1, int p2, int p3, int p4, int p5)
		: base(p1, BattleCommandType.SetReInforceActorInFormation)
	{
		CharId = p2;
		SkillId = p3;
		SkinId = p4;
		Star = p5;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} CharId:{CharId} SkillId:{SkillId} SkinId:{SkinId} Star:{Star}";
	}
}
