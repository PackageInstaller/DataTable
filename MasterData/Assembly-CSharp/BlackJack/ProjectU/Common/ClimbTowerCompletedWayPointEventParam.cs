using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerCompletedWayPointEventParam
{
	[CompilerGenerated]
	private ClimbTowerBattleEventParam _0024mDA;

	[CompilerGenerated]
	private ClimbTowerChooseEventParam _0024MDA;

	[CompilerGenerated]
	private ClimbTowerTreasureCardDropEventParam _0024nDA;

	public ClimbTowerBattleEventParam BattleEventParam
	{
		[CompilerGenerated]
		get
		{
			return _0024mDA;
		}
		[CompilerGenerated]
		set
		{
			_0024mDA = value;
		}
	}

	public ClimbTowerChooseEventParam ChooseEventParam
	{
		[CompilerGenerated]
		get
		{
			return _0024MDA;
		}
		[CompilerGenerated]
		set
		{
			_0024MDA = value;
		}
	}

	public ClimbTowerTreasureCardDropEventParam TreasureCardDropEventParam
	{
		[CompilerGenerated]
		get
		{
			return _0024nDA;
		}
		[CompilerGenerated]
		set
		{
			_0024nDA = value;
		}
	}
}
