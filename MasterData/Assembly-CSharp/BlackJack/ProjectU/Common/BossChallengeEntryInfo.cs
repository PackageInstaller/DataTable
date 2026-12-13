using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeEntryInfo
{
	[CompilerGenerated]
	private int _0024MaA;

	[CompilerGenerated]
	private int _0024naA;

	public Dictionary<int, BossChallengeNodeInfo> NodeInfos = new Dictionary<int, BossChallengeNodeInfo>();

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024MaA;
		}
		[CompilerGenerated]
		private set
		{
			_0024MaA = value;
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
			return _0024naA;
		}
		[CompilerGenerated]
		set
		{
			_0024naA = value;
		}
	}

	public BossChallengeEntryInfo(int _1, BossChallengeNodeInfo _1)
	{
		EntryId = _1;
		NodeInfos.Add(_1.NodeId, _1);
	}

	public BossChallengeEntryInfo(int _1, int _1)
	{
		EntryId = _1;
		HistoryMaxScore = _1;
	}

	public BossChallengeEntryInfo(int _1, int _1, IEnumerable<BossChallengeNodeInfo> _1)
	{
		EntryId = _1;
		HistoryMaxScore = _1;
		foreach (BossChallengeNodeInfo item in _1)
		{
			NodeInfos.Add(item.NodeId, item);
		}
	}

	public BossChallengeEntryInfo(int _1, IEnumerable<BossChallengeNodeInfo> _1)
	{
		EntryId = _1;
		foreach (BossChallengeNodeInfo item in _1)
		{
			NodeInfos.Add(item.NodeId, item);
		}
	}
}
