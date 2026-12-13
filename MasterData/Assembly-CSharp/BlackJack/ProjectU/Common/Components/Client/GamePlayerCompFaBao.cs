using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFaBao : GamePlayerCompFaBaoBase, IGamePlayerCompFaBao, IGamePlayerCompFaBaoBase, IGamePlayerComp, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase, IGamePlayerFaBao
{
	private IGamePlayerCompBag _0024Udb;

	private FaBaoFormationSetupActor _0024vdb;

	public GamePlayerCompFaBao(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Udb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		_0024vdb = new FaBaoFormationSetupActor();
		m_compBagBase._0024BHD((BagItem bagItem) =>
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (_0024nSB(bagItem, dictionary))
			{
				_0024NSB(dictionary, out var _);
			}
		}, ItemType.ItemType_FabaoLinbao, 0);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		_0024xiB();
		return true;
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (_0024Udb == null)
		{
			return;
		}
		_0024Udb._0024cHD((BagItem bagItem) =>
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (_0024nSB(bagItem, dictionary))
			{
				_0024NSB(dictionary, out var _);
			}
		}, ItemType.ItemType_FabaoLinbao, 0);
	}

	private void _0024wiB(BagItem _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (_0024nSB(_1, dictionary))
		{
			_0024NSB(dictionary, out var _);
		}
	}

	public void _0024awd(int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null)
		{
			_0024eSB(faBaoActor, out var _);
		}
	}

	public void _0024Awd(int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null)
		{
			_0024ESB(faBaoActor, _1, out var _);
		}
	}

	public void _0024bwd(int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null)
		{
			_0024fSB(faBaoActor, out var _);
		}
	}

	public void _0024Bwd(int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null)
		{
			_0024FSB(faBaoActor, _1, out var _);
		}
	}

	public void _0024cwd(int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null)
		{
			_0024gSB(faBaoActor, _1, out var _);
		}
	}

	public void _0024Cwd(int _1, int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null)
		{
			_0024GSB(faBaoActor, _1, _1, out var _);
		}
	}

	public void _0024dwd(int _1, int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null)
		{
			_0024hSB(faBaoActor, _1, _1, out var _);
		}
	}

	public void _0024Dwd(int _1, int _1, List<BagItem> _1, out Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		_1 = new Dictionary<int, int>();
		ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
		int num = _1 * _1;
		string text = $"[fabao] extract";
		_0024Udb._0024MhD(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, num, GameFunctionType.GameFunctionType_FaBao, text);
		if (_1.Count <= 0)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			_0024nSB(item, _1);
		}
		if (_1.Count > 0)
		{
			_0024NSB(_1, out _1);
		}
	}

	public FaBaoFormationSetupActor _0024ewd(int _1)
	{
		if (!_0024FSD(_1, out var _2))
		{
			_2 = 0;
		}
		_0024vdb._0024TiB(_2);
		return _0024vdb;
	}

	public void _0024Ewd(int _1, int _1)
	{
		if (_0024iSB(_1, _1, out var _))
		{
			IFaBaoActor faBaoActor = _0024WsD(_1);
			_0024vdb._0024viB(_1, faBaoActor);
		}
	}

	public bool _0024fwd(BattleType _1, List<int> _1, out List<ConfigDataFaBaoAttachEnergyActivityInfo> _1, out int _1)
	{
		_1 = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		_1 = 0;
		int _2 = 0;
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FaBao, out _2))
		{
			return false;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = m_compOperationalActivityBase._0024uYD(OperationalActivityType.OperationalActivityType_FaBaoAttachEnergy, ActivtyOpenLimitFlag.InOperation);
		if (enumerable == null || enumerable.Count() == 0)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = enumerable.First();
		_1 = iLBOperationalActivityBase._0024pIe();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)_1);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		foreach (ConfigDataFaBaoAttachEnergyActivityInfo item in _0024LSB(_1, configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, iLBOperationalActivityBase._0024RIe()))
		{
			List<FaBaoActivityConditionParamInfo> list = new List<FaBaoActivityConditionParamInfo>();
			FaBaoActivityConditionParamInfo faBaoActivityConditionParamInfo = new FaBaoActivityConditionParamInfo();
			faBaoActivityConditionParamInfo.ActivityMode = item.ActivityMode;
			faBaoActivityConditionParamInfo.Params.AddRange(item.Params);
			list.Add(faBaoActivityConditionParamInfo);
			if (_0024WiB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list, _1))
			{
				_1.Add(item);
			}
		}
		if (_1.Count == 0)
		{
			return false;
		}
		return true;
	}

	private bool _0024WiB(FaBaoActivityModeType _1, List<FaBaoActivityConditionParamInfo> _1, List<int> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if ((uint)(_1 - 12) <= 1u)
		{
			foreach (FaBaoActivityConditionParamInfo item in _1)
			{
				if (item.Params == null)
				{
					continue;
				}
				foreach (int item2 in _1)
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

	public void _0024Fwd(Dictionary<int, int> _1)
	{
		int _2 = 0;
		_0024MSB(_1, out _2);
		if (_2 > 0)
		{
			ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
			BagItem item = new BagItem(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, _2);
			_0024Udb._0024Ptd(new List<BagItem> { item });
		}
	}

	public int _0024gwd()
	{
		return m_dcFaBao._0024bye()?.CarryId ?? 0;
	}

	protected override void _0024Gwd(ConfigDataFaBaoCarry _1)
	{
		base._0024Gwd(_1);
		_0024vdb._0024uiB(_1);
		_0024vdb._0024UiB();
		foreach (ConfigDataFaBaoCarryInfo carrySlot in m_dcFaBao._0024bye().CarrySlots)
		{
			int num = m_dcFaBao._0024cye(carrySlot.SlotId);
			if (num > 0)
			{
				IFaBaoActor faBaoActor = _0024WsD(num);
				if (faBaoActor != null)
				{
					_0024vdb._0024viB(carrySlot.SlotId, faBaoActor);
				}
			}
		}
	}

	public IFaBaoActor _0024hwd(int _1, int _1)
	{
		FaBaoInfo faBaoInfo = FaBaoInfo._0024yhb(_1);
		faBaoInfo.CurLevel = new FaBaoLevelInfo
		{
			Level = _1
		};
		return FaBaoActor._0024Zrb(faBaoInfo, this);
	}

	public IFaBaoActor _0024Hwd(int _1, int _1, Dictionary<int, int> _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1);
		if (configDataFaBaoInfo == null)
		{
			return null;
		}
		FaBaoInfo faBaoInfo = FaBaoInfo._0024yhb(_1);
		faBaoInfo.CurLevel = new FaBaoLevelInfo
		{
			Level = _1
		};
		if (_1 != null)
		{
			foreach (KeyValuePair<int, int> item in _1)
			{
				int value = item.Value;
				ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = configDataFaBaoInfo.GetSoulSlotInfoById(item.Key);
				if (soulSlotInfoById != null && soulSlotInfoById.SlotType == FaBaoSoulType.FaBaoSoulType_Point && value > 0)
				{
					FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024bHb(soulSlotInfoById.ID);
					faBaoSoulSlotInfo.Unlock = true;
					faBaoSoulSlotInfo.PointLevel = value;
					faBaoInfo.SoulSlotInfos.set_Item(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
				}
			}
		}
		return FaBaoActor._0024Zrb(faBaoInfo, this);
	}

	public override void _0024iwd(int _1, int _1)
	{
		if (_0024iSB(_1, _1, out var _))
		{
			IFaBaoActor faBaoActor = _0024WsD(_1);
			_0024vdb._0024viB(_1, faBaoActor);
		}
	}

	private void _0024xiB()
	{
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024bye();
		_0024vdb._0024uiB(configDataFaBaoCarry);
		if (configDataFaBaoCarry == null)
		{
			return;
		}
		foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
		{
			int num = _0024eSD(carrySlot.SlotId);
			if (num > 0)
			{
				IFaBaoActor faBaoActor = _0024WsD(num);
				if (faBaoActor != null)
				{
					_0024vdb._0024viB(carrySlot.SlotId, faBaoActor);
				}
			}
		}
	}
}
