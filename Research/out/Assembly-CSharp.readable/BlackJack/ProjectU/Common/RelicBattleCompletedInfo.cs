using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RelicBattleCompletedInfo
{
	[CompilerGenerated]
	private int _0024ipA;

	[CompilerGenerated]
	private string _0024IpA;

	[CompilerGenerated]
	private List<RelicBattleLevelRecordInfo> _0024jpA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024ipA;
		}
		[CompilerGenerated]
		set
		{
			_0024ipA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024IpA;
		}
		[CompilerGenerated]
		set
		{
			_0024IpA = value;
		}
	}

	public List<RelicBattleLevelRecordInfo> RecordInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024jpA;
		}
		[CompilerGenerated]
		set
		{
			_0024jpA = value;
		}
	}

	public RelicBattleCompletedInfo(int p1)
	{
		EntryId = p1;
		RecordInfos = new List<RelicBattleLevelRecordInfo>();
	}

	public int _0024Rlb()
	{
		int num = 0;
		foreach (RelicBattleLevelRecordInfo recordInfo in RecordInfos)
		{
			num += recordInfo.Damage;
		}
		return num;
	}

	public int _0024slb()
	{
		int num = 0;
		foreach (RelicBattleLevelRecordInfo recordInfo in RecordInfos)
		{
			num += recordInfo.SkillDamage;
		}
		return num;
	}
}
