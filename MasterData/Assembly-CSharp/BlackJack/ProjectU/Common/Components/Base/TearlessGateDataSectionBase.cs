using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TearlessGateDataSectionBase : DataSection
{
	[CompilerGenerated]
	private TearlessGateGameInfo _0024bub;

	[CompilerGenerated]
	private int _0024Bub;

	public HashSet<int> WeeklyRewardIdxSet = new HashSet<int>();

	public Dictionary<int, int> m_facultyIdToLevelDict = new Dictionary<int, int>();

	public List<int> m_handbookCollectedItems = new List<int>();

	public List<int> m_handbookReceivedItems = new List<int>();

	public List<int> m_handbookReceivedSerieses = new List<int>();

	public Dictionary<int, List<int>> m_handbookReceivedChapters = new Dictionary<int, List<int>>();

	public TearlessGateGameInfo GameInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bub;
		}
		[CompilerGenerated]
		set
		{
			_0024bub = value;
		}
	}

	public int WeeklyCompleteTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024Bub;
		}
		[CompilerGenerated]
		set
		{
			_0024Bub = value;
		}
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_TearlessGate;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
	}
}
