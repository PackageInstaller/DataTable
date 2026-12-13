using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RelicBattleLevelInfo
{
	[CompilerGenerated]
	private readonly int _0024WNA;

	[CompilerGenerated]
	private bool _0024xNA;

	[CompilerGenerated]
	private RelicBattleLevelRecordInfo _0024XNA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024WNA;
		}
	}

	public bool FirstPass
	{
		[CompilerGenerated]
		get
		{
			return _0024xNA;
		}
		[CompilerGenerated]
		set
		{
			_0024xNA = value;
		}
	}

	public RelicBattleLevelRecordInfo BattleRecordInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024XNA;
		}
		[CompilerGenerated]
		set
		{
			_0024XNA = value;
		}
	}

	public RelicBattleLevelInfo(int _1)
	{
		_0024WNA = _1;
	}

	public int _0024hKb()
	{
		if (BattleRecordInfo != null)
		{
			return BattleRecordInfo.Damage;
		}
		return 0;
	}

	public int _0024HKb()
	{
		if (BattleRecordInfo != null)
		{
			return BattleRecordInfo.SkillDamage;
		}
		return 0;
	}
}
