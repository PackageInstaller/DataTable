using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.OperatorLog;

namespace ProjectU.LogicComp.Comp.Base;

public abstract class GamePlayerCompComposeBase : GamePlayerCompBase, IGamePlayerCompComposeBase, IGamePlayerComp, IGamePlayerComposeBase, IGameEventPipeListener
{
	protected IComposeDataContainerBase m_dcBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IOperateLog m_operateLog;

	protected int m_kMaxWakanNum;

	protected int m_kSelectCostWakanCount;

	protected int m_kEnergyCountPerWakan;

	protected GamePlayerCompComposeBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Compose";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_MaxWakanNum;
		m_kMaxWakanNum = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		ConfigableConstId configableConstId2 = ConfigableConstId.ConfigableConstId_SelectRecipeCostWakan;
		m_kSelectCostWakanCount = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId2);
		ConfigableConstId configableConstId3 = ConfigableConstId.ConfigableConstId_AcquireWakanPerEnergy;
		m_kEnergyCountPerWakan = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId3);
		m_dcBase = _0024fQB()._0024hqd();
		m_compBagBase = _0024fQB()._0024ypD<GamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024fQB()._0024ypD<GamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compEventPipeBase._0024PsD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.EnergyChange };
	}

	public void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId != GameEventIdDefine.EnergyChange || !(_1 is GameEventDefault gameEventDefault))
		{
			return;
		}
		int num = -gameEventDefault.m_p1;
		if (num > 0)
		{
			int num2 = m_dcBase._0024Swe();
			num = Math.Min(m_kMaxWakanNum * m_kEnergyCountPerWakan - num2, num);
			if (num > 0)
			{
				m_dcBase._0024twe(num);
				int num3 = m_dcBase._0024Swe();
				m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Wakan, num, num3, (GameFunctionType)gameEventDefault.m_p2, "");
			}
		}
	}

	protected virtual bool DecomposeItemsCommon(List<BagItem> _1, out int _1)
	{
		if (_1.Count == 0)
		{
			_1 = 5204;
			return false;
		}
		List<BagItem> list = BagItemHelper._0024MLB(_1);
		foreach (BagItem item in list)
		{
			if (!m_compBagBase._0024WhD(item.m_type, item.m_itemId, item.m_count))
			{
				_1 = 3002;
				return false;
			}
		}
		foreach (BagItem item2 in list)
		{
			if (item2 != null && item2.m_count > 0)
			{
				if (BagItemHelper._0024jLB(item2) == 0)
				{
					_1 = 5205;
					return false;
				}
				if (item2.IsLocked)
				{
					_1 = 3010;
					return false;
				}
				m_compBagBase._0024phD(item2, GameFunctionType.GameFunctionType_ItemDecompose);
			}
		}
		_1 = 0;
		return true;
	}

	public bool CanComposeItem(int _1, int _1, out int _1)
	{
		if (!m_compBagBase._0024WhD(ItemType.ItemType_Recipe, _1, 1))
		{
			_1 = 5201;
			return false;
		}
		ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(_1);
		foreach (ItemInfo needItem in configDataRecipeInfo.NeedItems)
		{
			if (!m_compBagBase._0024WhD(needItem.ItemType, needItem.ItemId, needItem.Count * _1))
			{
				_1 = 3204;
				return false;
			}
		}
		if (!m_compBasicBase._0024PjD(configDataRecipeInfo.NeedCurrencyType, configDataRecipeInfo.NeedCurrencyCount * _1))
		{
			_1 = 2007;
			return false;
		}
		if (!configDataRecipeInfo.IsComsumed && m_compBagBase._0024QhD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3018;
			return false;
		}
		if (configDataRecipeInfo.IsComsumed && _1 != 1)
		{
			_1 = -33;
			return false;
		}
		foreach (ItemInfo item in DropHelper._0024vGb(configDataRecipeInfo.ComposeDrop))
		{
			if (item.ItemType == ItemType.ItemType_EnchantmentScroll && m_compBagBase._0024QhD(BagType.BagType_EnchantmentScroll))
			{
				_1 = 3018;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public virtual bool ComposeItem(int _1, int _1, List<BagItem> _1, out int _1)
	{
		if (!CanComposeItem(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(_1);
		string text = _1.ToString();
		for (int i = 0; i < _1; i++)
		{
			m_compBasicBase._0024eID(configDataRecipeInfo.NeedCurrencyType, -configDataRecipeInfo.NeedCurrencyCount, GameFunctionType.GameFunctionType_ItemCompose, text);
			m_compBagBase._0024PhD(configDataRecipeInfo.NeedItems, GameFunctionType.GameFunctionType_ItemCompose, text);
		}
		if (configDataRecipeInfo.IsComsumed)
		{
			m_compBagBase._0024MhD(ItemType.ItemType_Recipe, _1, 1, GameFunctionType.GameFunctionType_ItemCompose, text);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ComposeSpecial, 1));
		}
		else
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.ComposeSeal, 1));
		}
		return true;
	}

	public bool CanTripodSelect(int _1, bool _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTripodSelectPoolInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SelectRecipeCostWakan;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = (_1 ? 1 : 10);
		if (GetWakanCount() < configDataConfigableConstInt * num)
		{
			_1 = 5202;
			return false;
		}
		if (m_compBagBase._0024QhD(BagType.BagType_Soul))
		{
			_1 = 3015;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void OnTripodSingleSelect(int _1)
	{
		AddWakan(-1, _1.ToString());
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SelectRecipeBestSelectTimes;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		int num = m_dcBase._0024Twe() + 1;
		if (num > configDataConfigableConstInt)
		{
			num -= configDataConfigableConstInt;
		}
		m_dcBase._0024uwe(num);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TripodSelect, 1));
	}

	public int GetWakanCount()
	{
		return m_dcBase._0024Swe() / m_kEnergyCountPerWakan;
	}

	public int GetSelectedTimes()
	{
		return m_dcBase._0024Twe();
	}

	public void AddWakan(int _1, string _1 = "")
	{
		int num = m_kSelectCostWakanCount * _1 * m_kEnergyCountPerWakan;
		m_dcBase._0024twe(num);
		GameFunctionType gameFunctionType = ((_1 > 0) ? GameFunctionType.GameFunctionType_GM : GameFunctionType.GameFunctionType_SoulStoneSelect);
		int num2 = m_dcBase._0024Swe();
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Wakan, num, num2, gameFunctionType, _1);
		if (num < 0)
		{
			IOperateLog operateLog = m_operateLog;
			string text = Math.Abs(num).ToString();
			int num3 = (int)gameFunctionType;
			operateLog.OutputWebActivityConsumeMockCurrency(MockCurrencyType.MockCurrencyType_Wakan, text, num3.ToString(), _1);
		}
	}

	public bool CanSoulDecompose(List<Rarity> _1, bool _1, out int _1)
	{
		if (!_1 && (_1 == null || _1.Count == 0))
		{
			_1 = 3718;
			return false;
		}
		List<SoulItemInfo> canDecomposeSouls = GetCanDecomposeSouls(_1, _1);
		if (canDecomposeSouls == null || canDecomposeSouls.Count == 0)
		{
			_1 = 3717;
			return false;
		}
		_1 = 0;
		return true;
	}

	public List<BagItem> OnSoulDecompose(List<Rarity> _1, bool _1)
	{
		List<SoulItemInfo> canDecomposeSouls = GetCanDecomposeSouls(_1, _1);
		List<BagItem> list = CalcSoulDecomposeOutput(canDecomposeSouls);
		foreach (SoulItemInfo item in canDecomposeSouls)
		{
			m_compBagBase._0024phD(item, GameFunctionType.GameFunctionType_SoulDecompose);
			if (item != null && item.ItemConfig.Rarity == Rarity.Rarity_SSR)
			{
				_0024gQB("SoulDecomposeSSR:" + item);
			}
		}
		foreach (BagItem item2 in list)
		{
			m_compBagBase._0024NhD(item2, GameFunctionType.GameFunctionType_SoulDecompose);
		}
		return list;
	}

	public List<BagItem> CalcSoulDecomposeOutput(List<Rarity> _1, bool _1)
	{
		List<SoulItemInfo> canDecomposeSouls = GetCanDecomposeSouls(_1, _1);
		return CalcSoulDecomposeOutput(canDecomposeSouls);
	}

	protected List<BagItem> CalcSoulDecomposeOutput(List<SoulItemInfo> _1)
	{
		List<BagItem> list = new List<BagItem>();
		if (_1 == null || _1.Count == 0)
		{
			return list;
		}
		Dictionary<Rarity, int> dictionary = new Dictionary<Rarity, int>();
		foreach (SoulItemInfo item2 in _1)
		{
			if (item2 != null && item2.ItemConfig != null)
			{
				int num = m_compBagBase._0024uHD(item2.m_itemId, item2.Level, item2.Exp);
				if (dictionary.ContainsKey(item2.ItemConfig.Rarity))
				{
					dictionary.get_Item(item2.ItemConfig.Rarity) += num;
				}
				else
				{
					dictionary.set_Item(item2.ItemConfig.Rarity, num);
				}
			}
		}
		foreach (KeyValuePair<Rarity, int> item3 in dictionary)
		{
			if (ConfigDataSoulRarityInfo.Rarity2Info.ContainsKey(item3.Key))
			{
				ConfigDataSoulRarityInfo configDataSoulRarityInfo = ConfigDataSoulRarityInfo.Rarity2Info.get_Item(item3.Key);
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataSoulRarityInfo.MeltedItem);
				if (configDataItemInfo.FunParams.Count < 1)
				{
					_0024HQB("soul rarity:{0} MeltedItem.FunParam.Count=0", item3.Key);
				}
				else
				{
					int num2 = item3.Value / configDataItemInfo.FunParams.get_Item(0);
					BagItem item = new BagItem(ItemType.ItemType_Material, configDataSoulRarityInfo.MeltedItem, num2);
					list.Add(item);
				}
			}
		}
		return list;
	}

	public List<SoulItemInfo> GetCanDecomposeSouls(List<Rarity> _1, bool _1)
	{
		List<SoulItemInfo> list = new List<SoulItemInfo>();
		foreach (SoulItemInfo item in m_compBagBase._0024lhD<SoulItemInfo>())
		{
			if (item != null && item.ItemConfig != null && !m_compBagBase._0024XHD(item.InstanceId) && item.Level <= 1 && !item.IsLocked && (_1.Contains(item.ItemConfig.Rarity) || (item.PreDiscard & _1)))
			{
				list.Add(item);
			}
		}
		return list;
	}
}
