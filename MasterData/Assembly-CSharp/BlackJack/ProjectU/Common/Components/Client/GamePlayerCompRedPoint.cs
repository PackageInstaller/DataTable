using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompRedPoint(IGamePlayerCompOwner p1) : GamePlayerCompRedPointBase(p1), IGamePlayerCompRedPoint, IGamePlayerCompRedPointBase, IGamePlayerComp, IGamePlayerRedPointBase, IGamePlayerRedPoint
{
	private readonly HashSet<GameFunctionType> _0024OEb = new HashSet<GameFunctionType>();

	private readonly Dictionary<GameFunctionType, ErasableRedPointProvider> _0024pEb = new Dictionary<GameFunctionType, ErasableRedPointProvider>(EqualityComparer.m_gameFuncTypeComparer);

	public int m_dailyLoginCount;

	public DateTime m_dailyLoginLastTime;

	protected DateTime m_lastTickTime = DateTime.MinValue;

	private bool _0024PEb;

	private IGamePlayerCompBasicCtxBase _0024qEb;

	private IGamePlayerCompDelegateMission _0024QEb;

	private IGamePlayerCompBag _0024rEb;

	private IGamePlayerCompPrestige _0024REb;

	private IGamePlayerCompOperationalActivity _0024sEb;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024pEb.Clear();
		_0024OEb.Clear();
		_0024QEb = _0024NrB()._0024aQD<IGamePlayerCompDelegateMission>("DelegateMission");
		_0024rEb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024REb = _0024NrB()._0024aQD<IGamePlayerCompPrestige>("Prestige");
		_0024sEb = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivity>("OperationalActivity");
		_0024qEb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024QEb.EventOnAddNewUnlockDelegateMission += (int p1) =>
		{
			_0024ZaD(GameFunctionType.GameFunctionType_DelegateMission, p1);
		};
		_0024rEb._0024DID((BagItem p1) =>
		{
			if (p1.ItemConfig != null && p1.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll)
			{
				_0024ZaD(GameFunctionType.GameFunctionType_EquipEnhantment, p1.InstanceId.GetHashCode());
			}
		}, ItemType.ItemType_EnchantmentScroll, 0);
		return true;
	}

	public override string GetName()
	{
		return "RedPoint";
	}

	public void _0024KJB(BagItem p1)
	{
		if (p1.ItemConfig != null && p1.ItemConfig.ItemType == ItemType.ItemType_EnchantmentScroll)
		{
			_0024ZaD(GameFunctionType.GameFunctionType_EquipEnhantment, p1.InstanceId.GetHashCode());
		}
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		DateTime dateTime = _0024qEb._0024PUd();
		if (m_lastTickTime < dateTime)
		{
			DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(dateTime);
			DateTime dateTime2 = ((m_lastTickTime == DateTime.MinValue) ? initialTimeInOneDay : TimeCaculate.GetInitialTimeInOneDay(m_lastTickTime.AddMilliseconds(-5000.0)));
			m_lastTickTime = ((m_lastTickTime == DateTime.MinValue) ? dateTime.AddMilliseconds(5000.0) : m_lastTickTime.AddMilliseconds(5000.0));
			if (dateTime2 != initialTimeInOneDay)
			{
				_0024lJB();
			}
		}
	}

	public bool _0024WaD(GameFunctionType p1, int p2 = 0)
	{
		bool flag = false;
		if (p1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			if (p2 <= 0)
			{
				return false;
			}
			flag = _0024mJB(p1)._0024qaD(p2);
		}
		else
		{
			flag = _0024mJB(p1)._0024qaD(p2);
		}
		if (flag)
		{
			_0024PEb = true;
		}
		return flag;
	}

	public bool _0024xaD(GameFunctionType p1, int p2 = 0, int p3 = 0)
	{
		if (p1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			return _0024nJB(p2, p3);
		}
		return _0024mJB(p1)._0024PaD(p2);
	}

	public bool _0024XaD(GameFunctionType p1)
	{
		return _0024mJB(p1)._0024RaD();
	}

	public void _0024yaD(GameFunctionType p1)
	{
		_0024mJB(p1)._0024saD();
		_0024PEb = true;
	}

	public RedPointPersistenceData _0024YaD()
	{
		if (!_0024PEb)
		{
			return null;
		}
		RedPointPersistenceData redPointPersistenceData = new RedPointPersistenceData();
		if (_0024OEb.Count > 0)
		{
			foreach (GameFunctionType item in _0024OEb)
			{
				redPointPersistenceData.m_simplestRedPoints.Add((int)item);
			}
		}
		if (_0024pEb.Count > 0)
		{
			foreach (KeyValuePair<GameFunctionType, ErasableRedPointProvider> item2 in _0024pEb)
			{
				List<int> list = new List<int>();
				foreach (int item3 in item2.Value._0024raD())
				{
					list.Add(item3);
				}
				redPointPersistenceData.m_redPointsBySet.Add((int)item2.Key, list);
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				Dictionary<int, int>.Enumerator enumerator4 = item2.Value._0024JJB();
				while (enumerator4.MoveNext())
				{
					dictionary.Add(enumerator4.Current.Key, enumerator4.Current.Value);
				}
				redPointPersistenceData.m_mapredPointsBySet.Add((int)item2.Key, dictionary);
				Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
				Dictionary<int, List<int>>.Enumerator enumerator5 = item2.Value._0024kJB();
				while (enumerator5.MoveNext())
				{
					dictionary2.Add(enumerator5.Current.Key, enumerator5.Current.Value);
				}
				redPointPersistenceData.m_mapListredPointsBySet.Add((int)item2.Key, dictionary2);
			}
		}
		redPointPersistenceData.m_dailyLoginCount = m_dailyLoginCount;
		redPointPersistenceData.m_dailyLoginLastTime = m_dailyLoginLastTime;
		_0024PEb = false;
		return redPointPersistenceData;
	}

	public void _0024zaD(RedPointPersistenceData p1)
	{
		if (p1.m_simplestRedPoints != null && p1.m_simplestRedPoints.Count > 0)
		{
			_0024OEb.Clear();
			foreach (int simplestRedPoint in p1.m_simplestRedPoints)
			{
				if (Enum.IsDefined(typeof(GameFunctionType), simplestRedPoint))
				{
					_0024OEb.Add((GameFunctionType)simplestRedPoint);
				}
			}
		}
		_0024pEb.Clear();
		if (p1.m_redPointsBySet != null && p1.m_redPointsBySet.Count > 0)
		{
			foreach (KeyValuePair<int, List<int>> item in p1.m_redPointsBySet)
			{
				if (!Enum.IsDefined(typeof(GameFunctionType), item.Key))
				{
					continue;
				}
				ErasableRedPointProvider erasableRedPointProvider = new ErasableRedPointProvider();
				foreach (int item2 in item.Value)
				{
					erasableRedPointProvider._0024QaD(item2);
				}
				_0024pEb.Add((GameFunctionType)item.Key, erasableRedPointProvider);
			}
		}
		if (p1.m_mapredPointsBySet != null && p1.m_mapredPointsBySet.Count > 0)
		{
			foreach (KeyValuePair<int, Dictionary<int, int>> item3 in p1.m_mapredPointsBySet)
			{
				if (!Enum.IsDefined(typeof(GameFunctionType), item3.Key))
				{
					continue;
				}
				ErasableRedPointProvider value = null;
				if (!_0024pEb.TryGetValue((GameFunctionType)item3.Key, out value))
				{
					value = new ErasableRedPointProvider();
					_0024pEb.Add((GameFunctionType)item3.Key, value);
				}
				foreach (KeyValuePair<int, int> item4 in item3.Value)
				{
					value._0024uaD(item4.Key, item4.Value);
				}
			}
		}
		if (p1.m_mapListredPointsBySet != null && p1.m_mapListredPointsBySet.Count > 0)
		{
			foreach (KeyValuePair<int, Dictionary<int, List<int>>> item5 in p1.m_mapListredPointsBySet)
			{
				if (!Enum.IsDefined(typeof(GameFunctionType), item5.Key))
				{
					continue;
				}
				ErasableRedPointProvider value2 = null;
				if (!_0024pEb.TryGetValue((GameFunctionType)item5.Key, out value2))
				{
					value2 = new ErasableRedPointProvider();
					_0024pEb.Add((GameFunctionType)item5.Key, value2);
				}
				foreach (KeyValuePair<int, List<int>> item6 in item5.Value)
				{
					value2._0024waD(item6.Key, item6.Value);
				}
			}
		}
		m_dailyLoginCount = p1.m_dailyLoginCount;
		m_dailyLoginLastTime = p1.m_dailyLoginLastTime;
		_0024PEb = false;
		_0024lJB();
	}

	private void _0024lJB()
	{
		_0024LJB();
		_0024MJB();
		_0024OJB();
	}

	private void _0024LJB()
	{
		DateTime initialTimeInOneDay = TimeCaculate.GetInitialTimeInOneDay(m_dailyLoginLastTime);
		DateTime initialTimeInOneDay2 = TimeCaculate.GetInitialTimeInOneDay(_0024qEb._0024PUd());
		m_dailyLoginCount = ((initialTimeInOneDay != initialTimeInOneDay2) ? 1 : (m_dailyLoginCount + 1));
		m_dailyLoginLastTime = _0024qEb._0024PUd();
		_0024PEb = true;
	}

	public bool _0024ZaD(GameFunctionType p1, int p2 = 0)
	{
		bool flag = false;
		if (p1 == GameFunctionType.GameFunctionType_DelegateMission)
		{
			if (p2 <= 0)
			{
				return false;
			}
			flag = _0024mJB(p1)._0024QaD(p2);
		}
		else
		{
			flag = _0024mJB(p1)._0024QaD(p2);
		}
		if (flag)
		{
			_0024PEb = true;
		}
		return flag;
	}

	public void _0024aAD(GameFunctionType p1)
	{
		_0024mJB(p1)._0024SaD();
		_0024PEb = true;
	}

	public void _0024AAD(GameFunctionType p1, int p2, int p3)
	{
		if (_0024mJB(p1)._0024uaD(p2, p3))
		{
			_0024PEb = true;
		}
	}

	public bool _0024bAD(GameFunctionType p1, int p2)
	{
		if (_0024mJB(p1)._0024taD(p2))
		{
			_0024PEb = true;
			return true;
		}
		return false;
	}

	public bool _0024BAD(GameFunctionType p1, int p2, out int p3)
	{
		return _0024mJB(p1)._0024TaD(p2, out p3);
	}

	public void _0024cAD(GameFunctionType p1)
	{
		_0024mJB(p1)._0024UaD();
		_0024PEb = true;
	}

	public void _0024CAD(GameFunctionType p1, int p2, List<int> p3)
	{
		if (_0024mJB(p1)._0024waD(p2, p3))
		{
			_0024PEb = true;
		}
	}

	public bool _0024dAD(GameFunctionType p1, int p2)
	{
		if (_0024mJB(p1)._0024vaD(p2))
		{
			_0024PEb = true;
			return true;
		}
		return false;
	}

	public bool _0024DAD(GameFunctionType p1, int p2, out List<int> p3)
	{
		return _0024mJB(p1)._0024VaD(p2, out p3);
	}

	public bool _0024eAD(GameFunctionType p1, int p2, int p3)
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024mJB(p1);
		erasableRedPointProvider._0024VaD(p2, out var p4);
		if (p4 == null)
		{
			p4 = new List<int> { p3 };
			erasableRedPointProvider._0024waD(p2, p4);
			_0024PEb = true;
			return true;
		}
		if (!p4.Contains(p3))
		{
			p4.Add(p3);
			_0024PEb = true;
			return true;
		}
		return false;
	}

	public bool _0024EAD(GameFunctionType p1, int p2, int p3)
	{
		if (_0024DAD(p1, p2, out var p4))
		{
			return p4.Contains(p3);
		}
		return false;
	}

	private IErasableRedPointProvider _0024mJB(GameFunctionType p1)
	{
		if (!_0024pEb.TryGetValue(p1, out var value))
		{
			value = new ErasableRedPointProvider();
			_0024pEb.Add(p1, value);
		}
		return value;
	}

	private void _0024MJB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024mJB(GameFunctionType.GameFunctionType_DelegateMission);
		if (!erasableRedPointProvider._0024RaD())
		{
			return;
		}
		List<int> list = new List<int>();
		list.AddRange(erasableRedPointProvider._0024raD());
		foreach (int item in list)
		{
			if (!_0024QEb._0024CrD(item))
			{
				erasableRedPointProvider._0024qaD(item);
			}
		}
	}

	private bool _0024nJB(int p1 = 0, int p2 = 0)
	{
		if (p1 == 0 && p2 == 0)
		{
			foreach (ILBProcessingDelegateMissionBase item in _0024QEb._0024yQD())
			{
				if (item._0024ZrD())
				{
					return true;
				}
			}
			foreach (KeyValuePair<int, ConfigDataDistrictInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataDistrictInfo())
			{
				if (_0024NJB((DistrictType)item2.Value.ID))
				{
					return true;
				}
			}
		}
		else if (p1 > 0 && p2 == 0)
		{
			if (Enum.IsDefined(typeof(DistrictType), p1))
			{
				return _0024NJB((DistrictType)p1);
			}
		}
		else if (p2 > 0)
		{
			return _0024mJB(GameFunctionType.GameFunctionType_DelegateMission)._0024PaD(p2);
		}
		return false;
	}

	private bool _0024NJB(DistrictType p1)
	{
		if (!_0024REb._0024lyD(p1))
		{
			return false;
		}
		foreach (int item in _0024mJB(GameFunctionType.GameFunctionType_DelegateMission)._0024raD())
		{
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item);
			if (configDataDelegateMissionInfo != null && configDataDelegateMissionInfo.District == p1)
			{
				return true;
			}
		}
		return false;
	}

	private void _0024oJB(int p1)
	{
		_0024ZaD(GameFunctionType.GameFunctionType_DelegateMission, p1);
	}

	private void _0024OJB()
	{
		_0024pJB();
		_0024PJB();
		_0024qJB();
		_0024QJB();
	}

	private void _0024pJB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024mJB(GameFunctionType.GameFunctionType_OperationalActivity);
		if (!erasableRedPointProvider._0024RaD())
		{
			return;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024sEb._0024vZD();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			ConfigDataOperationalPanelParam configDataOperationalPanelParam = ConfigDataLoader.Instance.GetConfigDataOperationalPanelParam(item._0024Fke().PanelParam);
			list.Add(item._0024eke());
			if (m_dailyLoginCount == 1 && configDataOperationalPanelParam != null && configDataOperationalPanelParam.RedMark == OperationalRedmarkType.OperationalRedmarkType_Daily)
			{
				list2.Add(item._0024eke());
			}
		}
		if (_0024rJB())
		{
			list.Add(-100);
		}
		IEnumerable<int> enumerable2 = erasableRedPointProvider._0024raD();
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
			_0024WaD(GameFunctionType.GameFunctionType_OperationalActivity, item3);
			_0024dAD(GameFunctionType.GameFunctionType_OperationalActivity, item3);
		}
	}

	private void _0024PJB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024mJB(GameFunctionType.GameFunctionType_BackFlowActivity);
		if (!erasableRedPointProvider._0024RaD())
		{
			return;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024sEb._0024vZD();
		List<int> list = new List<int>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (item._0024Fke().ActivityType != OperationalActivityType.OperationalActivityType_BackFlow)
			{
				continue;
			}
			foreach (KeyValuePair<int, ConfigDataBackFlowActivity> item2 in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity())
			{
				if (item2.Value.BackFlowID == item._0024eke())
				{
					list.Add(item2.Value.ID);
				}
			}
			break;
		}
		IEnumerable<int> enumerable2 = erasableRedPointProvider._0024raD();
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
			_0024WaD(GameFunctionType.GameFunctionType_BackFlowActivity, item4);
		}
	}

	private void _0024qJB()
	{
		IErasableRedPointProvider erasableRedPointProvider = _0024mJB(GameFunctionType.GameFunctionType_ShareActivity);
		if (!erasableRedPointProvider._0024RaD())
		{
			return;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024sEb._0024vZD();
		List<int> list = new List<int>();
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			if (item._0024Fke().ActivityType == OperationalActivityType.OperationalActivityType_ShareActivity)
			{
				int num = ((item._0024Fke().OperationalActivityParms != null && item._0024Fke().OperationalActivityParms.Count > 0) ? item._0024Fke().OperationalActivityParms.get_Item(0).P1 : (-1));
				if (num > 0)
				{
					list.Add(num);
				}
			}
		}
		IEnumerable<int> enumerable2 = erasableRedPointProvider._0024raD();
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
			_0024WaD(GameFunctionType.GameFunctionType_ShareActivity, item3);
		}
	}

	private void _0024QJB()
	{
		SpringMusicDataHelper.CheckAllSpringMusicSongFlags();
	}

	private bool _0024rJB()
	{
		WebInfoShowControl webInfoShowControl = _0024sEb._0024yzd();
		if (webInfoShowControl == null)
		{
			return false;
		}
		if (_0024qEb._0024PUd() >= webInfoShowControl.BeginTime)
		{
			return _0024qEb._0024PUd() <= webInfoShowControl.EndTime;
		}
		return false;
	}
}
