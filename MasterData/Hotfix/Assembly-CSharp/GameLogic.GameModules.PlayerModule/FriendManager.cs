using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class FriendManager : IDisposable
{
	public static readonly int MAX_RECENT_CHAT_PLAYER = 20;

	public int ReceiveGiftCount { get; private set; }

	public List<ProtoData_Friend__brief> ListFriend { get; private set; } = new List<ProtoData_Friend__brief>();

	public List<ProtoData_Friend__brief> ListApply { get; private set; } = new List<ProtoData_Friend__brief>();

	public List<ProtoData_Friend__brief> ListRecommend { get; private set; } = new List<ProtoData_Friend__brief>();

	public List<ProtoData_Friend__brief> ListBlack { get; private set; } = new List<ProtoData_Friend__brief>();

	private FriendManager()
	{
	}

	public void Dispose()
	{
	}

	private void protoParse_friendList(Proto_Friend__GetlistData in_proto)
	{
		if (in_proto == null || in_proto._FRIEND_LIST == null)
		{
			return;
		}
		ListFriend.Clear();
		for (int i = 0; i < in_proto._FRIEND_LIST.Length; i++)
		{
			ProtoData_Friend__brief protoData_Friend__brief = in_proto._FRIEND_LIST[i];
			if (protoData_Friend__brief != null)
			{
				ListFriend.Add(protoData_Friend__brief);
			}
		}
	}

	public bool IsFriend(string code)
	{
		for (int i = 0; i < ListFriend.Count; i++)
		{
			if (ListFriend.get_Item(i).user_code == code)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsFriendMax()
	{
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_NUM_MAX);
		return ListFriend.Count >= num;
	}

	public bool IsReceiveStaminaMax()
	{
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_GIFT_MAX);
		return ReceiveGiftCount >= num;
	}

	public ProtoData_Friend__brief GetFriendProtoData(string code)
	{
		for (int i = 0; i < ListFriend.Count; i++)
		{
			if (ListFriend.get_Item(i).user_code == code)
			{
				return ListFriend.get_Item(i);
			}
		}
		return null;
	}

	public List<ProtoData_Friend__brief> GetFriendList(FriendOption Option)
	{
		List<ProtoData_Friend__brief> list = new List<ProtoData_Friend__brief>();
		int userID = Singleton<PlayerManager>.Get().Master.UserID;
		switch (Option)
		{
		case FriendOption.Apply:
		{
			int num2 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_APPLY_NUM_MAX);
			for (int l = 0; l < ListApply.Count; l++)
			{
				if (ListApply.get_Item(l).user_id != userID && !InList(ListBlack, ListApply.get_Item(l).user_id) && list.Count < num2)
				{
					list.Add(ListApply.get_Item(l));
				}
			}
			break;
		}
		case FriendOption.Search:
		{
			for (int j = 0; j < ListRecommend.Count; j++)
			{
				if (ListRecommend.get_Item(j).user_id != userID && !InList(ListBlack, ListRecommend.get_Item(j).user_id))
				{
					list.Add(ListRecommend.get_Item(j));
				}
			}
			break;
		}
		case FriendOption.BlackList:
		{
			int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_BLACK_NUM_MAX);
			for (int k = 0; k < ListBlack.Count; k++)
			{
				if (ListBlack.get_Item(k).user_id != userID && list.Count < num)
				{
					list.Add(ListBlack.get_Item(k));
				}
			}
			break;
		}
		default:
		{
			for (int i = 0; i < ListFriend.Count; i++)
			{
				if (ListFriend.get_Item(i).user_id != userID && !InList(ListBlack, ListFriend.get_Item(i).user_id))
				{
					list.Add(ListFriend.get_Item(i));
				}
			}
			break;
		}
		}
		return list;
	}

	public bool IsFriendSpecialInterest(string code)
	{
		return false;
	}

	public void changeFriendSpecialInterest(string code, bool in_interest)
	{
	}

	public void SetSendFriendgift(string code, int in_flag)
	{
	}

	public void SetReceFriendgift(string code, int in_flag)
	{
	}

	public void RemoveFriend(int userId)
	{
		for (int i = 0; i < ListFriend.Count; i++)
		{
			if (ListFriend.get_Item(i).user_id == userId)
			{
				ListFriend.RemoveAt(i);
				break;
			}
		}
	}

	public void AddNewFriend(ProtoData_Friend__brief friendData)
	{
		if (friendData == null)
		{
			return;
		}
		ProtoData_Friend__brief protoData_Friend__brief = new ProtoData_Friend__brief();
		protoData_Friend__brief.user_id = friendData.user_id;
		protoData_Friend__brief.user_name = friendData.user_name;
		protoData_Friend__brief.lvl = friendData.lvl;
		protoData_Friend__brief.portrait_0 = friendData.portrait_0;
		protoData_Friend__brief.portrait_1 = friendData.portrait_1;
		protoData_Friend__brief.user_code = friendData.user_code;
		protoData_Friend__brief.user_exp = friendData.user_exp;
		protoData_Friend__brief.phrase = friendData.phrase;
		protoData_Friend__brief.tower = friendData.tower;
		protoData_Friend__brief.receive_gift = friendData.receive_gift;
		protoData_Friend__brief.send_gift = friendData.send_gift;
		for (int num = ListFriend.Count - 1; num >= 0; num--)
		{
			if (ListFriend.get_Item(num).user_code == protoData_Friend__brief.user_code)
			{
				ListFriend.RemoveAt(num);
			}
		}
		ListFriend.Add(protoData_Friend__brief);
		Singleton<SignalManager>.Get().Find<Signal_Player__HintInstigateAll>()?.Invoke();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_AddFriendSuccess>()?.Invoke();
	}

	public void RemoveBlackList(int userId)
	{
		for (int i = 0; i < ListBlack.Count; i++)
		{
			if (ListBlack.get_Item(i).user_id == userId)
			{
				ListBlack.RemoveAt(i);
				break;
			}
		}
	}

	public void AddBlackList(ProtoData_Friend__brief friendData)
	{
		if (friendData == null)
		{
			return;
		}
		ProtoData_Friend__brief protoData_Friend__brief = new ProtoData_Friend__brief();
		protoData_Friend__brief.user_id = friendData.user_id;
		protoData_Friend__brief.user_name = friendData.user_name;
		protoData_Friend__brief.lvl = friendData.lvl;
		protoData_Friend__brief.portrait_0 = friendData.portrait_0;
		protoData_Friend__brief.portrait_1 = friendData.portrait_1;
		protoData_Friend__brief.user_code = friendData.user_code;
		protoData_Friend__brief.user_exp = friendData.user_exp;
		protoData_Friend__brief.phrase = friendData.phrase;
		protoData_Friend__brief.tower = friendData.tower;
		protoData_Friend__brief.receive_gift = friendData.receive_gift;
		protoData_Friend__brief.send_gift = friendData.send_gift;
		for (int num = ListBlack.Count - 1; num >= 0; num--)
		{
			if (ListBlack.get_Item(num).user_id == protoData_Friend__brief.user_id)
			{
				ListBlack.RemoveAt(num);
			}
		}
		ListBlack.Add(protoData_Friend__brief);
	}

	public void SaveRecentChatPlayerId(List<int> in_listId, List<string> in_listName)
	{
		if (in_listId != null && in_listName != null && in_listId.Count == in_listName.Count)
		{
			List<MRFL> list = new List<MRFL>();
			for (int i = 0; i < in_listId.Count; i++)
			{
				list.Add(new MRFL
				{
					order_id = i,
					user_id = in_listId.get_Item(i),
					name = in_listName.get_Item(i)
				});
			}
			Singleton<PlayerDataCacheManager>.Get().Save(list);
		}
	}

	public List<MRFL> LoadRecentChatPlayerId()
	{
		return Singleton<PlayerDataCacheManager>.Get().Load<MRFL>();
	}

	public void Proto_Friend_getFriendList(bool in_fromLogin, Action in_action = null)
	{
		string url = Proto_Friend__Getlist.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__Getlist proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				ReceiveGiftCount = proto.DATA.received_count;
				Singleton<FriendManager>.Get().protoParse_friendList(proto.DATA);
				if (in_action != null)
				{
					in_action();
				}
			}
			else if (!in_fromLogin)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
			}
		});
	}

	public void Proto_Friend_getBlackList(bool in_fromLogin, Action in_action = null)
	{
		string url = Proto_BlackList_RequestList.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_BlackList_RequestList proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto != null && proto._BLACK_LIST != null)
				{
					ListBlack.Clear();
					for (int i = 0; i < proto._BLACK_LIST.Length; i++)
					{
						ProtoData_Friend__brief protoData_Friend__brief = proto._BLACK_LIST[i];
						if (protoData_Friend__brief != null)
						{
							ListBlack.Add(protoData_Friend__brief);
						}
					}
					if (in_action != null)
					{
						in_action();
					}
				}
			}
			else if (!in_fromLogin)
			{
				Debug.LogError("Response error: " + errorOrText);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Login__Fail>()?.Invoke(proto.RESULT, errorOrText);
			}
		});
	}

	public void Proto_Friend_getApplyList(Action success = null, Action fail = null)
	{
		string url = Proto_Friend__getApplyList.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__getApplyList proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ListApply.Clear();
				if (proto._APPLY_LIST != null)
				{
					List<ProtoData_Friend__brief> list = proto._APPLY_LIST.ToList();
					for (int num = list.Count - 1; num >= 0; num--)
					{
						if (IsFriend(list.get_Item(num).user_code) || InList(ListBlack, list.get_Item(num).user_id))
						{
							list.RemoveAt(num);
						}
					}
					ListApply = list;
				}
				success?.Invoke();
			}
			else
			{
				fail?.Invoke();
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_Friend_getSuggestFriend(Action success = null, Action fail = null)
	{
		string url = Proto_Friend__getSuggestFriend.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__getSuggestFriend proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ListRecommend.Clear();
				if (proto._LIST != null)
				{
					List<ProtoData_Friend__brief> list = proto._LIST.ToList();
					for (int num = list.Count - 1; num >= 0; num--)
					{
						if (IsFriend(list.get_Item(num).user_code))
						{
							list.RemoveAt(num);
						}
					}
					ListRecommend = list;
				}
				success?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Player__HintInstigateAll>()?.Invoke();
			}
			else
			{
				fail?.Invoke();
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public void Proto_Friend_searchUser(string code, Action<ProtoData_Friend__brief> success = null)
	{
		string url = Proto_Friend__searchUser.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__searchUser proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA.user_id > 0)
				{
					success?.Invoke(proto.DATA);
				}
				else
				{
					success?.Invoke(null);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, code);
	}

	public void Proto_Friend_getShowBuddy(int userId, int[] showBuddy, Action<ProtoData_Friend_BuddyInfo[]> success = null)
	{
		string url = Proto_Character_GetBrief.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Character_GetBrief proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				success?.Invoke(proto.DATA);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, userId, showBuddy);
	}

	public void Proto_Friend_AddFriend(int userId, Action success = null)
	{
		if (userId == Singleton<PlayerManager>.Get().Master.UserID)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Friend_CantAddSelf",
				string.Empty
			});
			return;
		}
		string url = Proto_Friend__requestBeFriend.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__requestBeFriend proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int i = 0; i < ListRecommend.Count; i++)
				{
					if (ListRecommend.get_Item(i).user_id == userId)
					{
						ListRecommend.RemoveAt(i);
						Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_AddRecFriendSuccess>()?.Invoke();
						break;
					}
				}
				success?.Invoke();
			}
			else if (proto != null && proto.RESULT == -10249)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText13"));
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, userId);
	}

	public void Proto_Friend_DeleteFriend(int userId, Action success = null)
	{
		string url = Proto_Friend__deleteFriend.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__deleteFriend proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				RemoveFriend(userId);
				success?.Invoke();
				Singleton<RedManager>.Get().UpdateReceiveFriendGiftRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Friend>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Friend_ReceiveGiftRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_AddBlackList>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_RemoveFriendSuccess>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, userId);
	}

	public void Proto_Friend_AgreeFriendApply(bool agree, int userId, Action success = null)
	{
		if ((userId == Singleton<PlayerManager>.Get().Master.UserID) & agree)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Friend_CantAddSelf",
				string.Empty
			});
			return;
		}
		if (IsFriendMax() & agree)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText11"));
			return;
		}
		string url = Proto_Friend__acceptRequest.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__acceptRequest proto, string errorOrText) =>
		{
			if (proto != null && proto.DATA != null && proto.DATA.code == 0)
			{
				for (int i = 0; i < ListApply.Count; i++)
				{
					if (ListApply.get_Item(i).user_id == userId)
					{
						if (agree)
						{
							ListFriend.Add(ListApply.get_Item(i));
						}
						ListApply.RemoveAt(i);
						break;
					}
				}
				success?.Invoke();
				if (agree)
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_AgreeFriendSuccess>()?.Invoke();
				}
				else
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_RefuseFriendSuccess>()?.Invoke();
				}
				Singleton<RedManager>.Get().UpdateApplyFriendRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Friend>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Friend_ApplyFriend>()?.Invoke();
			}
			else if (proto != null && proto.DATA != null && proto.DATA.code == 10302)
			{
				for (int j = 0; j < ListApply.Count; j++)
				{
					if (ListApply.get_Item(j).user_id == userId)
					{
						ListApply.RemoveAt(j);
						break;
					}
				}
				success?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_AgreeFriendSuccess>()?.Invoke();
				CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText11"));
				Singleton<RedManager>.Get().UpdateApplyFriendRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Friend>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Friend_ApplyFriend>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, agree, userId);
	}

	public void Proto_Friend_AddBlackList(List<int> list, Action success = null)
	{
		if (list.Contains(Singleton<PlayerManager>.Get().Master.UserID))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Friend_CantBlackSelf",
				string.Empty
			});
			list.Remove(Singleton<PlayerManager>.Get().Master.UserID);
		}
		int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_FRIEND_BLACK_NUM_MAX);
		if (ListBlack.Count + list.Count > num)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText14"));
		}
		else
		{
			if (list == null || list.Count <= 0)
			{
				return;
			}
			string url = Proto_BlackList_Add.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_BlackList_Add proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					for (int num2 = ListRecommend.Count - 1; num2 >= 0; num2--)
					{
						if (list.Contains(ListRecommend.get_Item(num2).user_id))
						{
							ListBlack.Add(ListRecommend.get_Item(num2));
							ListRecommend.RemoveAt(num2);
						}
					}
					for (int num3 = ListFriend.Count - 1; num3 >= 0; num3--)
					{
						if (list.Contains(ListFriend.get_Item(num3).user_id))
						{
							ListBlack.Add(ListFriend.get_Item(num3));
							ListFriend.RemoveAt(num3);
						}
					}
					success?.Invoke();
					Singleton<RedManager>.Get().UpdateReceiveFriendGiftRed();
					Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Friend>()?.Invoke();
					Singleton<SignalManager>.Get().Find<RedUpdate_Friend_ReceiveGiftRed>()?.Invoke();
					Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_AddBlackList>()?.Invoke();
				}
				else
				{
					Debug.LogError("Response error: " + errorOrText);
				}
			}, list);
		}
	}

	public void Proto_Friend_RemoveBlackList(List<int> list, Action success = null)
	{
		if (list.Contains(Singleton<PlayerManager>.Get().Master.UserID))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_Friend_CantBlackSelf",
				string.Empty
			});
			list.Remove(Singleton<PlayerManager>.Get().Master.UserID);
		}
		if (list == null || list.Count <= 0)
		{
			return;
		}
		string url = Proto_BlackList_Remove.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_BlackList_Remove proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int num = ListBlack.Count - 1; num >= 0; num--)
				{
					if (list.Contains(ListBlack.get_Item(num).user_id))
					{
						ListBlack.RemoveAt(num);
					}
				}
				success?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_RemoveBlackList>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, list);
	}

	public void proto_Friend__sendGift(int userId, Action success = null)
	{
		if (userId == Singleton<PlayerManager>.Get().Master.UserID)
		{
			return;
		}
		string url = Proto_Friend__sendGift.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__sendGift proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int i = 0; i < ListFriend.Count; i++)
				{
					if (ListFriend.get_Item(i).user_id == userId)
					{
						ListFriend.get_Item(i).send_gift = 1;
						break;
					}
				}
				Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_SendGiftSuccess>()?.Invoke();
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, userId);
	}

	public void proto_Friend__receiveGift(List<int> userIds, Action success = null)
	{
		if (userIds == null || userIds.Count <= 0)
		{
			return;
		}
		if (IsReceiveStaminaMax())
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_FriendText15"));
			return;
		}
		string url = Proto_Friend__receiveGift.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__receiveGift proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ReceiveGiftCount += userIds.Count;
				for (int i = 0; i < ListFriend.Count; i++)
				{
					for (int j = 0; j < userIds.Count; j++)
					{
						if (ListFriend.get_Item(i).user_id == userIds.get_Item(j))
						{
							ListFriend.get_Item(i).receive_gift = 2;
							break;
						}
					}
				}
				if (proto.DATA != null && proto.DATA.Length != 0)
				{
					CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA));
					Singleton<PlayerManager>.Get().Master.StartStaminiaLoopCheck(0f);
				}
				Singleton<SignalManager>.Get().Find<Signal_Flush_Friend_ReceiveGiftSuccess>()?.Invoke();
				success?.Invoke();
				Singleton<RedManager>.Get().UpdateReceiveFriendGiftRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Friend>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Friend_ReceiveGiftRed>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, userIds);
	}

	public void AddSpecialInterest(string code)
	{
		if (string.IsNullOrEmpty(code))
		{
			return;
		}
		string url = Proto_Friend__SpecialInterestOn.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__SpecialInterestOn proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				changeFriendSpecialInterest(code, in_interest: true);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, code);
	}

	public void RemoveSpecialInterest(string code)
	{
		if (string.IsNullOrEmpty(code))
		{
			return;
		}
		string url = Proto_Friend__SpecialInterestOff.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Friend__SpecialInterestOff proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				changeFriendSpecialInterest(code, in_interest: false);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, code);
	}

	public bool InList(List<ProtoData_Friend__brief> list, int userId)
	{
		bool result = false;
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).user_id == userId)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public VecStrInt ProcessFriendNotify(string in_data, string code)
	{
		VecStrInt zero = VecStrInt.zero;
		if (string.IsNullOrEmpty(in_data))
		{
			return zero;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Parser.ParseJsonStr(in_data, dictionary);
		string text = string.Empty;
		if (dictionary.ContainsKey("type"))
		{
			text = dictionary.get_Item("type");
		}
		zero.Str = text;
		switch (text)
		{
		case "0":
			if (GLMisc.InCity())
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.GotFriendRequest,
					string.Empty
				});
			}
			Proto_Friend_getApplyList();
			break;
		case "2":
		{
			new ProtoData_Friend__brief();
			string key = "buddyid";
			dictionary.ContainsKey(key);
			key = "exp";
			dictionary.ContainsKey(key);
			key = "friend_id";
			dictionary.ContainsKey(key);
			key = "lvl";
			dictionary.ContainsKey(key);
			key = "updated_at";
			dictionary.ContainsKey(key);
			key = "send_gift_flag";
			dictionary.ContainsKey(key);
			key = "rece_gift_flag";
			dictionary.ContainsKey(key);
			key = "user_name";
			dictionary.ContainsKey(key);
			if (GLMisc.InCity())
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			}
			break;
		}
		case "3":
			if (GLMisc.InCity())
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.MyFriendMax,
					string.Empty
				});
			}
			break;
		case "4":
			if (GLMisc.InCity())
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.NetFriendMax,
					string.Empty
				});
			}
			break;
		case "5":
			SetReceFriendgift(code, 1);
			break;
		case "6":
			if (GLMisc.InCity())
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.FriendRemoved,
					code
				});
			}
			break;
		case "7":
		{
			string url = Proto_Proto_Package_getItem.GetUrl(1);
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Proto_Package_getItem proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					if (proto.ITEM_DATA.cItemId > 0)
					{
						Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numChange(proto.ITEM_DATA, proto.ITEM_DATA.itemNum, in_checkItemIdZero: true);
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
						{
							Name_FloatText.ShopPayOK,
							string.Empty
						});
					}
				}
				else
				{
					Debug.LogError("Response error: " + errorOrText);
				}
			});
			return zero;
		}
		}
		return zero;
	}
}
