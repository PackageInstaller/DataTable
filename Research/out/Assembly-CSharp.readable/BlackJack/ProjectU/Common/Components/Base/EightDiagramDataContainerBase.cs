using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EightDiagramDataContainerBase : IEightDiagramDataContainerBase
{
	private EightDiagramDataSectionBase _0024usb;

	public virtual void _0024iFD(EightDiagramDataSectionBase p1)
	{
		_0024usb = p1;
	}

	public void _0024tYe()
	{
		_0024usb._0024PVc();
	}

	public void _0024TYe(int p1, int p2, bool p3)
	{
		if (!_0024usb.m_fightRecords.TryGetValue(p1, out var value))
		{
			value = new EightDiagramFightRecord
			{
				LevelId = p1
			};
			_0024usb.m_fightRecords.Add(p1, value);
		}
		value.UsedAssistId = p2;
		if (!_0024usb.m_rewardInfos.TryGetValue(p1, out var value2))
		{
			value2 = new EightDiagramRewardInfo
			{
				LevelId = p1
			};
			_0024usb.m_rewardInfos.Add(p1, value2);
		}
		value2.GotNormalReward = true;
		if (p3)
		{
			value2.GotHardReward = true;
		}
		_0024usb._0024wHd();
	}

	public bool _0024uYe(int p1)
	{
		return _0024usb.m_fightRecords.ContainsKey(p1);
	}

	public bool _0024UYe(int p1, int p2)
	{
		foreach (EightDiagramFightRecord value in _0024usb.m_fightRecords.Values)
		{
			if (value.LevelId != p2 && value.UsedAssistId == p1)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> _0024vYe(int p1)
	{
		foreach (EightDiagramFightRecord value in _0024usb.m_fightRecords.Values)
		{
			if (value.LevelId != p1)
			{
				yield return value.UsedAssistId;
			}
		}
	}

	public void _0024VYe(int p1)
	{
		if (_0024usb.m_fightRecords.Remove(p1))
		{
			_0024usb._0024wHd();
		}
	}

	public bool _0024wYe(int p1, bool p2)
	{
		if (!_0024usb.m_rewardInfos.TryGetValue(p1, out var value))
		{
			return false;
		}
		if (!p2)
		{
			return value.GotNormalReward;
		}
		return value.GotHardReward;
	}
}
