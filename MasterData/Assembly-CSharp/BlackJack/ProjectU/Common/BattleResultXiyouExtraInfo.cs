using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleResultXiyouExtraInfo : BattleResultExtraInfo
{
	[CompilerGenerated]
	private int _0024RxA;

	[CompilerGenerated]
	private int _0024sxA;

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024RxA;
		}
		[CompilerGenerated]
		set
		{
			_0024RxA = value;
		}
	}

	public int DifficultyLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024sxA;
		}
		[CompilerGenerated]
		set
		{
			_0024sxA = value;
		}
	}

	public override BattleResultExtraInfoType _0024kid()
	{
		return BattleResultExtraInfoType.Xiyou;
	}
}
