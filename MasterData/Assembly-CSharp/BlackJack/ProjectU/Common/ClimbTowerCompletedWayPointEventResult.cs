using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerCompletedWayPointEventResult
{
	[CompilerGenerated]
	private int _0024QDA;

	[CompilerGenerated]
	private ClimbTowerEventInfo _0024rDA;

	[CompilerGenerated]
	private ClimbTowerBattleEventResult _0024RDA;

	[CompilerGenerated]
	private ClimbTowerTreaureBoxEventResult _0024sDA;

	[CompilerGenerated]
	private ClimbTowerTreasureCardDropEventResult _0024SDA;

	[CompilerGenerated]
	private ClimbTowerChooseEventResult _0024tDA;

	[CompilerGenerated]
	private List<ClimbTowerWayPointInitInfo> _0024TDA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024QDA;
		}
		[CompilerGenerated]
		set
		{
			_0024QDA = value;
		}
	}

	public ClimbTowerEventInfo NewEventInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rDA;
		}
		[CompilerGenerated]
		set
		{
			_0024rDA = value;
		}
	}

	public ClimbTowerBattleEventResult BattleEventResult
	{
		[CompilerGenerated]
		get
		{
			return _0024RDA;
		}
		[CompilerGenerated]
		set
		{
			_0024RDA = value;
		}
	}

	public ClimbTowerTreaureBoxEventResult TreaureBoxEventResult
	{
		[CompilerGenerated]
		get
		{
			return _0024sDA;
		}
		[CompilerGenerated]
		set
		{
			_0024sDA = value;
		}
	}

	public ClimbTowerTreasureCardDropEventResult TreasureCardDropEventResult
	{
		[CompilerGenerated]
		get
		{
			return _0024SDA;
		}
		[CompilerGenerated]
		set
		{
			_0024SDA = value;
		}
	}

	public ClimbTowerChooseEventResult ChooseEventResult
	{
		[CompilerGenerated]
		get
		{
			return _0024tDA;
		}
		[CompilerGenerated]
		set
		{
			_0024tDA = value;
		}
	}

	public List<ClimbTowerWayPointInitInfo> NextFloorWayPointInitInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024TDA;
		}
		[CompilerGenerated]
		set
		{
			_0024TDA = value;
		}
	}
}
