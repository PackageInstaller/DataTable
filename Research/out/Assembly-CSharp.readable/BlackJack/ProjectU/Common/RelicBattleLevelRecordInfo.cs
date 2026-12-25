using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class RelicBattleLevelRecordInfo
{
	[CompilerGenerated]
	private int _0024BpA;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024cpA;

	[CompilerGenerated]
	private int _0024CpA;

	[CompilerGenerated]
	private int _0024dpA;

	[CompilerGenerated]
	private int _0024DpA;

	[CompilerGenerated]
	private int _0024epA;

	[CompilerGenerated]
	private int _0024EpA;

	[CompilerGenerated]
	private List<int> _0024fpA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024BpA;
		}
		[CompilerGenerated]
		set
		{
			_0024BpA = value;
		}
	}

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024cpA;
		}
		[CompilerGenerated]
		set
		{
			_0024cpA = value;
		}
	}

	public int RelicId
	{
		[CompilerGenerated]
		get
		{
			return _0024CpA;
		}
		[CompilerGenerated]
		set
		{
			_0024CpA = value;
		}
	}

	public int RelicCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024dpA;
		}
		[CompilerGenerated]
		set
		{
			_0024dpA = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024DpA;
		}
		[CompilerGenerated]
		set
		{
			_0024DpA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024epA;
		}
		[CompilerGenerated]
		set
		{
			_0024epA = value;
		}
	}

	public int SkillDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024EpA;
		}
		[CompilerGenerated]
		set
		{
			_0024EpA = value;
		}
	}

	public List<int> CompleteAchIds
	{
		[CompilerGenerated]
		get
		{
			return _0024fpA;
		}
		[CompilerGenerated]
		set
		{
			_0024fpA = value;
		}
	}

	public RelicBattleLevelRecordInfo(int p1)
	{
		LevelId = p1;
		CharInfos = new List<CharSimpleInfo>();
		CompleteAchIds = new List<int>();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(" levelId:{0} relicId:{1} relicCharId:{2}", LevelId, RelicId, RelicCharId);
		stringBuilder.AppendFormat(" Damage:{0} SkillId:{1} SkillDamage:{2}", Damage, SkillId, SkillDamage);
		stringBuilder.Append(" achId:");
		foreach (int completeAchId in CompleteAchIds)
		{
			stringBuilder.AppendFormat("{0},", completeAchId);
		}
		return stringBuilder.ToString();
	}
}
