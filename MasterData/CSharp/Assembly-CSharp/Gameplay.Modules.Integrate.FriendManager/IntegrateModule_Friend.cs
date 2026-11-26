using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Gameplay.Modules.Integrate.FriendManager;

public class IntegrateModule_Friend : BaseIntegrateModule
{
	private class PlayerRequestInfo
	{
		public HashSet<uint> playerIds = new HashSet<uint>();

		public uint[] types;

		public List<QueryDungeonUnlock> dungeonQueryLists;
	}

	private Dictionary<EReqPlayerBaseInfoSource, KeyValuePair<string, uint[]>> enumDict = new Dictionary<EReqPlayerBaseInfoSource, KeyValuePair<string, uint[]>>
	{
		{
			EReqPlayerBaseInfoSource.MultiTeamHubPlayerHead,
			new KeyValuePair<string, uint[]>("multiTeamHubPlayerHead", new uint[4] { 1u, 6u, 15u, 11u })
		},
		{
			EReqPlayerBaseInfoSource.NestTeamPlayerAvatar,
			new KeyValuePair<string, uint[]>("nestTeamPlayerAvatar", new uint[2] { 6u, 16u })
		},
		{
			EReqPlayerBaseInfoSource.KiboArenaPvpName,
			new KeyValuePair<string, uint[]>("kiboArenaPvpName", new uint[1] { 1u })
		},
		{
			EReqPlayerBaseInfoSource.MultipleTeamInvitePlayerInfo,
			new KeyValuePair<string, uint[]>("multipleTeamInvitePlayerInfo", new uint[1])
		},
		{
			EReqPlayerBaseInfoSource.RankListPlayerInfo,
			new KeyValuePair<string, uint[]>("rankListPlayerInfo", new uint[4] { 1u, 11u, 15u, 13u })
		},
		{
			EReqPlayerBaseInfoSource.PlayerAvatar,
			new KeyValuePair<string, uint[]>("playerAvatar", new uint[2] { 6u, 16u })
		}
	};

	private const int maxPlayerNumForSingleReq = 50;

	private Dictionary<string, PlayerRequestInfo> m_RequestDict = new Dictionary<string, PlayerRequestInfo>();

	private Dictionary<string, int> m_TimerDict = new Dictionary<string, int>();

	private const float REQUEST_DELAY = 0.1f;

	protected override string MODULE_NAME => "Friend";

	public string GetReqKeyByEType(EReqPlayerBaseInfoSource type)
	{
		if (enumDict.TryGetValue(type, out var value))
		{
			string key = value.Key;
			_ = value.Value;
			return key;
		}
		MJLog.LogError("enumDict not contains type{0} 请先在字典中添加", type);
		return string.Empty;
	}

	public void ReqPlayerInfoByType(uint playerId, EReqPlayerBaseInfoSource type)
	{
		if (enumDict.TryGetValue(type, out var value))
		{
			string key = value.Key;
			uint[] value2 = value.Value;
			ReqPlayerInfo(playerId, value2, key);
		}
		else
		{
			MJLog.LogError("enumDict not contains type{0} 请先在字典中添加", type);
		}
	}

	public void ReqPlayersInfoByType(List<uint> playerIds, EReqPlayerBaseInfoSource type)
	{
		if (enumDict.TryGetValue(type, out var value))
		{
			string key = value.Key;
			uint[] value2 = value.Value;
			ReqPlayersInfo(playerIds, value2, key);
		}
		else
		{
			MJLog.LogError("enumDict not contains type{0} 请先在字典中添加", type);
		}
	}

	public void ReqPlayersInfo(List<uint> playerIds, uint[] types, string reqKey)
	{
		if (!m_RequestDict.TryGetValue(reqKey, out var value))
		{
			value = new PlayerRequestInfo();
			m_RequestDict.set_Item(reqKey, value);
		}
		foreach (uint playerId in playerIds)
		{
			value.playerIds.Add(playerId);
		}
		value.types = types;
		if (!m_TimerDict.ContainsKey(reqKey))
		{
			int value2 = TimerMgr.instance.Once((float d) =>
			{
				OnTimerCallback(reqKey, d);
			}, 0.1f, "FriendModule_RequestPlayerInfo_" + reqKey);
			m_TimerDict.set_Item(reqKey, value2);
		}
	}

	public void ReqPlayerInfo(uint playerId, uint[] types, string reqKey)
	{
		if (!m_RequestDict.TryGetValue(reqKey, out var value))
		{
			value = new PlayerRequestInfo();
			m_RequestDict.set_Item(reqKey, value);
		}
		value.playerIds.Add(playerId);
		value.types = types;
		if (!m_TimerDict.ContainsKey(reqKey))
		{
			int value2 = TimerMgr.instance.Once((float d) =>
			{
				OnTimerCallback(reqKey, d);
			}, 0.1f, "FriendModule_RequestPlayerInfo_" + reqKey);
			m_TimerDict.set_Item(reqKey, value2);
		}
	}

