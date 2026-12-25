using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeNewHardBattleResult
{
	[CompilerGenerated]
	private int _0024ty;

	[CompilerGenerated]
	private bool _0024Ty;

	[CompilerGenerated]
	private List<BagItem> _0024uy;

	[CompilerGenerated]
	private BattleResultStatInfo _0024Uy;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024ty;
		}
		[CompilerGenerated]
		set
		{
			_0024ty = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024Ty;
		}
		[CompilerGenerated]
		set
		{
			_0024Ty = value;
		}
	}

	public List<BagItem> DamageStageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024uy;
		}
		[CompilerGenerated]
		set
		{
			_0024uy = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Uy;
		}
		[CompilerGenerated]
		set
		{
			_0024Uy = value;
		}
	}
}
