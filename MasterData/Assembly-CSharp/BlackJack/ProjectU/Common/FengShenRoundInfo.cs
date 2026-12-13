using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FengShenRoundInfo
{
	[CompilerGenerated]
	private int _0024LfA;

	[CompilerGenerated]
	private int _0024mfA;

	[CompilerGenerated]
	private int _0024MfA;

	[CompilerGenerated]
	private int _0024nfA;

	[CompilerGenerated]
	private int _0024NfA;

	[CompilerGenerated]
	private int _0024ofA;

	[CompilerGenerated]
	private int _0024OfA;

	[CompilerGenerated]
	private bool _0024pfA;

	public Dictionary<int, FengShenActorInfo> Actors = new Dictionary<int, FengShenActorInfo>();

	public List<int> SelectedFaBao = new List<int>();

	public HashSet<int> GainedFaBao = new HashSet<int>();

	public HashSet<int> LearnedPracticeNodes = new HashSet<int>();

	[CompilerGenerated]
	private int _0024PfA;

	public List<FengShenDailyExtraAddGoldEffectInfo> DailyExtraAddGoldInfos = new List<FengShenDailyExtraAddGoldEffectInfo>();

	[CompilerGenerated]
	private FengShenTrainingInfo _0024qfA;

	public List<FengShenMapEventInfo> MapEvents = new List<FengShenMapEventInfo>();

	public List<FengShenBattleScheduleInfo> BattleScheduleEvents = new List<FengShenBattleScheduleInfo>();

	public List<int> SelectedAssists = new List<int>();

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024LfA;
		}
		[CompilerGenerated]
		set
		{
			_0024LfA = value;
		}
	}

	public int Loop
	{
		[CompilerGenerated]
		get
		{
			return _0024mfA;
		}
		[CompilerGenerated]
		set
		{
			_0024mfA = value;
		}
	}

	public int Schedule
	{
		[CompilerGenerated]
		get
		{
			return _0024MfA;
		}
		[CompilerGenerated]
		set
		{
			_0024MfA = value;
		}
	}

	public int ChiefId
	{
		[CompilerGenerated]
		get
		{
			return _0024nfA;
		}
		[CompilerGenerated]
		set
		{
			_0024nfA = value;
		}
	}

	public int AssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024NfA;
		}
		[CompilerGenerated]
		set
		{
			_0024NfA = value;
		}
	}

	public int TeamLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ofA;
		}
		[CompilerGenerated]
		set
		{
			_0024ofA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024OfA;
		}
		[CompilerGenerated]
		set
		{
			_0024OfA = value;
		}
	}

	public bool IsBattleWin
	{
		[CompilerGenerated]
		get
		{
			return _0024pfA;
		}
		[CompilerGenerated]
		set
		{
			_0024pfA = value;
		}
	}

	public int Gold
	{
		[CompilerGenerated]
		get
		{
			return _0024PfA;
		}
		[CompilerGenerated]
		set
		{
			_0024PfA = value;
		}
	}

	public FengShenTrainingInfo TrainingInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024qfA;
		}
		[CompilerGenerated]
		set
		{
			_0024qfA = value;
		}
	}
}
