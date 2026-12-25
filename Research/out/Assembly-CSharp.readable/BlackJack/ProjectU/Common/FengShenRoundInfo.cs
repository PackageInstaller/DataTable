using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FengShenRoundInfo
{
	[CompilerGenerated]
	private int _0024DFA;

	[CompilerGenerated]
	private int _0024eFA;

	[CompilerGenerated]
	private int _0024EFA;

	[CompilerGenerated]
	private int _0024fFA;

	[CompilerGenerated]
	private int _0024FFA;

	[CompilerGenerated]
	private int _0024gFA;

	[CompilerGenerated]
	private int _0024GFA;

	[CompilerGenerated]
	private bool _0024hFA;

	public Dictionary<int, FengShenActorInfo> Actors = new Dictionary<int, FengShenActorInfo>();

	public List<int> SelectedFaBao = new List<int>();

	public HashSet<int> GainedFaBao = new HashSet<int>();

	public HashSet<int> LearnedPracticeNodes = new HashSet<int>();

	[CompilerGenerated]
	private int _0024HFA;

	public List<FengShenDailyExtraAddGoldEffectInfo> DailyExtraAddGoldInfos = new List<FengShenDailyExtraAddGoldEffectInfo>();

	[CompilerGenerated]
	private FengShenTrainingInfo _0024iFA;

	public List<FengShenMapEventInfo> MapEvents = new List<FengShenMapEventInfo>();

	public List<FengShenBattleScheduleInfo> BattleScheduleEvents = new List<FengShenBattleScheduleInfo>();

	public List<int> SelectedAssists = new List<int>();

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024DFA;
		}
		[CompilerGenerated]
		set
		{
			_0024DFA = value;
		}
	}

	public int Loop
	{
		[CompilerGenerated]
		get
		{
			return _0024eFA;
		}
		[CompilerGenerated]
		set
		{
			_0024eFA = value;
		}
	}

	public int Schedule
	{
		[CompilerGenerated]
		get
		{
			return _0024EFA;
		}
		[CompilerGenerated]
		set
		{
			_0024EFA = value;
		}
	}

	public int ChiefId
	{
		[CompilerGenerated]
		get
		{
			return _0024fFA;
		}
		[CompilerGenerated]
		set
		{
			_0024fFA = value;
		}
	}

	public int AssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024FFA;
		}
		[CompilerGenerated]
		set
		{
			_0024FFA = value;
		}
	}

	public int TeamLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024gFA;
		}
		[CompilerGenerated]
		set
		{
			_0024gFA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024GFA;
		}
		[CompilerGenerated]
		set
		{
			_0024GFA = value;
		}
	}

	public bool IsBattleWin
	{
		[CompilerGenerated]
		get
		{
			return _0024hFA;
		}
		[CompilerGenerated]
		set
		{
			_0024hFA = value;
		}
	}

	public int Gold
	{
		[CompilerGenerated]
		get
		{
			return _0024HFA;
		}
		[CompilerGenerated]
		set
		{
			_0024HFA = value;
		}
	}

	public FengShenTrainingInfo TrainingInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024iFA;
		}
		[CompilerGenerated]
		set
		{
			_0024iFA = value;
		}
	}
}
