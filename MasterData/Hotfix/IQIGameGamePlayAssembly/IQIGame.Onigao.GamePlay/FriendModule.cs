using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class FriendModule : Singleton<FriendModule>, CNetCentralFriend, INetClientModule
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBlockPlayer_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FriendModule _003C_003E4__this;

		public long pid;

		private UniTask<CNetCentralFriend.AddBlacklistResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			FriendModule friendModule = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<CNetCentralFriend.AddBlacklistResultData>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a6;
				}
				if (friendModule.friendModuleData.dicCurrBlack.Count < TableCenter.global.FriendParam.get_Item(3))
				{
					awaiter = NetCore.CS_addBlacklist(pid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00a6;
				}
				NoticeModule.ShowNoticeNoCall(APIUIFriend.Notice_Block_Full);
				result = false;
				goto end_IL_000e;
				IL_00a6:
				if (!awaiter.GetResult().IsSuccess)
				{
					result = false;
				}
				else
				{
					Singleton<ChatModule>.Instance.RemovePlayerPrivateChat(pid);
					result = true;
				}
				end_IL_000e:;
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
	private struct _003CAddFriend_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<long> pids;

		private UniTask<CNetCentralFriend.ApplyFriendsResultData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool isSuccess;
			try
			{
				UniTask<CNetCentralFriend.ApplyFriendsResultData>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = NetCore.CS_applyFriends(pids).GetAwaiter();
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
				CNetCentralFriend.ApplyFriendsResultData result = awaiter.GetResult();
				if (result.IsSuccess)
				{
					NoticeModule.ShowNotice(APIUIFriend.Notice_Add_Friend).Forget();
				}
				isSuccess = result.IsSuccess;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(isSuccess);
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

	private FriendModuleData friendModuleData => GameDataCenter.PlayerData?.friend;

	public static CNetCentralFriend NetCore => Singleton<FriendModule>.Instance;

	private FriendModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.friend = new FriendModuleData();
		foreach (FriendPOD friend in playerPOD.friends)
		{
			UpdateData(friend);
		}
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.FriendApplicationList, friendModuleData.dicCurrApply.Count);
	}

	public void ClearModule()
	{
		GameDataCenter.PlayerData.friend?.Clear();
	}

	private void RemoveFriend(long pid)
	{
		long num = -1L;
		foreach (KeyValuePair<long, FriendPOD> dicCurrFriend in friendModuleData.dicCurrFriends)
		{
			if (dicCurrFriend.Value.pid == pid)
			{
				num = dicCurrFriend.Key;
				break;
			}
		}
		if (num != -1)
		{
			friendModuleData.dicCurrFriends.Remove(num);
			MsgDispatcher.Broadcast(MsgEventType.FriendChanged);
		}
	}

	private void UpdateData(FriendPOD friendData)
	{
		switch (friendData.type)
		{
		case FriendType.FRIEND:
			friendModuleData.dicCurrFriends.set_Item(friendData.id, friendData);
			break;
		case FriendType.APPLY:
			friendModuleData.dicCurrApply.set_Item(friendData.id, friendData);
			Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.FriendApplicationList, friendModuleData.dicCurrApply.Count);
			break;
		case FriendType.BLACKLIST:
			friendModuleData.dicCurrBlack.set_Item(friendData.id, friendData);
			RemoveFriend(friendData.pid);
			break;
		case FriendType.MY_APPLY:
			friendModuleData.dicCurrMyApply.set_Item(friendData.id, friendData);
			break;
		case FriendType.TEMP:
			break;
		}
	}

	public bool IsBlocked(long pid)
	{
		foreach (KeyValuePair<long, FriendPOD> item in friendModuleData.dicCurrBlack)
		{
			if (item.Value.pid == pid)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsFriend(long pid)
	{
		foreach (KeyValuePair<long, FriendPOD> dicCurrFriend in friendModuleData.dicCurrFriends)
		{
			if (dicCurrFriend.Value.pid == pid)
			{
				return true;
			}
		}
		return false;
	}

	public FriendPOD GetFriendData(long pid)
	{
		foreach (KeyValuePair<long, FriendPOD> dicCurrFriend in friendModuleData.dicCurrFriends)
		{
			if (dicCurrFriend.Value.pid == pid)
			{
				return dicCurrFriend.Value;
			}
		}
		return null;
	}

	public PlayerSimplePOD GetFriendSimplePOD(long pid)
	{
		foreach (KeyValuePair<long, FriendPOD> dicCurrFriend in friendModuleData.dicCurrFriends)
		{
			if (dicCurrFriend.Value.pid == pid)
			{
				return FormatByFriendPod(dicCurrFriend.Value);
			}
		}
		return null;
	}

	public static PlayerSimplePOD FormatByFriendPod(FriendPOD friendPod)
	{
		PlayerSimplePOD playerSimplePOD = PODPool<PlayerSimplePOD>.Get();
		playerSimplePOD.pid = friendPod.pid;
		playerSimplePOD.avatar = friendPod.avatar;
		playerSimplePOD.title = friendPod.title;
		playerSimplePOD.playerName = friendPod.playerName;
		playerSimplePOD.avatarFrame = friendPod.avatarFrame;
		playerSimplePOD.level = friendPod.level;
		playerSimplePOD.guid = friendPod.guid;
		playerSimplePOD.gameServerId = friendPod.gameServerId;
		return playerSimplePOD;
	}

	[AsyncStateMachine(typeof(_003CBlockPlayer_003Ed__12))]
	public UniTask<bool> BlockPlayer(long pid)
	{
		_003CBlockPlayer_003Ed__12 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.pid = pid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void RemoveSearchDic(FriendPOD friend)
	{
		friendModuleData.dicSearchRes.Remove(friend.id);
		MsgDispatcher.Broadcast(MsgEventType.SearchChanged);
	}

	ISession CNetCentralFriend.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetCentralFriend.SC_notifyAddFriend(ISession session, List<FriendPOD> friends)
	{
		for (int i = 0; i < friends.Count; i++)
		{
			FriendPOD friendData = friends.get_Item(i);
			UpdateData(friendData);
		}
		MsgDispatcher.Broadcast(MsgEventType.FriendChanged);
	}

	void CNetCentralFriend.SC_notifyDeleteFriend(ISession session, List<long> ids)
	{
		for (int i = 0; i < ids.Count; i++)
		{
			foreach (Dictionary<long, FriendPOD> dictionary in friendModuleData.dictionaries)
			{
				if (dictionary.Remove(ids.get_Item(i), out var value))
				{
					Singleton<ChatModule>.Instance.RemovePlayerPrivateChat(value.pid);
					PODPool<FriendPOD>.Put(value);
					break;
				}
			}
		}
		Singleton<RedDotManager>.Instance.SetRedDotValue(RedDotId.FriendApplicationList, friendModuleData.dicCurrApply.Count);
		MsgDispatcher.Broadcast(MsgEventType.FriendChanged);
	}

	void CNetCentralFriend.SC_notifyUpdateFriend(ISession session, List<FriendPOD> friends)
	{
		for (int i = 0; i < friends.Count; i++)
		{
			FriendPOD friendData = friends.get_Item(i);
			UpdateData(friendData);
		}
		MsgDispatcher.Broadcast(MsgEventType.FriendChanged);
	}

	internal async UniTaskVoid SearchPlayer(string id)
	{
		CNetCentralFriend.SearchPlayerResultData searchPlayerResultData = await NetCore.CS_searchPlayer(id);
		if (!searchPlayerResultData.IsCanceled)
		{
			if (searchPlayerResultData.IsFail || searchPlayerResultData.friend == null)
			{
				NoticeModule.ShowNotice(APIUIFriend.Notice_Search_Player).Forget();
				return;
			}
			FriendPOD friend = searchPlayerResultData.friend;
			string gameServerId = friend.gameServerId;
			long pid = friend.pid;
			PODPool<FriendPOD>.Put(friend);
			await Singleton<PlayerProfileModule>.Instance.ViewPlayerProfile(gameServerId, pid);
		}
	}

	internal async UniTaskVoid RecommandPlayer()
	{
		UpSearchListData((await NetCore.CS_recommend()).friends);
		MsgDispatcher.Broadcast(MsgEventType.SearchChanged);
	}

	internal void DeleteSearchListData(long id = 0L)
	{
		if (id == 0L)
		{
			foreach (FriendPOD value2 in friendModuleData.dicSearchRes.Values)
			{
				PODPool<FriendPOD>.Put(value2);
			}
			friendModuleData.dicSearchRes.Clear();
		}
		else
		{
			friendModuleData.dicSearchRes.Remove(id, out var value);
			PODPool<FriendPOD>.Put(value);
		}
		MsgDispatcher.Broadcast(MsgEventType.SearchChanged);
	}

	internal void UpSearchListData(FriendPOD friend)
	{
		foreach (FriendPOD value in friendModuleData.dicSearchRes.Values)
		{
			PODPool<FriendPOD>.Put(value);
		}
		friendModuleData.dicSearchRes.Clear();
		friendModuleData.dicSearchRes.set_Item(friend.pid, friend);
	}

	internal void UpSearchListData(List<FriendPOD> friends)
	{
		foreach (FriendPOD value in friendModuleData.dicSearchRes.Values)
		{
			PODPool<FriendPOD>.Put(value);
		}
		friendModuleData.dicSearchRes.Clear();
		foreach (FriendPOD friend in friends)
		{
			friendModuleData.dicSearchRes.set_Item(friend.pid, friend);
		}
	}

	internal Dictionary<long, FriendPOD> GetSearchListData()
	{
		return friendModuleData.dicSearchRes;
	}

	internal Dictionary<long, FriendPOD> GetFriendListData()
	{
		return friendModuleData.dicCurrFriends;
	}

	internal Dictionary<long, FriendPOD> GetFriendApplyListData()
	{
		return friendModuleData.dicCurrApply;
	}

	internal Dictionary<long, FriendPOD> GetShieldListData()
	{
		return friendModuleData.dicCurrBlack;
	}

	[AsyncStateMachine(typeof(_003CAddFriend_003Ed__29))]
	public UniTask<bool> AddFriend(List<long> pids)
	{
		_003CAddFriend_003Ed__29 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.pids = pids;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
