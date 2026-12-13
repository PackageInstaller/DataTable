using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class FengShenRoundInfo
{
	[CompilerGenerated]
	private int _0024IfA;

	[CompilerGenerated]
	private int _0024jfA;

	[CompilerGenerated]
	private int _0024JfA;

	[CompilerGenerated]
	private int _0024kfA;

	[CompilerGenerated]
	private int _0024KfA;

	[CompilerGenerated]
	private int _0024lfA;

	[CompilerGenerated]
	private int _0024LfA;

	[CompilerGenerated]
	private bool _0024mfA;

	public Dictionary<int, FengShenActorInfo> Actors = new Dictionary<int, FengShenActorInfo>();

	public List<int> SelectedFaBao = new List<int>();

	public HashSet<int> GainedFaBao = new HashSet<int>();

	public HashSet<int> LearnedPracticeNodes = new HashSet<int>();

	[CompilerGenerated]
	private int _0024MfA;

	public List<FengShenDailyExtraAddGoldEffectInfo> DailyExtraAddGoldInfos = new List<FengShenDailyExtraAddGoldEffectInfo>();

	[CompilerGenerated]
	private FengShenTrainingInfo _0024nfA;

	public List<FengShenMapEventInfo> MapEvents = new List<FengShenMapEventInfo>();

	public List<FengShenBattleScheduleInfo> BattleScheduleEvents = new List<FengShenBattleScheduleInfo>();

	public List<int> SelectedAssists = new List<int>();

	public int Round
	{
		[CompilerGenerated]
		get
		{
			return _0024IfA;
		}
		[CompilerGenerated]
		set
		{
			_0024IfA = value;
		}
	}

	public int Loop
	{
		[CompilerGenerated]
		get
		{
			return _0024jfA;
		}
		[CompilerGenerated]
		set
		{
			_0024jfA = value;
		}
	}

	public int Schedule
	{
		[CompilerGenerated]
		get
		{
			return _0024JfA;
		}
		[CompilerGenerated]
		set
		{
			_0024JfA = value;
		}
	}

	public int ChiefId
	{
		[CompilerGenerated]
		get
		{
			return _0024kfA;
		}
		[CompilerGenerated]
		set
		{
			_0024kfA = value;
		}
	}

	public int AssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024KfA;
		}
		[CompilerGenerated]
		set
		{
			_0024KfA = value;
		}
	}

	public int TeamLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024lfA;
		}
		[CompilerGenerated]
		set
		{
			_0024lfA = value;
		}
	}

	public int Exp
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

	public bool IsBattleWin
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

	public int Gold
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

	public FengShenTrainingInfo TrainingInfo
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
}
