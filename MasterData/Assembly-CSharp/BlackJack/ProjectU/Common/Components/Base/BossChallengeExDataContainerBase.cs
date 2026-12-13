using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BossChallengeExDataContainerBase : IBossChallengeExDataContainerBase
{
	private BossChallengeExDataSectionBase _0024KRb;

	public virtual void _0024YeD(BossChallengeExDataSectionBase _1)
	{
		_0024KRb = _1;
	}

	public BossChallengeExEntryInfo _0024YTe(int _1)
	{
		return _0024KRb._0024cUc(_1);
	}

	public IEnumerable<BossChallengeExEntryInfo> _0024zTe()
	{
		return _0024KRb._0024CUc();
	}

	public void _0024ZTe(int _1, BossChallengeExResultInfo _1, bool _1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024YTe(_1);
		if (bossChallengeExEntryInfo != null)
		{
			if (_1)
			{
				bossChallengeExEntryInfo.ChallengeBestResult = _1;
				_0024KRb._0024AUc(_1);
			}
			else
			{
				bossChallengeExEntryInfo.NormalBestResult = _1;
			}
			_0024KRb._0024uGd();
		}
	}

	public BossChallengeExLevelInfo _0024aue(int _1, int _1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024KRb._0024cUc(_1);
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

	public bool _0024Aue(int _1, int _1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024KRb._0024cUc(_1);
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

	public void _0024bue(int _1, int _1, int? _1 = null, IEnumerable<CharSimpleInfo> _1 = null)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024KRb._0024cUc(_1);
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
		_0024KRb._0024uGd();
	}

	public void _0024Bue(int _1, int _1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024KRb._0024cUc(_1);
		if (bossChallengeExEntryInfo != null && bossChallengeExEntryInfo.LevelInfos.TryGetValue(_1, out var value))
		{
			value._0024Kfb();
			_0024KRb._0024uGd();
		}
	}

	public List<int> _0024cue(int _1, List<int> _1)
	{
		List<int> list = new List<int>();
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024KRb._0024cUc(_1);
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

	public void _0024Cue(int _1, int _1 = 1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024KRb._0024cUc(_1);
		if (bossChallengeExEntryInfo != null)
		{
			bossChallengeExEntryInfo.SweepTimes += _1;
			_0024KRb._0024uGd();
		}
	}

	public void _0024due()
	{
		foreach (BossChallengeExEntryInfo item in _0024KRb._0024CUc())
		{
			item.SweepTimes = 0;
		}
		_0024KRb._0024uGd();
	}

	public List<int> _0024Due(ActorSign _1, int _1 = -1)
	{
		List<int> list = new List<int>();
		if (!_0024KRb.SignFormationInfos.TryGetValue(_1, out var value))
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

	public List<int> _0024eue(ActorSign _1, int _1)
	{
		List<int> list = new List<int>();
		if (!_0024KRb.SignFormationInfos.TryGetValue(_1, out var value))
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

	public void _0024Eue(ActorSign _1, int _1, bool _1, bool _1, List<int> _1)
	{
		if (_1 == ActorSign.ActorSign_None || _1 == null || _1 < 0)
		{
			return;
		}
		if (!_0024KRb.SignFormationInfos.TryGetValue(_1, out var value))
		{
			value = new BossChallengeExSignFormationInfo();
			_0024KRb.SignFormationInfos.set_Item(_1, value);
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
		_0024KRb._0024uGd();
	}

	public void _0024fue(ActorSign _1, int _1, List<int> _1)
	{
		if (_1 == ActorSign.ActorSign_None || _1 < 0 || _1 == null)
		{
			return;
		}
		_0024Eue(_1, _1, _1: true, _1: true, _1);
		foreach (KeyValuePair<int, List<int>> indexFormationInfo in _0024KRb.SignFormationInfos.get_Item(_1).IndexFormationInfos)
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
		_0024KRb._0024uGd();
	}

	public void _0024Fue(ActorSign _1, List<int> _1)
	{
		if (_1 == ActorSign.ActorSign_None || _1 == null || !_0024KRb.SignFormationInfos.TryGetValue(_1, out var value))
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
		_0024KRb._0024uGd();
	}
}
