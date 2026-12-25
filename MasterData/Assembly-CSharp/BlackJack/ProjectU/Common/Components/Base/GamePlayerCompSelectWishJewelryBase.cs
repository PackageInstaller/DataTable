using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSelectWishJewelryBase : GamePlayerCompBase, IGamePlayerCompSelectWishJewelryBase, IGamePlayerComp, IGamePlayerSelectWishJewelryBase
{
	private ISelectWishJewelryDataContainerBase _0024mOb;

	protected GamePlayerCompBagBase m_compBagBase;

	protected GamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected const int FiveSelectNumber = 5;

	protected GamePlayerCompSelectWishJewelryBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "SelectWishJewelry";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024mOb = _0024NrB()._0024rRd();
		m_compBagBase = _0024NrB()._0024aQD<GamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public ConfigDataWishJewelryOperationalInfo _0024Iee(int p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024yZD(p1, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
		if (configDataOperationalActivityInfo.OperationalActivityParms.Count != 1)
		{
			return null;
		}
		int p2 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataWishJewelryOperationalInfo(p2);
	}

	public bool _0024jee(int p1, int p2)
	{
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = _0024Iee(p1);
		if (configDataWishJewelryOperationalInfo == null)
		{
			return false;
		}
		if (!configDataWishJewelryOperationalInfo.PoolIds.Contains(p2))
		{
			return false;
		}
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(p2);
		if (configDataWishJewelryPoolInfo == null)
		{
			return false;
		}
		foreach (PoolUnlockInfo unlockCondition in configDataWishJewelryPoolInfo.UnlockConditions)
		{
			WishJewelryPoolInfo wishJewelryPoolInfo = _0024mOb._0024hGE(unlockCondition.PoolId);
			if (wishJewelryPoolInfo == null)
			{
				return false;
			}
			if (wishJewelryPoolInfo.DoneGetTrackTimes < unlockCondition.TrackNum)
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024Jee(int p1)
	{
		if (!_0024Ogc(p1))
		{
			return false;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024mOb._0024hGE(p1);
		if (wishJewelryPoolInfo == null || wishJewelryPoolInfo.Config == null)
		{
			return true;
		}
		return wishJewelryPoolInfo.CurTrackItemId <= 0;
	}

	private bool _0024Ogc(int p1)
	{
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024mOb._0024hGE(p1);
		if (wishJewelryPoolInfo == null || wishJewelryPoolInfo.Config == null)
		{
			return true;
		}
		if (wishJewelryPoolInfo.DoneGetTrackTimes == 0)
		{
			return true;
		}
		if ((ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(wishJewelryPoolInfo.Config.CoreGroupID)?.Items.Count ?? 0) - wishJewelryPoolInfo.SelectedCoreItemIds.Count > wishJewelryPoolInfo.Config.TrackUpTimes)
		{
			return true;
		}
		return false;
	}

	public WishJewelryPoolInfo _0024kee(int p1)
	{
		return _0024mOb._0024hGE(p1);
	}

	public bool _0024Kee(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (!(m_compActivityBase._0024yZD(p1, ActivtyOpenLimitFlag.InOperation) is ILBSelectWishJewelryOperationalActivityBase p5))
		{
			p4 = 6907;
			return false;
		}
		if (!_0024jee(p1, p2))
		{
			p4 = 15201;
			return false;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024mOb._0024hGE(p2, p2: true);
		if (_0024Jee(p2))
		{
			p4 = 15204;
			return false;
		}
		if (wishJewelryPoolInfo.IsClosed)
		{
			p4 = 15203;
			return false;
		}
		_0024pgc(p5, p2, p3, out var p6, out var _);
		int num = (p3 ? 1 : 5);
		if (p6 < num)
		{
			p4 = 15202;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p4 = 3001;
			return false;
		}
		if (m_compBagBase._0024SiD(BagType.BagType_EnchantmentScroll))
		{
			p4 = 3018;
			return false;
		}
		return true;
	}

	protected List<ItemInfo> _0024pgc(ILBSelectWishJewelryOperationalActivityBase p1, int p2, bool p3, out int p4, out int p5)
	{
		p4 = 0;
		p5 = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024mOb._0024hGE(p2);
		if (wishJewelryPoolInfo == null || wishJewelryPoolInfo.Config == null || p1 == null)
		{
			return list;
		}
		int num = -1;
		foreach (ItemInfo singleConsumeItem in wishJewelryPoolInfo.Config.SingleConsumeItems)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleConsumeItem.ItemId);
			if (configDataItemInfo != null && singleConsumeItem.Count > 0)
			{
				int num2 = (int)m_compBagBase._0024gID(configDataItemInfo.ID);
				num = ((num != -1) ? Math.Min(num, num2 / singleConsumeItem.Count) : (num2 / singleConsumeItem.Count));
			}
		}
		int num3 = (p3 ? 1 : 5);
		if (num == -1)
		{
			num = 0;
		}
		else if (num > num3)
		{
			num = num3;
		}
		if (num > 0)
		{
			foreach (ItemInfo singleConsumeItem2 in wishJewelryPoolInfo.Config.SingleConsumeItems)
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleConsumeItem2.ItemId);
				if (configDataItemInfo2 != null && singleConsumeItem2.Count > 0)
				{
					ItemInfo item = new ItemInfo
					{
						ItemId = configDataItemInfo2.ID,
						ItemType = configDataItemInfo2.ItemType,
						Count = singleConsumeItem2.Count * num
					};
					list.Add(item);
				}
			}
			p4 += num;
		}
		int num4 = num3 - num;
		if (num4 > 0)
		{
			ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = _0024Iee(p1._0024eke());
			int val = configDataWishJewelryOperationalInfo.ExtSelectTimeMax - p1._0024Wke();
			num4 = Math.Min(num4, val);
			if (num4 > 0)
			{
				foreach (ItemInfo singleExtConsumeItem in configDataWishJewelryOperationalInfo.SingleExtConsumeItems)
				{
					ConfigDataItemInfo configDataItemInfo3 = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleExtConsumeItem.ItemId);
					if (configDataItemInfo3 != null && singleExtConsumeItem.Count > 0)
					{
						int num5 = (int)m_compBagBase._0024gID(configDataItemInfo3.ID);
						num4 = Math.Min(num4, num5 / singleExtConsumeItem.Count);
					}
				}
			}
			if (num4 > 0)
			{
				p4 += num4;
				p5 += num4;
				foreach (ItemInfo singleExtConsumeItem2 in configDataWishJewelryOperationalInfo.SingleExtConsumeItems)
				{
					ConfigDataItemInfo configDataItemInfo4 = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleExtConsumeItem2.ItemId);
					if (configDataItemInfo4 != null && singleExtConsumeItem2.Count > 0)
					{
						ItemInfo item2 = new ItemInfo
						{
							ItemId = configDataItemInfo4.ID,
							ItemType = configDataItemInfo4.ItemType,
							Count = singleExtConsumeItem2.Count * num4
						};
						list.Add(item2);
					}
				}
			}
		}
		return list;
	}

	public bool _0024lee(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		if (m_compActivityBase._0024yZD(p1, ActivtyOpenLimitFlag.InOperation) == null)
		{
			p4 = 6907;
			return false;
		}
		if (!_0024jee(p1, p2))
		{
			p4 = 15201;
			return false;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024mOb._0024hGE(p2, p2: true);
		if (!_0024Ogc(p2))
		{
			p4 = 15205;
			return false;
		}
		if (wishJewelryPoolInfo.IsClosed)
		{
			p4 = 15203;
			return false;
		}
		ConfigDataWishJewelryGroupInfo configDataWishJewelryGroupInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(wishJewelryPoolInfo.Config.CoreGroupID);
		if (configDataWishJewelryGroupInfo == null)
		{
			p4 = -111;
			return false;
		}
		if (configDataWishJewelryGroupInfo.Items.FindIndex((int num) => num == p3) == -1)
		{
			p4 = 15206;
			return false;
		}
		if (wishJewelryPoolInfo.SelectedCoreItemIds.Contains(p3))
		{
			p4 = 15207;
			return false;
		}
		return true;
	}

	protected void _0024Pgc(int p1, int p2)
	{
		_0024mOb._0024HGE(p1, p2);
	}
}
