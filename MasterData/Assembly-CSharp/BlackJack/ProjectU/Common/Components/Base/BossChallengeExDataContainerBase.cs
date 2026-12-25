using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BossChallengeExDataContainerBase : IBossChallengeExDataContainerBase
{
	private BossChallengeExDataSectionBase _0024hsb;

	public virtual void _0024AFD(BossChallengeExDataSectionBase p1)
	{
		_0024hsb = p1;
	}

	public BossChallengeExEntryInfo _0024Nve(int p1)
	{
		return _0024hsb._0024xvc(p1);
	}

	public IEnumerable<BossChallengeExEntryInfo> _0024ove()
	{
		return _0024hsb._0024Xvc();
	}

	public void _0024Ove(int p1, BossChallengeExResultInfo p2, bool p3)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024Nve(p1);
		if (bossChallengeExEntryInfo != null)
		{
			if (p3)
			{
				bossChallengeExEntryInfo.ChallengeBestResult = p2;
				_0024hsb._0024Vvc(p1);
			}
			else
			{
				bossChallengeExEntryInfo.NormalBestResult = p2;
			}
			_0024hsb._0024wHd();
		}
	}

	public BossChallengeExLevelInfo _0024pve(int p1, int p2)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024hsb._0024xvc(p1);
		if (bossChallengeExEntryInfo == null)
		{
			return null;
		}
		if (!bossChallengeExEntryInfo.LevelInfos.TryGetValue(p2, out var value))
		{
			return null;
		}
		return value;
	}

	public bool _0024Pve(int p1, int p2)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024hsb._0024xvc(p1);
		if (bossChallengeExEntryInfo == null)
		{
			return false;
		}
		if (!bossChallengeExEntryInfo.LevelInfos.TryGetValue(p2, out var value))
		{
			return false;
		}
		return value.State == BossChallengeExLevelSate.New;
	}

	public void _0024qve(int p1, int p2, int? p3 = null, IEnumerable<CharSimpleInfo> p4 = null)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024hsb._0024xvc(p1);
		if (bossChallengeExEntryInfo == null || !bossChallengeExEntryInfo.LevelInfos.TryGetValue(p2, out var value))
		{
			return;
		}
		value.State = BossChallengeExLevelSate.Cleared;
		if (p3.HasValue)
		{
			value.RoundNum = p3.Value;
		}
		if (p4 != null)
		{
			value.UsedCharSimpleInfos.Clear();
			foreach (CharSimpleInfo item in p4)
			{
				value.UsedCharSimpleInfos.Add(item);
			}
		}
		_0024hsb._0024wHd();
	}

	public void _0024Qve(int p1, int p2)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024hsb._0024xvc(p1);
		if (bossChallengeExEntryInfo != null && bossChallengeExEntryInfo.LevelInfos.TryGetValue(p2, out var value))
		{
			value._0024QFb();
			_0024hsb._0024wHd();
		}
	}

	public List<int> _0024rve(int p1, List<int> p2)
	{
		List<int> list = new List<int>();
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024hsb._0024xvc(p1);
		if (bossChallengeExEntryInfo == null)
		{
			return list;
		}
		foreach (BossChallengeExLevelInfo value in bossChallengeExEntryInfo.LevelInfos.Values)
		{
			if (p2.Contains(value.Id))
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

	public void _0024Rve(int p1, int p2 = 1)
	{
		BossChallengeExEntryInfo bossChallengeExEntryInfo = _0024hsb._0024xvc(p1);
		if (bossChallengeExEntryInfo != null)
		{
			bossChallengeExEntryInfo.SweepTimes += p2;
			_0024hsb._0024wHd();
		}
	}

	public void _0024sve()
	{
		foreach (BossChallengeExEntryInfo item in _0024hsb._0024Xvc())
		{
			item.SweepTimes = 0;
		}
		_0024hsb._0024wHd();
	}

	public List<int> _0024Sve(ActorSign p1, int p2 = -1)
	{
		List<int> list = new List<int>();
		if (!_0024hsb.SignFormationInfos.TryGetValue(p1, out var value))
		{
			return list;
		}
		foreach (KeyValuePair<int, List<int>> indexFormationInfo in value.IndexFormationInfos)
		{
			if ((p2 == -1 || p2 != indexFormationInfo.Key) && indexFormationInfo.Value != null)
			{
				list.AddRange(indexFormationInfo.Value);
			}
		}
		return list;
	}

	public List<int> _0024tve(ActorSign p1, int p2)
	{
		List<int> list = new List<int>();
		if (!_0024hsb.SignFormationInfos.TryGetValue(p1, out var value))
		{
			return list;
		}
		if (!value.IndexFormationInfos.TryGetValue(p2, out var value2))
		{
			return list;
		}
		if (value2 != null)
		{
			list.AddRange(value2);
		}
		return list;
	}

	public void _0024Tve(ActorSign p1, int p2, bool p3, bool p4, List<int> p5)
	{
		if (p1 == ActorSign.ActorSign_None || p5 == null || p2 < 0)
		{
			return;
		}
		if (!_0024hsb.SignFormationInfos.TryGetValue(p1, out var value))
		{
			value = new BossChallengeExSignFormationInfo();
			_0024hsb.SignFormationInfos.set_Item(p1, value);
		}
		if (!value.IndexFormationInfos.TryGetValue(p2, out var value2))
		{
			value2 = new List<int>();
			value.IndexFormationInfos.set_Item(p2, value2);
		}
		if (p3 & p4)
		{
			value2.Clear();
		}
		foreach (int item in p5)
		{
			if (p3)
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
		_0024hsb._0024wHd();
	}

	public void _0024uve(ActorSign p1, int p2, List<int> p3)
	{
		if (p1 == ActorSign.ActorSign_None || p2 < 0 || p3 == null)
		{
			return;
		}
		_0024Tve(p1, p2, p3: true, p4: true, p3);
		foreach (KeyValuePair<int, List<int>> indexFormationInfo in _0024hsb.SignFormationInfos.get_Item(p1).IndexFormationInfos)
		{
			if (indexFormationInfo.Key == p2)
			{
				continue;
			}
			List<int> value = indexFormationInfo.Value;
			if (value == null)
			{
				continue;
			}
			foreach (int item in p3)
			{
				value.Remove(item);
			}
		}
		_0024hsb._0024wHd();
	}

	public void _0024Uve(ActorSign p1, List<int> p2)
	{
		if (p1 == ActorSign.ActorSign_None || p2 == null || !_0024hsb.SignFormationInfos.TryGetValue(p1, out var value))
		{
			return;
		}
		foreach (KeyValuePair<int, List<int>> indexFormationInfo in value.IndexFormationInfos)
		{
			int key = indexFormationInfo.Key;
			if (p2.Contains(key))
			{
				indexFormationInfo.Value.Clear();
			}
		}
		_0024hsb._0024wHd();
	}
}
