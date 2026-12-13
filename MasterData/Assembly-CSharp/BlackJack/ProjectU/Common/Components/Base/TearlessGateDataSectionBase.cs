using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TearlessGateDataSectionBase : DataSection
{
	[CompilerGenerated]
	private TearlessGateGameInfo _0024HQb;

	[CompilerGenerated]
	private int _0024iQb;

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
			return _0024HQb;
		}
		[CompilerGenerated]
		set
		{
			_0024HQb = value;
		}
	}

	public int WeeklyCompleteTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024iQb;
		}
		[CompilerGenerated]
		set
		{
			_0024iQb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_TearlessGate;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
	}
}
