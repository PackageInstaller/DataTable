using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RelicBattleLevelInfo
{
	[CompilerGenerated]
	private readonly int _0024apA;

	[CompilerGenerated]
	private bool _0024ApA;

	[CompilerGenerated]
	private RelicBattleLevelRecordInfo _0024bpA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024apA;
		}
	}

	public bool FirstPass
	{
		[CompilerGenerated]
		get
		{
			return _0024ApA;
		}
		[CompilerGenerated]
		set
		{
			_0024ApA = value;
		}
	}

	public RelicBattleLevelRecordInfo BattleRecordInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bpA;
		}
		[CompilerGenerated]
		set
		{
			_0024bpA = value;
		}
	}

	public RelicBattleLevelInfo(int p1)
	{
		_0024apA = p1;
	}

	public int _0024Qlb()
	{
		if (BattleRecordInfo != null)
		{
			return BattleRecordInfo.Damage;
		}
		return 0;
	}

	public int _0024rlb()
	{
		if (BattleRecordInfo != null)
		{
			return BattleRecordInfo.SkillDamage;
		}
		return 0;
	}
}
