using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFaBao : GamePlayerCompFaBaoBase, IGamePlayerCompFaBao, IGamePlayerCompFaBaoBase, IGamePlayerComp, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase, IGamePlayerFaBao
{
	private IGamePlayerCompBag _0024sDb;

	private FaBaoFormationSetupActor _0024SDb;

	public GamePlayerCompFaBao(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024sDb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		_0024SDb = new FaBaoFormationSetupActor();
		m_compBagBase._0024DID((BagItem p1) =>
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (_0024VtB(p1, dictionary))
			{
				_0024wtB(dictionary, out var _);
			}
		}, ItemType.ItemType_FabaoLinbao, 0);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		_0024FjB();
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (_0024sDb == null)
		{
			return;
		}
		_0024sDb._0024eID((BagItem p1) =>
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (_0024VtB(p1, dictionary))
			{
				_0024wtB(dictionary, out var _);
			}
		}, ItemType.ItemType_FabaoLinbao, 0);
	}

	private void _0024EjB(BagItem p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (_0024VtB(p1, dictionary))
		{
			_0024wtB(dictionary, out var _);
		}
	}

	public void _0024cxd(int p1)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null)
		{
			_0024MtB(faBaoActor, out var _);
		}
	}

	public void _0024Cxd(int p1, int p2)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null)
		{
			_0024ntB(faBaoActor, p2, out var _);
		}
	}

	public void _0024dxd(int p1)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null)
		{
			_0024NtB(faBaoActor, out var _);
		}
	}

	public void _0024Dxd(int p1, int p2)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null)
		{
			_0024otB(faBaoActor, p2, out var _);
		}
	}

	public void _0024exd(int p1, int p2)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null)
		{
			_0024OtB(faBaoActor, p2, out var _);
		}
	}

	public void _0024Exd(int p1, int p2, int p3)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null)
		{
			_0024ptB(faBaoActor, p3, p2, out var _);
		}
	}

	public void _0024fxd(int p1, int p2, int p3)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null)
		{
			_0024PtB(faBaoActor, p2, p3, out var _);
		}
	}

	public void _0024Fxd(int p1, int p2, List<BagItem> p3, out Dictionary<int, int> p4, out int p5)
	{
		p5 = 0;
		p4 = new Dictionary<int, int>();
		ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
		int p6 = p2 * p1;
		string p7 = $"[fabao] extract";
		_0024sDb._0024OiD(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, p6, GameFunctionType.GameFunctionType_FaBao, p7);
		if (p3.Count <= 0)
		{
			return;
		}
		foreach (BagItem item in p3)
		{
			_0024VtB(item, p4);
		}
		if (p4.Count > 0)
		{
			_0024wtB(p4, out p5);
		}
	}

	public FaBaoFormationSetupActor _0024gxd(int p1)
	{
		if (!_0024HTD(p1, out var p2))
		{
			p2 = 0;
		}
		_0024SDb._0024cjB(p2);
		return _0024SDb;
	}

	public void _0024Gxd(int p1, int p2)
	{
		if (_0024QtB(p1, p2, out var _))
		{
			IFaBaoActor p4 = _0024YtD(p2);
			_0024SDb._0024DjB(p1, p4);
		}
	}

	public bool _0024hxd(BattleType p1, List<int> p2, out List<ConfigDataFaBaoAttachEnergyActivityInfo> p3, out int p4)
	{
		p3 = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		p4 = 0;
		int p5 = 0;
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FaBao, out p5))
		{
			return false;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = m_compOperationalActivityBase._0024wZD(OperationalActivityType.OperationalActivityType_FaBaoAttachEnergy, ActivtyOpenLimitFlag.InOperation);
		if (enumerable == null || enumerable.Count() == 0)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = enumerable.First();
		p4 = iLBOperationalActivityBase._0024eke();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)p1);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		foreach (ConfigDataFaBaoAttachEnergyActivityInfo item in _0024utB(p4, configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, iLBOperationalActivityBase._0024Gke()))
		{
			List<FaBaoActivityConditionParamInfo> list = new List<FaBaoActivityConditionParamInfo>();
			FaBaoActivityConditionParamInfo faBaoActivityConditionParamInfo = new FaBaoActivityConditionParamInfo();
			faBaoActivityConditionParamInfo.ActivityMode = item.ActivityMode;
			faBaoActivityConditionParamInfo.Params.AddRange(item.Params);
			list.Add(faBaoActivityConditionParamInfo);
			if (_0024fjB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list, p2))
			{
				p3.Add(item);
			}
		}
		if (p3.Count == 0)
		{
			return false;
		}
		return true;
	}

	private bool _0024fjB(FaBaoActivityModeType p1, List<FaBaoActivityConditionParamInfo> p2, List<int> p3)
	{
		if (p3 == null)
		{
			return false;
		}
		if ((uint)(p1 - 12) <= 1u)
		{
			foreach (FaBaoActivityConditionParamInfo item in p2)
			{
				if (item.Params == null)
				{
					continue;
				}
				foreach (int item2 in p3)
				{
					if (item.Params.Contains(item2))
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	public void _0024Hxd(Dictionary<int, int> p1)
	{
		int p2 = 0;
		_0024vtB(p1, out p2);
		if (p2 > 0)
		{
			ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
			BagItem item = new BagItem(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, p2);
			_0024sDb._0024Rud(new List<BagItem> { item });
		}
	}

	public int _0024ixd()
	{
		return m_dcFaBao._0024qze()?.CarryId ?? 0;
	}

	protected override void _0024Ixd(ConfigDataFaBaoCarry p1)
	{
		base._0024Ixd(p1);
		_0024SDb._0024CjB(p1);
		_0024SDb._0024djB();
		foreach (ConfigDataFaBaoCarryInfo carrySlot in m_dcFaBao._0024qze().CarrySlots)
		{
			int num = m_dcFaBao._0024rze(carrySlot.SlotId);
			if (num > 0)
			{
				IFaBaoActor faBaoActor = _0024YtD(num);
				if (faBaoActor != null)
				{
					_0024SDb._0024DjB(carrySlot.SlotId, faBaoActor);
				}
			}
		}
	}

	public IFaBaoActor _0024jxd(int p1, int p2)
	{
		FaBaoInfo faBaoInfo = FaBaoInfo._0024eib(p1);
		faBaoInfo.CurLevel = new FaBaoLevelInfo
		{
			Level = p2
		};
		return FaBaoActor._0024hsb(faBaoInfo, this);
	}

	public IFaBaoActor _0024Jxd(int p1, int p2, Dictionary<int, int> p3)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p1);
		if (configDataFaBaoInfo == null)
		{
			return null;
		}
		FaBaoInfo faBaoInfo = FaBaoInfo._0024eib(p1);
		faBaoInfo.CurLevel = new FaBaoLevelInfo
		{
			Level = p2
		};
		if (p3 != null)
		{
			foreach (KeyValuePair<int, int> item in p3)
			{
				int value = item.Value;
				ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = configDataFaBaoInfo.GetSoulSlotInfoById(item.Key);
				if (soulSlotInfoById != null && soulSlotInfoById.SlotType == FaBaoSoulType.FaBaoSoulType_Point && value > 0)
				{
					FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024hib(soulSlotInfoById.ID);
					faBaoSoulSlotInfo.Unlock = true;
					faBaoSoulSlotInfo.PointLevel = value;
					faBaoInfo.SoulSlotInfos.set_Item(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
				}
			}
		}
		return FaBaoActor._0024hsb(faBaoInfo, this);
	}

	public override void _0024kxd(int p1, int p2)
	{
		if (_0024QtB(p1, p2, out var _))
		{
			IFaBaoActor p4 = _0024YtD(p2);
			_0024SDb._0024DjB(p1, p4);
		}
	}

	private void _0024FjB()
	{
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024qze();
		_0024SDb._0024CjB(configDataFaBaoCarry);
		if (configDataFaBaoCarry == null)
		{
			return;
		}
		foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
		{
			int num = _0024gTD(carrySlot.SlotId);
			if (num > 0)
			{
				IFaBaoActor faBaoActor = _0024YtD(num);
				if (faBaoActor != null)
				{
					_0024SDb._0024DjB(carrySlot.SlotId, faBaoActor);
				}
			}
		}
	}
}
