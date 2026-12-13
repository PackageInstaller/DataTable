using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompDunHuangMuralBase : GamePlayerCompBase, IGamePlayerCompDunHuangMuralBase, IGamePlayerComp, IGamePlayerDunHuangMuralBase, IGameEventPipeListener
{
	private IDunHuangMuralDataContainerBase _0024GJb;

	protected IGamePlayerCompUnrealSeaBase m_compUnrealSeaBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected GamePlayerCompDunHuangMuralBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "DunHuangMural";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024GJb = _0024fQB()._0024dQd();
		m_compUnrealSeaBase = _0024fQB()._0024ypD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		if (!_0024nRB())
		{
			m_compEventPipeBase._0024PsD(this);
		}
		return true;
	}

	public List<int> _0024kQD()
	{
		return _0024GJb._0024aXe();
	}

	public bool _0024KQD(int _1)
	{
		return _0024GJb._0024AXe(_1);
	}

	public bool _0024lQD(int _1, bool _1, out int _1)
	{
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1);
		if (configDataDunHuangMuralPaintInfo == null)
		{
			_1 = 12800;
			return false;
		}
		foreach (DunHuangPaintUnlockInfo item in configDataDunHuangMuralPaintInfo.PaintUnlock)
		{
			int condType = item.CondType;
			if (!m_compUnrealSeaBase._0024OzD(condType))
			{
				_1 = 12801;
				return false;
			}
		}
		if (_1)
		{
			bool flag = false;
			foreach (int needColorInfo in configDataDunHuangMuralPaintInfo.NeedColorInfos)
			{
				if (_0024GJb._0024AXe(needColorInfo))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				_1 = 12802;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public List<DunHuangMuralRegionInfo> _0024LQD(int _1)
	{
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1);
		if (configDataDunHuangMuralPaintInfo == null)
		{
			_0024HQB("GetDunHuangPaintRegionInfos no paint config:{0}", _1);
			return EnumerableEmptyRefs.EmptyDunHuangMuralRegionInfos;
		}
		List<DunHuangMuralRegionInfo> list = null;
		foreach (int regionId in configDataDunHuangMuralPaintInfo.RegionIds)
		{
			DunHuangMuralRegionInfo dunHuangMuralRegionInfo = _0024GJb._0024BXe(regionId);
			if (dunHuangMuralRegionInfo != null)
			{
				if (list == null)
				{
					list = new List<DunHuangMuralRegionInfo>();
				}
				list.Add(dunHuangMuralRegionInfo._0024VGb());
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyDunHuangMuralRegionInfos;
		}
		return list;
	}

	public bool _0024mQD(int _1, List<DunHuangMuralRegionInfo> _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_DunHuang, out _1))
		{
			return false;
		}
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_DunHuang, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (!_0024lQD(_1, _1: true, out _1))
		{
			return false;
		}
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1);
		foreach (DunHuangMuralRegionInfo item in _1)
		{
			if (!configDataDunHuangMuralPaintInfo.RegionIds.Contains(item.RegionId))
			{
				_1 = 12803;
				return false;
			}
			if (item.SelectedColorId != 0 && !configDataDunHuangMuralPaintInfo.NeedColorInfos.Contains(item.SelectedColorId))
			{
				_1 = 12804;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024MQD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_DunHuang, out _1))
		{
			return false;
		}
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_DunHuang, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (!_0024OQD(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024nQD(int _1)
	{
		IEnumerable<int> dunHuangMuralIdsByActivity = ConfigDataLoader.Instance.GetDunHuangMuralIdsByActivity(_1);
		return _0024GJb._0024dXe(dunHuangMuralIdsByActivity);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.AddItem };
	}

	public void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.AddItem)
		{
			int p = ((GameEventDefault)_1).m_p1;
			_0024MRB(p);
		}
	}

	private void _0024MRB(int _1)
	{
		if (ConfigDataLoader.Instance.GetDunHuangMuralItemUnlockColor(_1, out var _2) && !_0024GJb._0024AXe(_2))
		{
			_0024GJb._0024bXe(_2);
			if (_0024nRB())
			{
				m_compEventPipeBase._0024qsD(this);
			}
		}
	}

	public void _0024NQD()
	{
		foreach (KeyValuePair<int, ConfigDataDunHuangMuralColorInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralColorInfo())
		{
			int key = item.Key;
			if (!_0024GJb._0024AXe(key))
			{
				_0024GJb._0024bXe(key);
			}
		}
		if (_0024nRB())
		{
			m_compEventPipeBase._0024qsD(this);
		}
	}

	public void _0024oQD()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataDunHuangMuralPaintInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralPaintInfo())
		{
			RepeatedField<DunHuangPaintUnlockInfo> paintUnlock = item.Value.PaintUnlock;
			if (!paintUnlock.Any())
			{
				continue;
			}
			int condType = paintUnlock.get_Item(0).CondType;
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(condType);
			if (configDataUnrealSeaInfo != null)
			{
				int unrealSeaSettingId = ConfigDataLoader.Instance.GetUnrealSeaSettingId(configDataUnrealSeaInfo.ID);
				if (unrealSeaSettingId != 0 && !list.Contains(unrealSeaSettingId))
				{
					list.Add(unrealSeaSettingId);
				}
			}
		}
		int  = 0;
		foreach (int item2 in list)
		{
			m_compUnrealSeaBase._0024MPe(item2, out );
		}
	}

	public bool _0024OQD(int _1, out int _1)
	{
		ConfigDataDunHuangMuralInfo configDataDunHuangMuralInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(_1);
		if (configDataDunHuangMuralInfo == null)
		{
			_1 = 12800;
			return false;
		}
		foreach (int paint in configDataDunHuangMuralInfo.PaintList)
		{
			ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(paint);
			if (configDataDunHuangMuralPaintInfo == null)
			{
				_1 = 12800;
				return false;
			}
			foreach (int regionId in configDataDunHuangMuralPaintInfo.RegionIds)
			{
				if (_0024GJb._0024BXe(regionId) != null)
				{
					_1 = 0;
					return true;
				}
			}
		}
		_1 = 12805;
		return false;
	}

	private bool _0024nRB()
	{
		List<int> list = _0024kQD();
		IEnumerable<int> dunHuangMuralAllColors = ConfigDataLoader.Instance.GetDunHuangMuralAllColors();
		return list.Equal(dunHuangMuralAllColors, _1: false);
	}
}
