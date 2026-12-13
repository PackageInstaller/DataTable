using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationBattleRecordInfo
{
	[CompilerGenerated]
	private List<CharSimpleInfo> _0024lgA;

	[CompilerGenerated]
	private List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024LgA;

	[CompilerGenerated]
	private int _0024mgA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024MgA;

	[CompilerGenerated]
	private int _0024ngA;

	[CompilerGenerated]
	private int _0024NgA;

	[CompilerGenerated]
	private int _0024ogA;

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024lgA;
		}
		[CompilerGenerated]
		set
		{
			_0024lgA = value;
		}
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> ReInforceSkills
	{
		[CompilerGenerated]
		get
		{
			return _0024LgA;
		}
		[CompilerGenerated]
		set
		{
			_0024LgA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024mgA;
		}
		[CompilerGenerated]
		set
		{
			_0024mgA = value;
		}
	}

	public Dictionary<int, int> SPCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024MgA;
		}
		[CompilerGenerated]
		set
		{
			_0024MgA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024ngA;
		}
		[CompilerGenerated]
		set
		{
			_0024ngA = value;
		}
	}

	public int TurnCount
	{
		[CompilerGenerated]
		get
		{
			return _0024NgA;
		}
		[CompilerGenerated]
		set
		{
			_0024NgA = value;
		}
	}

	public int DiedCharNum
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
