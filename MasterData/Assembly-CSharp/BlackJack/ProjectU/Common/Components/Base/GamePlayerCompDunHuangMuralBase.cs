using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompDunHuangMuralBase : GamePlayerCompBase, IGamePlayerCompDunHuangMuralBase, IGamePlayerComp, IGamePlayerDunHuangMuralBase, IGameEventPipeListener
{
	private IDunHuangMuralDataContainerBase _0024GHb;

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
		_0024GHb = _0024kPB()._0024amd();
		m_compUnrealSeaBase = _0024kPB()._0024ikD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		if (!_0024sQB())
		{
			m_compEventPipeBase._0024ZMD(this);
		}
		return true;
	}

	public List<int> _0024ulD()
	{
		return _0024GHb._0024gre();
	}

	public bool _0024UlD(int _1)
	{
		return _0024GHb._0024Gre(_1);
	}

	public bool _0024vlD(int _1, bool _1, out int _1)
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
			if (!m_compUnrealSeaBase._0024xTD(condType))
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
				if (_0024GHb._0024Gre(needColorInfo))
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

	public List<DunHuangMuralRegionInfo> _0024VlD(int _1)
	{
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(_1);
		if (configDataDunHuangMuralPaintInfo == null)
		{
			_0024MPB("GetDunHuangPaintRegionInfos no paint config:{0}", _1);
			return EnumerableEmptyRefs.EmptyDunHuangMuralRegionInfos;
		}
		List<DunHuangMuralRegionInfo> list = null;
		foreach (int regionId in configDataDunHuangMuralPaintInfo.RegionIds)
		{
			DunHuangMuralRegionInfo dunHuangMuralRegionInfo = _0024GHb._0024Hre(regionId);
			if (dunHuangMuralRegionInfo != null)
			{
				if (list == null)
				{
					list = new List<DunHuangMuralRegionInfo>();
				}
				list.Add(dunHuangMuralRegionInfo._0024tGb());
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyDunHuangMuralRegionInfos;
		}
		return list;
	}

	public bool _0024wlD(int _1, List<DunHuangMuralRegionInfo> _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_DunHuang, out _1))
		{
			return false;
		}
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_DunHuang, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (!_0024vlD(_1, _1: true, out _1))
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

	public bool _0024WlD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_DunHuang, out _1))
		{
			return false;
		}
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_DunHuang, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (!_0024YlD(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024xlD(int _1)
	{
		IEnumerable<int> dunHuangMuralIdsByActivity = ConfigDataLoader.Instance.GetDunHuangMuralIdsByActivity(_1);
		return _0024GHb._0024jre(dunHuangMuralIdsByActivity);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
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
			_0024RQB(p);
		}
	}

	private void _0024RQB(int _1)
	{
		if (ConfigDataLoader.Instance.GetDunHuangMuralItemUnlockColor(_1, out var _2) && !_0024GHb._0024Gre(_2))
		{
			_0024GHb._0024hre(_2);
			if (_0024sQB())
			{
				m_compEventPipeBase._0024anD(this);
			}
		}
	}

	public void _0024XlD()
	{
		foreach (KeyValuePair<int, ConfigDataDunHuangMuralColorInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralColorInfo())
		{
			int key = item.Key;
			if (!_0024GHb._0024Gre(key))
			{
				_0024GHb._0024hre(key);
			}
		}
		if (_0024sQB())
		{
			m_compEventPipeBase._0024anD(this);
		}
	}

	public void _0024ylD()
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
			m_compUnrealSeaBase._0024Sje(item2, out );
		}
	}

	public bool _0024YlD(int _1, out int _1)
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
				if (_0024GHb._0024Hre(regionId) != null)
				{
					_1 = 0;
					return true;
				}
			}
		}
		_1 = 12805;
		return false;
	}

	private bool _0024sQB()
	{
		List<int> list = _0024ulD();
		IEnumerable<int> dunHuangMuralAllColors = ConfigDataLoader.Instance.GetDunHuangMuralAllColors();
		return list.Equal(dunHuangMuralAllColors, _1: false);
	}
}
