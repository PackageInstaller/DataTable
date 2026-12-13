using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FengShenFinalStatisticsInfo
{
	[CompilerGenerated]
	private bool _0024vfA;

	[CompilerGenerated]
	private int _0024VfA;

	[CompilerGenerated]
	private int _0024wfA;

	[CompilerGenerated]
	private int _0024WfA;

	public List<int> SelectedAssists = new List<int>();

	public Dictionary<FengShenTrainingPropertyType, int> TrainingProperties = new Dictionary<FengShenTrainingPropertyType, int>();

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024vfA;
		}
		[CompilerGenerated]
		set
		{
			_0024vfA = value;
		}
	}

	public int RoundId
	{
		[CompilerGenerated]
		get
		{
			return _0024VfA;
		}
		[CompilerGenerated]
		set
		{
			_0024VfA = value;
		}
	}

	public int ChiefId
	{
		[CompilerGenerated]
		get
		{
			return _0024wfA;
		}
		[CompilerGenerated]
		set
		{
			_0024wfA = value;
		}
	}

	public int TeamLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024WfA;
		}
		[CompilerGenerated]
		set
		{
			_0024WfA = value;
		}
	}
}
