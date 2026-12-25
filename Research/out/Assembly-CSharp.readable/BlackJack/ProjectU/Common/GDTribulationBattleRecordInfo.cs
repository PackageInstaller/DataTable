using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationBattleRecordInfo
{
	[CompilerGenerated]
	private List<CharSimpleInfo> _0024gGA;

	[CompilerGenerated]
	private List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024GGA;

	[CompilerGenerated]
	private int _0024hGA;

	[CompilerGenerated]
	private Dictionary<int, int> _0024HGA;

	[CompilerGenerated]
	private int _0024iGA;

	[CompilerGenerated]
	private int _0024IGA;

	[CompilerGenerated]
	private int _0024jGA;

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024gGA;
		}
		[CompilerGenerated]
		set
		{
			_0024gGA = value;
		}
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> ReInforceSkills
	{
		[CompilerGenerated]
		get
		{
			return _0024GGA;
		}
		[CompilerGenerated]
		set
		{
			_0024GGA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024hGA;
		}
		[CompilerGenerated]
		set
		{
			_0024hGA = value;
		}
	}

	public Dictionary<int, int> SPCharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024HGA;
		}
		[CompilerGenerated]
		set
		{
			_0024HGA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024iGA;
		}
		[CompilerGenerated]
		set
		{
			_0024iGA = value;
		}
	}

	public int TurnCount
	{
		[CompilerGenerated]
		get
		{
			return _0024IGA;
		}
		[CompilerGenerated]
		set
		{
			_0024IGA = value;
		}
	}

	public int DiedCharNum
	{
		[CompilerGenerated]
		get
		{
			return _0024jGA;
		}
		[CompilerGenerated]
		set
		{
			_0024jGA = value;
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
