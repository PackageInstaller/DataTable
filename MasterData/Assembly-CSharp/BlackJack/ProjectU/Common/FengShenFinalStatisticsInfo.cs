using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenFinalStatisticsInfo
{
	[CompilerGenerated]
	private bool _0024yfA;

	[CompilerGenerated]
	private int _0024YfA;

	[CompilerGenerated]
	private int _0024zfA;

	[CompilerGenerated]
	private int _0024ZfA;

	public List<int> SelectedAssists = new List<int>();

	public Dictionary<FengShenTrainingPropertyType, int> TrainingProperties = new Dictionary<FengShenTrainingPropertyType, int>();

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024yfA;
		}
		[CompilerGenerated]
		set
		{
			_0024yfA = value;
		}
	}

	public int RoundId
	{
		[CompilerGenerated]
		get
		{
			return _0024YfA;
		}
		[CompilerGenerated]
		set
		{
			_0024YfA = value;
		}
	}

	public int ChiefId
	{
		[CompilerGenerated]
		get
		{
			return _0024zfA;
		}
		[CompilerGenerated]
		set
		{
			_0024zfA = value;
		}
	}

	public int TeamLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ZfA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZfA = value;
		}
	}
}
