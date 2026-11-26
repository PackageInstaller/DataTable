using System;
using System.Collections.Generic;
using System.Text;
using Azur.Core.Collection;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;
using Tea.Utils;

namespace Azur.Gameplay.PlayerModule;

public class FriendStore : BaseStore
{
	private HashSet<string> playerBaseInfoReqKeySet = new HashSet<string>();

	private const int maxCachePlayerInfoNum = 60;

	private bool bPlayerInfoUseLRU = true;

	private Dictionary<uint, PlayerInfoData> playerInfoDataDict = new Dictionary<uint, PlayerInfoData>();

	private SharedList<uint> LRUPlayerInfoQueue = new SharedList<uint>(new SharedListPool<uint>(65));

	private Dictionary<uint, int> playerId2LRUKey = new Dictionary<uint, int>();

	public Dictionary<long, AvatarData> allAvatarData = new Dictionary<long, AvatarData>();

	public Dictionary<uint, FriendId> friendInfoDict = new Dictionary<uint, FriendId>();

	public Dictionary<uint, OtherId> blackInfoDict = new Dictionary<uint, OtherId>();

	public void AddPlayerBaseInfoReqKey(string reqKey)
	{
		playerBaseInfoReqKeySet.Add(reqKey);
	}

	public void Req_PlayersBaseInfos(uint[] infoTypes, uint[] playerIds, OnNetMsgCallback callback = null)
	{
		PlayerQueryReq playerQueryReq = ProtoFactory.Get<PlayerQueryReq>();
		playerQueryReq.types = infoTypes;
		playerQueryReq.playerIds = playerIds;
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerInfo, playerQueryReq, callback, isMask: false);
	}

	public void Req_PlayersDungeonInviteBaseInfos(uint[] infoTypes, uint[] playerIds, List<QueryDungeonUnlock> dungeonQueryLists = null, OnNetMsgCallback callback = null)
	{
		PlayerQueryReq playerQueryReq = ProtoFactory.Get<PlayerQueryReq>();
		playerQueryReq.types = infoTypes;
		playerQueryReq.playerIds = playerIds;
		playerQueryReq.dungeonQueryLists.AddRange(dungeonQueryLists);
		NetManager.SendMessage(CSProtoIDType.CSProtoPlayerInfo, playerQueryReq, callback, isMask: false);
	}

	public void Req_OperationPlayer(EFriendOpType opType, EFriendOp op, int playerId, Action<int> callback)
	{
		CSOpFriend cSOpFriend = ProtoFactory.Get<CSOpFriend>();
		cSOpFriend.optype = (uint)opType;
		cSOpFriend.op = (uint)op;
		cSOpFriend.id = (uint)playerId;
		NetManager.SendMessage(CSProtoIDType.CSProtoOpFriend, cSOpFriend, (int errocode, object obj) =>
		{
			callback?.Invoke(errocode);
		}, isMask: false);
	}

	public void Req_ModifyFriendMark(uint playerId, string remark, Action<int> callback = null)
	{
		CSChangeFriendRemark cSChangeFriendRemark = ProtoFactory.Get<CSChangeFriendRemark>();
		cSChangeFriendRemark.id = playerId;
		cSChangeFriendRemark.remark = Encoding.UTF8.GetBytes(remark);
		NetManager.SendMessage(CSProtoIDType.CSProtoChangeFriendRemark, cSChangeFriendRemark, (int errocode, object obj) =>
		{
			callback?.Invoke(errocode);
		}, isMask: false);
	}

	public void Req_RecommandFriend(Action<int> callback = null)
	{
		CSFriendRecommend data = ProtoFactory.Get<CSFriendRecommend>();
		NetManager.SendMessage(CSProtoIDType.CSProtoFriendRecommend, data, (int errocode, object obj) =>
		{
			callback?.Invoke(errocode);
		}, isMask: false);
	}

	public void Sync_PlayerBaseInfos(PlayerBasicInfos o)
	{
		foreach (PlayerBasicInfo playerInfo in o.playerInfos)
		{
			if (playerInfo.id == AzurWorld.playerMgr.myPlayerId)
			{
				AzurWorld.playerMgr.myPlayerData.baseInfoData.Populate(playerInfo);
				AzurWorld.playerMgr.myPlayerData.SyncPlayerWardrobeInfo(playerInfo);
				AzurWorld.playerMgr.Dispatch(EPlayerEvent.ERefreshPlayerBaseDataEvent);
			}
			else
			{
				uint id = playerInfo.id;
				if (!playerInfoDataDict.TryGetValue(id, out var value))
				{
					value = new PlayerInfoData();
					playerInfoDataDict.set_Item(id, value);
					if (bPlayerInfoUseLRU)
					{
						if (playerInfoDataDict.Count > 60)
						{
							uint key = LRUPlayerInfoQueue.Dequeue();
							playerInfoDataDict.Remove(key);
							playerId2LRUKey.Remove(key);
						}
						LRUPlayerInfoQueue.Add(id, out var key2);
						playerId2LRUKey.Add(id, key2);
					}
				}
				else if (bPlayerInfoUseLRU)
				{
					int key3 = playerId2LRUKey.Get(id, 0);
					LRUPlayerInfoQueue.UnsafeRemoveByKey(key3);
					LRUPlayerInfoQueue.Add(playerInfo.id);
				}
				value.Populate(playerInfo);
			}
			if (playerInfo.wardrobe != null)
			{
				PlayerWardrobeData playerWardrobeData = new PlayerWardrobeData();
				playerWardrobeData.Populate(playerInfo.wardrobe);
				playerWardrobeData.PopulateDecorate(playerInfo.clothesInfo);
				AvatarData avatarData = new AvatarData();
				avatarData.Refresh(playerWardrobeData);
				allAvatarData.set_Item((long)playerInfo.id, avatarData.Freeze());
			}
		}
		if (playerBaseInfoReqKeySet.Count <= 0)
		{
			return;
		}
		VarList args = VarList.Get();
		foreach (string item in playerBaseInfoReqKeySet)
		{
			args.AddString(item);
		}
		playerBaseInfoReqKeySet.Clear();
		LuaShitManager.L_FriendStore.DoAction<Action>("CSharpSetSyncPlayerBaseInfoList", () =>
		{
			EventAdapter<EFriendStoreEvent>.instance.Dispatch(EFriendStoreEvent.SyncReqPlayerBaseInfos, args);
		});
	}

	public void Sync_FriendInfos(SCFriendIdList o)
	{
		if (o == null)
		{
			return;
		}
		friendInfoDict.Clear();
		List<FriendId> friends = o.info.friends;
		if (friends != null)
		{
			foreach (FriendId item in friends)
			{
				friendInfoDict.set_Item(item.id, item);
			}
		}
		blackInfoDict.Clear();
		List<OtherId> bans = o.info.bans;
		if (bans != null)
		{
			foreach (OtherId item2 in bans)
			{
				blackInfoDict.set_Item(item2.id, item2);
			}
		}
		EventAdapter<EFriendStoreEvent>.instance.Dispatch(EFriendStoreEvent.RefreshFriendIDList);
	}

	public void Sync_FriendMarkChange(CSChangeFriendRemarkRsp o)
	{
		if (o != null)
		{
			if (!friendInfoDict.TryGetValue(o.id, out var value))
			{
				value = ProtoFactory.Get<FriendId>();
				value.id = o.id;
				friendInfoDict.set_Item(o.id, value);
			}
			value.remark = o.remark;
			EventAdapter<EFriendStoreEvent>.instance.Dispatch(EFriendStoreEvent.RefreshFriendIDList);
		}
	}

	public void Sync_FriendIncChange(SCFriendIncChange o)
	{
		if (o == null)
		{
			return;
		}
		foreach (FriendChangeOne datalist in o.datalists)
		{
			uint type = datalist.type;
			FriendId friendItem = datalist.friendItem;
			if ((type & 1) == 1)
			{
				friendInfoDict.set_Item(friendItem.id, friendItem);
			}
			if ((type & 2) == 2)
			{
				OtherId otherId = new OtherId();
				otherId.id = friendItem.id;
				otherId.time = friendItem.time;
				blackInfoDict.set_Item(friendItem.id, otherId);
			}
			_ = type & 4;
			_ = 4;
			if ((type & 8) == 8)
			{
				friendInfoDict.Remove(friendItem.id);
			}
			if ((type & 0x10) == 16)
			{
				blackInfoDict.Remove(friendItem.id);
			}
			_ = type & 0x20;
			_ = 32;
			_ = type & 0x40;
			_ = 64;
		}
		EventAdapter<EFriendStoreEvent>.instance.Dispatch(EFriendStoreEvent.RefreshFriendIDList);
	}

	public void Sync_FriendShield(SCFriendShield o)
	{
		if (o != null)
		{
			uint friendId = o.friendId;
			if (friendInfoDict.TryGetValue(friendId, out var value))
			{
				value.isShield = o.bShield;
			}
		}
	}

	public PlayerInfoData GetPlayerBaseInfo(int playerId)
	{
		if (playerId == AzurWorld.playerMgr.myPlayerId)
		{
			return AzurWorld.playerMgr.myPlayerData.baseInfoData;
		}
		if (playerInfoDataDict.TryGetValue((uint)playerId, out var value))
		{
			if (bPlayerInfoUseLRU)
			{
				int key = playerId2LRUKey.Get(value.id, 0);
				LRUPlayerInfoQueue.UnsafeRemoveByKey(key);
				LRUPlayerInfoQueue.Add(value.id);
			}
			return value;
		}
		return null;
	}

	public Dictionary<uint, PlayerInfoData> GetPlayerInfoDataDict()
	{
		return playerInfoDataDict;
	}

	public bool CheckHasPlayerBaseInfo(int playerId)
	{
		return GetPlayerBaseInfo(playerId) != null;
	}

	public AvatarData GetAvatarData(long id)
	{
		if (allAvatarData.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public bool GetIsFriend(int playerId)
	{
		return friendInfoDict.ContainsKey((uint)playerId);
	}

	public Dictionary<uint, FriendId> GetFriendInfoDict()
	{
		return friendInfoDict;
	}

	public Dictionary<uint, OtherId> GetBlackInfoDict()
	{
		return blackInfoDict;
	}

	public string GetFriendMarkName(int playerId)
	{
		if (friendInfoDict.TryGetValue((uint)playerId, out var value))
		{
			return Encoding.UTF8.GetString(value.remark);
		}
		return string.Empty;
	}

	public override void Initialize()
	{
		playerBaseInfoReqKeySet.Clear();
		playerInfoDataDict.Clear();
		LRUPlayerInfoQueue.Clear();
		playerId2LRUKey.Clear();
		allAvatarData.Clear();
		friendInfoDict.Clear();
		blackInfoDict.Clear();
	}

	public override void Clear()
	{
		playerBaseInfoReqKeySet.Clear();
		playerInfoDataDict.Clear();
		LRUPlayerInfoQueue.Clear();
		playerId2LRUKey.Clear();
		allAvatarData.Clear();
		friendInfoDict.Clear();
		blackInfoDict.Clear();
	}
}
