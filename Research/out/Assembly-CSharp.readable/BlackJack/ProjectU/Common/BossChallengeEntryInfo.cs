using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeEntryInfo
{
	[CompilerGenerated]
	private int _0024HAA;

	[CompilerGenerated]
	private int _0024iAA;

	public Dictionary<int, BossChallengeNodeInfo> NodeInfos = new Dictionary<int, BossChallengeNodeInfo>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024HAA;
		}
		[CompilerGenerated]
		private set
		{
			_0024HAA = value;
		}
	}

	public int NowTotalScore
	{
		get
		{
			int num = 0;
			foreach (BossChallengeNodeInfo value in NodeInfos.Values)
			{
				num += value.NodeScore;
			}
			return num;
		}
	}

	public int HistoryMaxScore
	{
		[CompilerGenerated]
		get
		{
			return _0024iAA;
		}
		[CompilerGenerated]
		set
		{
			_0024iAA = value;
		}
	}

	public BossChallengeEntryInfo(int p1, BossChallengeNodeInfo p2)
	{
		EntryId = p1;
		NodeInfos.Add(p2.NodeId, p2);
	}

	public BossChallengeEntryInfo(int p1, int p2)
	{
		EntryId = p1;
		HistoryMaxScore = p2;
	}

	public BossChallengeEntryInfo(int p1, int p2, IEnumerable<BossChallengeNodeInfo> p3)
	{
		EntryId = p1;
		HistoryMaxScore = p2;
		foreach (BossChallengeNodeInfo item in p3)
		{
			NodeInfos.Add(item.NodeId, item);
		}
	}

	public BossChallengeEntryInfo(int p1, IEnumerable<BossChallengeNodeInfo> p2)
	{
		EntryId = p1;
		foreach (BossChallengeNodeInfo item in p2)
		{
			NodeInfos.Add(item.NodeId, item);
		}
	}
}
