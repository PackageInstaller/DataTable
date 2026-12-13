using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class RelicBattleLevelRecordInfo
{
	[CompilerGenerated]
	private int _0024yNA;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024YNA;

	[CompilerGenerated]
	private int _0024zNA;

	[CompilerGenerated]
	private int _0024ZNA;

	[CompilerGenerated]
	private int _0024aoA;

	[CompilerGenerated]
	private int _0024AoA;

	[CompilerGenerated]
	private int _0024boA;

	[CompilerGenerated]
	private List<int> _0024BoA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024yNA;
		}
		[CompilerGenerated]
		set
		{
			_0024yNA = value;
		}
	}

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024YNA;
		}
		[CompilerGenerated]
		set
		{
			_0024YNA = value;
		}
	}

	public int RelicId
	{
		[CompilerGenerated]
		get
		{
			return _0024zNA;
		}
		[CompilerGenerated]
		set
		{
			_0024zNA = value;
		}
	}

	public int RelicCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZNA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZNA = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024aoA;
		}
		[CompilerGenerated]
		set
		{
			_0024aoA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024AoA;
		}
		[CompilerGenerated]
		set
		{
			_0024AoA = value;
		}
	}

	public int SkillDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024boA;
		}
		[CompilerGenerated]
		set
		{
			_0024boA = value;
		}
	}

	public List<int> CompleteAchIds
	{
		[CompilerGenerated]
		get
		{
			return _0024BoA;
		}
		[CompilerGenerated]
		set
		{
			_0024BoA = value;
		}
	}

	public RelicBattleLevelRecordInfo(int _1)
	{
		LevelId = _1;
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
