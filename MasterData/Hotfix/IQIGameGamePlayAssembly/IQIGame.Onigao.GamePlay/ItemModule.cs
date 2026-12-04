using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class ItemModule : Singleton<ItemModule>, CNetItem, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUseItemAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ItemUseResult> _003C_003Et__builder;

		public UseItemRequestPOD request;

		private UniTask<CNetItem.UseItemResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ItemUseResult result;
			try
			{
				UniTask<CNetItem.UseItemResultData>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b2;
				}
				if (Singleton<GameplayAreaManager>.Instance.curAreaType != GameplayAreaType.Level)
				{
					goto IL_0050;
				}
				LevelPlayController levelPlay = Singleton<LevelPlayModule>.Instance.levelPlay;
				if (levelPlay != null && levelPlay.occupationAffectUI == LevelOccupationAffectUI.None)
				{
					goto IL_0050;
				}
				NoticeModule.ShowNoticeNoCall(500020);
				result = new ItemUseResult(isBlocked: true, default);
				goto end_IL_0007;
				IL_00b2:
				CNetItem.UseItemResultData result2 = awaiter.GetResult();
				result = new ItemUseResult(isBlocked: false, result2);
				goto end_IL_0007;
				IL_0050:
				awaiter = NetCore.CS_useItem(request).GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = awaiter;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
				goto IL_00b2;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendViewPortableItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ItemPortableData itemData;

		private UniTask<CNetItem.ViewPortableItemResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<CNetItem.ViewPortableItemResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = NetCore.CS_viewPortableItem(itemData.id).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (awaiter.GetResult().IsSuccess)
				{
					itemData.view = true;
					MsgDispatcher.Broadcast(MsgEventType.ItemPortableViewed);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private ItemModuleData itemModuleData => GameDataCenter.PlayerData?.item;

	public static CNetItem NetCore => Singleton<ItemModule>.Instance;

	private ItemModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.item = new ItemModuleData(playerPOD);
		GameDataCenter.PlayerData.portableItemId = playerPOD.portableItemId;
	}

	public void ClearModule()
	{
		ItemModuleData item = GameDataCenter.PlayerData.item;
		GameDataCenter.PlayerData.item = null;
		item?.Clear();
	}

	[AsyncStateMachine(typeof(_003CUseItemAsync_003Ed__7))]
	public UniTask<ItemUseResult> UseItemAsync(UseItemRequestPOD request)
	{
		_003CUseItemAsync_003Ed__7 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<ItemUseResult>.Create();
		stateMachine.request = request;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendViewPortableItem_003Ed__8))]
	public UniTask<bool> SendViewPortableItem(ItemPortableData itemData)
	{
		_003CSendViewPortableItem_003Ed__8 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.itemData = itemData;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	void CNetItem.SC_notifyItemChange(ISession session, List<ItemPOD> updateList)
	{
		foreach (ItemPOD update in updateList)
		{
			if (TryGetItem(update.id, out var item))
			{
				int num = item.num;
				item.Sync(update);
				MsgDispatcher.Broadcast(MsgEventType.OneItemChanged, item, ItemChangeType.Update);
				if (num != item.num)
				{
					MsgDispatcher.Broadcast(MsgEventType.ItemNumChanged, item, num, item.num);
				}
			}
			else
			{
				item = ItemData.ConvertFromPOD(update);
				itemModuleData.AddItem(item);
				MsgDispatcher.Broadcast(MsgEventType.OneItemChanged, item, ItemChangeType.Add);
			}
			PODPool<ItemPOD>.Put(update);
		}
		MsgDispatcher.Broadcast(MsgEventType.ItemChanged);
	}

	void CNetItem.SC_notifyItemRemove(ISession session, List<long> removeList)
	{
		foreach (long remove in removeList)
		{
			if (itemModuleData.TryRemoveItem(remove, out var item))
			{
				int num = item.num;
				MsgDispatcher.Broadcast(MsgEventType.OneItemChanged, item, ItemChangeType.Remove);
				MsgDispatcher.Broadcast(MsgEventType.ItemNumChanged, item, num, 0);
				item.Put2Pool();
			}
		}
		MsgDispatcher.Broadcast(MsgEventType.ItemChanged);
	}

	void CNetItem.SC_notifyBasicItemChange(ISession session, Dictionary<int, int> updateList)
	{
		foreach (KeyValuePair<int, int> update in updateList)
		{
			if (!TryGetItem(update.Key, out var item))
			{
				item = ItemData.ConvertFromBasicItem(update.Key, update.Value);
				itemModuleData.AddItem(item);
				MsgDispatcher.Broadcast(MsgEventType.OneItemChanged, item, ItemChangeType.Add);
			}
			else
			{
				int num = item.num;
				item.SetNum(update.Value);
				MsgDispatcher.Broadcast(MsgEventType.OneItemChanged, item, ItemChangeType.Update);
				MsgDispatcher.Broadcast(MsgEventType.ItemNumChanged, item, num, item.num);
			}
		}
		MsgDispatcher.Broadcast(MsgEventType.ItemChanged);
	}

	void CNetItem.SC_notifyItemDebts(ISession session, Dictionary<int, int> itemDebts)
	{
		itemModuleData.UpItemDebts(itemDebts);
	}

	void CNetItem.SC_notifyItemCdInfo(ISession session, Dictionary<int, long> itemCdInfo)
	{
		UpItemCdInfo(itemCdInfo);
	}

	void CNetItem.SC_notifyUpdatePortableItem(ISession session, long itemId)
	{
		GameDataCenter.PlayerData.portableItemId = itemId;
		MsgDispatcher.Broadcast(MsgEventType.ItemPortableSwitch, itemId);
	}

	ISession CNetItem.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	public void UpItemCdInfo(Dictionary<int, long> itemCdInfo)
	{
		itemModuleData.UpItemCdInfo(itemCdInfo);
	}

	public ItemData GetItemById(long id)
	{
		if (TryGetItem(id, out var item))
		{
			return item;
		}
		return null;
	}

	public bool TryGetItem(long id, out ItemData item)
	{
		return itemModuleData.TryGetItem(id, out item);
	}

	public ItemData GetItemOneByCid(int cid)
	{
		CfgItem cfgItem = TableCenter.item.Get(cid);
		if (cfgItem != null)
		{
			if (cfgItem.Type == ItemType.Basic)
			{
				return GetItemById(cid);
			}
			foreach (ItemData value in itemModuleData.items.Values)
			{
				if (value.cid == cid)
				{
					return value;
				}
			}
		}
		return null;
	}

	public void GetItemAllByCid(int cid, List<ItemData> outList)
	{
		if (TableCenter.item.Get(cid).Type == ItemType.Basic)
		{
			ItemData itemById = GetItemById(cid);
			if (itemById != null)
			{
				outList.Add(itemById);
			}
			return;
		}
		foreach (ItemData value in itemModuleData.items.Values)
		{
			if (value.cid == cid)
			{
				outList.Add(value);
			}
		}
	}

	public int GetNum(int cid, Func<ItemData, bool> filter = null)
	{
		if (itemModuleData == null)
		{
			return 0;
		}
		if (cid == 3)
		{
			return GameDataCenter.PlayerData.payPoint;
		}
		int num = 0;
		CfgItem cfgItem = TableCenter.item.Get(cid);
		if (cfgItem == null)
		{
			return num;
		}
		if (cfgItem.Type == ItemType.Basic)
		{
			if (TryGetItem(cid, out var item) && (filter == null || filter(item)))
			{
				num = item.num;
			}
		}
		else
		{
			foreach (ItemData value in itemModuleData.items.Values)
			{
				if (value.cid == cid && (filter == null || filter(value)))
				{
					num += value.num;
				}
			}
		}
		return num;
	}

	public int CountItemByType(int type, int subType, int quality, int star)
	{
		int num = 0;
		foreach (ItemData value in itemModuleData.items.Values)
		{
			CfgItem cfgData = value.cfgData;
			if ((type != -1 && cfgData.Type != (ItemType)type) || (subType != -1 && cfgData.SubType != subType) || (quality != -1 && cfgData.Quality < quality))
			{
				continue;
			}
			if (star != -1)
			{
				int num2 = cfgData.InitialStar;
				if (value is ItemEquipmentData)
				{
					num2 = (value as ItemEquipmentData).star;
				}
				if (num2 < star)
				{
					continue;
				}
			}
			num += value.num;
		}
		return num;
	}

	public List<ItemEquipmentData> LeachEquipList(List<ItemEquipmentData> orgList, EquipFilter filter, List<ItemEquipmentData> destList = null)
	{
		if (destList == null)
		{
			destList = new List<ItemEquipmentData>(16);
		}
		bool flag = filter == EquipFilter.Default;
		foreach (ItemEquipmentData org in orgList)
		{
			if (flag || IsCanAddData(org, filter))
			{
				destList.Add(org);
			}
		}
		return destList;
	}

	private bool IsCanAddData(ItemEquipmentData data, EquipFilter filter)
	{
		if (IsCanAddTypeState(data, filter) && IsCanAddQuality(data, filter))
		{
			return IsCanAddWearState(data, filter);
		}
		return false;
	}

	private bool IsCanAddTypeState(ItemEquipmentData data, EquipFilter filter)
	{
		return filter.IsLocationMatched(data.cfgData.SubType);
	}

	private bool IsCanAddQuality(ItemEquipmentData data, EquipFilter filter)
	{
		return filter.IsQualityMatched(data.cfgData.Quality);
	}

	private bool IsCanAddWearState(ItemEquipmentData data, EquipFilter filter)
	{
		if (filter.wearState <= 0)
		{
			return true;
		}
		bool flag = filter.wearState == 1;
		HeroData currWearer = data.currWearer;
		if (flag)
		{
			return currWearer != null;
		}
		return currWearer == null;
	}

	public void ReorderEquipList(List<ItemEquipmentData> equipItems, EquipSort sort, Func<ItemEquipmentData, ItemEquipmentData, int> funcOutSort = null)
	{
		if ((equipItems?.Count ?? 0) > 1)
		{
			Comparison<ItemEquipmentData> comparison = MakeEquipListSortFunc(sort, funcOutSort);
			equipItems.Sort(comparison);
		}
	}

	private Comparison<ItemEquipmentData> MakeEquipListSortFunc(EquipSort sort, Func<ItemEquipmentData, ItemEquipmentData, int> funcOutSort = null)
	{
		return (ItemEquipmentData a, ItemEquipmentData b) =>
		{
			if (funcOutSort != null)
			{
				int num = funcOutSort(a, b);
				if (num != 0)
				{
					return num;
				}
			}
			UIEquipSortType sortType = (UIEquipSortType)sort.sortType;
			int num2 = EquipSortCompare(a, b, sortType);
			if (num2 == 0)
			{
				num2 = ((a.cfgData.Quality != b.cfgData.Quality) ? a.cfgData.Quality.CompareTo(b.cfgData.Quality) : ((a.star != b.star) ? a.star.CompareTo(b.star) : ((a.level != b.level) ? a.level.CompareTo(b.level) : ((a.cfgData.Id == b.cfgData.Id) ? a.id.CompareTo(b.id) : a.cfgData.Id.CompareTo(b.cfgData.Id)))));
			}
			return num2 * ((!sort.isDesc) ? 1 : (-1));
		};
	}

	public int GetCanUseMaxNum(ItemData itemData)
	{
		return GetCanUseMaxNum(itemData.cid, itemData.id);
	}

	public int GetCanUseMaxNum(int itemCid, long itemId = 0L)
	{
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		if (cfgItem == null)
		{
			return 0;
		}
		int num = ((itemId > 0) ? GetItemById(itemId) : null)?.usedNum ?? 0;
		return Math.Min(GetNum(itemCid), cfgItem.BatchUseLimit - num);
	}

	public int EquipSortCompare(ItemEquipmentData a, ItemEquipmentData b, UIEquipSortType sortType)
	{
		long num = 0L;
		long value = 0L;
		switch (sortType)
		{
		case UIEquipSortType.Quality:
			num = a.cfgData.Quality;
			value = b.cfgData.Quality;
			break;
		case UIEquipSortType.Star:
			num = a.star;
			value = b.star;
			break;
		case UIEquipSortType.Lv:
			num = a.level;
			value = b.level;
			break;
		}
		return num.CompareTo(value);
	}

	public void BuyItem(int id)
	{
		foreach (CfgExchange data in TableCenter.exchange.DataList)
		{
			if (data.GetItem == id)
			{
				ManagerCenter.UI.ShowWindow<UIBuyExchangePanel>(UD_BuyExchangePanel.NewFromPool().Sync(data.Id));
				return;
			}
		}
		switch (id)
		{
		case 102:
			ManagerCenter.UI.ShowWindow<UIBuyPanel>(UD_BuyPanel.Create(APIUILottery.lotteryMallMap.get_Item(APIUILottery.LotteryEquip)));
			break;
		case 101:
			ManagerCenter.UI.ShowWindow<UIBuyPanel>(UD_BuyPanel.Create(APIUILottery.lotteryMallMap.get_Item(APIUILottery.LotteryHero)));
			break;
		default:
			LogGame.LogError($"暂不支持购买道具：{id}，需要跳转功能，内购功能。若想屏蔽按钮，请修改APICommon.ItemCanBuy()。");
			break;
		}
	}
}
