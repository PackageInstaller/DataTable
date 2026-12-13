using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRedPoint(IGamePlayerCompOwner _1) : GamePlayerCompRedPointBase(_1), IGamePlayerCompRedPoint, IGamePlayerCompRedPointBase, IGamePlayerComp, IGamePlayerRedPointBase, IGamePlayerRedPoint
{
	private readonly HashSet<GameFunctionType> _0024Ucb = new HashSet<GameFunctionType>();

	private readonly Dictionary<GameFunctionType, ErasableRedPointProvider> _0024vcb = new Dictionary<GameFunctionType, ErasableRedPointProvider>(EqualityComparer.m_gameFuncTypeComparer);

	public int m_dailyLoginCount;

	public DateTime m_dailyLoginLastTime;

	protected DateTime m_lastTickTime = DateTime.MinValue;

	private bool _0024Vcb;

	private IGamePlayerCompBasicCtxBase _0024wcb;

	private IGamePlayerCompDelegateMission _0024Wcb;

	private IGamePlayerCompBag _0024xcb;

	private IGamePlayerCompPrestige _0024Xcb;

	private IGamePlayerCompOperationalActivity _0024ycb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024vcb.Clear();
		_0024Ucb.Clear();
		_0024Wcb = _0024kPB()._0024ikD<IGamePlayerCompDelegateMission>("DelegateMission");
		_0024xcb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024Xcb = _0024kPB()._0024ikD<IGamePlayerCompPrestige>("Prestige");
		_0024ycb = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivity>("OperationalActivity");
		_0024wcb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024Wcb.EventOnAddNewUnlockDelegateMission += (int num) =>
		{
			_0024NUd(GameFunctionType.GameFunctionType_DelegateMission, num);
		};
		_0024xcb._0024dCD((BagItem bagItem) =>
		{
			if (bagItem.ItemConfig != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll)
			{
				_0024NUd(GameFunctionType.GameFunctionType_EquipEnhantment, bagItem.InstanceId.GetHashCode());
			}
		}, ItemType.ItemType_EnchantmentScroll, 0);
		return true;
	}

	public override string GetName()
	{
		return "RedPoint";
	}

	public void _0024qiB(BagItem _1)
	{
		if (_1.ItemConfig != null && _1.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll)
		{
			_0024NUd(GameFunctionType.GameFunctionType_EquipEnhantment, _1.InstanceId.GetHashCode());
		}
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		DateTime dateTime = _0024wcb._0024Jpd();
		if (m_lastTickTime < dateTime)
		{
			DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(dateTime);
			DateTime dateTime2 = ((m_lastTickTime == DateTime.MinValue) ? initialTimeInOneDay : TimeCaculate.GetInitialTimeInOneDay(m_lastTickTime.AddMilliseconds(-5000.0)));
			m_lastTickTime = ((m_lastTickTime == DateTime.MinValue) ? dateTime.AddMilliseconds(5000.0) : m_lastTickTime.AddMilliseconds(5000.0));
			if (dateTime2 != initialTimeInOneDay)
			{
				_0024QiB();
			}
		}
	}

	public bool _0024KUd(GameFunctionType _1, int _1 = 0)
	{
		bool flag = false;
		if (_1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			if (_1 <= 0)
			{
				return false;
			}
			flag = _0024RiB(_1)._0024eUd(_1);
		}
		else
		{
			flag = _0024RiB(_1)._0024eUd(_1);
		}
		if (flag)
		{
			_0024Vcb = true;
		}
		return flag;
	}

	public bool _0024lUd(GameFunctionType _1, int _1 = 0, int _1 = 0)
	{
		if (_1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			return _0024SiB(_1, _1);
		}
		return _0024RiB(_1)._0024DUd(_1);
	}

	public bool _0024LUd(GameFunctionType _1)
	{
		return _0024RiB(_1)._0024FUd();
	}

	public void _0024mUd(GameFunctionType _1)
	{
		_0024RiB(_1)._0024gUd();
		_0024Vcb = true;
	}

	public RedPointPersistenceData _0024MUd()
	{
		if (!_0024Vcb)
		{
			return null;
		}
		RedPointPersistenceData redPointPersistenceData = new RedPointPersistenceData();
		if (_0024Ucb.Count > 0)
		{
			foreach (GameFunctionType item in _0024Ucb)
			{
				redPointPersistenceData.m_simplestRedPoints.Add((int)item);
			}
		}
		if (_0024vcb.Count > 0)
		{
			foreach (KeyValuePair<GameFunctionType, ErasableRedPointProvider> item2 in _0024vcb)
			{
				List<int> list = new List<int>();
				foreach (int item3 in item2.Value._0024fUd())
				{
					list.Add(item3);
				}
				redPointPersistenceData.m_redPointsBySet.Add((int)item2.Key, list);
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				Dictionary<int, int>.Enumerator enumerator4 = item2.Value._0024piB();
				while (enumerator4.MoveNext())
				{
					dictionary.Add(enumerator4.Current.Key, enumerator4.Current.Value);
				}
				redPointPersistenceData.m_mapredPointsBySet.Add((int)item2.Key, dictionary);
				Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
				Dictionary<int, List<int>>.Enumerator enumerator5 = item2.Value._0024PiB();
				while (enumerator5.MoveNext())
				{
					dictionary2.Add(enumerator5.Current.Key, enumerator5.Current.Value);
				}
				redPointPersistenceData.m_mapListredPointsBySet.Add((int)item2.Key, dictionary2);
			}
		}
		redPointPersistenceData.m_dailyLoginCount = m_dailyLoginCount;
		redPointPersistenceData.m_dailyLoginLastTime = m_dailyLoginLastTime;
		_0024Vcb = false;
		return redPointPersistenceData;
	}

	public void _0024nUd(RedPointPersistenceData _1)
	{
		if (_1.m_simplestRedPoints != null && _1.m_simplestRedPoints.Count > 0)
		{
			_0024Ucb.Clear();
			foreach (int simplestRedPoint in _1.m_simplestRedPoints)
			{
				if (Enum.IsDefined(typeof(GameFunctionType), simplestRedPoint))
				{
					_0024Ucb.Add((GameFunctionType)simplestRedPoint);
				}
			}
		}
		_0024vcb.Clear();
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
					erasableRedPointProvider._0024EUd(item2);
				}
				_0024vcb.Add((GameFunctionType)item.Key, erasableRedPointProvider);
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
				if (!_0024vcb.TryGetValue((GameFunctionType)item3.Key, out value))
				{
					value = new ErasableRedPointProvider();
					_0024vcb.Add((GameFunctionType)item3.Key, value);
				}
				foreach (KeyValuePair<int, int> item4 in item3.Value)
				{
					value._0024iUd(item4.Key, item4.Value);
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
				if (!_0024vcb.TryGetValue((GameFunctionType)item5.Key, out value2))
				{
					value2 = new ErasableRedPointProvider();
					_0024vcb.Add((GameFunctionType)item5.Key, value2);
				}
				foreach (KeyValuePair<int, List<int>> item6 in item5.Value)
				{
					value2._0024kUd(item6.Key, item6.Value);
				}
			}
		}
		m_dailyLoginCount = _1.m_dailyLoginCount;
		m_dailyLoginLastTime = _1.m_dailyLoginLastTime;
		_0024Vcb = false;
		_0024QiB();
	}

	private void _0024QiB()
	{
		_0024riB();
		_0024siB();
		_0024uiB();
	}

	private void _0024riB()
	{
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(m_dailyLoginLastTime);
		DateTime initialTimeInOneDay2 = TimeCaculate.GetInitialTimeInOneDay(_0024wcb._0024Jpd());
		m_dailyLoginCount = ((initialTimeInOneDay != initialTimeInOneDay2) ? 1 : (m_dailyLoginCount + 1));
		m_dailyLoginLastTime = _0024wcb._0024Jpd();
		_0024Vcb = true;
	}

	public bool _0024NUd(GameFunctionType _1, int _1 = 0)
	{
		bool flag = false;
		if (_1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			if (_1 <= 0)
			{
				return false;
			}
			flag = _0024RiB(_1)._0024EUd(_1);
		}
		else
		{
			flag = _0024RiB(_1)._0024EUd(_1);
		}
		if (flag)
		{
			_0024Vcb = true;
		}
		return flag;
	}

	public void _0024oUd(GameFunctionType _1)
	{
		_0024RiB(_1)._0024GUd();
		_0024Vcb = true;
	}

	public void _0024OUd(GameFunctionType _1, int _1, int _1)
	{
		if (_0024RiB(_1)._0024iUd(_1, _1))
		{
			_0024Vcb = true;
		}
	}

	public bool _0024pUd(GameFunctionType _1, int _1)
	{
		if (_0024RiB(_1)._0024hUd(_1))
		{
			_0024Vcb = true;
			return true;
		}
		return false;
	}

	public bool _0024PUd(GameFunctionType _1, int _1, out int _1)
	{
		return _0024RiB(_1)._0024HUd(_1, out _1);
	}

	public void _0024qUd(GameFunctionType _1)
	{
		_0024RiB(_1)._0024IUd();
		_0024Vcb = true;
	}

	public void _0024QUd(GameFunctionType _1, int _1, List<int> _1)
	{
		if (_0024RiB(_1)._0024kUd(_1, _1))
		{
			_0024Vcb = true;
		}
	}

	public bool _0024rUd(GameFunctionType _1, int _1)
	{
		if (_0024RiB(_1)._0024jUd(_1))
		{
			_0024Vcb = true;
			return true;
		}
		return false;
	}

	public bool _0024RUd(GameFunctionType _1, int _1, out List<int> _1)
	{
		return _0024RiB(_1)._0024JUd(_1, out _1);
	}

	public bool _0024sUd(GameFunctionType _1, int _1, int _1)
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024RiB(_1);
		erasableRedPointProvider._0024JUd(_1, out var _2);
		if (_2 == null)
		{
			_2 = new List<int> { _1 };
			erasableRedPointProvider._0024kUd(_1, _2);
			_0024Vcb = true;
			return true;
		}
		if (!_2.Contains(_1))
		{
			_2.Add(_1);
			_0024Vcb = true;
			return true;
		}
		return false;
	}

	public bool _0024SUd(GameFunctionType _1, int _1, int _1)
	{
		if (_0024RUd(_1, _1, out var _2))
		{
			return _2.Contains(_1);
		}
		return false;
	}

	private IErasableRedPointProvider _0024RiB(GameFunctionType _1)
	{
		if (!_0024vcb.TryGetValue(_1, out var value))
		{
			value = new ErasableRedPointProvider();
			_0024vcb.Add(_1, value);
		}
		return value;
	}

	private void _0024siB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024RiB(GameFunctionType.GameFunctionType_DelegateMission);
		if (!erasableRedPointProvider._0024FUd())
		{
			return;
		}
		List<int> list = new List<int>();
		list.AddRange(erasableRedPointProvider._0024fUd());
		foreach (int item in list)
		{
			if (!_0024Wcb._0024KKD(item))
			{
				erasableRedPointProvider._0024eUd(item);
			}
		}
	}

	private bool _0024SiB(int _1 = 0, int _1 = 0)
	{
		if (_1 == 0 && _1 == 0)
		{
			foreach (ILBProcessingDelegateMissionBase item in _0024Wcb._0024gKD())
			{
				if (item._0024HlD())
				{
					return true;
				}
			}
			foreach (KeyValuePair<int, ConfigDataDistrictInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
			{
				if (_0024tiB((DistrictType)item2.Value.ID))
				{
					return true;
				}
			}
		}
		else if (_1 > 0 && _1 == 0)
		{
			if (Enum.IsDefined(typeof(DistrictType), _1))
			{
				return _0024tiB((DistrictType)_1);
			}
		}
		else if (_1 > 0)
		{
			return _0024RiB(GameFunctionType.GameFunctionType_DelegateMission)._0024DUd(_1);
		}
		return false;
	}

	private bool _0024tiB(DistrictType _1)
	{
		if (!_0024Xcb._0024RRD(_1))
		{
			return false;
		}
		foreach (int item in _0024RiB(GameFunctionType.GameFunctionType_DelegateMission)._0024fUd())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			if (configDataDelegateMissionInfo != null && configDataDelegateMissionInfo.District == _1)
			{
				return true;
			}
		}
		return false;
	}

	private void _0024TiB(int _1)
	{
		_0024NUd(GameFunctionType.GameFunctionType_DelegateMission, _1);
	}

	private void _0024uiB()
	{
		_0024UiB();
		_0024viB();
		_0024ViB();
		_0024wiB();
	}

	private void _0024UiB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024RiB(GameFunctionType.GameFunctionType_OperationalActivity);
		if (!erasableRedPointProvider._0024FUd())
		{
			return;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024ycb._0024BTD();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(item._0024ECe().PanelParam);
			list.Add(item._0024dCe());
			if (m_dailyLoginCount == 1 && configDataOperationalPanelParam != null && configDataOperationalPanelParam.RedMark == OperationalRedmarkType.OperationalRedmarkType_Daily)
			{
				list2.Add(item._0024dCe());
			}
		}
		if (_0024WiB())
		{
			list.Add(-100);
		}
		IEnumerable<int> enumerable2 = erasableRedPointProvider._0024fUd();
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
			_0024KUd(GameFunctionType.GameFunctionType_OperationalActivity, item3);
			_0024rUd(GameFunctionType.GameFunctionType_OperationalActivity, item3);
		}
	}

	private void _0024viB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024RiB(GameFunctionType.GameFunctionType_BackFlowActivity);
		if (!erasableRedPointProvider._0024FUd())
		{
			return;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024ycb._0024BTD();
		List<int> list = new List<int>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (item._0024ECe().ActivityType != OperationalActivityType.OperationalActivityType_BackFlow)
			{
				continue;
			}
			foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item2 in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
			{
				if (item2.Value.BackFlowID == item._0024dCe())
				{
					list.Add(item2.Value.ID);
				}
			}
			break;
		}
		IEnumerable<int> enumerable2 = erasableRedPointProvider._0024fUd();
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
			_0024KUd(GameFunctionType.GameFunctionType_BackFlowActivity, item4);
		}
	}

	private void _0024ViB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024RiB(GameFunctionType.GameFunctionType_ShareActivity);
		if (!erasableRedPointProvider._0024FUd())
		{
			return;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024ycb._0024BTD();
		List<int> list = new List<int>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (item._0024ECe().ActivityType == OperationalActivityType.OperationalActivityType_ShareActivity)
			{
				int num = ((item._0024ECe().OperationalActivityParms != null && item._0024ECe().OperationalActivityParms.Count > 0) ? item._0024ECe().OperationalActivityParms.get_Item(0).P1 : (-1));
				if (num > 0)
				{
					list.Add(num);
				}
			}
		}
		IEnumerable<int> enumerable2 = erasableRedPointProvider._0024fUd();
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
			_0024KUd(GameFunctionType.GameFunctionType_ShareActivity, item3);
		}
	}

	private void _0024wiB()
	{
		SpringMusicDataHelper.CheckAllSpringMusicSongFlags();
	}

	private bool _0024WiB()
	{
		WebInfoShowControl webInfoShowControl = _0024ycb._0024mTd();
		if (webInfoShowControl == null)
		{
			return false;
		}
		if (_0024wcb._0024Jpd() >= webInfoShowControl.BeginTime)
		{
			return _0024wcb._0024Jpd() <= webInfoShowControl.EndTime;
		}
		return false;
	}
}
