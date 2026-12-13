using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BossChallengeDataContainerBase : IBossChallengeDataContainerBase
{
	private BossChallengeDataSectionBase _0024kRb;

	public virtual void _0024yeD(BossChallengeDataSectionBase _1)
	{
		_0024kRb = _1;
	}

	public bool _0024UTe(int _1)
	{
		return _0024kRb._0024Zuc(_1);
	}

	public void _0024vTe(int _1)
	{
		_0024kRb._0024aUc(_1);
	}

	public void _0024VTe(int _1, int _1)
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024kRb._0024yuc(_1);
		if (bossChallengeEntryInfo != null && bossChallengeEntryInfo.NodeInfos.TryGetValue(_1, out var value))
		{
			value._0024Jfb();
			_0024kRb._0024uGd();
		}
	}

	public bool _0024wTe(int _1, int _1, int _1, HashSet<int> _1)
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024kRb._0024yuc(_1);
		if (bossChallengeEntryInfo == null)
		{
			BossChallengeNodeInfo bossChallengeNodeInfo = new BossChallengeNodeInfo(_1, _1, _1);
			bossChallengeEntryInfo = new BossChallengeEntryInfo(_1, bossChallengeNodeInfo);
			_0024kRb._0024Yuc(bossChallengeEntryInfo);
			return true;
		}
		if (bossChallengeEntryInfo.NodeInfos.TryGetValue(_1, out var value))
		{
			if (value.NodeScore <= _1)
			{
				value.NodeScore = _1;
				value.UsedCharIds.Clear();
				foreach (int item in _1)
				{
					value.UsedCharIds.Add(item);
				}
				_0024kRb._0024uGd();
				return true;
			}
			return false;
		}
		value = new BossChallengeNodeInfo(_1, _1, _1);
		bossChallengeEntryInfo.NodeInfos.Add(value.NodeId, value);
		_0024kRb._0024uGd();
		return true;
	}

	public HashSet<int> _0024WTe(int _1, int _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024kRb._0024yuc(_1);
		if (bossChallengeEntryInfo == null)
		{
			return hashSet;
		}
		foreach (BossChallengeNodeInfo value in bossChallengeEntryInfo.NodeInfos.Values)
		{
			if (value.NodeId != _1)
			{
				hashSet.UnionWith(value.UsedCharIds);
			}
		}
		return hashSet;
	}

	public int _0024xTe(int _1)
	{
		return _0024kRb._0024yuc(_1)?.NowTotalScore ?? 0;
	}

	public int _0024XTe(int _1)
	{
		return _0024kRb._0024zuc(_1);
	}

	public void _0024yTe(int _1, int _1)
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024kRb._0024yuc(_1);
		if (bossChallengeEntryInfo == null)
		{
			bossChallengeEntryInfo = new BossChallengeEntryInfo(_1, _1);
			_0024kRb._0024Yuc(bossChallengeEntryInfo);
		}
		else if (bossChallengeEntryInfo.HistoryMaxScore < _1)
		{
			bossChallengeEntryInfo.HistoryMaxScore = _1;
			_0024kRb._0024uGd();
		}
	}
}
