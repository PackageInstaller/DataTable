using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeNewHardBattleResult
{
	[CompilerGenerated]
	private int _0024Cy;

	[CompilerGenerated]
	private bool _0024dy;

	[CompilerGenerated]
	private List<BagItem> _0024Dy;

	[CompilerGenerated]
	private BattleResultStatInfo _0024ey;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024Cy;
		}
		[CompilerGenerated]
		set
		{
			_0024Cy = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024dy;
		}
		[CompilerGenerated]
		set
		{
			_0024dy = value;
		}
	}

	public List<BagItem> DamageStageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024Dy;
		}
		[CompilerGenerated]
		set
		{
			_0024Dy = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ey;
		}
		[CompilerGenerated]
		set
		{
			_0024ey = value;
		}
	}
}
