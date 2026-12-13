using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompMountainBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompMountainBase, IGamePlayerComp, IGamePlayerMountainBase, ICustomizedProviderForBattle
{
	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	private IGamePlayerCompHomeBase _0024Ynb;

	protected IMountainDataContainerBase m_dcBase;

	protected DateTime m_mountainSystemNextRefreshTime = DateTime.MaxValue;

	[CompilerGenerated]
	private Action<DateTime> _0024znb;

	protected IOperateLog m_operateLog;

	protected IGamePlayerCompOldWorldClassicBase m_compOldWorldClassic;

	protected List<ItemInfo> m_beforeExchangeItems = new List<ItemInfo>();

	protected List<BagItem> m_afterExchangeItems = new List<BagItem>();

	public event Action<DateTime> EventOnSeasonRefresh
	{
		[CompilerGenerated]
		add
		{
			Action<DateTime> action = _0024znb;
			Action<DateTime> action2;
			do
			{
				action2 = action;
				Action<DateTime> value2 = (Action<DateTime>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024znb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DateTime> action = _0024znb;
			Action<DateTime> action2;
			do
			{
				action2 = action;
				Action<DateTime> value2 = (Action<DateTime>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024znb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override string GetName()
	{
		return "Mountain";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024kqd();
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		_0024Ynb = _0024fQB()._0024ypD<IGamePlayerCompHomeBase>("Home");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compOldWorldClassic = _0024fQB()._0024ypD<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		m_compOldWorldClassic.EventOnWeeklyTreasureBoxGet += (GameFunctionType gameFunctionType) =>
		{
			if (gameFunctionType == GameFunctionType.GameFunctionType_Mountain)
			{
				int num = 0;
				int num2 = 0;
				foreach (KeyValuePair<int, ConfigDataMountainInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMountainInfo())
				{
					ConfigDataMountainInfo value = item.Value;
					if (value != null)
					{
						int level = value.Level;
						if (level <= m_compBasicBase._0024uiD() && level > num)
						{
							num = level;
							num2 = value.ID;
						}
					}
				}
				if (num2 != 0)
				{
					m_dcBase._0024ZcE(num2);
					m_dcBase._0024HCE();
					m_dcBase._0024cCE();
					_0024Lie(int.MaxValue);
				}
			}
		};
		if (m_compOldWorldClassic._0024jCe() && m_dcBase._0024zcE() != 0 && !_0024ZCc())
		{
			m_compOldWorldClassic._0024bIe(GameFunctionType.GameFunctionType_Mountain);
		}
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		if (m_compBasicBase._0024NTd() >= m_mountainSystemNextRefreshTime)
		{
			_0024lie();
			m_mountainSystemNextRefreshTime = _0024bdc(m_compBasicBase._0024NTd());
			if (_0024znb != null)
			{
				_0024znb(m_mountainSystemNextRefreshTime);
			}
		}
	}

	private void _0024xCc(GameFunctionType _1)
	{
		if (_1 != GameFunctionType.GameFunctionType_Mountain)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataMountainInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMountainInfo())
		{
			ConfigDataMountainInfo value = item.Value;
			if (value != null)
			{
				int level = value.Level;
				if (level <= m_compBasicBase._0024uiD() && level > num)
				{
					num = level;
					num2 = value.ID;
				}
			}
		}
		if (num2 != 0)
		{
			m_dcBase._0024ZcE(num2);
			m_dcBase._0024HCE();
			m_dcBase._0024cCE();
			_0024Lie(int.MaxValue);
		}
	}

	protected bool _0024XCc(int _1, out int _1)
	{
		int num = m_dcBase._0024zcE();
		if (!_0024ZCc() && num > 0)
		{
			_1 = 6402;
			return false;
		}
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(_1);
		if (configDataMountainInfo == null)
		{
			_1 = 6401;
			return false;
		}
		if (m_compBasicBase._0024uiD() < configDataMountainInfo.Level)
		{
			_1 = 2006;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024eYD(int _1)
	{
		m_dcBase._0024dCE(_1);
	}

	public void _0024yCc(int _1, DateTime _1, List<MountainNodeInfo> _1)
	{
		m_dcBase._0024ZcE(_1);
		m_dcBase._0024ACE(_1);
		m_dcBase._0024sCE(_1);
		m_mountainSystemNextRefreshTime = _1;
		m_compOldWorldClassic._0024bIe(GameFunctionType.GameFunctionType_Mountain);
	}

	public void _0024EYD(int _1, List<BagItem> _1)
	{
		MountainEventInfo mountainEventInfo = (m_dcBase._0024iCE() as MountainEventNodeInfo).EventInfos.get_Item(m_dcBase._0024CCE());
		ConfigDataMountainShopEventInfo configDataMountainShopEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainShopEventInfo(mountainEventInfo.EventId);
		ItemInfoWithWeight buyItem = configDataMountainShopEventInfo.Items.get_Item(_1);
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(buyItem.Id);
		List<ItemInfo> prices = new List<ItemInfo>();
		configDataMountainItemInfo.Price.ForEach((ItemInfo itemInfo) =>
		{
			ItemInfo item = new ItemInfo
			{
				ItemType = itemInfo.ItemType,
				ItemId = itemInfo.ItemId,
				Count = itemInfo.Count * buyItem.Count
			};
			prices.Add(item);
		});
		m_compBagBase._0024PhD(prices, GameFunctionType.GameFunctionType_MountainShop);
		m_dcBase._0024hCE(_1);
		m_dcBase._0024LCE(_1);
		m_dcBase._0024rCE(_1);
		m_dcBase._0024SCE(m_dcBase._0024tCE() + 1);
	}

	public void _0024fYD(int _1)
	{
		MountainEventInfo mountainEventInfo = (m_dcBase._0024iCE() as MountainEventNodeInfo).EventInfos.get_Item(m_dcBase._0024CCE());
		m_dcBase._0024MCE(_1, mountainEventInfo.PrayBuffId);
		_0024iYD();
	}

	public void _0024FYD(List<BagItem> _1)
	{
		m_dcBase._0024LCE(_1);
		m_dcBase._0024rCE(_1);
		_0024iYD();
	}

	public void _0024gYD(int _1)
	{
		m_dcBase._0024eCE(_1);
	}

	public void _0024GYD(List<BagItem> _1)
	{
		m_dcBase._0024LCE(_1);
		m_dcBase._0024rCE(_1);
		_0024iYD();
	}

	public void _0024hYD(MountainBattleBeforeChoice _1, bool _1, List<BagItem> _1)
	{
		m_dcBase._0024fCE(_1);
		m_dcBase._0024dCE((int)_1);
		switch (_1)
		{
		case MountainBattleBeforeChoice.Extort:
			if (_1)
			{
				break;
			}
			goto case MountainBattleBeforeChoice.Free;
		case MountainBattleBeforeChoice.Free:
		{
			MountainBattleNodeInfo mountainBattleNodeInfo = m_dcBase._0024iCE() as MountainBattleNodeInfo;
			ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
			m_compBasicBase._0024BjD(-configDataMountainBattleInfo.EnergySuccess, GameFunctionType.GameFunctionType_MountainBattle, _1: true, mountainBattleNodeInfo.BattleId.ToString());
			m_compBasicBase._0024bjD(configDataMountainBattleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_MountainBattle, mountainBattleNodeInfo.BattleId.ToString());
			m_dcBase._0024LCE(_1);
			m_dcBase._0024rCE(_1);
			_0024iYD();
			break;
		}
		}
	}

	public void _0024HYD(int _1)
	{
		m_dcBase._0024gCE(_1);
		m_compBattleBase._0024JJd(BattleType.BattleType_Mountain);
	}

	protected void _0024YCc(bool _1, List<int> _1, List<int> _1, IEnumerable<int> _1, List<BagItem> _1, int _1)
	{
		MountainBattleNodeInfo mountainBattleNodeInfo = m_dcBase._0024iCE() as MountainBattleNodeInfo;
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
		if (_1)
		{
			if (_1 != null)
			{
				foreach (int item in _1)
				{
					m_compCharacterBase._0024qmD(item)?._0024dld(configDataMountainBattleInfo.CharExpReward, GameFunctionType.GameFunctionType_MountainBattle);
				}
			}
			m_compBasicBase._0024bjD(configDataMountainBattleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_MountainBattle, mountainBattleNodeInfo.BattleId.ToString());
			m_compBasicBase._0024BjD(-configDataMountainBattleInfo.EnergySuccess, GameFunctionType.GameFunctionType_MountainBattle, _1: true, mountainBattleNodeInfo.BattleId.ToString());
			m_dcBase._0024OCE(1);
			m_dcBase._0024LCE(_1);
			m_dcBase._0024rCE(_1);
			if (_1 != null)
			{
				m_dcBase._0024PCE(_1.Count);
			}
			int num = m_dcBase._0024FCE();
			m_compBagBase._0024MhD(ItemType.ItemType_MountainArtifact, num, 1, GameFunctionType.GameFunctionType_MountainBattle);
			if (_1 != null)
			{
				foreach (int item2 in _1)
				{
					m_dcBase._0024JCE(item2);
				}
				m_dcBase._0024NCE(_1.Count());
			}
			_0024iYD();
			_0024cdc(_1);
		}
		else
		{
			m_dcBase._0024gCE(-1);
			m_compBasicBase._0024BjD(-configDataMountainBattleInfo.EnergyFail, GameFunctionType.GameFunctionType_MountainBattle, _1: true, mountainBattleNodeInfo.BattleId.ToString());
		}
		m_compBattleBase._0024pJd();
	}

	public void _0024iYD()
	{
		m_dcBase._0024HCE();
		int num = m_dcBase._0024uCE(m_dcBase._0024zcE());
		int num2 = m_dcBase._0024bCE();
		if (num2 > num)
		{
			m_dcBase._0024UCE(m_dcBase._0024zcE(), num2);
		}
		m_dcBase._0024BCE(num2 + 1);
		if (m_dcBase._0024iCE() == null)
		{
			int num3 = m_dcBase._0024zcE();
			_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.CompleteMountainChapter, num3));
		}
	}

	protected virtual IEnumerable<BagItem> _0024jie()
	{
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(m_dcBase._0024zcE());
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(configDataMountainInfo.Exchange);
		int num = int.MaxValue;
		foreach (ItemInfo item in configDataMountainItemInfo.Price)
		{
			BagItem bagItem = m_compBagBase._0024jhD<BagItem>(item.ItemType, item.ItemId);
			if (bagItem == null)
			{
				num = 0;
				break;
			}
			num = Math.Min(num, bagItem.m_count / item.Count);
		}
		if (num != int.MaxValue && num > 0)
		{
			foreach (ItemInfo item2 in configDataMountainItemInfo.Price)
			{
				m_compBagBase._0024MhD(item2.ItemType, item2.ItemId, item2.Count * num, GameFunctionType.GameFunctionType_Mountain);
				ItemInfo itemInfo = item2.Copy();
				itemInfo.Count = item2.Count * num;
				m_beforeExchangeItems.Add(itemInfo);
			}
		}
		return EnumerableEmptyRefs.EmptyBagItems;
	}

	protected ItemInfo _0024zCc(int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return null;
		}
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(_1);
		if (configDataMountainItemInfo == null)
		{
			return null;
		}
		int num = int.MaxValue;
		foreach (ItemInfo item in configDataMountainItemInfo.Price)
		{
			BagItem bagItem = m_compBagBase._0024jhD<BagItem>(item.ItemType, item.ItemId);
			if (bagItem == null)
			{
				num = 0;
				break;
			}
			num = Math.Min(num, bagItem.m_count / item.Count);
		}
		if (num != int.MaxValue && num > 0)
		{
			return new ItemInfo
			{
				ItemType = configDataItemInfo.ItemType,
				ItemId = configDataItemInfo.ID,
				Count = num
			};
		}
		return null;
	}

	public bool _0024IYD()
	{
		int num = m_dcBase._0024uCE(m_dcBase._0024zcE());
		if (m_dcBase._0024bCE() > num)
		{
			return false;
		}
		MountainNodeInfo mountainNodeInfo = m_dcBase._0024iCE();
		if (!(mountainNodeInfo is MountainBattleNodeInfo mountainBattleNodeInfo))
		{
			return false;
		}
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
		if (configDataMountainBattleInfo.Type == MountainBattleNodeType.MountainBattleNodeType_Boss && !_0024KYD())
		{
			return false;
		}
		ConfigDataMountainBattleNodeInfo configDataMountainBattleNodeInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleNodeInfo(mountainNodeInfo.NodeId);
		IntPair intPair = null;
		for (int i = 0; i < configDataMountainBattleInfo.BattlelPower.Count && (intPair == null || configDataMountainBattleNodeInfo.Level >= configDataMountainBattleInfo.BattlelPower.get_Item(i).Key); i++)
		{
			intPair = configDataMountainBattleInfo.BattlelPower.get_Item(i);
		}
		if (intPair == null)
		{
			_0024HQB("十里山河战场找不到战力区间 nodeId:" + mountainBattleNodeInfo.NodeId);
			return false;
		}
		int num2 = (int)((float)configDataMountainBattleNodeInfo.Level / (float)intPair.Key * (float)intPair.Value * (float)configDataMountainBattleInfo.TriggerRatio / 100f);
		return m_compCharacterBase._0024GMD() >= num2;
	}

	public bool _0024Jie(out int _1, int _1 = 0)
	{
		List<int> list = m_dcBase._0024jCE();
		if (list.Count == 0)
		{
			_1 = 6409;
			return false;
		}
		if (_1 > 0 && !list.Contains(_1))
		{
			_1 = 6409;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024kie(int _1 = 0)
	{
		List<int> list = m_dcBase._0024jCE();
		if (_1 > 0)
		{
			m_dcBase._0024kCE(_1);
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (int item in list)
		{
			int num3 = m_compCharacterBase._0024qmD(item)._0024dJC();
			if (num3 > num2)
			{
				num = item;
				num2 = num3;
			}
		}
		m_dcBase._0024kCE(num);
	}

	public bool _0024ZCc()
	{
		DateTime dateTime = m_dcBase._0024aCE();
		return m_compBasicBase._0024NTd() >= dateTime;
	}

	public bool _0024Kie()
	{
		if (m_dcBase._0024zcE() == 0)
		{
			return false;
		}
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(m_dcBase._0024zcE());
		if (configDataMountainInfo == null)
		{
			return false;
		}
		int num = 0;
		foreach (ConfigDataMountainChapterInfo chapter in configDataMountainInfo.Chapters)
		{
			num += chapter.Nodes.Count;
		}
		if (m_dcBase._0024bCE() < num)
		{
			return false;
		}
		return true;
	}

	public void _0024lie()
	{
		m_dcBase._0024TCE();
		m_compBagBase._0024qhD(ItemType.ItemType_MountainArtifact, GameFunctionType.GameFunctionType_Mountain);
		m_beforeExchangeItems.Clear();
		m_afterExchangeItems.Clear();
	}

	public void _0024Lie(int _1)
	{
		m_dcBase._0024HCE();
		m_dcBase._0024BCE(_1);
		int num = m_dcBase._0024zcE();
		if (_1 > m_dcBase._0024uCE(num))
		{
			m_dcBase._0024UCE(num, _1);
		}
	}

	public DateTime _0024jYD()
	{
		return m_mountainSystemNextRefreshTime;
	}

	public void _0024CFD(DateTime _1)
	{
		m_mountainSystemNextRefreshTime = _1;
	}

	private void _0024adc(ref List<int> _1, ref List<int> _1)
	{
		if (!(m_dcBase._0024iCE() is MountainBattleNodeInfo mountainBattleNodeInfo))
		{
			return;
		}
		List<int> list = new List<int>();
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
		if (m_dcBase._0024ECE() && configDataMountainBattleInfo.AngryAssistId > 0)
		{
			list.Add(configDataMountainBattleInfo.AngryAssistId);
		}
		foreach (BagItem item in m_compBagBase._0024khD<BagItem>(ItemType.ItemType_MountainArtifact))
		{
			ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(item.m_itemId);
			if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_EnhanceBattle && configDataMountainItemInfo.FuncParam1 > 0 && (configDataMountainItemInfo.FuncParam2 || !list.Contains(configDataMountainItemInfo.FuncParam1)))
			{
				list.Add(configDataMountainItemInfo.FuncParam1);
			}
		}
		list.AddRange(_0024JYD());
		foreach (int item2 in list)
		{
			ConfigDataMountainAssistCampInfo configDataMountainAssistCampInfo = ConfigDataLoader.Instance.GetConfigDataMountainAssistCampInfo(item2);
			if (configDataMountainAssistCampInfo != null)
			{
				if (_1 != null && configDataMountainAssistCampInfo.ToAttacker)
				{
					_1.Add(configDataMountainAssistCampInfo.AssistId);
				}
				if (_1 != null && configDataMountainAssistCampInfo.ToDefender)
				{
					_1.Add(configDataMountainAssistCampInfo.AssistId);
				}
			}
		}
	}

	public IEnumerable<int> _0024JYD()
	{
		MountainNodeInfo mountainNodeInfo = m_dcBase._0024iCE();
		MountainBattleNodeInfo battleNode = mountainNodeInfo as MountainBattleNodeInfo;
		if (battleNode == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		int num = m_dcBase._0024FCE();
		int replaceAssistId = battleNode.BattleAssistId;
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(num);
		if (battleNode.BattleAssistId > 0)
		{
			list.Add(battleNode.BattleAssistId);
		}
		if (configDataMountainItemInfo != null)
		{
			if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_AssistReplace)
			{
				configDataMountainItemInfo.FuncParam3.ForEach((IntPair intPair) =>
				{
					if (intPair.Key == battleNode.BattleAssistId)
					{
						replaceAssistId = intPair.Value;
					}
				});
				if (replaceAssistId > 0)
				{
					list.Remove(battleNode.BattleAssistId);
					list.Add(replaceAssistId);
				}
			}
			else if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_AssistAdd && configDataMountainItemInfo.FuncParam1 > 0)
			{
				list.Add(configDataMountainItemInfo.FuncParam1);
			}
		}
		return list;
	}

	private List<ParticularBufInfo> _0024Adc()
	{
		List<ParticularBufInfo> list = new List<ParticularBufInfo>();
		foreach (KeyValuePair<int, int> item2 in m_dcBase._0024mCE())
		{
			ParticularBufInfo item = new ParticularBufInfo
			{
				BufId = item2.Value,
				BufSrcType = BufSrcType.MountainCharEnhance,
				CharId = item2.Key
			};
			list.Add(item);
		}
		return list;
	}

	public List<int> _0024kYD()
	{
		return m_dcBase._0024jCE();
	}

	public bool _0024KYD()
	{
		int num = m_dcBase._0024vCE(m_dcBase._0024iCE().NodeId);
		if (num == 0)
		{
			return false;
		}
		return _0024fQB()._0024XpD(RectificationFunctionType.AddMountainBossFree) >= num;
	}

	public bool _0024lYD(out int _1, out int _1, out List<int> _1)
	{
		_1 = 0;
		_1 = null;
		int num = m_dcBase._0024zcE();
		if (num == 0)
		{
			_1 = 6414;
			return false;
		}
		if (m_dcBase._0024iCE() == null)
		{
			_1 = 6411;
			return false;
		}
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(num);
		if (configDataMountainInfo == null)
		{
			_1 = 6401;
			return false;
		}
		if (configDataMountainInfo.Level > m_dcBase._0024VCE())
		{
			_1 = 6415;
			return false;
		}
		IHomeBuilding homeBuilding = _0024Ynb._0024zAe<IHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain);
		if (homeBuilding == null)
		{
			_1 = 6415;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_MountainSweepNeedHomeBuildingLevel;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (homeBuilding.GetLevel() < configDataConfigableConstInt)
		{
			_1 = 6415;
			return false;
		}
		if (m_compBagBase._0024QhD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3018;
			return false;
		}
		int i = m_dcBase._0024bCE();
		for (List<MountainNodeInfo> list = m_dcBase._0024ICE(); i < list.Count; i++)
		{
			MountainNodeInfo mountainNodeInfo = list.get_Item(i);
			if (mountainNodeInfo == null)
			{
				continue;
			}
			int num2;
			if (mountainNodeInfo.NodeType == MountainNodeType.MountainNodeType_Battle)
			{
				if (!(mountainNodeInfo is MountainBattleNodeInfo mountainBattleNodeInfo))
				{
					continue;
				}
				ConfigDataMountainBattleNodeInfo configDataMountainBattleNodeInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleNodeInfo(mountainBattleNodeInfo.NodeId);
				if (configDataMountainBattleNodeInfo == null)
				{
					_1 = -111;
					return false;
				}
				ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
				if (configDataMountainBattleInfo == null)
				{
					_1 = -111;
					return false;
				}
				_1 += configDataMountainBattleInfo.EnergySuccess;
				num2 = configDataMountainBattleNodeInfo.Reward;
			}
			else
			{
				ConfigDataMountainEventNodeInfo configDataMountainEventNodeInfo = ConfigDataLoader.Instance.GetConfigDataMountainEventNodeInfo(mountainNodeInfo.NodeId);
				if (configDataMountainEventNodeInfo == null)
				{
					_1 = -111;
					return false;
				}
				num2 = configDataMountainEventNodeInfo.SweepDropId;
			}
			if (_1 == null)
			{
				_1 = new List<int>();
			}
			if (num2 > 0)
			{
				_1.Add(num2);
			}
		}
		if (!m_compBasicBase._0024ZiD(_1))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public static DateTime _0024bdc(DateTime _1)
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_MountainRefreshSeasonHour;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		DateTime dateTime = _1;
		if (_1.DayOfWeek == DayOfWeek.Sunday)
		{
			dateTime = _1.AddDays(1.0);
			return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, configDataConfigableConstInt, 0, 0);
		}
		if (_1.DayOfWeek == DayOfWeek.Monday && _1.Hour < configDataConfigableConstInt)
		{
			return new DateTime(_1.Year, _1.Month, _1.Day, configDataConfigableConstInt, 0, 0);
		}
		int num = (int)(7 - (_1.DayOfWeek - 1));
		dateTime = _1.AddDays(num);
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, configDataConfigableConstInt, 0, 0);
	}

	protected void _0024Bdc(int _1, List<BagItem> _1)
	{
		m_dcBase._0024HCE();
		m_dcBase._0024cCE();
		m_dcBase._0024LCE(_1);
		int num = m_dcBase._0024zcE();
		m_compBasicBase._0024BjD(-_1, GameFunctionType.GameFunctionType_Mountain, _1: false, num.ToString());
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.CompleteMountainChapter, num));
	}

	private void _0024cdc(int _1)
	{
		if (m_dcBase._0024iCE() != null)
		{
			_0024gQB("CheckMountainCanSweep failed, not all node finished, node index:{0}", m_dcBase._0024bCE());
			return;
		}
		int num = m_dcBase._0024zcE();
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(num);
		if (configDataMountainInfo == null)
		{
			_0024gQB("CheckMountainCanSweep failed, cannot find mountain info, mountain id:{0}", num);
			return;
		}
		if (configDataMountainInfo.Level <= m_dcBase._0024VCE())
		{
			_0024gQB("CheckMountainCanSweep failed, mountain level:{0} <= sweep level:{1}", configDataMountainInfo.Level, m_dcBase._0024VCE());
			return;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_MountainSweepNeedBattleTurnCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (_1 > configDataConfigableConstInt)
		{
			_0024gQB("CheckMountainCanSweep failed, battle turn count:{0} > need:{1}", _1, configDataConfigableConstInt);
		}
		else
		{
			m_dcBase._0024wCE(configDataMountainInfo.Level);
		}
	}

	private IEnumerable<BattleType> _0024mie()
	{
		return new List<BattleType> { BattleType.BattleType_Mountain };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mie
		return this._0024mie();
	}

	private bool _0024Mie(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_Mountain)
		{
			_1 = 0;
			return true;
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mie
		return this._0024Mie(_1, out _1);
	}

	private IEnumerable<int> _0024nie(BattleType _1)
	{
		return _0024kYD();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nie
		return this._0024nie(_1);
	}

	private BattleBase _0024Nie(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nie
		return this._0024Nie(_1, _1);
	}

	private void _0024oie(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oie
		this._0024oie(_1);
	}

	private void _0024Oie(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Oie
		this._0024Oie(_1, out _1);
	}

	private BattleCamp _0024pie(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pie
		return this._0024pie(_1);
	}

	private bool _0024Pie(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Pie
		return this._0024Pie(_1);
	}

	private bool _0024qie(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qie
		return this._0024qie(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Qie(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qie
		this._0024Qie(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024rie(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rie
		this._0024rie(_1, ref _1, ref _1, _1);
	}

	private void _0024Rie(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != null)
		{
			_1.AddRange(_0024Adc());
		}
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Rie
		this._0024Rie(_1, _1, ref _1, ref _1);
	}

	private void _0024sie(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		_0024adc(ref _1, ref _1);
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sie
		this._0024sie(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Sie(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Sie
		return this._0024Sie(_1);
	}
}
