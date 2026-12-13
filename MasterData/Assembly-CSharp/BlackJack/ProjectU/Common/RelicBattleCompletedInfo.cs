using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RelicBattleCompletedInfo
{
	[CompilerGenerated]
	private int _0024EoA;

	[CompilerGenerated]
	private string _0024foA;

	[CompilerGenerated]
	private List<RelicBattleLevelRecordInfo> _0024FoA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024EoA;
		}
		[CompilerGenerated]
		set
		{
			_0024EoA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024foA;
		}
		[CompilerGenerated]
		set
		{
			_0024foA = value;
		}
	}

	public List<RelicBattleLevelRecordInfo> RecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024FoA;
		}
		[CompilerGenerated]
		set
		{
			_0024FoA = value;
		}
	}

	public RelicBattleCompletedInfo(int _1)
	{
		EntryId = _1;
		RecordInfos = new List<RelicBattleLevelRecordInfo>();
	}

	public int _0024iKb()
	{
		int num = 0;
		foreach (RelicBattleLevelRecordInfo recordInfo in RecordInfos)
		{
			num += recordInfo.Damage;
		}
		return num;
	}

	public int _0024IKb()
	{
		int num = 0;
		foreach (RelicBattleLevelRecordInfo recordInfo in RecordInfos)
		{
			num += recordInfo.SkillDamage;
		}
		return num;
	}
}
