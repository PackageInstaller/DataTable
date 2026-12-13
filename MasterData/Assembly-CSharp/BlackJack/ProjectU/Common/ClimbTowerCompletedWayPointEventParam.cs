using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerCompletedWayPointEventParam
{
	[CompilerGenerated]
	private ClimbTowerBattleEventParam _0024pDA;

	[CompilerGenerated]
	private ClimbTowerChooseEventParam _0024PDA;

	[CompilerGenerated]
	private ClimbTowerTreasureCardDropEventParam _0024qDA;

	public ClimbTowerBattleEventParam BattleEventParam
	{
		[CompilerGenerated]
		get
		{
			return _0024pDA;
		}
		[CompilerGenerated]
		set
		{
			_0024pDA = value;
		}
	}

	public ClimbTowerChooseEventParam ChooseEventParam
	{
		[CompilerGenerated]
		get
		{
			return _0024PDA;
		}
		[CompilerGenerated]
		set
		{
			_0024PDA = value;
		}
	}

	public ClimbTowerTreasureCardDropEventParam TreasureCardDropEventParam
	{
		[CompilerGenerated]
		get
		{
			return _0024qDA;
		}
		[CompilerGenerated]
		set
		{
			_0024qDA = value;
		}
	}
}
