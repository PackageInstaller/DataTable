using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BossChallengeDataContainerBase : IBossChallengeDataContainerBase
{
	private BossChallengeDataSectionBase _0024NOb;

	public virtual void _0024AZd(BossChallengeDataSectionBase _1)
	{
		_0024NOb = _1;
	}

	public bool _0024ANe(int _1)
	{
		return _0024NOb._0024Eqc(_1);
	}

	public void _0024bNe(int _1)
	{
		_0024NOb._0024fqc(_1);
	}

	public void _0024BNe(int _1, int _1)
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024NOb._0024dqc(_1);
		if (bossChallengeEntryInfo != null && bossChallengeEntryInfo.NodeInfos.TryGetValue(_1, out var value))
		{
			value._0024ifb();
			_0024NOb._0024scd();
		}
	}

	public bool _0024cNe(int _1, int _1, int _1, HashSet<int> _1)
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024NOb._0024dqc(_1);
		if (bossChallengeEntryInfo == null)
		{
			BossChallengeNodeInfo bossChallengeNodeInfo = new BossChallengeNodeInfo(_1, _1, _1);
			bossChallengeEntryInfo = new BossChallengeEntryInfo(_1, bossChallengeNodeInfo);
			_0024NOb._0024Dqc(bossChallengeEntryInfo);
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
				_0024NOb._0024scd();
				return true;
			}
			return false;
		}
		value = new BossChallengeNodeInfo(_1, _1, _1);
		bossChallengeEntryInfo.NodeInfos.Add(value.NodeId, value);
		_0024NOb._0024scd();
		return true;
	}

	public HashSet<int> _0024CNe(int _1, int _1)
	{
		HashSet<int> hashSet = new HashSet<int>();
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024NOb._0024dqc(_1);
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

	public int _0024dNe(int _1)
	{
		return _0024NOb._0024dqc(_1)?.NowTotalScore ?? 0;
	}

	public int _0024DNe(int _1)
	{
		return _0024NOb._0024eqc(_1);
	}

	public void _0024eNe(int _1, int _1)
	{
		BossChallengeEntryInfo bossChallengeEntryInfo = _0024NOb._0024dqc(_1);
		if (bossChallengeEntryInfo == null)
		{
			bossChallengeEntryInfo = new BossChallengeEntryInfo(_1, _1);
			_0024NOb._0024Dqc(bossChallengeEntryInfo);
		}
		else if (bossChallengeEntryInfo.HistoryMaxScore < _1)
		{
			bossChallengeEntryInfo.HistoryMaxScore = _1;
			_0024NOb._0024scd();
		}
	}
}
