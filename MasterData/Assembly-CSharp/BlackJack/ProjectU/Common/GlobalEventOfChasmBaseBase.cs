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

	private List<int> _0024rdA = new List<int>(30);

	public IEnumerable<IChasmNodeBase> _0024Yhd()
	{
		return m_nodes;
	}

	public IChasmNodeBase _0024zhd(int _1)
	{
		return m_nodes.Find((IChasmNodeBase chasmNodeBase) => chasmNodeBase._0024shd() == _1);
	}

	public int _0024Zhd()
	{
		long num = _0024BHd().MaxPoint;
		int num2 = (int)(_0024aHd() * 100 / num);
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

	public long _0024aHd()
	{
		return m_currentPoint;
	}

	public DateTime _0024AHd()
	{
		return m_startTime;
	}

	public DateTime _0024bHd()
	{
		return m_endTime;
	}

	public ConfigDataChasmInfo _0024BHd()
	{
		return ConfigDataLoader.Instance.GetConfigDataChasmInfo(m_chasmId);
	}

	public List<int> _0024cHd()
	{
		_0024rdA.Clear();
		foreach (IChasmNodeBase item in _0024Yhd())
		{
			if (!item._0024Shd())
			{
				continue;
			}
			foreach (int effect in item._0024rhd().EffectList)
			{
				ConfigDataGlobalEventEffectInfo v = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(effect);
				if (v == null)
				{
					continue;
				}
				if (v.ReplaceRule == GlobalEventEffectReplaceRule.GlobalEventEffectReplaceRule_Overlap)
				{
					_0024rdA.Add(effect);
				}
				else
				{
					if (v.ReplaceRule != GlobalEventEffectReplaceRule.GlobalEventEffectReplaceRule_Priority)
					{
						continue;
					}
					int num = _0024rdA.FindIndex((int num2) =>
					{
						ConfigDataGlobalEventEffectInfo configDataGlobalEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(num2);
						return configDataGlobalEventEffectInfo != null && configDataGlobalEventEffectInfo.EffectType == v.EffectType;
					});
					if (num >= 0)
					{
						if (ConfigDataLoader.Instance.GetConfigDataGlobalEventEffectInfo(_0024rdA.get_Item(num)).Priority < v.Priority)
						{
							_0024rdA.RemoveAt(num);
							_0024rdA.Add(effect);
						}
					}
					else
					{
						_0024rdA.Add(effect);
					}
				}
			}
		}
		return _0024rdA;
	}

	public DateTime? _0024CHd(IChasmNodeBase _1)
	{
		DateTime dateTime = _0024AHd();
		if (_1 == null)
		{
			return null;
		}
		if (_1._0024rhd().ChasmNodeOpenCond.Count > 0 && _1._0024rhd().ChasmNodeOpenCond.get_Item(0).OpenCondType == ChasmNodeOpenCondType.ChasmNodeOpenCondType_SystemPoint)
		{
			int point = _1._0024rhd().ChasmNodeOpenCond.get_Item(0).P1;
			KeyValuePair<int, ConfigDataChasmPointInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataChasmPointInfo().FirstOrDefault((KeyValuePair<int, ConfigDataChasmPointInfo> keyValuePair2) => keyValuePair2.Value.SystemPoint == point);
			if (keyValuePair.Value != null)
			{
				int key = keyValuePair.Key;
				return UnnaturalTimeCalculator._0024vMb(dateTime).AddDays(key);
			}
		}
		return null;
	}

	public bool _0024dHd(DateTime _1)
	{
		DateTime? dateTime = _0024DHd();
		if (dateTime.HasValue)
		{
			return _1 >= dateTime.Value;
		}
		return false;
	}

	public DateTime? _0024DHd()
	{
		foreach (IChasmNodeBase item in _0024Yhd())
		{
			if (item._0024Shd() && item._0024Vhd())
			{
				return item._0024whd();
			}
		}
		return null;
	}

	public int _0024eHd()
	{
		return m_chasmId;
	}

	public bool _0024EHd(DateTime _1)
	{
		return _1 >= _0024bHd();
	}

	public void _0024fHd(int _1, string _1)
	{
		if (_0024zhd(_1) is IChasmNodeOfBossBase chasmNodeOfBossBase)
		{
			chasmNodeOfBossBase._0024xhd(_1);
		}
	}

	protected IChasmNodeBase _0024DGb(int _1, bool _1, DateTime _1, string _1)
	{
		ConfigDataChasmNodeInfo configDataChasmNodeInfo = ConfigDataLoader.Instance.GetConfigDataChasmNodeInfo(_1);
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
			result = new ChasmNodeBase(this, _1, _1, _1);
			break;
		case ChasmNodeType.ChasmNodeType_BossReward:
			result = new ChasmNodeOfBossBase(this, _1, _1, _1, _1);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case ChasmNodeType.ChasmNodeType_None:
			break;
		}
		return result;
	}
}
