using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRedPoint(IGamePlayerCompOwner _1) : GamePlayerCompRedPointBase(_1), IGamePlayerCompRedPoint, IGamePlayerCompRedPointBase, IGamePlayerComp, IGamePlayerRedPointBase, IGamePlayerRedPoint
{
	private readonly HashSet<GameFunctionType> _0024reb = new HashSet<GameFunctionType>();

	private readonly Dictionary<GameFunctionType, ErasableRedPointProvider> _0024Reb = new Dictionary<GameFunctionType, ErasableRedPointProvider>(EqualityComparer.m_gameFuncTypeComparer);

	public int m_dailyLoginCount;

	public DateTime m_dailyLoginLastTime;

	protected DateTime m_lastTickTime = DateTime.MinValue;

	private bool _0024seb;

	private IGamePlayerCompBasicCtxBase _0024Seb;

	private IGamePlayerCompDelegateMission _0024teb;

	private IGamePlayerCompBag _0024Teb;

	private IGamePlayerCompPrestige _0024ueb;

	private IGamePlayerCompOperationalActivity _0024Ueb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Reb.Clear();
		_0024reb.Clear();
		_0024teb = _0024fQB()._0024ypD<IGamePlayerCompDelegateMission>("DelegateMission");
		_0024Teb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024ueb = _0024fQB()._0024ypD<IGamePlayerCompPrestige>("Prestige");
		_0024Ueb = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivity>("OperationalActivity");
		_0024Seb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024teb.EventOnAddNewUnlockDelegateMission += (int num) =>
		{
			_0024Xzd(GameFunctionType.GameFunctionType_DelegateMission, num);
		};
		_0024Teb._0024BHD((BagItem bagItem) =>
		{
			if (bagItem.ItemConfig != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll)
			{
				_0024Xzd(GameFunctionType.GameFunctionType_EquipEnhantment, bagItem.InstanceId.GetHashCode());
			}
		}, ItemType.ItemType_EnchantmentScroll, 0);
		return true;
	}

	public override string GetName()
	{
		return "RedPoint";
	}

	public void _0024cjB(BagItem _1)
	{
		if (_1.ItemConfig != null && _1.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll)
		{
			_0024Xzd(GameFunctionType.GameFunctionType_EquipEnhantment, _1.InstanceId.GetHashCode());
		}
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		DateTime dateTime = _0024Seb._0024NTd();
		if (m_lastTickTime < dateTime)
		{
			DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(dateTime);
			DateTime dateTime2 = ((m_lastTickTime == DateTime.MinValue) ? initialTimeInOneDay : TimeCaculate.GetInitialTimeInOneDay(m_lastTickTime.AddMilliseconds(-5000.0)));
			m_lastTickTime = ((m_lastTickTime == DateTime.MinValue) ? dateTime.AddMilliseconds(5000.0) : m_lastTickTime.AddMilliseconds(5000.0));
			if (dateTime2 != initialTimeInOneDay)
			{
				_0024CjB();
			}
		}
	}

	public bool _0024Uzd(GameFunctionType _1, int _1 = 0)
	{
		bool flag = false;
		if (_1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			if (_1 <= 0)
			{
				return false;
			}
			flag = _0024DjB(_1)._0024ozd(_1);
		}
		else
		{
			flag = _0024DjB(_1)._0024ozd(_1);
		}
		if (flag)
		{
			_0024seb = true;
		}
		return flag;
	}

	public bool _0024vzd(GameFunctionType _1, int _1 = 0, int _1 = 0)
	{
		if (_1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			return _0024EjB(_1, _1);
		}
		return _0024DjB(_1)._0024Nzd(_1);
	}

	public bool _0024Vzd(GameFunctionType _1)
	{
		return _0024DjB(_1)._0024Pzd();
	}

	public void _0024wzd(GameFunctionType _1)
	{
		_0024DjB(_1)._0024qzd();
		_0024seb = true;
	}

	public RedPointPersistenceData _0024Wzd()
	{
		if (!_0024seb)
		{
			return null;
		}
		RedPointPersistenceData redPointPersistenceData = new RedPointPersistenceData();
		if (_0024reb.Count > 0)
		{
			foreach (GameFunctionType item in _0024reb)
			{
				redPointPersistenceData.m_simplestRedPoints.Add((int)item);
			}
		}
		if (_0024Reb.Count > 0)
		{
			foreach (KeyValuePair<GameFunctionType, ErasableRedPointProvider> item2 in _0024Reb)
			{
				List<int> list = new List<int>();
				foreach (int item3 in item2.Value._0024pzd())
				{
					list.Add(item3);
				}
				redPointPersistenceData.m_redPointsBySet.Add((int)item2.Key, list);
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				Dictionary<int, int>.Enumerator enumerator4 = item2.Value._0024bjB();
				while (enumerator4.MoveNext())
				{
					dictionary.Add(enumerator4.Current.Key, enumerator4.Current.Value);
				}
				redPointPersistenceData.m_mapredPointsBySet.Add((int)item2.Key, dictionary);
				Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
				Dictionary<int, List<int>>.Enumerator enumerator5 = item2.Value._0024BjB();
				while (enumerator5.MoveNext())
				{
					dictionary2.Add(enumerator5.Current.Key, enumerator5.Current.Value);
				}
				redPointPersistenceData.m_mapListredPointsBySet.Add((int)item2.Key, dictionary2);
			}
		}
		redPointPersistenceData.m_dailyLoginCount = m_dailyLoginCount;
		redPointPersistenceData.m_dailyLoginLastTime = m_dailyLoginLastTime;
		_0024seb = false;
		return redPointPersistenceData;
	}

	public void _0024xzd(RedPointPersistenceData _1)
	{
		if (_1.m_simplestRedPoints != null && _1.m_simplestRedPoints.Count > 0)
		{
			_0024reb.Clear();
			foreach (int simplestRedPoint in _1.m_simplestRedPoints)
			{
				if (Enum.IsDefined(typeof(GameFunctionType), simplestRedPoint))
				{
					_0024reb.Add((GameFunctionType)simplestRedPoint);
				}
			}
		}
		_0024Reb.Clear();
		if (_1.m_redPointsBySet != null && _1.m_redPointsBySet.Count > 0)
		{
			foreach (KeyValuePair<int, List<int>> item in _1.m_redPointsBySet)
			{
				if (!Enum.IsDefined(typeof(GameFunctionType), item.Key))
				{
					continue;
				}
				ErasableRedPointProvider erasableRedPointProvider = new ErasableRedPointProvider();
				foreach (int item2 in item.Value)
				{
					erasableRedPointProvider._0024Ozd(item2);
				}
				_0024Reb.Add((GameFunctionType)item.Key, erasableRedPointProvider);
			}
		}
		if (_1.m_mapredPointsBySet != null && _1.m_mapredPointsBySet.Count > 0)
		{
			foreach (KeyValuePair<int, Dictionary<int, int>> item3 in _1.m_mapredPointsBySet)
			{
				if (!Enum.IsDefined(typeof(GameFunctionType), item3.Key))
				{
					continue;
				}
				ErasableRedPointProvider value = null;
				if (!_0024Reb.TryGetValue((GameFunctionType)item3.Key, out value))
				{
					value = new ErasableRedPointProvider();
					_0024Reb.Add((GameFunctionType)item3.Key, value);
				}
				foreach (KeyValuePair<int, int> item4 in item3.Value)
				{
					value._0024szd(item4.Key, item4.Value);
				}
			}
		}
		if (_1.m_mapListredPointsBySet != null && _1.m_mapListredPointsBySet.Count > 0)
		{
			foreach (KeyValuePair<int, Dictionary<int, List<int>>> item5 in _1.m_mapListredPointsBySet)
			{
				if (!Enum.IsDefined(typeof(GameFunctionType), item5.Key))
				{
					continue;
				}
				ErasableRedPointProvider value2 = null;
				if (!_0024Reb.TryGetValue((GameFunctionType)item5.Key, out value2))
				{
					value2 = new ErasableRedPointProvider();
					_0024Reb.Add((GameFunctionType)item5.Key, value2);
				}
				foreach (KeyValuePair<int, List<int>> item6 in item5.Value)
				{
					value2._0024uzd(item6.Key, item6.Value);
				}
			}
		}
		m_dailyLoginCount = _1.m_dailyLoginCount;
		m_dailyLoginLastTime = _1.m_dailyLoginLastTime;
		_0024seb = false;
		_0024CjB();
	}

	private void _0024CjB()
	{
		_0024djB();
		_0024ejB();
		_0024gjB();
	}

	private void _0024djB()
	{
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(m_dailyLoginLastTime);
		DateTime initialTimeInOneDay2 = TimeCaculate.GetInitialTimeInOneDay(_0024Seb._0024NTd());
		m_dailyLoginCount = ((initialTimeInOneDay != initialTimeInOneDay2) ? 1 : (m_dailyLoginCount + 1));
		m_dailyLoginLastTime = _0024Seb._0024NTd();
		_0024seb = true;
	}

	public bool _0024Xzd(GameFunctionType _1, int _1 = 0)
	{
		bool flag = false;
		if (_1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			if (_1 <= 0)
			{
				return false;
			}
			flag = _0024DjB(_1)._0024Ozd(_1);
		}
		else
		{
			flag = _0024DjB(_1)._0024Ozd(_1);
		}
		if (flag)
		{
			_0024seb = true;
		}
		return flag;
	}

	public void _0024yzd(GameFunctionType _1)
	{
		_0024DjB(_1)._0024Qzd();
		_0024seb = true;
	}

	public void _0024Yzd(GameFunctionType _1, int _1, int _1)
	{
		if (_0024DjB(_1)._0024szd(_1, _1))
		{
			_0024seb = true;
		}
	}

	public bool _0024zzd(GameFunctionType _1, int _1)
	{
		if (_0024DjB(_1)._0024rzd(_1))
		{
			_0024seb = true;
			return true;
		}
		return false;
	}

	public bool _0024Zzd(GameFunctionType _1, int _1, out int _1)
	{
		return _0024DjB(_1)._0024Rzd(_1, out _1);
	}

	public void _0024aZd(GameFunctionType _1)
	{
		_0024DjB(_1)._0024Szd();
		_0024seb = true;
	}

	public void _0024AZd(GameFunctionType _1, int _1, List<int> _1)
	{
		if (_0024DjB(_1)._0024uzd(_1, _1))
		{
			_0024seb = true;
		}
	}

	public bool _0024bZd(GameFunctionType _1, int _1)
	{
		if (_0024DjB(_1)._0024tzd(_1))
		{
			_0024seb = true;
			return true;
		}
		return false;
	}

	public bool _0024BZd(GameFunctionType _1, int _1, out List<int> _1)
	{
		return _0024DjB(_1)._0024Tzd(_1, out _1);
	}

	public bool _0024cZd(GameFunctionType _1, int _1, int _1)
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024DjB(_1);
		erasableRedPointProvider._0024Tzd(_1, out var _2);
		if (_2 == null)
		{
			_2 = new List<int> { _1 };
			erasableRedPointProvider._0024uzd(_1, _2);
			_0024seb = true;
			return true;
		}
		if (!_2.Contains(_1))
		{
			_2.Add(_1);
			_0024seb = true;
			return true;
		}
		return false;
	}

	public bool _0024CZd(GameFunctionType _1, int _1, int _1)
	{
		if (_0024BZd(_1, _1, out var _2))
		{
			return _2.Contains(_1);
		}
		return false;
	}

	private IErasableRedPointProvider _0024DjB(GameFunctionType _1)
	{
		if (!_0024Reb.TryGetValue(_1, out var value))
		{
			value = new ErasableRedPointProvider();
			_0024Reb.Add(_1, value);
		}
		return value;
	}

	private void _0024ejB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024DjB(GameFunctionType.GameFunctionType_DelegateMission);
		if (!erasableRedPointProvider._0024Pzd())
		{
			return;
		}
		List<int> list = new List<int>();
		list.AddRange(erasableRedPointProvider._0024pzd());
		foreach (int item in list)
		{
			if (!_0024teb._0024AqD(item))
			{
				erasableRedPointProvider._0024ozd(item);
			}
		}
	}

	private bool _0024EjB(int _1 = 0, int _1 = 0)
	{
		if (_1 == 0 && _1 == 0)
		{
			foreach (ILBProcessingDelegateMissionBase item in _0024teb._0024wPD())
			{
				if (item._0024XqD())
				{
					return true;
				}
			}
			foreach (KeyValuePair<int, ConfigDataDistrictInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
			{
				if (_0024fjB((DistrictType)item2.Value.ID))
				{
					return true;
				}
			}
		}
		else if (_1 > 0 && _1 == 0)
		{
			if (Enum.IsDefined(typeof(DistrictType), _1))
			{
				return _0024fjB((DistrictType)_1);
			}
		}
		else if (_1 > 0)
		{
			return _0024DjB(GameFunctionType.GameFunctionType_DelegateMission)._0024Nzd(_1);
		}
		return false;
	}

	private bool _0024fjB(DistrictType _1)
	{
		if (!_0024ueb._0024jxD(_1))
		{
			return false;
		}
		foreach (int item in _0024DjB(GameFunctionType.GameFunctionType_DelegateMission)._0024pzd())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			if (configDataDelegateMissionInfo != null && configDataDelegateMissionInfo.District == _1)
			{
				return true;
			}
		}
		return false;
	}

	private void _0024FjB(int _1)
	{
		_0024Xzd(GameFunctionType.GameFunctionType_DelegateMission, _1);
	}

	private void _0024gjB()
	{
		_0024GjB();
		_0024hjB();
		_0024HjB();
		_0024ijB();
	}

	private void _0024GjB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024DjB(GameFunctionType.GameFunctionType_OperationalActivity);
		if (!erasableRedPointProvider._0024Pzd())
		{
			return;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024Ueb._0024tYD();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(item._0024QIe().PanelParam);
			list.Add(item._0024pIe());
			if (m_dailyLoginCount == 1 && configDataOperationalPanelParam != null && configDataOperationalPanelParam.RedMark == OperationalRedmarkType.OperationalRedmarkType_Daily)
			{
				list2.Add(item._0024pIe());
			}
		}
		if (_0024IjB())
		{
			list.Add(-100);
		}
		IEnumerable<int> enumerable2 = erasableRedPointProvider._0024pzd();
		List<int> list3 = new List<int>();
		foreach (int item2 in enumerable2)
		{
			if (!list.Contains(item2))
			{
				list3.Add(item2);
			}
		}
		for (int i = 0; i < list2.Count; i++)
		{
			if (!list3.Contains(list2.get_Item(i)))
			{
				list3.Add(list2.get_Item(i));
			}
		}
		foreach (int item3 in list3)
		{
			_0024Uzd(GameFunctionType.GameFunctionType_OperationalActivity, item3);
			_0024bZd(GameFunctionType.GameFunctionType_OperationalActivity, item3);
		}
	}

	private void _0024hjB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024DjB(GameFunctionType.GameFunctionType_BackFlowActivity);
		if (!erasableRedPointProvider._0024Pzd())
		{
			return;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024Ueb._0024tYD();
		List<int> list = new List<int>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (item._0024QIe().ActivityType != OperationalActivityType.OperationalActivityType_BackFlow)
			{
				continue;
			}
			foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item2 in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
			{
				if (item2.Value.BackFlowID == item._0024pIe())
				{
					list.Add(item2.Value.ID);
				}
			}
			break;
		}
		IEnumerable<int> enumerable2 = erasableRedPointProvider._0024pzd();
		List<int> list2 = new List<int>();
		foreach (int item3 in enumerable2)
		{
			if (!list.Contains(item3))
			{
				list2.Add(item3);
			}
		}
		foreach (int item4 in list2)
		{
			_0024Uzd(GameFunctionType.GameFunctionType_BackFlowActivity, item4);
		}
	}

	private void _0024HjB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024DjB(GameFunctionType.GameFunctionType_ShareActivity);
		if (!erasableRedPointProvider._0024Pzd())
		{
			return;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024Ueb._0024tYD();
		List<int> list = new List<int>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (item._0024QIe().ActivityType == OperationalActivityType.OperationalActivityType_ShareActivity)
			{
				int num = ((item._0024QIe().OperationalActivityParms != null && item._0024QIe().OperationalActivityParms.Count > 0) ? item._0024QIe().OperationalActivityParms.get_Item(0).P1 : (-1));
				if (num > 0)
				{
					list.Add(num);
				}
			}
		}
		IEnumerable<int> enumerable2 = erasableRedPointProvider._0024pzd();
		List<int> list2 = new List<int>();
		foreach (int item2 in enumerable2)
		{
			if (!list.Contains(item2))
			{
				list2.Add(item2);
			}
		}
		foreach (int item3 in list2)
		{
			_0024Uzd(GameFunctionType.GameFunctionType_ShareActivity, item3);
		}
	}

	private void _0024ijB()
	{
		SpringMusicDataHelper.CheckAllSpringMusicSongFlags();
	}

	private bool _0024IjB()
	{
		WebInfoShowControl webInfoShowControl = _0024Ueb._0024wyd();
		if (webInfoShowControl == null)
		{
			return false;
		}
		if (_0024Seb._0024NTd() >= webInfoShowControl.BeginTime)
		{
			return _0024Seb._0024NTd() <= webInfoShowControl.EndTime;
		}
		return false;
	}
}
