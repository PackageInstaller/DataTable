using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompMountainBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompMountainBase, IGamePlayerComp, IGamePlayerMountainBase, ICustomizedProviderForBattle
{
	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	private IGamePlayerCompHomeBase _0024wNb;

	protected IMountainDataContainerBase m_dcBase;

	protected DateTime m_mountainSystemNextRefreshTime = DateTime.MaxValue;

	[CompilerGenerated]
	private Action<DateTime> _0024WNb;

	protected IOperateLog m_operateLog;

	protected IGamePlayerCompOldWorldClassicBase m_compOldWorldClassic;

	protected List<ItemInfo> m_beforeExchangeItems = new List<ItemInfo>();

	protected List<BagItem> m_afterExchangeItems = new List<BagItem>();

	public event Action<DateTime> EventOnSeasonRefresh
	{
		[CompilerGenerated]
		add
		{
			Action<DateTime> action = _0024WNb;
			Action<DateTime> action2;
			do
			{
				action2 = action;
				Action<DateTime> value2 = (Action<DateTime>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024WNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DateTime> action = _0024WNb;
			Action<DateTime> action2;
			do
			{
				action2 = action;
				Action<DateTime> value2 = (Action<DateTime>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024WNb, value2, action2);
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
		m_dcBase = _0024NrB()._0024mrd();
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024wNb = _0024NrB()._0024aQD<IGamePlayerCompHomeBase>("Home");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compOldWorldClassic = _0024NrB()._0024aQD<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		m_compOldWorldClassic.EventOnWeeklyTreasureBoxGet += (GameFunctionType p1) =>
		{
			if (p1 == GameFunctionType.GameFunctionType_Mountain)
			{
				int num = 0;
				int num2 = 0;
				foreach (KeyValuePair<int, ConfigDataMountainInfo> item in ConfigDataLoader.Instance.GetAllConfigDataMountainInfo())
				{
					ConfigDataMountainInfo value = item.Value;
					if (value != null)
					{
						int level = value.Level;
						if (level <= m_compBasicBase._0024wjD() && level > num)
						{
							num = level;
							num2 = value.ID;
						}
					}
				}
				if (num2 != 0)
				{
					m_dcBase._0024qDE(num2);
					m_dcBase._0024yDE();
					m_dcBase._0024SDE();
					_0024AJe(int.MaxValue);
				}
			}
		};
		if (m_compOldWorldClassic._0024RDe() && m_dcBase._0024PDE() != 0 && !_0024NDc())
		{
			m_compOldWorldClassic._0024qJe(GameFunctionType.GameFunctionType_Mountain);
		}
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		if (m_compBasicBase._0024PUd() >= m_mountainSystemNextRefreshTime)
		{
			_0024aJe();
			m_mountainSystemNextRefreshTime = _0024pDc(m_compBasicBase._0024PUd());
			if (_0024WNb != null)
			{
				_0024WNb(m_mountainSystemNextRefreshTime);
			}
		}
	}

	private void _0024lDc(GameFunctionType p1)
	{
		if (p1 != GameFunctionType.GameFunctionType_Mountain)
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
				if (level <= m_compBasicBase._0024wjD() && level > num)
				{
					num = level;
					num2 = value.ID;
				}
			}
		}
		if (num2 != 0)
		{
			m_dcBase._0024qDE(num2);
			m_dcBase._0024yDE();
			m_dcBase._0024SDE();
			_0024AJe(int.MaxValue);
		}
	}

	protected bool _0024LDc(int p1, out int p2)
	{
		int num = m_dcBase._0024PDE();
		if (!_0024NDc() && num > 0)
		{
			p2 = 6402;
			return false;
		}
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(p1);
		if (configDataMountainInfo == null)
		{
			p2 = 6401;
			return false;
		}
		if (m_compBasicBase._0024wjD() < configDataMountainInfo.Level)
		{
			p2 = 2006;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024gZD(int p1)
	{
		m_dcBase._0024TDE(p1);
	}

	public void _0024mDc(int p1, DateTime p2, List<MountainNodeInfo> p3)
	{
		m_dcBase._0024qDE(p1);
		m_dcBase._0024rDE(p2);
		m_dcBase._0024IeE(p3);
		m_mountainSystemNextRefreshTime = p2;
		m_compOldWorldClassic._0024qJe(GameFunctionType.GameFunctionType_Mountain);
	}

	public void _0024GZD(int p1, List<BagItem> p2)
	{
		MountainEventInfo mountainEventInfo = (m_dcBase._0024YDE() as MountainEventNodeInfo).EventInfos.get_Item(m_dcBase._0024tDE());
		ConfigDataMountainShopEventInfo configDataMountainShopEventInfo = ConfigDataLoader.Instance.GetConfigDataMountainShopEventInfo(mountainEventInfo.EventId);
		ItemInfoWithWeight buyItem = configDataMountainShopEventInfo.Items.get_Item(p1);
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
		m_compBagBase._0024RiD(prices, GameFunctionType.GameFunctionType_MountainShop);
		m_dcBase._0024XDE(p1);
		m_dcBase._0024ceE(p2);
		m_dcBase._0024HeE(p2);
		m_dcBase._0024jeE(m_dcBase._0024JeE() + 1);
	}

	public void _0024hZD(int p1)
	{
		MountainEventInfo mountainEventInfo = (m_dcBase._0024YDE() as MountainEventNodeInfo).EventInfos.get_Item(m_dcBase._0024tDE());
		m_dcBase._0024deE(p1, mountainEventInfo.PrayBuffId);
		_0024kZD();
	}

	public void _0024HZD(List<BagItem> p1)
	{
		m_dcBase._0024ceE(p1);
		m_dcBase._0024HeE(p1);
		_0024kZD();
	}

	public void _0024iZD(int p1)
	{
		m_dcBase._0024UDE(p1);
	}

	public void _0024IZD(List<BagItem> p1)
	{
		m_dcBase._0024ceE(p1);
		m_dcBase._0024HeE(p1);
		_0024kZD();
	}

	public void _0024jZD(MountainBattleBeforeChoice p1, bool p2, List<BagItem> p3)
	{
		m_dcBase._0024VDE(p2);
		m_dcBase._0024TDE((int)p1);
		switch (p1)
		{
		case MountainBattleBeforeChoice.Extort:
			if (p2)
			{
				break;
			}
			goto case MountainBattleBeforeChoice.Free;
		case MountainBattleBeforeChoice.Free:
		{
			MountainBattleNodeInfo mountainBattleNodeInfo = m_dcBase._0024YDE() as MountainBattleNodeInfo;
			ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
			m_compBasicBase._0024DkD(-configDataMountainBattleInfo.EnergySuccess, GameFunctionType.GameFunctionType_MountainBattle, p3: true, mountainBattleNodeInfo.BattleId.ToString());
			m_compBasicBase._0024dkD(configDataMountainBattleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_MountainBattle, mountainBattleNodeInfo.BattleId.ToString());
			m_dcBase._0024ceE(p3);
			m_dcBase._0024HeE(p3);
			_0024kZD();
			break;
		}
		}
	}

	public void _0024JZD(int p1)
	{
		m_dcBase._0024WDE(p1);
		m_compBattleBase._0024LKd(BattleType.BattleType_Mountain);
	}

	protected void _0024MDc(bool p1, List<int> p2, List<int> p3, IEnumerable<int> p4, List<BagItem> p5, int p6)
	{
		MountainBattleNodeInfo mountainBattleNodeInfo = m_dcBase._0024YDE() as MountainBattleNodeInfo;
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
		if (p1)
		{
			if (p2 != null)
			{
				foreach (int item in p2)
				{
					m_compCharacterBase._0024snD(item)?._0024fmd(configDataMountainBattleInfo.CharExpReward, GameFunctionType.GameFunctionType_MountainBattle);
				}
			}
			m_compBasicBase._0024dkD(configDataMountainBattleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_MountainBattle, mountainBattleNodeInfo.BattleId.ToString());
			m_compBasicBase._0024DkD(-configDataMountainBattleInfo.EnergySuccess, GameFunctionType.GameFunctionType_MountainBattle, p3: true, mountainBattleNodeInfo.BattleId.ToString());
			m_dcBase._0024feE(1);
			m_dcBase._0024ceE(p5);
			m_dcBase._0024HeE(p5);
			if (p3 != null)
			{
				m_dcBase._0024geE(p3.Count);
			}
			int p7 = m_dcBase._0024wDE();
			m_compBagBase._0024OiD(ItemType.ItemType_MountainArtifact, p7, 1, GameFunctionType.GameFunctionType_MountainBattle);
			if (p4 != null)
			{
				foreach (int item2 in p4)
				{
					m_dcBase._0024aeE(item2);
				}
				m_dcBase._0024eeE(p4.Count());
			}
			_0024kZD();
			_0024qDc(p6);
		}
		else
		{
			m_dcBase._0024WDE(-1);
			m_compBasicBase._0024DkD(-configDataMountainBattleInfo.EnergyFail, GameFunctionType.GameFunctionType_MountainBattle, p3: true, mountainBattleNodeInfo.BattleId.ToString());
		}
		m_compBattleBase._0024rKd();
	}

	public void _0024kZD()
	{
		m_dcBase._0024yDE();
		int num = m_dcBase._0024KeE(m_dcBase._0024PDE());
		int num2 = m_dcBase._0024RDE();
		if (num2 > num)
		{
			m_dcBase._0024leE(m_dcBase._0024PDE(), num2);
		}
		m_dcBase._0024sDE(num2 + 1);
		if (m_dcBase._0024YDE() == null)
		{
			int p = m_dcBase._0024PDE();
			_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CompleteMountainChapter, p));
		}
	}

	protected virtual IEnumerable<BagItem> _0024yje()
	{
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(m_dcBase._0024PDE());
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(configDataMountainInfo.Exchange);
		int num = int.MaxValue;
		foreach (ItemInfo item in configDataMountainItemInfo.Price)
		{
			BagItem bagItem = m_compBagBase._0024liD<BagItem>(item.ItemType, item.ItemId);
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
				m_compBagBase._0024OiD(item2.ItemType, item2.ItemId, item2.Count * num, GameFunctionType.GameFunctionType_Mountain);
				ItemInfo itemInfo = item2.Copy();
				itemInfo.Count = item2.Count * num;
				m_beforeExchangeItems.Add(itemInfo);
			}
		}
		return EnumerableEmptyRefs.EmptyBagItems;
	}

	protected ItemInfo _0024nDc(int p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return null;
		}
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(p1);
		if (configDataMountainItemInfo == null)
		{
			return null;
		}
		int num = int.MaxValue;
		foreach (ItemInfo item in configDataMountainItemInfo.Price)
		{
			BagItem bagItem = m_compBagBase._0024liD<BagItem>(item.ItemType, item.ItemId);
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

	public bool _0024KZD()
	{
		int num = m_dcBase._0024KeE(m_dcBase._0024PDE());
		if (m_dcBase._0024RDE() > num)
		{
			return false;
		}
		MountainNodeInfo mountainNodeInfo = m_dcBase._0024YDE();
		if (!(mountainNodeInfo is MountainBattleNodeInfo mountainBattleNodeInfo))
		{
			return false;
		}
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
		if (configDataMountainBattleInfo.Type == MountainBattleNodeType.MountainBattleNodeType_Boss && !_0024MZD())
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
			_0024qrB("十里山河战场找不到战力区间 nodeId:" + mountainBattleNodeInfo.NodeId);
			return false;
		}
		int num2 = (int)((float)configDataMountainBattleNodeInfo.Level / (float)intPair.Key * (float)intPair.Value * (float)configDataMountainBattleInfo.TriggerRatio / 100f);
		return m_compCharacterBase._0024IND() >= num2;
	}

	public bool _0024Yje(out int p1, int p2 = 0)
	{
		List<int> list = m_dcBase._0024ZDE();
		if (list.Count == 0)
		{
			p1 = 6409;
			return false;
		}
		if (p2 > 0 && !list.Contains(p2))
		{
			p1 = 6409;
			return false;
		}
		p1 = 0;
		return true;
	}

	public void _0024zje(int p1 = 0)
	{
		List<int> list = m_dcBase._0024ZDE();
		if (p1 > 0)
		{
			m_dcBase._0024AeE(p1);
			return;
		}
		int p2 = 0;
		int num = 0;
		foreach (int item in list)
		{
			int num2 = m_compCharacterBase._0024snD(item)._0024AKC();
			if (num2 > num)
			{
				p2 = item;
				num = num2;
			}
		}
		m_dcBase._0024AeE(p2);
	}

	public bool _0024NDc()
	{
		DateTime dateTime = m_dcBase._0024QDE();
		return m_compBasicBase._0024PUd() >= dateTime;
	}

	public bool _0024Zje()
	{
		if (m_dcBase._0024PDE() == 0)
		{
			return false;
		}
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(m_dcBase._0024PDE());
		if (configDataMountainInfo == null)
		{
			return false;
		}
		int num = 0;
		foreach (ConfigDataMountainChapterInfo chapter in configDataMountainInfo.Chapters)
		{
			num += chapter.Nodes.Count;
		}
		if (m_dcBase._0024RDE() < num)
		{
			return false;
		}
		return true;
	}

	public void _0024aJe()
	{
		m_dcBase._0024keE();
		m_compBagBase._0024siD(ItemType.ItemType_MountainArtifact, GameFunctionType.GameFunctionType_Mountain);
		m_beforeExchangeItems.Clear();
		m_afterExchangeItems.Clear();
	}

	public void _0024AJe(int p1)
	{
		m_dcBase._0024yDE();
		m_dcBase._0024sDE(p1);
		int p2 = m_dcBase._0024PDE();
		if (p1 > m_dcBase._0024KeE(p2))
		{
			m_dcBase._0024leE(p2, p1);
		}
	}

	public DateTime _0024lZD()
	{
		return m_mountainSystemNextRefreshTime;
	}

	public void _0024EGD(DateTime p1)
	{
		m_mountainSystemNextRefreshTime = p1;
	}

	private void _0024oDc(ref List<int> p1, ref List<int> p2)
	{
		if (!(m_dcBase._0024YDE() is MountainBattleNodeInfo mountainBattleNodeInfo))
		{
			return;
		}
		List<int> list = new List<int>();
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
		if (m_dcBase._0024vDE() && configDataMountainBattleInfo.AngryAssistId > 0)
		{
			list.Add(configDataMountainBattleInfo.AngryAssistId);
		}
		foreach (BagItem item in m_compBagBase._0024miD<BagItem>(ItemType.ItemType_MountainArtifact))
		{
			ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(item.m_itemId);
			if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_EnhanceBattle && configDataMountainItemInfo.FuncParam1 > 0 && (configDataMountainItemInfo.FuncParam2 || !list.Contains(configDataMountainItemInfo.FuncParam1)))
			{
				list.Add(configDataMountainItemInfo.FuncParam1);
			}
		}
		list.AddRange(_0024LZD());
		foreach (int item2 in list)
		{
			ConfigDataMountainAssistCampInfo configDataMountainAssistCampInfo = ConfigDataLoader.Instance.GetConfigDataMountainAssistCampInfo(item2);
			if (configDataMountainAssistCampInfo != null)
			{
				if (p1 != null && configDataMountainAssistCampInfo.ToAttacker)
				{
					p1.Add(configDataMountainAssistCampInfo.AssistId);
				}
				if (p2 != null && configDataMountainAssistCampInfo.ToDefender)
				{
					p2.Add(configDataMountainAssistCampInfo.AssistId);
				}
			}
		}
	}

	public IEnumerable<int> _0024LZD()
	{
		MountainNodeInfo mountainNodeInfo = m_dcBase._0024YDE();
		MountainBattleNodeInfo battleNode = mountainNodeInfo as MountainBattleNodeInfo;
		if (battleNode == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		int p = m_dcBase._0024wDE();
		int replaceAssistId = battleNode.BattleAssistId;
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(p);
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

	private List<ParticularBufInfo> _0024ODc()
	{
		List<ParticularBufInfo> list = new List<ParticularBufInfo>();
		foreach (KeyValuePair<int, int> item2 in m_dcBase._0024CeE())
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

	public List<int> _0024mZD()
	{
		return m_dcBase._0024ZDE();
	}

	public bool _0024MZD()
	{
		int num = m_dcBase._0024LeE(m_dcBase._0024YDE().NodeId);
		if (num == 0)
		{
			return false;
		}
		return _0024NrB()._0024ZqD(RectificationFunctionType.AddMountainBossFree) >= num;
	}

	public bool _0024nZD(out int p1, out int p2, out List<int> p3)
	{
		p2 = 0;
		p3 = null;
		int num = m_dcBase._0024PDE();
		if (num == 0)
		{
			p1 = 6414;
			return false;
		}
		if (m_dcBase._0024YDE() == null)
		{
			p1 = 6411;
			return false;
		}
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(num);
		if (configDataMountainInfo == null)
		{
			p1 = 6401;
			return false;
		}
		if (configDataMountainInfo.Level > m_dcBase._0024meE())
		{
			p1 = 6415;
			return false;
		}
		IHomeBuilding homeBuilding = _0024wNb._0024bce<IHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain);
		if (homeBuilding == null)
		{
			p1 = 6415;
			return false;
		}
		ConfigableConstId p4 = ConfigableConstId.ConfigableConstId_MountainSweepNeedHomeBuildingLevel;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p4);
		if (homeBuilding.GetLevel() < configDataConfigableConstInt)
		{
			p1 = 6415;
			return false;
		}
		if (m_compBagBase._0024SiD(BagType.BagType_EnchantmentScroll))
		{
			p1 = 3018;
			return false;
		}
		int i = m_dcBase._0024RDE();
		for (List<MountainNodeInfo> list = m_dcBase._0024zDE(); i < list.Count; i++)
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
					p1 = -111;
					return false;
				}
				ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
				if (configDataMountainBattleInfo == null)
				{
					p1 = -111;
					return false;
				}
				p2 += configDataMountainBattleInfo.EnergySuccess;
				num2 = configDataMountainBattleNodeInfo.Reward;
			}
			else
			{
				ConfigDataMountainEventNodeInfo configDataMountainEventNodeInfo = ConfigDataLoader.Instance.GetConfigDataMountainEventNodeInfo(mountainNodeInfo.NodeId);
				if (configDataMountainEventNodeInfo == null)
				{
					p1 = -111;
					return false;
				}
				num2 = configDataMountainEventNodeInfo.SweepDropId;
			}
			if (p3 == null)
			{
				p3 = new List<int>();
			}
			if (num2 > 0)
			{
				p3.Add(num2);
			}
		}
		if (!m_compBasicBase._0024BJD(p2))
		{
			p1 = 2005;
			return false;
		}
		p1 = 0;
		return true;
	}

	public static DateTime _0024pDc(DateTime p1)
	{
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_MountainRefreshSeasonHour;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		DateTime dateTime = p1;
		if (p1.DayOfWeek == DayOfWeek.Sunday)
		{
			dateTime = p1.AddDays(1.0);
			return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, configDataConfigableConstInt, 0, 0);
		}
		if (p1.DayOfWeek == DayOfWeek.Monday && p1.Hour < configDataConfigableConstInt)
		{
			return new DateTime(p1.Year, p1.Month, p1.Day, configDataConfigableConstInt, 0, 0);
		}
		int num = (int)(7 - (p1.DayOfWeek - 1));
		dateTime = p1.AddDays(num);
		return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, configDataConfigableConstInt, 0, 0);
	}

	protected void _0024PDc(int p1, List<BagItem> p2)
	{
		m_dcBase._0024yDE();
		m_dcBase._0024SDE();
		m_dcBase._0024ceE(p2);
		int p3 = m_dcBase._0024PDE();
		m_compBasicBase._0024DkD(-p1, GameFunctionType.GameFunctionType_Mountain, p3: false, p3.ToString());
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CompleteMountainChapter, p3));
	}

	private void _0024qDc(int p1)
	{
		if (m_dcBase._0024YDE() != null)
		{
			_0024OrB("CheckMountainCanSweep failed, not all node finished, node index:{0}", m_dcBase._0024RDE());
			return;
		}
		int num = m_dcBase._0024PDE();
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(num);
		if (configDataMountainInfo == null)
		{
			_0024OrB("CheckMountainCanSweep failed, cannot find mountain info, mountain id:{0}", num);
			return;
		}
		if (configDataMountainInfo.Level <= m_dcBase._0024meE())
		{
			_0024OrB("CheckMountainCanSweep failed, mountain level:{0} <= sweep level:{1}", configDataMountainInfo.Level, m_dcBase._0024meE());
			return;
		}
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_MountainSweepNeedBattleTurnCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2);
		if (p1 > configDataConfigableConstInt)
		{
			_0024OrB("CheckMountainCanSweep failed, battle turn count:{0} > need:{1}", p1, configDataConfigableConstInt);
		}
		else
		{
			m_dcBase._0024MeE(configDataMountainInfo.Level);
		}
	}

	private IEnumerable<BattleType> _0024bJe()
	{
		return new List<BattleType> { BattleType.BattleType_Mountain };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bJe
		return this._0024bJe();
	}

	private bool _0024BJe(BattleType p1, out int p2)
	{
		if (p1 == BattleType.BattleType_Mountain)
		{
			p2 = 0;
			return true;
		}
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BJe
		return this._0024BJe(p1, out p2);
	}

	private IEnumerable<int> _0024cJe(BattleType p1)
	{
		return _0024mZD();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cJe
		return this._0024cJe(p1);
	}

	private BattleBase _0024CJe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CJe
		return this._0024CJe(p1, p2);
	}

	private void _0024dJe(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dJe
		this._0024dJe(p1);
	}

	private void _0024DJe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DJe
		this._0024DJe(p1, out p2);
	}

	private BattleCamp _0024eJe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eJe
		return this._0024eJe(p1);
	}

	private bool _0024EJe(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EJe
		return this._0024EJe(p1);
	}

	private bool _0024fJe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fJe
		return this._0024fJe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024FJe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FJe
		this._0024FJe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024gJe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gJe
		this._0024gJe(p1, ref p2, ref p3, p4);
	}

	private void _0024GJe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		if (p3 != null)
		{
			p3.AddRange(_0024ODc());
		}
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GJe
		this._0024GJe(p1, p2, ref p3, ref p4);
	}

	private void _0024hJe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		_0024oDc(ref p3, ref p4);
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hJe
		this._0024hJe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024HJe(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HJe
		return this._0024HJe(p1);
	}
}
