using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationBattleRecordInfo
{
	[CompilerGenerated]
	private List<CharSimpleInfo> _0024ogA;

	[CompilerGenerated]
	private List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024OgA;

	[CompilerGenerated]
	private int _0024pgA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024PgA;

	[CompilerGenerated]
	private int _0024qgA;

	[CompilerGenerated]
	private int _0024QgA;

	[CompilerGenerated]
	private int _0024rgA;

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024ogA;
		}
		[CompilerGenerated]
		set
		{
			_0024ogA = value;
		}
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> ReInforceSkills
	{
		[CompilerGenerated]
		get
		{
			return _0024OgA;
		}
		[CompilerGenerated]
		set
		{
			_0024OgA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024pgA;
		}
		[CompilerGenerated]
		set
		{
			_0024pgA = value;
		}
	}

	public Dictionary<int, int> SPCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024PgA;
		}
		[CompilerGenerated]
		set
		{
			_0024PgA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024qgA;
		}
		[CompilerGenerated]
		set
		{
			_0024qgA = value;
		}
	}

	public int TurnCount
	{
		[CompilerGenerated]
		get
		{
			return _0024QgA;
		}
		[CompilerGenerated]
		set
		{
			_0024QgA = value;
		}
	}

	public int DiedCharNum
	{
		[CompilerGenerated]
		get
		{
			return _0024rgA;
		}
		[CompilerGenerated]
		set
		{
			_0024rgA = value;
		}
	}

	public GDTribulationBattleRecordInfo()
	{
		CharInfos = new List<CharSimpleInfo>();
		Difficulty = 1;
		TurnCount = 1;
		Score = 0;
		SPCharIds = new Dictionary<int, int>();
		ReInforceSkills = new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
	}
}
