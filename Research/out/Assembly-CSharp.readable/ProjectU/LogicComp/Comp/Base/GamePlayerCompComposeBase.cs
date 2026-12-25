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

	protected GamePlayerCompComposeBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		ConfigableConstId p = ConfigableConstId.ConfigableConstId_MaxWakanNum;
		m_kMaxWakanNum = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_SelectRecipeCostWakan;
		m_kSelectCostWakanCount = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_AcquireWakanPerEnergy;
		m_kEnergyCountPerWakan = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		m_dcBase = _0024NrB()._0024jrd();
		m_compBagBase = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024NrB()._0024aQD<GamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compEventPipeBase._0024RtD(this);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.EnergyChange };
	}

	public void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId != GameEventIdDefine.EnergyChange || !(p1 is GameEventDefault gameEventDefault))
		{
			return;
		}
		int num = -gameEventDefault.m_p1;
		if (num > 0)
		{
			int num2 = m_dcBase._0024HXe();
			num = Math.Min(m_kMaxWakanNum * m_kEnergyCountPerWakan - num2, num);
			if (num > 0)
			{
				m_dcBase._0024iXe(num);
				int num3 = m_dcBase._0024HXe();
				m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Wakan, num, num3, (GameFunctionType)gameEventDefault.m_p2, "");
			}
		}
	}

	protected virtual bool DecomposeItemsCommon(List<BagItem> p1, out int p2)
	{
		if (p1.Count == 0)
		{
			p2 = 5204;
			return false;
		}
		List<BagItem> list = BagItemHelper._0024vmB(p1);
		foreach (BagItem item in list)
		{
			if (!m_compBagBase._0024YiD(item.m_type, item.m_itemId, item.m_count))
			{
				p2 = 3002;
				return false;
			}
		}
		foreach (BagItem item2 in list)
		{
			if (item2 != null && item2.m_count > 0)
			{
				if (BagItemHelper._0024RmB(item2) == 0)
				{
					p2 = 5205;
					return false;
				}
				if (item2.IsLocked)
				{
					p2 = 3010;
					return false;
				}
				m_compBagBase._0024riD(item2, GameFunctionType.GameFunctionType_ItemDecompose);
			}
		}
		p2 = 0;
		return true;
	}

	public bool CanComposeItem(int p1, int p2, out int p3)
	{
		if (!m_compBagBase._0024YiD(ItemType.ItemType_Recipe, p1, 1))
		{
			p3 = 5201;
			return false;
		}
		ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(p1);
		foreach (ItemInfo needItem in configDataRecipeInfo.NeedItems)
		{
			if (!m_compBagBase._0024YiD(needItem.ItemType, needItem.ItemId, needItem.Count * p2))
			{
				p3 = 3204;
				return false;
			}
		}
		if (!m_compBasicBase._0024RkD(configDataRecipeInfo.NeedCurrencyType, configDataRecipeInfo.NeedCurrencyCount * p2))
		{
			p3 = 2007;
			return false;
		}
		if (!configDataRecipeInfo.IsComsumed && m_compBagBase._0024SiD(BagType.BagType_EnchantmentScroll))
		{
			p3 = 3018;
			return false;
		}
		if (configDataRecipeInfo.IsComsumed && p2 != 1)
		{
			p3 = -33;
			return false;
		}
		foreach (ItemInfo item in DropHelper._0024bHb(configDataRecipeInfo.ComposeDrop))
		{
			if (item.ItemType == ItemType.ItemType_EnchantmentScroll && m_compBagBase._0024SiD(BagType.BagType_EnchantmentScroll))
			{
				p3 = 3018;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public virtual bool ComposeItem(int p1, int p2, List<BagItem> p3, out int p4)
	{
		if (!CanComposeItem(p1, p2, out p4))
		{
			return false;
		}
		ConfigDataRecipeInfo configDataRecipeInfo = ConfigDataLoader.Instance.GetConfigDataRecipeInfo(p1);
		string text = p1.ToString();
		for (int i = 0; i < p2; i++)
		{
			m_compBasicBase._0024gJD(configDataRecipeInfo.NeedCurrencyType, -configDataRecipeInfo.NeedCurrencyCount, GameFunctionType.GameFunctionType_ItemCompose, text);
			m_compBagBase._0024RiD(configDataRecipeInfo.NeedItems, GameFunctionType.GameFunctionType_ItemCompose, text);
		}
		if (configDataRecipeInfo.IsComsumed)
		{
			m_compBagBase._0024OiD(ItemType.ItemType_Recipe, p1, 1, GameFunctionType.GameFunctionType_ItemCompose, text);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ComposeSpecial, 1));
		}
		else
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.ComposeSeal, 1));
		}
		return true;
	}

	public bool CanTripodSelect(int p1, bool p2, out int p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTripodSelectPoolInfo(p1) == null)
		{
			p3 = 3101;
			return false;
		}
		ConfigableConstId p4 = ConfigableConstId.ConfigableConstId_SelectRecipeCostWakan;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p4);
		int num = (p2 ? 1 : 10);
		if (GetWakanCount() < configDataConfigableConstInt * num)
		{
			p3 = 5202;
			return false;
		}
		if (m_compBagBase._0024SiD(BagType.BagType_Soul))
		{
			p3 = 3015;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void OnTripodSingleSelect(int p1)
	{
		AddWakan(-1, p1.ToString());
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_SelectRecipeBestSelectTimes;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		int num = m_dcBase.GetSelectedTimes() + 1;
		if (num > configDataConfigableConstInt)
		{
			num -= configDataConfigableConstInt;
		}
		m_dcBase._0024jXe(num);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TripodSelect, 1));
	}

	public int GetWakanCount()
	{
		return m_dcBase._0024HXe() / m_kEnergyCountPerWakan;
	}

	public int GetSelectedTimes()
	{
		return m_dcBase.GetSelectedTimes();
	}

	public void AddWakan(int p1, string p2 = "")
	{
		int num = m_kSelectCostWakanCount * p1 * m_kEnergyCountPerWakan;
		m_dcBase._0024iXe(num);
		GameFunctionType gameFunctionType = ((p1 > 0) ? GameFunctionType.GameFunctionType_GM : GameFunctionType.GameFunctionType_SoulStoneSelect);
		int num2 = m_dcBase._0024HXe();
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Wakan, num, num2, gameFunctionType, p2);
		if (num < 0)
		{
			IOperateLog operateLog = m_operateLog;
			string p3 = Math.Abs(num).ToString();
			int num3 = (int)gameFunctionType;
			operateLog.OutputWebActivityConsumeMockCurrency(MockCurrencyType.MockCurrencyType_Wakan, p3, num3.ToString(), p2);
		}
	}

	public bool CanSoulDecompose(List<Rarity> p1, bool p2, out int p3)
	{
		if (!p2 && (p1 == null || p1.Count == 0))
		{
			p3 = 3718;
			return false;
		}
		List<SoulItemInfo> canDecomposeSouls = GetCanDecomposeSouls(p1, p2);
		if (canDecomposeSouls == null || canDecomposeSouls.Count == 0)
		{
			p3 = 3717;
			return false;
		}
		p3 = 0;
		return true;
	}

	public List<BagItem> OnSoulDecompose(List<Rarity> p1, bool p2)
	{
		List<SoulItemInfo> canDecomposeSouls = GetCanDecomposeSouls(p1, p2);
		List<BagItem> list = CalcSoulDecomposeOutput(canDecomposeSouls);
		foreach (SoulItemInfo item in canDecomposeSouls)
		{
			m_compBagBase._0024riD(item, GameFunctionType.GameFunctionType_SoulDecompose);
			if (item != null && item.ItemConfig.Rarity == Rarity.Rarity_SSR)
			{
				_0024OrB("SoulDecomposeSSR:" + item);
			}
		}
		foreach (BagItem item2 in list)
		{
			m_compBagBase._0024PiD(item2, GameFunctionType.GameFunctionType_SoulDecompose);
		}
		return list;
	}

	public List<BagItem> CalcSoulDecomposeOutput(List<Rarity> p1, bool p2)
	{
		List<SoulItemInfo> canDecomposeSouls = GetCanDecomposeSouls(p1, p2);
		return CalcSoulDecomposeOutput(canDecomposeSouls);
	}

	protected List<BagItem> CalcSoulDecomposeOutput(List<SoulItemInfo> p1)
	{
		List<BagItem> list = new List<BagItem>();
		if (p1 == null || p1.Count == 0)
		{
			return list;
		}
		Dictionary<Rarity, int> dictionary = new Dictionary<Rarity, int>();
		foreach (SoulItemInfo item2 in p1)
		{
			if (item2 != null && item2.ItemConfig != null)
			{
				int num = m_compBagBase._0024wID(item2.m_itemId, item2.Level, item2.Exp);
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
					_0024qrB("soul rarity:{0} MeltedItem.FunParam.Count=0", item3.Key);
				}
				else
				{
					int p2 = item3.Value / configDataItemInfo.FunParams.get_Item(0);
					BagItem item = new BagItem(ItemType.ItemType_Material, configDataSoulRarityInfo.MeltedItem, p2);
					list.Add(item);
				}
			}
		}
		return list;
	}

	public List<SoulItemInfo> GetCanDecomposeSouls(List<Rarity> p1, bool p2)
	{
		List<SoulItemInfo> list = new List<SoulItemInfo>();
		foreach (SoulItemInfo item in m_compBagBase._0024niD<SoulItemInfo>())
		{
			if (item != null && item.ItemConfig != null && !m_compBagBase._0024ZID(item.InstanceId) && item.Level <= 1 && !item.IsLocked && (p1.Contains(item.ItemConfig.Rarity) || (item.PreDiscard & p2)))
			{
				list.Add(item);
			}
		}
		return list;
	}
}
