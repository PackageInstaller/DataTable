using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetReInforceActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024wGA;

	[CompilerGenerated]
	private int _0024WGA;

	[CompilerGenerated]
	private int _0024xGA;

	[CompilerGenerated]
	private int _0024XGA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024wGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024wGA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024WGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WGA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024xGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024xGA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024XGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024XGA = value;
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
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} CharId:{CharId} SkillId:{SkillId} SkinId:{SkinId} Star:{Star}";
	}
}
