using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class EnterTowerWayPointResult
{
	[CompilerGenerated]
	private int _0024gDA;

	[CompilerGenerated]
	private ClimbTowerEventInfo _0024GDA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024gDA;
		}
		[CompilerGenerated]
		set
		{
			_0024gDA = value;
		}
	}

	public ClimbTowerEventInfo EventInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024GDA;
		}
		[CompilerGenerated]
		set
		{
			_0024GDA = value;
		}
	}
}
