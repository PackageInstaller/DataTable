using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Friend : UIController<FriendModel>
{
	private bool _isImmediatelyRefresh;

	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_AddFriendSuccess>(CallBack_FriendChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_RemoveFriendSuccess>(CallBack_FriendChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_AgreeFriendSuccess>(CallBack_FriendChangeWithAgree);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_RefuseFriendSuccess>(CallBack_FriendRefuse);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_AddRecFriendSuccess>(CallBack_FriendRecommend);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_AddBlackList>(CallBack_BlackListChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_RemoveBlackList>(CallBack_BlackListChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_ReceiveGiftSuccess>(CallBack_ReceiveGiftSuccess);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_SendGiftSuccess>(CallBack_SendGiftSuccess);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_FriendList_SetSortType>(CallBack_FriendListSetSortType);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_AddFriendSuccess>(CallBack_FriendChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_RemoveFriendSuccess>(CallBack_FriendChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_AgreeFriendSuccess>(CallBack_FriendChangeWithAgree);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_RefuseFriendSuccess>(CallBack_FriendRefuse);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_AddRecFriendSuccess>(CallBack_FriendRecommend);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_AddBlackList>(CallBack_BlackListChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_RemoveBlackList>(CallBack_BlackListChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_ReceiveGiftSuccess>(CallBack_ReceiveGiftSuccess);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_SendGiftSuccess>(CallBack_SendGiftSuccess);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_FriendList_SetSortType>(CallBack_FriendListSetSortType);
	}

	public void RP_RequestData(Action<int> action)
	{
		FlushData_InitFriendSort();
		FlushData_RefreshCurrPage();
		action?.Invoke(Model.Option);
	}

	public void RP_SearchID(string code)
	{
		if (!string.IsNullOrEmpty(code))
		{
			Singleton<FriendManager>.Get().Proto_Friend_searchUser(code, (ProtoData_Friend__brief brief) =>
			{
				FlushData_RefreshFriendSearch(brief);
			});
		}
	}

	public void RP_SwitchPage(int page)
	{
		if (Model.Option != page)
		{
			Model.Option = page;
			Model.ResetFilter();
			FlushData_InitFriendSort();
			FlushData_RefreshCurrPage();
		}
	}

	public void RP_RefuseAllFriend(List<ProtoData_Friend__brief> friendList)
	{
		if (friendList.Count <= 0)
		{
			_isImmediatelyRefresh = false;
			return;
		}
		_isImmediatelyRefresh = true;
		ProtoData_Friend__brief protoData_Friend__brief = friendList.get_Item(0);
		friendList.RemoveAt(0);
		Singleton<FriendManager>.Get().Proto_Friend_AgreeFriendApply(agree: false, protoData_Friend__brief.user_id, () =>
		{
			RP_RefuseAllFriend(friendList);
		});
	}

	public void RP_AcceptAllFriend(List<ProtoData_Friend__brief> friendList)
	{
		if (friendList.Count <= 0)
		{
			_isImmediatelyRefresh = false;
			return;
		}
		if (Singleton<FriendManager>.Get().IsFriendMax())
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText11"));
			_isImmediatelyRefresh = false;
			return;
		}
		_isImmediatelyRefresh = true;
		ProtoData_Friend__brief protoData_Friend__brief = friendList.get_Item(0);
		friendList.RemoveAt(0);
		Singleton<FriendManager>.Get().Proto_Friend_AgreeFriendApply(agree: true, protoData_Friend__brief.user_id, () =>
		{
			RP_AcceptAllFriend(friendList);
		});
	}

	public void RP_GiveAndGetAllStamina(List<ProtoData_Friend__brief> friendList)
	{
		if (friendList.Count <= 0)
		{
			return;
		}
		_isImmediatelyRefresh = true;
		Singleton<FriendManager>.Get().proto_Friend__sendGift(-1, () =>
		{
			int num = Singleton<FriendManager>.Get().ReceiveGiftCount;
			int num2 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_GIFT_MAX);
			List<int> list = new List<int>();
			for (int i = 0; i < friendList.Count; i++)
			{
				if (friendList.get_Item(i).receive_gift == 1 && num < num2)
				{
					num++;
					list.Add(friendList.get_Item(i).user_id);
				}
			}
			if (list.Count <= 0)
			{
				FlushData_RefreshCurrPage();
				_isImmediatelyRefresh = false;
			}
			else
			{
				Singleton<FriendManager>.Get().proto_Friend__receiveGift(list, () =>
				{
					FlushData_RefreshCurrPage();
					_isImmediatelyRefresh = false;
				});
			}
		});
	}

	public void RP_DeleteFriends(List<ProtoData_Friend__brief> friendList)
	{
		if (friendList.Count <= 0)
		{
			_isImmediatelyRefresh = false;
			return;
		}
		_isImmediatelyRefresh = true;
		ProtoData_Friend__brief protoData_Friend__brief = friendList.get_Item(0);
		friendList.RemoveAt(0);
		Singleton<FriendManager>.Get().Proto_Friend_DeleteFriend(protoData_Friend__brief.user_id, () =>
		{
			RP_DeleteFriends(friendList);
		});
	}

	public void RP_RefreshRecommnd()
	{
		Singleton<FriendManager>.Get().Proto_Friend_getSuggestFriend(() =>
		{
			FlushData_RefreshFriendRecommond();
		});
	}

	private void CallBack_FriendChange()
	{
		if (!_isImmediatelyRefresh)
		{
			FlushData_RefreshCurrPage();
		}
	}

	private void CallBack_FriendChangeWithAgree()
	{
		if (!_isImmediatelyRefresh)
		{
			FlushData_RefreshFriendApply();
		}
	}

	private void CallBack_FriendRefuse()
	{
		if (!_isImmediatelyRefresh)
		{
			FlushData_RefreshFriendApply();
		}
	}

	private void CallBack_FriendRecommend()
	{
	}

	private void CallBack_BlackListChange()
	{
		if (Model.Option == 0)
		{
			Model.UpdateFriendDataList();
			FlushData_RefreshFriendList();
		}
		else if (Model.Option == 2)
		{
			Model.UpdateFriendDataList();
			if (Model.ListData.Count <= 0)
			{
				Singleton<FriendManager>.Get().Proto_Friend_getSuggestFriend(() =>
				{
					FlushData_RefreshFriendRecommond();
				});
			}
			else
			{
				FlushData_RefreshFriendRecommond();
			}
		}
		else if (Model.Option == 3)
		{
			FlushData_RefreshFriendBlack();
		}
	}

	private void CallBack_ReceiveGiftSuccess()
	{
		if (!_isImmediatelyRefresh)
		{
			FlushData_RefreshFriendList();
		}
	}

	private void CallBack_SendGiftSuccess()
	{
		if (!_isImmediatelyRefresh)
		{
			FlushData_RefreshFriendList();
		}
	}

	private void FlushData_RefreshCurrPage()
	{
		if (Model.Option == 0)
		{
			Singleton<FriendManager>.Get().Proto_Friend_getFriendList(in_fromLogin: false, () =>
			{
				FlushData_RefreshFriendList();
			});
		}
		else if (Model.Option == 1)
		{
			Singleton<FriendManager>.Get().Proto_Friend_getApplyList(() =>
			{
				FlushData_RefreshFriendApply();
			});
		}
		else if (Model.Option == 2)
		{
			Singleton<FriendManager>.Get().Proto_Friend_getSuggestFriend(() =>
			{
				FlushData_RefreshFriendRecommond();
			});
		}
		else if (Model.Option == 3)
		{
			Singleton<FriendManager>.Get().Proto_Friend_getBlackList(in_fromLogin: false, () =>
			{
				FlushData_RefreshFriendBlack();
			});
		}
	}

	private void FlushData_RefreshFriendList()
	{
		Model.UpdateFriendDataList();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_RefreshFriendListPanel>()?.Invoke(Model.ListData);
	}

	private void FlushData_RefreshFriendApply()
	{
		Model.UpdateFriendDataList();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_RefreshFriendApplyPanel>()?.Invoke(Model.ListData);
	}

	private void FlushData_RefreshFriendRecommond()
	{
		Model.UpdateFriendDataList();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_RefreshFriendSearchPanel>()?.Invoke(Model.ListData, isSearch: false);
	}

	private void FlushData_RefreshFriendSearch(ProtoData_Friend__brief friend__Brief)
	{
		if (friend__Brief == null)
		{
			Model.UpdateFriendDataList(new List<ProtoData_Friend__brief>());
		}
		else
		{
			Model.UpdateFriendDataList(new List<ProtoData_Friend__brief> { friend__Brief });
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_RefreshFriendSearchPanel>()?.Invoke(Model.ListData, isSearch: true);
	}

	private void FlushData_RefreshFriendBlack()
	{
		Model.UpdateFriendDataList();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_RefreshFriendBlackPanel>()?.Invoke(Model.ListData);
	}

	private void CallBack_FriendListSetSortType(SortType sortType, SortOrder sortOrder)
	{
		Model.SetSortType(sortType, sortOrder);
		FlushData_RefreshCurrPage();
	}

	private void FlushData_InitFriendSort()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_UpdateFriendSort>()?.Invoke(Model.Option, new List<SortType>
		{
			SortType.Offline,
			SortType.Level
		}, new List<string>
		{
			GLMisc.StringText("UI_FriendText12"),
			GLMisc.GetSortTypeText(SortType.Level)
		}, SortOrder.Descend, 0);
	}
}
