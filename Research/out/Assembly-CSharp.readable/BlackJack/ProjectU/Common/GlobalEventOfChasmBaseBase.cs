using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class GlobalEventOfChasmBaseBase : IGlobalEventOfChasmBase
{
	protected int m_chasmId;

	protected List<IChasmNodeBase> m_nodes = new List<IChasmNodeBase>();

	protected DateTime m_startTime;

	protected DateTime m_endTime;

	protected long m_currentPoint;

	private List<int> _0024jDA = new List<int>(30);

	public IEnumerable<IChasmNodeBase> _0024AId()
	{
		return m_nodes;
	}

	public IChasmNodeBase _0024bId(int p1)
	{
		return m_nodes.Find((IChasmNodeBase chasmNodeBase) => chasmNodeBase._0024uid() == p1);
	}

	public int _0024BId()
	{
		long num = _0024DId().MaxPoint;
		int num2 = (int)(_0024cId() * 100 / num);
		if (num2 > 100)
		{
			num2 = 100;
		}
		else if (num2 < 0)
		{
			num2 = 0;
		}
		return num2;
	}

	public long _0024cId()
	{
		return m_currentPoint;
	}

	public DateTime _0024CId()
	{
		return m_startTime;
	}

	public DateTime _0024dId()
	{
		return m_endTime;
	}

	public ConfigDataChasmInfo _0024DId()
	{
		return ConfigDataLoader.Instance.GetConfigDataChasmInfo(m_chasmId);
	}

	public List<int> _0024eId()
	{
		_0024jDA.Clear();
		foreach (IChasmNodeBase item in _0024AId())
		{
			if (!item._0024Uid())
			{
				continue;
			}
			foreach (int effect in item._0024tid().EffectList)
			{
				ConfigDataGlobalEventEffectInfo v = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(effect);
				if (v == null)
				{
					continue;
				}
				if (v.ReplaceRule == GlobalEventEffectReplaceRule.GlobalEventEffectReplaceRule_Overlap)
				{
					_0024jDA.Add(effect);
				}
				else
				{
					if (v.ReplaceRule != GlobalEventEffectReplaceRule.GlobalEventEffectReplaceRule_Priority)
					{
						continue;
					}
					int num = _0024jDA.FindIndex((int p1) =>
					{
						ConfigDataGlobalEventEffectInfo configDataGlobalEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(p1);
						return configDataGlobalEventEffectInfo != null && configDataGlobalEventEffectInfo.EffectType == v.EffectType;
					});
					if (num >= 0)
					{
						if (ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(_0024jDA.get_Item(num)).Priority < v.Priority)
						{
							_0024jDA.RemoveAt(num);
							_0024jDA.Add(effect);
						}
					}
					else
					{
						_0024jDA.Add(effect);
					}
				}
			}
		}
		return _0024jDA;
	}

	public DateTime? _0024EId(IChasmNodeBase p1)
	{
		DateTime p2 = _0024CId();
		if (p1 == null)
		{
			return null;
		}
		if (p1._0024tid().ChasmNodeOpenCond.Count > 0 && p1._0024tid().ChasmNodeOpenCond.get_Item(0).OpenCondType == ChasmNodeOpenCondType.ChasmNodeOpenCondType_SystemPoint)
		{
			int point = p1._0024tid().ChasmNodeOpenCond.get_Item(0).P1;
			KeyValuePair<int, ConfigDataChasmPointInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataChasmPointInfo().FirstOrDefault((KeyValuePair<int, ConfigDataChasmPointInfo> keyValuePair2) => keyValuePair2.Value.SystemPoint == point);
			if (keyValuePair.Value != null)
			{
				int key = keyValuePair.Key;
				return UnnaturalTimeCalculator._0024bNb(p2).AddDays(key);
			}
		}
		return null;
	}

	public bool _0024fId(DateTime p1)
	{
		DateTime? dateTime = _0024FId();
		if (dateTime.HasValue)
		{
			return p1 >= dateTime.Value;
		}
		return false;
	}

	public DateTime? _0024FId()
	{
		foreach (IChasmNodeBase item in _0024AId())
		{
			if (item._0024Uid() && item._0024Xid())
			{
				return item._0024yid();
			}
		}
		return null;
	}

	public int _0024gId()
	{
		return m_chasmId;
	}

	public bool _0024GId(DateTime p1)
	{
		return p1 >= _0024dId();
	}

	public void _0024hId(int p1, string p2)
	{
		if (_0024bId(p1) is IChasmNodeOfBossBase chasmNodeOfBossBase)
		{
			chasmNodeOfBossBase._0024zid(p2);
		}
	}

	protected IChasmNodeBase _0024Jhb(int p1, bool p2, DateTime p3, string p4)
	{
		ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(p1);
		if (configDataChasmNodeInfo == null)
		{
			return null;
		}
		IChasmNodeBase result = null;
		switch (configDataChasmNodeInfo.NodeType)
		{
		case ChasmNodeType.ChasmNodeType_Information:
		case ChasmNodeType.ChasmNodeType_Reward:
		case ChasmNodeType.ChasmNodeType_Funciton:
			result = new ChasmNodeBase(this, p1, p2, p3);
			break;
		case ChasmNodeType.ChasmNodeType_BossReward:
			result = new ChasmNodeOfBossBase(this, p1, p2, p3, p4);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case ChasmNodeType.ChasmNodeType_None:
			break;
		}
		return result;
	}
}
