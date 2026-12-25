using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenFinalStatisticsInfo
{
	[CompilerGenerated]
	private bool _0024qFA;

	[CompilerGenerated]
	private int _0024QFA;

	[CompilerGenerated]
	private int _0024rFA;

	[CompilerGenerated]
	private int _0024RFA;

	public List<int> SelectedAssists = new List<int>();

	public Dictionary<FengShenTrainingPropertyType, int> TrainingProperties = new Dictionary<FengShenTrainingPropertyType, int>();

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024qFA;
		}
		[CompilerGenerated]
		set
		{
			_0024qFA = value;
		}
	}

	public int RoundId
	{
		[CompilerGenerated]
		get
		{
			return _0024QFA;
		}
		[CompilerGenerated]
		set
		{
			_0024QFA = value;
		}
	}

	public int ChiefId
	{
		[CompilerGenerated]
		get
		{
			return _0024rFA;
		}
		[CompilerGenerated]
		set
		{
			_0024rFA = value;
		}
	}

	public int TeamLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024RFA;
		}
		[CompilerGenerated]
		set
		{
			_0024RFA = value;
		}
	}
}
