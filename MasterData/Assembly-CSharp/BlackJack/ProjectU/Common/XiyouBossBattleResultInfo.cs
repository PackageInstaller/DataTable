using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class XiyouBossBattleResultInfo
{
	[CompilerGenerated]
	private int _0024cxA;

	[CompilerGenerated]
	private int _0024CxA;

	[CompilerGenerated]
	private bool _0024dxA;

	[CompilerGenerated]
	private int _0024DxA;

	[CompilerGenerated]
	private List<int> _0024exA;

	[CompilerGenerated]
	private List<BagItem> _0024ExA;

	[CompilerGenerated]
	private List<int> _0024fxA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024cxA;
		}
		[CompilerGenerated]
		set
		{
			_0024cxA = value;
		}
	}

	public int GameRecordId
	{
		[CompilerGenerated]
		get
		{
			return _0024CxA;
		}
		[CompilerGenerated]
		set
		{
			_0024CxA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024dxA;
		}
		[CompilerGenerated]
		set
		{
			_0024dxA = value;
		}
	}

	public int BattleDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024DxA;
		}
		[CompilerGenerated]
		set
		{
			_0024DxA = value;
		}
	}

	public List<int> DamageRewards
	{
		[CompilerGenerated]
		get
		{
			return _0024exA;
		}
		[CompilerGenerated]
		set
		{
			_0024exA = value;
		}
	}

	public List<BagItem> Rewards
	{
		[CompilerGenerated]
		get
		{
			return _0024ExA;
		}
		[CompilerGenerated]
		set
		{
			_0024ExA = value;
		}
	}

	public List<int> AchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024fxA;
		}
		[CompilerGenerated]
		set
		{
			_0024fxA = value;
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
