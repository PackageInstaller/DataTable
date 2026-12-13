using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BossChallengeExDataContainerBase : IBossChallengeExDataContainerBase
{
	private BossChallengeExDataSectionBase _0024oOb;

	public virtual void _0024bZd(BossChallengeExDataSectionBase _1)
	{
		_0024oOb = _1;
	}

	public BossChallengeExEntryInfo _0024ENe(int _1)
	{
		return _0024oOb._0024hqc(_1);
	}

	public IEnumerable<BossChallengeExEntryInfo> _0024fNe()
	{
		return _0024oOb._0024Hqc();
	}

	public void _0024FNe(int _1, BossChallengeExResultInfo _1, bool _1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024ENe(_1);
		if (bossChallengeExEntryInfo != null)
		{
			if (_1)
			{
				bossChallengeExEntryInfo.ChallengeBestResult = _1;
				_0024oOb._0024Fqc(_1);
			}
			else
			{
				bossChallengeExEntryInfo.NormalBestResult = _1;
			}
			_0024oOb._0024scd();
		}
	}

	public BossChallengeExLevelInfo _0024gNe(int _1, int _1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024oOb._0024hqc(_1);
		if (bossChallengeExEntryInfo == null)
		{
			return null;
		}
		if (!bossChallengeExEntryInfo.LevelInfos.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024GNe(int _1, int _1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024oOb._0024hqc(_1);
		if (bossChallengeExEntryInfo == null)
		{
			return false;
		}
		if (!bossChallengeExEntryInfo.LevelInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.State == BossChallengeExLevelSate.New;
	}

	public void _0024hNe(int _1, int _1, int? _1 = null, IEnumerable<CharSimpleInfo> _1 = null)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024oOb._0024hqc(_1);
		if (bossChallengeExEntryInfo == null || !bossChallengeExEntryInfo.LevelInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		value.State = BossChallengeExLevelSate.Cleared;
		if (_1.HasValue)
		{
			value.RoundNum = _1.Value;
		}
		if (_1 != null)
		{
			value.UsedCharSimpleInfos.Clear();
			foreach (CharSimpleInfo item in _1)
			{
				value.UsedCharSimpleInfos.Add(item);
			}
		}
		_0024oOb._0024scd();
	}

	public void _0024HNe(int _1, int _1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024oOb._0024hqc(_1);
		if (bossChallengeExEntryInfo != null && bossChallengeExEntryInfo.LevelInfos.TryGetValue(_1, out var value))
		{
			value._0024jfb();
			_0024oOb._0024scd();
		}
	}

	public List<int> _0024iNe(int _1, List<int> _1)
	{
		List<int> list = new List<int>();
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024oOb._0024hqc(_1);
		if (bossChallengeExEntryInfo == null)
		{
			return list;
		}
		foreach (BossChallengeExLevelInfo value in bossChallengeExEntryInfo.LevelInfos.Values)
		{
			if (_1.Contains(value.Id))
			{
				continue;
			}
			foreach (CharSimpleInfo usedCharSimpleInfo in value.UsedCharSimpleInfos)
			{
				list.Add(usedCharSimpleInfo.CharId);
			}
		}
		return list;
	}

	public void _0024INe(int _1, int _1 = 1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024oOb._0024hqc(_1);
		if (bossChallengeExEntryInfo != null)
		{
			bossChallengeExEntryInfo.SweepTimes += _1;
			_0024oOb._0024scd();
		}
	}

	public void _0024jNe()
	{
		foreach (BossChallengeExEntryInfo item in _0024oOb._0024Hqc())
		{
			item.SweepTimes = 0;
		}
		_0024oOb._0024scd();
	}

	public List<int> _0024JNe(ActorSign _1, int _1 = -1)
	{
		List<int> list = new List<int>();
		if (!_0024oOb.SignFormationInfos.TryGetValue(_1, out var value))
		{
			return list;
		}
		foreach (KeyValuePair<int, List<int>> indexFormationInfo in value.IndexFormationInfos)
		{
			if ((_1 == -1 || _1 != indexFormationInfo.Key) && indexFormationInfo.Value != null)
			{
				list.AddRange(indexFormationInfo.Value);
			}
		}
		return list;
	}

	public List<int> _0024kNe(ActorSign _1, int _1)
	{
		List<int> list = new List<int>();
		if (!_0024oOb.SignFormationInfos.TryGetValue(_1, out var value))
		{
			return list;
		}
		if (!value.IndexFormationInfos.TryGetValue(_1, out var value2))
		{
			return list;
		}
		if (value2 != null)
		{
			list.AddRange(value2);
		}
		return list;
	}

	public void _0024KNe(ActorSign _1, int _1, bool _1, bool _1, List<int> _1)
	{
		if (_1 == ActorSign.ActorSign_None || _1 == null || _1 < 0)
		{
			return;
		}
		if (!_0024oOb.SignFormationInfos.TryGetValue(_1, out var value))
		{
			value = new BossChallengeExSignFormationInfo();
			_0024oOb.SignFormationInfos.set_Item(_1, value);
		}
		if (!value.IndexFormationInfos.TryGetValue(_1, out var value2))
		{
			value2 = new List<int>();
			value.IndexFormationInfos.set_Item(_1, value2);
		}
		if (_1 & _1)
		{
			value2.Clear();
		}
		foreach (int item in _1)
		{
			if (_1)
			{
				if (!value2.Contains(item))
				{
					value2.Add(item);
				}
			}
			else
			{
				value2.Remove(item);
			}
		}
		_0024oOb._0024scd();
	}

	public void _0024lNe(ActorSign _1, int _1, List<int> _1)
	{
		if (_1 == ActorSign.ActorSign_None || _1 < 0 || _1 == null)
		{
			return;
		}
		_0024KNe(_1, _1, _1: true, _1: true, _1);
		foreach (KeyValuePair<int, List<int>> indexFormationInfo in _0024oOb.SignFormationInfos.get_Item(_1).IndexFormationInfos)
		{
			if (indexFormationInfo.Key == _1)
			{
				continue;
			}
			List<int> value = indexFormationInfo.Value;
			if (value == null)
			{
				continue;
			}
			foreach (int item in _1)
			{
				value.Remove(item);
			}
		}
		_0024oOb._0024scd();
	}

	public void _0024LNe(ActorSign _1, List<int> _1)
	{
		if (_1 == ActorSign.ActorSign_None || _1 == null || !_0024oOb.SignFormationInfos.TryGetValue(_1, out var value))
		{
			return;
		}
		foreach (KeyValuePair<int, List<int>> indexFormationInfo in value.IndexFormationInfos)
		{
			int key = indexFormationInfo.Key;
			if (_1.Contains(key))
			{
				indexFormationInfo.Value.Clear();
			}
		}
		_0024oOb._0024scd();
	}
}
