using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RelicBattleCompletedInfo
{
	[CompilerGenerated]
	private int _0024pOA;

	[CompilerGenerated]
	private string _0024POA;

	[CompilerGenerated]
	private List<RelicBattleLevelRecordInfo> _0024qOA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024pOA;
		}
		[CompilerGenerated]
		set
		{
			_0024pOA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024POA;
		}
		[CompilerGenerated]
		set
		{
			_0024POA = value;
		}
	}

	public List<RelicBattleLevelRecordInfo> RecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024qOA;
		}
		[CompilerGenerated]
		set
		{
			_0024qOA = value;
		}
	}

	public RelicBattleCompletedInfo(int _1)
	{
		EntryId = _1;
		RecordInfos = new List<RelicBattleLevelRecordInfo>();
	}

	public int _0024LKb()
	{
		int num = 0;
		foreach (RelicBattleLevelRecordInfo recordInfo in RecordInfos)
		{
			num += recordInfo.Damage;
		}
		return num;
	}

	public int _0024mKb()
	{
		int num = 0;
		foreach (RelicBattleLevelRecordInfo recordInfo in RecordInfos)
		{
			num += recordInfo.SkillDamage;
		}
		return num;
	}
}
