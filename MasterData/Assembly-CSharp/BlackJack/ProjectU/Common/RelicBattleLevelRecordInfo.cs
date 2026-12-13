using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class RelicBattleLevelRecordInfo
{
	[CompilerGenerated]
	private int _0024IOA;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024jOA;

	[CompilerGenerated]
	private int _0024JOA;

	[CompilerGenerated]
	private int _0024kOA;

	[CompilerGenerated]
	private int _0024KOA;

	[CompilerGenerated]
	private int _0024lOA;

	[CompilerGenerated]
	private int _0024LOA;

	[CompilerGenerated]
	private List<int> _0024mOA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024IOA;
		}
		[CompilerGenerated]
		set
		{
			_0024IOA = value;
		}
	}

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024jOA;
		}
		[CompilerGenerated]
		set
		{
			_0024jOA = value;
		}
	}

	public int RelicId
	{
		[CompilerGenerated]
		get
		{
			return _0024JOA;
		}
		[CompilerGenerated]
		set
		{
			_0024JOA = value;
		}
	}

	public int RelicCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024kOA;
		}
		[CompilerGenerated]
		set
		{
			_0024kOA = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024KOA;
		}
		[CompilerGenerated]
		set
		{
			_0024KOA = value;
		}
	}

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024lOA;
		}
		[CompilerGenerated]
		set
		{
			_0024lOA = value;
		}
	}

	public int SkillDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024LOA;
		}
		[CompilerGenerated]
		set
		{
			_0024LOA = value;
		}
	}

	public List<int> CompleteAchIds
	{
		[CompilerGenerated]
		get
		{
			return _0024mOA;
		}
		[CompilerGenerated]
		set
		{
			_0024mOA = value;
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
