using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleResultXiyouExtraInfo : BattleResultExtraInfo
{
	[CompilerGenerated]
	private int _0024wWA;

	[CompilerGenerated]
	private int _0024WWA;

	public int GameConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024wWA;
		}
		[CompilerGenerated]
		set
		{
			_0024wWA = value;
		}
	}

	public int DifficultyLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024WWA;
		}
		[CompilerGenerated]
		set
		{
			_0024WWA = value;
		}
	}

	public override BattleResultExtraInfoType _0024ihd()
	{
		return BattleResultExtraInfoType.Xiyou;
	}
}
