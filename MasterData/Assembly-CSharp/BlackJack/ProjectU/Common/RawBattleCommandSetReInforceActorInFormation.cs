using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetReInforceActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024zGA;

	[CompilerGenerated]
	private int _0024ZGA;

	[CompilerGenerated]
	private int _0024ahA;

	[CompilerGenerated]
	private int _0024AhA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024zGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zGA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZGA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024ahA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ahA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024AhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024AhA = value;
		}
	}

	public RawBattleCommandSetReInforceActorInFormation(ControllerId _1, int _1, int _1, int _1, int _1)
		: base(_1, BattleCommandType.SetReInforceActorInFormation)
	{
		CharId = _1;
		SkillId = _1;
		SkinId = _1;
		Star = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} CharId:{CharId} SkillId:{SkillId} SkinId:{SkinId} Star:{Star}";
	}
}
