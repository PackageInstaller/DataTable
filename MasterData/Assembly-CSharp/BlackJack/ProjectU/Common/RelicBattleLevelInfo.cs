using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RelicBattleLevelInfo
{
	[CompilerGenerated]
	private readonly int _0024hOA;

	[CompilerGenerated]
	private bool _0024HOA;

	[CompilerGenerated]
	private RelicBattleLevelRecordInfo _0024iOA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024hOA;
		}
	}

	public bool FirstPass
	{
		[CompilerGenerated]
		get
		{
			return _0024HOA;
		}
		[CompilerGenerated]
		set
		{
			_0024HOA = value;
		}
	}

	public RelicBattleLevelRecordInfo BattleRecordInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024iOA;
		}
		[CompilerGenerated]
		set
		{
			_0024iOA = value;
		}
	}

	public RelicBattleLevelInfo(int _1)
	{
		_0024hOA = _1;
	}

	public int _0024KKb()
	{
		if (BattleRecordInfo != null)
		{
			return BattleRecordInfo.Damage;
		}
		return 0;
	}

	public int _0024lKb()
	{
		if (BattleRecordInfo != null)
		{
			return BattleRecordInfo.SkillDamage;
		}
		return 0;
	}
}
