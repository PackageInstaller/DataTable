using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationBattleResult
{
	[CompilerGenerated]
	private int _0024RgA;

	[CompilerGenerated]
	private bool _0024sgA;

	[CompilerGenerated]
	private List<BagItem> _0024SgA;

	[CompilerGenerated]
	private List<int> _0024tgA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024TgA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024RgA;
		}
		[CompilerGenerated]
		set
		{
			_0024RgA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024sgA;
		}
		[CompilerGenerated]
		set
		{
			_0024sgA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024SgA;
		}
		[CompilerGenerated]
		set
		{
			_0024SgA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024tgA;
		}
		[CompilerGenerated]
		set
		{
			_0024tgA = value;
		}
	}

	public BattleResultStatInfo StatInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024TgA;
		}
		[CompilerGenerated]
		set
		{
			_0024TgA = value;
		}
	}

	public GDTribulationBattleResult()
	{
		AchievementIds = new List<int>();
	}
}
