using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouBossBattleResultInfo
{
	[CompilerGenerated]
	private int _0024PUA;

	[CompilerGenerated]
	private int _0024qUA;

	[CompilerGenerated]
	private bool _0024QUA;

	[CompilerGenerated]
	private int _0024rUA;

	[CompilerGenerated]
	private List<int> _0024RUA;

	[CompilerGenerated]
	private List<BagItem> _0024sUA;

	[CompilerGenerated]
	private List<int> _0024SUA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024PUA;
		}
		[CompilerGenerated]
		set
		{
			_0024PUA = value;
		}
	}

	public int GameRecordId
	{
		[CompilerGenerated]
		get
		{
			return _0024qUA;
		}
		[CompilerGenerated]
		set
		{
			_0024qUA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024QUA;
		}
		[CompilerGenerated]
		set
		{
			_0024QUA = value;
		}
	}

	public int BattleDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024rUA;
		}
		[CompilerGenerated]
		set
		{
			_0024rUA = value;
		}
	}

	public List<int> DamageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024RUA;
		}
		[CompilerGenerated]
		set
		{
			_0024RUA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024sUA;
		}
		[CompilerGenerated]
		set
		{
			_0024sUA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024SUA;
		}
		[CompilerGenerated]
		set
		{
			_0024SUA = value;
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
