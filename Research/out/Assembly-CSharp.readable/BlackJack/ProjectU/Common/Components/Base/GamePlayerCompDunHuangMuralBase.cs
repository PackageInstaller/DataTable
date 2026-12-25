using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompDunHuangMuralBase : GamePlayerCompBase, IGamePlayerCompDunHuangMuralBase, IGamePlayerComp, IGamePlayerDunHuangMuralBase, IGameEventPipeListener
{
	private IDunHuangMuralDataContainerBase _0024ekb;

	protected IGamePlayerCompUnrealSeaBase m_compUnrealSeaBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected GamePlayerCompDunHuangMuralBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		_0024ekb = _0024NrB()._0024fRd();
		m_compUnrealSeaBase = _0024NrB()._0024aQD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		if (!_0024VsB())
		{
			m_compEventPipeBase._0024RtD(this);
		}
		return true;
	}

	public List<int> _0024mRD()
	{
		return _0024ekb._0024pYe();
	}

	public bool _0024MRD(int p1)
	{
		return _0024ekb._0024PYe(p1);
	}

	public bool _0024nRD(int p1, bool p2, out int p3)
	{
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p1);
		if (configDataDunHuangMuralPaintInfo == null)
		{
			p3 = 12800;
			return false;
		}
		foreach (DunHuangPaintUnlockInfo item in configDataDunHuangMuralPaintInfo.PaintUnlock)
		{
			int condType = item.CondType;
			if (!m_compUnrealSeaBase._0024Qae(condType))
			{
				p3 = 12801;
				return false;
			}
		}
		if (p2)
		{
			bool flag = false;
			foreach (int needColorInfo in configDataDunHuangMuralPaintInfo.NeedColorInfos)
			{
				if (_0024ekb._0024PYe(needColorInfo))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				p3 = 12802;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public List<DunHuangMuralRegionInfo> _0024NRD(int p1)
	{
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p1);
		if (configDataDunHuangMuralPaintInfo == null)
		{
			_0024qrB("GetDunHuangPaintRegionInfos no paint config:{0}", p1);
			return EnumerableEmptyRefs.EmptyDunHuangMuralRegionInfos;
		}
		List<DunHuangMuralRegionInfo> list = null;
		foreach (int regionId in configDataDunHuangMuralPaintInfo.RegionIds)
		{
			DunHuangMuralRegionInfo dunHuangMuralRegionInfo = _0024ekb._0024QYe(regionId);
			if (dunHuangMuralRegionInfo != null)
			{
				if (list == null)
				{
					list = new List<DunHuangMuralRegionInfo>();
				}
				list.Add(dunHuangMuralRegionInfo._0024BHb());
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyDunHuangMuralRegionInfos;
		}
		return list;
	}

	public bool _0024oRD(int p1, List<DunHuangMuralRegionInfo> p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_DunHuang, out p3))
		{
			return false;
		}
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_DunHuang, out p3, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (!_0024nRD(p1, p2: true, out p3))
		{
			return false;
		}
		ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(p1);
		foreach (DunHuangMuralRegionInfo item in p2)
		{
			if (!configDataDunHuangMuralPaintInfo.RegionIds.Contains(item.RegionId))
			{
				p3 = 12803;
				return false;
			}
			if (item.SelectedColorId != 0 && !configDataDunHuangMuralPaintInfo.NeedColorInfos.Contains(item.SelectedColorId))
			{
				p3 = 12804;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024ORD(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_DunHuang, out p2))
		{
			return false;
		}
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_DunHuang, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		if (!_0024QRD(p1, out p2))
		{
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024pRD(int p1)
	{
		IEnumerable<int> dunHuangMuralIdsByActivity = ConfigDataLoader.Instance.GetDunHuangMuralIdsByActivity(p1);
		return _0024ekb._0024sYe(dunHuangMuralIdsByActivity);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.AddItem };
	}

	public void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId == GameEventIdDefine.AddItem)
		{
			int p2 = ((GameEventDefault)p1).m_p1;
			_0024vsB(p2);
		}
	}

	private void _0024vsB(int p1)
	{
		if (ConfigDataLoader.Instance.GetDunHuangMuralItemUnlockColor(p1, out var p2) && !_0024ekb._0024PYe(p2))
		{
			_0024ekb._0024qYe(p2);
			if (_0024VsB())
			{
				m_compEventPipeBase._0024stD(this);
			}
		}
	}

	public void _0024PRD()
	{
		foreach (KeyValuePair<int, ConfigDataDunHuangMuralColorInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDunHuangMuralColorInfo())
		{
			int key = item.Key;
			if (!_0024ekb._0024PYe(key))
			{
				_0024ekb._0024qYe(key);
			}
		}
		if (_0024VsB())
		{
			m_compEventPipeBase._0024stD(this);
		}
	}

	public void _0024qRD()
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
		int p = 0;
		foreach (int item2 in list)
		{
			m_compUnrealSeaBase._0024Bre(item2, out p);
		}
	}

	public bool _0024QRD(int p1, out int p2)
	{
		ConfigDataDunHuangMuralInfo configDataDunHuangMuralInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralInfo(p1);
		if (configDataDunHuangMuralInfo == null)
		{
			p2 = 12800;
			return false;
		}
		foreach (int paint in configDataDunHuangMuralInfo.PaintList)
		{
			ConfigDataDunHuangMuralPaintInfo configDataDunHuangMuralPaintInfo = ConfigDataLoader.Instance.GetConfigDataDunHuangMuralPaintInfo(paint);
			if (configDataDunHuangMuralPaintInfo == null)
			{
				p2 = 12800;
				return false;
			}
			foreach (int regionId in configDataDunHuangMuralPaintInfo.RegionIds)
			{
				if (_0024ekb._0024QYe(regionId) != null)
				{
					p2 = 0;
					return true;
				}
			}
		}
		p2 = 12805;
		return false;
	}

	private bool _0024VsB()
	{
		List<int> p = _0024mRD();
		IEnumerable<int> dunHuangMuralAllColors = ConfigDataLoader.Instance.GetDunHuangMuralAllColors();
		return p.Equal(dunHuangMuralAllColors, p3: false);
	}
}
