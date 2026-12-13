using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSelectWishJewelryBase : GamePlayerCompBase, IGamePlayerCompSelectWishJewelryBase, IGamePlayerComp, IGamePlayerSelectWishJewelryBase
{
	private ISelectWishJewelryDataContainerBase _0024Oob;

	protected GamePlayerCompBagBase m_compBagBase;

	protected GamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected const int FiveSelectNumber = 5;

	protected GamePlayerCompSelectWishJewelryBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024Oob = _0024fQB()._0024pQd();
		m_compBagBase = _0024fQB()._0024ypD<GamePlayerCompBagBase>("Bag");
		m_compBasicBase = _0024fQB()._0024ypD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public ConfigDataWishJewelryOperationalInfo _0024ade(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024wYD(_1, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
		if (configDataOperationalActivityInfo.OperationalActivityParms.Count != 1)
		{
			return null;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataWishJewelryOperationalInfo(p);
	}

	public bool _0024Ade(int _1, int _1)
	{
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = _0024ade(_1);
		if (configDataWishJewelryOperationalInfo == null)
		{
			return false;
		}
		if (!configDataWishJewelryOperationalInfo.PoolIds.Contains(_1))
		{
			return false;
		}
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(_1);
		if (configDataWishJewelryPoolInfo == null)
		{
			return false;
		}
		foreach (PoolUnlockInfo unlockCondition in configDataWishJewelryPoolInfo.UnlockConditions)
		{
			WishJewelryPoolInfo wishJewelryPoolInfo = _0024Oob._0024QfE(unlockCondition.PoolId);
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

	public bool _0024bde(int _1)
	{
		if (!_0024AFc(_1))
		{
			return false;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024Oob._0024QfE(_1);
		if (wishJewelryPoolInfo == null || wishJewelryPoolInfo.Config == null)
		{
			return true;
		}
		return wishJewelryPoolInfo.CurTrackItemId <= 0;
	}

	private bool _0024AFc(int _1)
	{
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024Oob._0024QfE(_1);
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

	public WishJewelryPoolInfo _0024Bde(int _1)
	{
		return _0024Oob._0024QfE(_1);
	}

	public bool _0024cde(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!(m_compActivityBase._0024wYD(_1, ActivtyOpenLimitFlag.InOperation) is ILBSelectWishJewelryOperationalActivityBase iLBSelectWishJewelryOperationalActivityBase))
		{
			_1 = 6907;
			return false;
		}
		if (!_0024Ade(_1, _1))
		{
			_1 = 15201;
			return false;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024Oob._0024QfE(_1, _1: true);
		if (_0024bde(_1))
		{
			_1 = 15204;
			return false;
		}
		if (wishJewelryPoolInfo.IsClosed)
		{
			_1 = 15203;
			return false;
		}
		_0024bFc(iLBSelectWishJewelryOperationalActivityBase, _1, _1, out var _2, out var _);
		int num = (_1 ? 1 : 5);
		if (_2 < num)
		{
			_1 = 15202;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (m_compBagBase._0024QhD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3018;
			return false;
		}
		return true;
	}

	protected List<ItemInfo> _0024bFc(ILBSelectWishJewelryOperationalActivityBase _1, int _1, bool _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024Oob._0024QfE(_1);
		if (wishJewelryPoolInfo == null || wishJewelryPoolInfo.Config == null || _1 == null)
		{
			return list;
		}
		int num = -1;
		foreach (ItemInfo singleConsumeItem in wishJewelryPoolInfo.Config.SingleConsumeItems)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleConsumeItem.ItemId);
			if (configDataItemInfo != null && singleConsumeItem.Count > 0)
			{
				int num2 = (int)m_compBagBase._0024eHD(configDataItemInfo.ID);
				num = ((num != -1) ? Math.Min(num, num2 / singleConsumeItem.Count) : (num2 / singleConsumeItem.Count));
			}
		}
		int num3 = (_1 ? 1 : 5);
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
			_1 += num;
		}
		int num4 = num3 - num;
		if (num4 > 0)
		{
			ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = _0024ade(_1._0024pIe());
			int val = configDataWishJewelryOperationalInfo.ExtSelectTimeMax - _1._0024Hje();
			num4 = Math.Min(num4, val);
			if (num4 > 0)
			{
				foreach (ItemInfo singleExtConsumeItem in configDataWishJewelryOperationalInfo.SingleExtConsumeItems)
				{
					ConfigDataItemInfo configDataItemInfo3 = ConfigDataLoader.Instance.GetConfigDataItemInfo(singleExtConsumeItem.ItemId);
					if (configDataItemInfo3 != null && singleExtConsumeItem.Count > 0)
					{
						int num5 = (int)m_compBagBase._0024eHD(configDataItemInfo3.ID);
						num4 = Math.Min(num4, num5 / singleExtConsumeItem.Count);
					}
				}
			}
			if (num4 > 0)
			{
				_1 += num4;
				_1 += num4;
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

	public bool _0024Cde(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		if (m_compActivityBase._0024wYD(_1, ActivtyOpenLimitFlag.InOperation) == null)
		{
			_1 = 6907;
			return false;
		}
		if (!_0024Ade(_1, _1))
		{
			_1 = 15201;
			return false;
		}
		WishJewelryPoolInfo wishJewelryPoolInfo = _0024Oob._0024QfE(_1, _1: true);
		if (!_0024AFc(_1))
		{
			_1 = 15205;
			return false;
		}
		if (wishJewelryPoolInfo.IsClosed)
		{
			_1 = 15203;
			return false;
		}
		ConfigDataWishJewelryGroupInfo configDataWishJewelryGroupInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryGroupInfo(wishJewelryPoolInfo.Config.CoreGroupID);
		if (configDataWishJewelryGroupInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (configDataWishJewelryGroupInfo.Items.FindIndex((int num) => num == _1) == -1)
		{
			_1 = 15206;
			return false;
		}
		if (wishJewelryPoolInfo.SelectedCoreItemIds.Contains(_1))
		{
			_1 = 15207;
			return false;
		}
		return true;
	}

	protected void _0024BFc(int _1, int _1)
	{
		_0024Oob._0024rfE(_1, _1);
	}
}
