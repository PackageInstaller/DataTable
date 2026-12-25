using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BossChallengeDataContainerBase : IBossChallengeDataContainerBase
{
	private BossChallengeDataSectionBase _0024Gsb;

	public virtual void _0024aFD(BossChallengeDataSectionBase p1)
	{
		_0024Gsb = p1;
	}

	public bool _0024Jve(int p1)
	{
		return _0024Gsb._0024Uvc(p1);
	}

	public void _0024kve(int p1)
	{
		_0024Gsb._0024vvc(p1);
	}

	public void _0024Kve(int p1, int p2)
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024Gsb._0024tvc(p1);
		if (bossChallengeEntryInfo != null && bossChallengeEntryInfo.NodeInfos.TryGetValue(p2, out var value))
		{
			value._0024PFb();
			_0024Gsb._0024wHd();
		}
	}

	public bool _0024lve(int p1, int p2, int p3, HashSet<int> p4)
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024Gsb._0024tvc(p1);
		if (bossChallengeEntryInfo == null)
		{
			BossChallengeNodeInfo p5 = new BossChallengeNodeInfo(p2, p3, p4);
			bossChallengeEntryInfo = new BossChallengeEntryInfo(p1, p5);
			_0024Gsb._0024Tvc(bossChallengeEntryInfo);
			return true;
		}
		if (bossChallengeEntryInfo.NodeInfos.TryGetValue(p2, out var value))
		{
			if (value.NodeScore <= p3)
			{
				value.NodeScore = p3;
				value.UsedCharIds.Clear();
				foreach (int item in p4)
				{
					value.UsedCharIds.Add(item);
				}
				_0024Gsb._0024wHd();
				return true;
			}
			return false;
		}
		value = new BossChallengeNodeInfo(p2, p3, p4);
		bossChallengeEntryInfo.NodeInfos.Add(value.NodeId, value);
		_0024Gsb._0024wHd();
		return true;
	}

	public HashSet<int> _0024Lve(int p1, int p2)
	{
		HashSet<int> hashSet = new HashSet<int>();
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024Gsb._0024tvc(p1);
		if (bossChallengeEntryInfo == null)
		{
			return hashSet;
		}
		foreach (BossChallengeNodeInfo value in bossChallengeEntryInfo.NodeInfos.Values)
		{
			if (value.NodeId != p2)
			{
				hashSet.UnionWith(value.UsedCharIds);
			}
		}
		return hashSet;
	}

	public int _0024mve(int p1)
	{
		return _0024Gsb._0024tvc(p1)?.NowTotalScore ?? 0;
	}

	public int _0024Mve(int p1)
	{
		return _0024Gsb._0024uvc(p1);
	}

	public void _0024nve(int p1, int p2)
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024Gsb._0024tvc(p1);
		if (bossChallengeEntryInfo == null)
		{
			bossChallengeEntryInfo = new BossChallengeEntryInfo(p1, p2);
			_0024Gsb._0024Tvc(bossChallengeEntryInfo);
		}
		else if (bossChallengeEntryInfo.HistoryMaxScore < p2)
		{
			bossChallengeEntryInfo.HistoryMaxScore = p2;
			_0024Gsb._0024wHd();
		}
	}
}
