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

	private IGamePlayerCompHomeBase _0024yKb;

	protected IMountainDataContainerBase m_dcBase;

	protected DateTime m_mountainSystemNextRefreshTime = DateTime.MaxValue;

	[CompilerGenerated]
	private Action<DateTime> _0024YKb;

	protected IOperateLog m_operateLog;

	protected IGamePlayerCompOldWorldClassicBase m_compOldWorldClassic;

	protected List<ItemInfo> m_beforeExchangeItems = new List<ItemInfo>();

	protected List<BagItem> m_afterExchangeItems = new List<BagItem>();

	public event Action<DateTime> EventOnSeasonRefresh
	{
		[CompilerGenerated]
		add
		{
			Action<DateTime> action = _0024YKb;
			Action<DateTime> action2;
			do
			{
				action2 = action;
				Action<DateTime> value2 = (Action<DateTime>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024YKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<DateTime> action = _0024YKb;
			Action<DateTime> action2;
			do
			{
				action2 = action;
				Action<DateTime> value2 = (Action<DateTime>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024YKb, value2, action2);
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
		m_dcBase = _0024kPB()._0024hLd();
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		_0024yKb = _0024kPB()._0024ikD<IGamePlayerCompHomeBase>("Home");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compOldWorldClassic = _0024kPB()._0024ikD<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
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
						if (level <= m_compBasicBase._0024VdD() && level > num)
						{
							num = level;
							num2 = value.ID;
						}
					}
				}
				if (num2 != 0)
				{
					m_dcBase._0024rVe(num2);
					m_dcBase._0024zVe();
					m_dcBase._0024TVe();
					_0024ZBe(int.MaxValue);
				}
			}
		};
		if (m_compOldWorldClassic._0024lxD() && m_dcBase._0024QVe() != 0 && !_0024aAc())
		{
			m_compOldWorldClassic._0024pce(GameFunctionType.GameFunctionType_Mountain);
		}
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		if (m_compBasicBase._0024Jpd() >= m_mountainSystemNextRefreshTime)
		{
			_0024zBe();
			m_mountainSystemNextRefreshTime = _0024BAc(m_compBasicBase._0024Jpd());
			if (_0024YKb != null)
			{
				_0024YKb(m_mountainSystemNextRefreshTime);
			}
		}
	}

	private void _0024Xac(GameFunctionType _1)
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
				if (level <= m_compBasicBase._0024VdD() && level > num)
				{
					num = level;
					num2 = value.ID;
				}
			}
		}
		if (num2 != 0)
		{
			m_dcBase._0024rVe(num2);
			m_dcBase._0024zVe();
			m_dcBase._0024TVe();
			_0024ZBe(int.MaxValue);
		}
	}

	protected bool _0024yac(int _1, out int _1)
	{
		int num = m_dcBase._0024QVe();
		if (!_0024aAc() && num > 0)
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
		if (m_compBasicBase._0024VdD() < configDataMountainInfo.Level)
		{
			_1 = 2006;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024MtD(int _1)
	{
		m_dcBase._0024UVe(_1);
	}

	public void _0024Yac(int _1, DateTime _1, List<MountainNodeInfo> _1)
	{
		m_dcBase._0024rVe(_1);
		m_dcBase._0024sVe(_1);
		m_dcBase._0024Jwe(_1);
		m_mountainSystemNextRefreshTime = _1;
		m_compOldWorldClassic._0024pce(GameFunctionType.GameFunctionType_Mountain);
	}

	public void _0024ntD(int _1, List<BagItem> _1)
	{
		MountainEventInfo mountainEventInfo = (m_dcBase._0024ZVe() as MountainEventNodeInfo).EventInfos.get_Item(m_dcBase._0024uVe());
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
		m_compBagBase._0024rcD(prices, GameFunctionType.GameFunctionType_MountainShop);
		m_dcBase._0024YVe(_1);
		m_dcBase._0024dwe(_1);
		m_dcBase._0024Iwe(_1);
		m_dcBase._0024kwe(m_dcBase._0024Kwe() + 1);
	}

	public void _0024NtD(int _1)
	{
		MountainEventInfo mountainEventInfo = (m_dcBase._0024ZVe() as MountainEventNodeInfo).EventInfos.get_Item(m_dcBase._0024uVe());
		m_dcBase._0024ewe(_1, mountainEventInfo.PrayBuffId);
		_0024QtD();
	}

	public void _0024otD(List<BagItem> _1)
	{
		m_dcBase._0024dwe(_1);
		m_dcBase._0024Iwe(_1);
		_0024QtD();
	}

	public void _0024OtD(int _1)
	{
		m_dcBase._0024VVe(_1);
	}

	public void _0024ptD(List<BagItem> _1)
	{
		m_dcBase._0024dwe(_1);
		m_dcBase._0024Iwe(_1);
		_0024QtD();
	}

	public void _0024PtD(MountainBattleBeforeChoice _1, bool _1, List<BagItem> _1)
	{
		m_dcBase._0024WVe(_1);
		m_dcBase._0024UVe((int)_1);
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
			MountainBattleNodeInfo mountainBattleNodeInfo = m_dcBase._0024ZVe() as MountainBattleNodeInfo;
			ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
			m_compBasicBase._0024deD(-configDataMountainBattleInfo.EnergySuccess, GameFunctionType.GameFunctionType_MountainBattle, _1: true, mountainBattleNodeInfo.BattleId.ToString());
			m_compBasicBase._0024CeD(configDataMountainBattleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_MountainBattle, mountainBattleNodeInfo.BattleId.ToString());
			m_dcBase._0024dwe(_1);
			m_dcBase._0024Iwe(_1);
			_0024QtD();
			break;
		}
		}
	}

	public void _0024qtD(int _1)
	{
		m_dcBase._0024XVe(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_Mountain);
	}

	protected void _0024zac(bool _1, List<int> _1, List<int> _1, IEnumerable<int> _1, List<BagItem> _1, int _1)
	{
		MountainBattleNodeInfo mountainBattleNodeInfo = m_dcBase._0024ZVe() as MountainBattleNodeInfo;
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
		if (_1)
		{
			if (_1 != null)
			{
				foreach (int item in _1)
				{
					m_compCharacterBase._0024ahD(item)?._0024AGd(configDataMountainBattleInfo.CharExpReward, GameFunctionType.GameFunctionType_MountainBattle);
				}
			}
			m_compBasicBase._0024CeD(configDataMountainBattleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_MountainBattle, mountainBattleNodeInfo.BattleId.ToString());
			m_compBasicBase._0024deD(-configDataMountainBattleInfo.EnergySuccess, GameFunctionType.GameFunctionType_MountainBattle, _1: true, mountainBattleNodeInfo.BattleId.ToString());
			m_dcBase._0024gwe(1);
			m_dcBase._0024dwe(_1);
			m_dcBase._0024Iwe(_1);
			if (_1 != null)
			{
				m_dcBase._0024hwe(_1.Count);
			}
			int num = m_dcBase._0024xVe();
			m_compBagBase._0024ocD(ItemType.ItemType_MountainArtifact, num, 1, GameFunctionType.GameFunctionType_MountainBattle);
			if (_1 != null)
			{
				foreach (int item2 in _1)
				{
					m_dcBase._0024bwe(item2);
				}
				m_dcBase._0024fwe(_1.Count());
			}
			_0024QtD();
			_0024CAc(_1);
		}
		else
		{
			m_dcBase._0024XVe(-1);
			m_compBasicBase._0024deD(-configDataMountainBattleInfo.EnergyFail, GameFunctionType.GameFunctionType_MountainBattle, _1: true, mountainBattleNodeInfo.BattleId.ToString());
		}
		m_compBattleBase._0024nfd();
	}

	public void _0024QtD()
	{
		m_dcBase._0024zVe();
		int num = m_dcBase._0024Lwe(m_dcBase._0024QVe());
		int num2 = m_dcBase._0024SVe();
		if (num2 > num)
		{
			m_dcBase._0024mwe(m_dcBase._0024QVe(), num2);
		}
		m_dcBase._0024tVe(num2 + 1);
		if (m_dcBase._0024ZVe() == null)
		{
			int num3 = m_dcBase._0024QVe();
			_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CompleteMountainChapter, num3));
		}
	}

	protected virtual IEnumerable<BagItem> _0024xBe()
	{
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(m_dcBase._0024QVe());
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(configDataMountainInfo.Exchange);
		int num = int.MaxValue;
		foreach (ItemInfo item in configDataMountainItemInfo.Price)
		{
			BagItem bagItem = m_compBagBase._0024KcD<BagItem>(item.ItemType, item.ItemId);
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
				m_compBagBase._0024ocD(item2.ItemType, item2.ItemId, item2.Count * num, GameFunctionType.GameFunctionType_Mountain);
				ItemInfo itemInfo = item2.Copy();
				itemInfo.Count = item2.Count * num;
				m_beforeExchangeItems.Add(itemInfo);
			}
		}
		return EnumerableEmptyRefs.EmptyBagItems;
	}

	protected ItemInfo _0024Zac(int _1)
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
			BagItem bagItem = m_compBagBase._0024KcD<BagItem>(item.ItemType, item.ItemId);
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

	public bool _0024rtD()
	{
		int num = m_dcBase._0024Lwe(m_dcBase._0024QVe());
		if (m_dcBase._0024SVe() > num)
		{
			return false;
		}
		MountainNodeInfo mountainNodeInfo = m_dcBase._0024ZVe();
		if (!(mountainNodeInfo is MountainBattleNodeInfo mountainBattleNodeInfo))
		{
			return false;
		}
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
		if (configDataMountainBattleInfo.Type == MountainBattleNodeType.MountainBattleNodeType_Boss && !_0024ttD())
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
			_0024MPB("十里山河战场找不到战力区间 nodeId:" + mountainBattleNodeInfo.NodeId);
			return false;
		}
		int num2 = (int)((float)configDataMountainBattleNodeInfo.Level / (float)intPair.Key * (float)intPair.Value * (float)configDataMountainBattleInfo.TriggerRatio / 100f);
		return m_compCharacterBase._0024QhD() >= num2;
	}

	public bool _0024XBe(out int _1, int _1 = 0)
	{
		List<int> list = m_dcBase._0024Awe();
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

	public void _0024yBe(int _1 = 0)
	{
		List<int> list = m_dcBase._0024Awe();
		if (_1 > 0)
		{
			m_dcBase._0024Bwe(_1);
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (int item in list)
		{
			int num3 = m_compCharacterBase._0024ahD(item)._0024GfC();
			if (num3 > num2)
			{
				num = item;
				num2 = num3;
			}
		}
		m_dcBase._0024Bwe(num);
	}

	public bool _0024aAc()
	{
		DateTime dateTime = m_dcBase._0024RVe();
		return m_compBasicBase._0024Jpd() >= dateTime;
	}

	public bool _0024YBe()
	{
		if (m_dcBase._0024QVe() == 0)
		{
			return false;
		}
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(m_dcBase._0024QVe());
		if (configDataMountainInfo == null)
		{
			return false;
		}
		int num = 0;
		foreach (ConfigDataMountainChapterInfo chapter in configDataMountainInfo.Chapters)
		{
			num += chapter.Nodes.Count;
		}
		if (m_dcBase._0024SVe() < num)
		{
			return false;
		}
		return true;
	}

	public void _0024zBe()
	{
		m_dcBase._0024lwe();
		m_compBagBase._0024RcD(ItemType.ItemType_MountainArtifact, GameFunctionType.GameFunctionType_Mountain);
		m_beforeExchangeItems.Clear();
		m_afterExchangeItems.Clear();
	}

	public void _0024ZBe(int _1)
	{
		m_dcBase._0024zVe();
		m_dcBase._0024tVe(_1);
		int num = m_dcBase._0024QVe();
		if (_1 > m_dcBase._0024Lwe(num))
		{
			m_dcBase._0024mwe(num, _1);
		}
	}

	public DateTime _0024RtD()
	{
		return m_mountainSystemNextRefreshTime;
	}

	public void _0024eAD(DateTime _1)
	{
		m_mountainSystemNextRefreshTime = _1;
	}

	private void _0024AAc(ref List<int> _1, ref List<int> _1)
	{
		if (!(m_dcBase._0024ZVe() is MountainBattleNodeInfo mountainBattleNodeInfo))
		{
			return;
		}
		List<int> list = new List<int>();
		ConfigDataMountainBattleInfo configDataMountainBattleInfo = ConfigDataLoader.Instance.GetConfigDataMountainBattleInfo(mountainBattleNodeInfo.BattleId);
		if (m_dcBase._0024wVe() && configDataMountainBattleInfo.AngryAssistId > 0)
		{
			list.Add(configDataMountainBattleInfo.AngryAssistId);
		}
		foreach (BagItem item in m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_MountainArtifact))
		{
			ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(item.m_itemId);
			if (configDataMountainItemInfo.Type == MountainItemType.MountainItemType_EnhanceBattle && configDataMountainItemInfo.FuncParam1 > 0 && (configDataMountainItemInfo.FuncParam2 || !list.Contains(configDataMountainItemInfo.FuncParam1)))
			{
				list.Add(configDataMountainItemInfo.FuncParam1);
			}
		}
		list.AddRange(_0024stD());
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

	public IEnumerable<int> _0024stD()
	{
		MountainNodeInfo mountainNodeInfo = m_dcBase._0024ZVe();
		MountainBattleNodeInfo battleNode = mountainNodeInfo as MountainBattleNodeInfo;
		if (battleNode == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		List<int> list = new List<int>();
		int num = m_dcBase._0024xVe();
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

	private List<ParticularBufInfo> _0024bAc()
	{
		List<ParticularBufInfo> list = new List<ParticularBufInfo>();
		foreach (KeyValuePair<int, int> item2 in m_dcBase._0024Dwe())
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

	public List<int> _0024StD()
	{
		return m_dcBase._0024Awe();
	}

	public bool _0024ttD()
	{
		int num = m_dcBase._0024Mwe(m_dcBase._0024ZVe().NodeId);
		if (num == 0)
		{
			return false;
		}
		return _0024kPB()._0024HkD(RectificationFunctionType.AddMountainBossFree) >= num;
	}

	public bool _0024TtD(out int _1, out int _1, out List<int> _1)
	{
		_1 = 0;
		_1 = null;
		int num = m_dcBase._0024QVe();
		if (num == 0)
		{
			_1 = 6414;
			return false;
		}
		if (m_dcBase._0024ZVe() == null)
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
		if (configDataMountainInfo.Level > m_dcBase._0024nwe())
		{
			_1 = 6415;
			return false;
		}
		IHomeBuilding homeBuilding = _0024yKb._0024HVD<IHomeBuilding>(HomeBuildingType.HomeBuildingType_Mountain);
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
		if (m_compBagBase._0024scD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3018;
			return false;
		}
		int i = m_dcBase._0024SVe();
		for (List<MountainNodeInfo> list = m_dcBase._0024awe(); i < list.Count; i++)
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
		if (!m_compBasicBase._0024bDD(_1))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public static DateTime _0024BAc(DateTime _1)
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

	protected void _0024cAc(int _1, List<BagItem> _1)
	{
		m_dcBase._0024zVe();
		m_dcBase._0024TVe();
		m_dcBase._0024dwe(_1);
		int num = m_dcBase._0024QVe();
		m_compBasicBase._0024deD(-_1, GameFunctionType.GameFunctionType_Mountain, _1: false, num.ToString());
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CompleteMountainChapter, num));
	}

	private void _0024CAc(int _1)
	{
		if (m_dcBase._0024ZVe() != null)
		{
			_0024lPB("CheckMountainCanSweep failed, not all node finished, node index:{0}", m_dcBase._0024SVe());
			return;
		}
		int num = m_dcBase._0024QVe();
		ConfigDataMountainInfo configDataMountainInfo = ConfigDataLoader.Instance.GetConfigDataMountainInfo(num);
		if (configDataMountainInfo == null)
		{
			_0024lPB("CheckMountainCanSweep failed, cannot find mountain info, mountain id:{0}", num);
			return;
		}
		if (configDataMountainInfo.Level <= m_dcBase._0024nwe())
		{
			_0024lPB("CheckMountainCanSweep failed, mountain level:{0} <= sweep level:{1}", configDataMountainInfo.Level, m_dcBase._0024nwe());
			return;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_MountainSweepNeedBattleTurnCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (_1 > configDataConfigableConstInt)
		{
			_0024lPB("CheckMountainCanSweep failed, battle turn count:{0} > need:{1}", _1, configDataConfigableConstInt);
		}
		else
		{
			m_dcBase._0024Nwe(configDataMountainInfo.Level);
		}
	}

	private IEnumerable<BattleType> _0024ace()
	{
		return new List<BattleType> { BattleType.BattleType_Mountain };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ace
		return this._0024ace();
	}

	private bool _0024Ace(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_Mountain)
		{
			_1 = 0;
			return true;
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ace
		return this._0024Ace(_1, out _1);
	}

	private IEnumerable<int> _0024bce(BattleType _1)
	{
		return _0024StD();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bce
		return this._0024bce(_1);
	}

	private BattleBase _0024Bce(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bce
		return this._0024Bce(_1, _1);
	}

	private void _0024cce(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cce
		this._0024cce(_1);
	}

	private void _0024Cce(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cce
		this._0024Cce(_1, out _1);
	}

	private BattleCamp _0024dce(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dce
		return this._0024dce(_1);
	}

	private bool _0024Dce(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dce
		return this._0024Dce(_1);
	}

	private bool _0024ece(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ece
		return this._0024ece(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024Ece(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ece
		this._0024Ece(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024fce(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fce
		this._0024fce(_1, ref _1, ref _1, _1);
	}

	private void _0024Fce(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != null)
		{
			_1.AddRange(_0024bAc());
		}
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fce
		this._0024Fce(_1, _1, ref _1, ref _1);
	}

	private void _0024gce(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		_0024AAc(ref _1, ref _1);
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gce
		this._0024gce(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024Gce(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gce
		return this._0024Gce(_1);
	}
}
