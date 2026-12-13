using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompFaBao : GamePlayerCompFaBaoBase, IGamePlayerCompFaBao, IGamePlayerCompFaBaoBase, IGamePlayerComp, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase, IGamePlayerFaBao
{
	private IGamePlayerCompBag _0024zbb;

	private FaBaoFormationSetupActor _0024Zbb;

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
		_0024zbb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		_0024Zbb = new FaBaoFormationSetupActor();
		m_compBagBase._0024dCD((BagItem bagItem) =>
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (_0024sRB(bagItem, dictionary))
			{
				_0024SRB(dictionary, out var _);
			}
		}, ItemType.ItemType_FabaoLinbao, 0);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		_0024LHB();
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (_0024zbb == null)
		{
			return;
		}
		_0024zbb._0024DCD((BagItem bagItem) =>
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (_0024sRB(bagItem, dictionary))
			{
				_0024SRB(dictionary, out var _);
			}
		}, ItemType.ItemType_FabaoLinbao, 0);
	}

	private void _0024KHB(BagItem _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (_0024sRB(_1, dictionary))
		{
			_0024SRB(dictionary, out var _);
		}
	}

	public void _0024wrd(int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null)
		{
			_0024jRB(faBaoActor, out var _);
		}
	}

	public void _0024Wrd(int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null)
		{
			_0024JRB(faBaoActor, _1, out var _);
		}
	}

	public void _0024xrd(int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null)
		{
			_0024kRB(faBaoActor, out var _);
		}
	}

	public void _0024Xrd(int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null)
		{
			_0024KRB(faBaoActor, _1, out var _);
		}
	}

	public void _0024yrd(int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null)
		{
			_0024lRB(faBaoActor, _1, out var _);
		}
	}

	public void _0024Yrd(int _1, int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null)
		{
			_0024LRB(faBaoActor, _1, _1, out var _);
		}
	}

	public void _0024zrd(int _1, int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null)
		{
			_0024mRB(faBaoActor, _1, _1, out var _);
		}
	}

	public void _0024Zrd(int _1, int _1, List<BagItem> _1, out Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		_1 = new Dictionary<int, int>();
		ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
		int num = _1 * _1;
		string text = $"[fabao] extract";
		_0024zbb._0024ocD(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, num, GameFunctionType.GameFunctionType_FaBao, text);
		if (_1.Count <= 0)
		{
			return;
		}
		foreach (BagItem item in _1)
		{
			_0024sRB(item, _1);
		}
		if (_1.Count > 0)
		{
			_0024SRB(_1, out _1);
		}
	}

	public FaBaoFormationSetupActor _0024aRd(int _1)
	{
		if (!_0024PnD(_1, out var _2))
		{
			_2 = 0;
		}
		_0024Zbb._0024iHB(_2);
		return _0024Zbb;
	}

	public void _0024ARd(int _1, int _1)
	{
		if (_0024nRB(_1, _1, out var _))
		{
			IFaBaoActor faBaoActor = _0024GnD(_1);
			_0024Zbb._0024JHB(_1, faBaoActor);
		}
	}

	public bool _0024bRd(BattleType _1, List<int> _1, out List<ConfigDataFaBaoAttachEnergyActivityInfo> _1, out int _1)
	{
		_1 = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		_1 = 0;
		int _2 = 0;
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FaBao, out _2))
		{
			return false;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = m_compOperationalActivityBase._0024CTD(OperationalActivityType.OperationalActivityType_FaBaoAttachEnergy, ActivtyOpenLimitFlag.InOperation);
		if (enumerable == null || enumerable.Count() == 0)
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = enumerable.First();
		_1 = iLBOperationalActivityBase._0024dCe();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)_1);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		foreach (ConfigDataFaBaoAttachEnergyActivityInfo item in _0024QRB(_1, configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, iLBOperationalActivityBase._0024FCe()))
		{
			List<FaBaoActivityConditionParamInfo> list = new List<FaBaoActivityConditionParamInfo>();
			FaBaoActivityConditionParamInfo faBaoActivityConditionParamInfo = new FaBaoActivityConditionParamInfo();
			faBaoActivityConditionParamInfo.ActivityMode = item.ActivityMode;
			faBaoActivityConditionParamInfo.Params.AddRange(item.Params);
			list.Add(faBaoActivityConditionParamInfo);
			if (_0024lHB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list, _1))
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

	private bool _0024lHB(FaBaoActivityModeType _1, List<FaBaoActivityConditionParamInfo> _1, List<int> _1)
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

	public void _0024BRd(Dictionary<int, int> _1)
	{
		int _2 = 0;
		_0024RRB(_1, out _2);
		if (_2 > 0)
		{
			ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
			BagItem item = new BagItem(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, _2);
			_0024zbb._0024LOd(new List<BagItem> { item });
		}
	}

	public int _0024cRd()
	{
		return m_dcFaBao._0024hRe()?.CarryId ?? 0;
	}

	protected override void _0024CRd(ConfigDataFaBaoCarry _1)
	{
		base._0024CRd(_1);
		_0024Zbb._0024IHB(_1);
		_0024Zbb._0024jHB();
		foreach (ConfigDataFaBaoCarryInfo carrySlot in m_dcFaBao._0024hRe().CarrySlots)
		{
			int num = m_dcFaBao._0024iRe(carrySlot.SlotId);
			if (num > 0)
			{
				IFaBaoActor faBaoActor = _0024GnD(num);
				if (faBaoActor != null)
				{
					_0024Zbb._0024JHB(carrySlot.SlotId, faBaoActor);
				}
			}
		}
	}

	public IFaBaoActor _0024dRd(int _1, int _1)
	{
		FaBaoInfo faBaoInfo = FaBaoInfo._0024Vhb(_1);
		faBaoInfo.CurLevel = new FaBaoLevelInfo
		{
			Level = _1
		};
		return FaBaoActor._0024Wrb(faBaoInfo, this);
	}

	public IFaBaoActor _0024DRd(int _1, int _1, Dictionary<int, int> _1)
	{
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1);
		if (configDataFaBaoInfo == null)
		{
			return null;
		}
		FaBaoInfo faBaoInfo = FaBaoInfo._0024Vhb(_1);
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
					FaBaoSoulSlotInfo faBaoSoulSlotInfo = FaBaoSoulSlotInfo._0024Yhb(soulSlotInfoById.ID);
					faBaoSoulSlotInfo.Unlock = true;
					faBaoSoulSlotInfo.PointLevel = value;
					faBaoInfo.SoulSlotInfos.set_Item(faBaoSoulSlotInfo.SlotId, faBaoSoulSlotInfo);
				}
			}
		}
		return FaBaoActor._0024Wrb(faBaoInfo, this);
	}

	public override void _0024eRd(int _1, int _1)
	{
		if (_0024nRB(_1, _1, out var _))
		{
			IFaBaoActor faBaoActor = _0024GnD(_1);
			_0024Zbb._0024JHB(_1, faBaoActor);
		}
	}

	private void _0024LHB()
	{
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024hRe();
		_0024Zbb._0024IHB(configDataFaBaoCarry);
		if (configDataFaBaoCarry == null)
		{
			return;
		}
		foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
		{
			int num = _0024onD(carrySlot.SlotId);
			if (num > 0)
			{
				IFaBaoActor faBaoActor = _0024GnD(num);
				if (faBaoActor != null)
				{
					_0024Zbb._0024JHB(carrySlot.SlotId, faBaoActor);
				}
			}
		}
	}
}