	public void ReqDungeonInvitePlayerInfo(List<uint> playerIds, EReqPlayerBaseInfoSource type, CampaignType dungeonType, int systemId)
	{
		if (enumDict.TryGetValue(type, out var value))
		{
			string reqKey = value.Key;
			uint[] value2 = value.Value;
			if (!m_RequestDict.TryGetValue(reqKey, out var value3))
			{
				value3 = new PlayerRequestInfo();
				m_RequestDict.set_Item(reqKey, value3);
			}
			foreach (uint playerId in playerIds)
			{
				value3.playerIds.Add(playerId);
			}
			value3.types = value2;
			QueryDungeonUnlock queryDungeonUnlock = new QueryDungeonUnlock();
			queryDungeonUnlock.SetDungeonSystemId((uint)systemId);
			queryDungeonUnlock.SetCampaignType((int)dungeonType);
			value3.dungeonQueryLists = new List<QueryDungeonUnlock> { queryDungeonUnlock };
			if (!m_TimerDict.ContainsKey(reqKey))
			{
				int value4 = TimerMgr.instance.Once((float d) =>
				{
					OnTimerCallback(reqKey, d);
				}, 0.1f, "FriendModule_RequestPlayerInfo_" + reqKey);
				m_TimerDict.set_Item(reqKey, value4);
			}
		}
		else
		{
			MJLog.LogError("enumDict not contains type{0} 请先在字典中添加", type);
		}
	}

	public void ClosePlayerDetailPageIfOpen()
	{
		if (UIManager.IsPageShowed("pagePlayerDetailInfo"))
		{
			UIManager.GetPage<PageMultiSettlementNew>("PageMultiSettlement")?.SetAlpha(1f);
			UIManager.GetPage<PageMainMenu>("pageMainMenu")?.SetAlpha(1f);
			UIManager.Close("pagePlayerDetailInfo");
		}
	}

	private void OnTimerCallback(string reqKey, float deltaTime)
	{
		bool flag = false;
		if (m_RequestDict.TryGetValue(reqKey, out var value))
		{
			if (value.playerIds.Count > 0 && value.types != null)
			{
				uint[] array = null;
				if (value.playerIds.Count > 50)
				{
					flag = true;
					List<uint> list = new List<uint>();
					uint[] array2 = value.playerIds.ToArray();
					value.playerIds.Clear();
					for (int i = 0; i < array2.Length; i++)
					{
						if (i < 50)
						{
							list.Add(array2[i]);
						}
						else
						{
							value.playerIds.Add(array2[i]);
						}
					}
					array = list.ToArray();
				}
				else
				{
					array = value.playerIds.ToArray();
				}
				if (value.dungeonQueryLists == null)
				{
					StoreManager.GetStore<FriendStore>().Req_PlayersBaseInfos(value.types, array, (int errorCode, object msgData) =>
					{
						StoreManager.GetStore<FriendStore>().AddPlayerBaseInfoReqKey(reqKey);
					});
				}
				else
				{
					StoreManager.GetStore<FriendStore>().Req_PlayersDungeonInviteBaseInfos(value.types, array, value.dungeonQueryLists, (int errorCode, object msgData) =>
					{
						StoreManager.GetStore<FriendStore>().AddPlayerBaseInfoReqKey(reqKey);
					});
				}
				if (flag)
				{
					int value2 = TimerMgr.instance.Once((float d) =>
					{
						OnTimerCallback(reqKey, d);
					}, 0.1f, "FriendModule_RequestPlayerInfo_" + reqKey);
					m_TimerDict.set_Item(reqKey, value2);
				}
			}
			if (!flag)
			{
				m_RequestDict.Remove(reqKey);
			}
		}
		if (!flag)
		{
			m_TimerDict.Remove(reqKey);
		}
	}

	private void DisposeTimers()
	{
		foreach (KeyValuePair<string, int> item in m_TimerDict)
		{
			int value = item.Value;
			if (value != -1)
			{
				TimerMgr.instance.Stop(value);
			}
		}
		m_TimerDict.Clear();
	}

	protected override void OnInitialize()
	{
		DisposeTimers();
		m_RequestDict.Clear();
	}

	protected override void OnDispose()
	{
		DisposeTimers();
		m_RequestDict.Clear();
	}

	protected override void OnRegisterEvents()
	{
	}

	protected override void OnUnregisterEvents()
	{
	}
}
