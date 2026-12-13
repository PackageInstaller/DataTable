using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouBossBattleResultInfo
{
	[CompilerGenerated]
	private int _0024GWA;

	[CompilerGenerated]
	private int _0024hWA;

	[CompilerGenerated]
	private bool _0024HWA;

	[CompilerGenerated]
	private int _0024iWA;

	[CompilerGenerated]
	private List<int> _0024IWA;

	[CompilerGenerated]
	private List<BagItem> _0024jWA;

	[CompilerGenerated]
	private List<int> _0024JWA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024GWA;
		}
		[CompilerGenerated]
		set
		{
			_0024GWA = value;
		}
	}

	public int GameRecordId
	{
		[CompilerGenerated]
		get
		{
			return _0024hWA;
		}
		[CompilerGenerated]
		set
		{
			_0024hWA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024HWA;
		}
		[CompilerGenerated]
		set
		{
			_0024HWA = value;
		}
	}

	public int BattleDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024iWA;
		}
		[CompilerGenerated]
		set
		{
			_0024iWA = value;
		}
	}

	public List<int> DamageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024IWA;
		}
		[CompilerGenerated]
		set
		{
			_0024IWA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024jWA;
		}
		[CompilerGenerated]
		set
		{
			_0024jWA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024JWA;
		}
		[CompilerGenerated]
		set
		{
			_0024JWA = value;
		}
	}

	public XiyouBossBattleResultInfo()
	{
		ErrCode = 0;
		Rewards = new List<BagItem>();
		BattleDamage = 0;
		DamageRewards = new List<int>();
		AchievementIds = new List<int>();
	}
}
