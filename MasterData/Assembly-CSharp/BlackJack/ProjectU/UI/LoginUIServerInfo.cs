using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.UI;

public class LoginUIServerInfo
{
	public class ServerInfoList
	{
		public List<string> m_serverStateDesc { get; set; }

		public string m_serverNameDesc { get; set; }

		public List<string> m_privilegeUserList { get; set; }

		public List<string> m_gmUserList { get; set; }

		public List<AreaInfo> m_areaList { get; set; }

		public bool m_serverOpen { get; set; }

		public string m_serverOpenMsg1 { get; set; }

		public string m_serverOpenMsg2 { get; set; }
	}

	public class AreaInfo
	{
		public int m_areaId { get; set; }

		public string m_areaName { get; set; }

		public string m_roleListServerUrl { get; set; }

		public string m_loginQueueServerUrl { get; set; }

		public string m_dynamicServerFetchUrl { get; set; }

		public List<ServerInfo> m_serverInfoList { get; set; }
	}

	public class ServerInfo
	{
		public enum State
		{
			Normal = 1,
			Maintain,
			Hot,
			Crowded
		}

		public string m_serverId { get; set; }

		public int m_serverState { get; set; }

		public int m_recommendWeight { get; set; }

		public string m_serverName { get; set; }

		public string m_serverDomain { get; set; }

		public string m_dispatchServerIp { get; set; }

		public string m_dispatchServerPort { get; set; }

		public bool m_isNewServer { get; set; }

		public int m_channelId { get; set; }

		public int m_bornChannelId { get; set; }

		public int m_realmId { get; set; }

		public bool m_isverify { get; set; }

		public string m_openDateTime { get; set; }

		public bool m_isForbidCreateNewCharacter { get; set; }

		public bool m_needLoginQueue { get; set; }

		public string m_dynamicServerName { get; set; }

		public State GetState()
		{
			return (State)m_serverState;
		}

		public int GetPort()
		{
			return int.Parse(m_dispatchServerPort);
		}

		public int GetServerId()
		{
			return int.Parse(m_serverId);
		}

		public bool IsDynamicServer()
		{
			return !string.IsNullOrEmpty(m_dynamicServerName);
		}
	}

	public class RoleListAck
	{
		public string status { get; set; }

		public List<ExistCharInfo> roleList { get; set; }
	}

	public class ExistCharInfo
	{
		public string UserId { get; set; }

		public int ServerId { get; set; }

		public int PlayerLevel { get; set; }

		public long HeadIcon { get; set; }

		public string Name { get; set; }

		public int LastLoginHours { get; set; }

		public int BanMinutes { get; set; }

		public string BanReason { get; set; }
	}

	public class DynamicServerInfo
	{
		public class Data
		{
			public string ip;

			public int dispatchPort;
		}

		public int result;

		public string message;

		public Data data;
	}

	public ServerInfoList mServerList = new ServerInfoList();

	private bool mbServerListInit;

	public Dictionary<int, List<ExistCharInfo>> mExistCharaMap = new Dictionary<int, List<ExistCharInfo>>();

	public void ParseServerList(string _1)
	{
		try
		{
			mServerList = JsonConvert.DeserializeObject<ServerInfoList>(_1);
			mbServerListInit = true;
		}
		catch (Exception ex)
		{
			Debug.LogError($"serverListText: Json parse error: {ex.Message}");
			mbServerListInit = false;
		}
	}

	public void ParseRoleList(int _1, string _1)
	{
		try
		{
			RoleListAck roleListAck = JsonConvert.DeserializeObject<RoleListAck>(_1);
			if (roleListAck.status.Equals("ok"))
			{
				if (!mExistCharaMap.ContainsKey(_1))
				{
					mExistCharaMap.Add(_1, roleListAck.roleList);
				}
				else
				{
					mExistCharaMap.set_Item(_1, roleListAck.roleList);
				}
			}
			else
			{
				Debug.LogError($"roleListText: ack error code: {roleListAck.status}");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError($"roleListText: Json parse error: {ex.Message}");
		}
	}

	public List<string> GetGmUserList()
	{
		if (mbServerListInit)
		{
			return mServerList.m_gmUserList;
		}
		Debug.LogError("Init Error");
		return null;
	}

	public List<string> GetPrivilegeUserList()
	{
		if (mbServerListInit)
		{
			return mServerList.m_privilegeUserList;
		}
		Debug.LogError("Init Error");
		return null;
	}

	public List<string> GetServerState()
	{
		if (mbServerListInit)
		{
			return mServerList.m_serverStateDesc;
		}
		Debug.LogError("Init Error");
		return null;
	}

	public bool IsAllMaintain()
	{
		List<AreaInfo> areaInfoList = GetAreaInfoList();
		if (areaInfoList == null || areaInfoList.Count == 0)
		{
			return true;
		}
		foreach (AreaInfo item in areaInfoList)
		{
			foreach (ServerInfo serverInfo in item.m_serverInfoList)
			{
				if (serverInfo.m_serverState != 2)
				{
					return false;
				}
			}
		}
		return true;
	}

	public List<AreaInfo> GetAreaInfoList()
	{
		if (mbServerListInit)
		{
			return mServerList.m_areaList;
		}
		Debug.LogError("Init Error");
		return null;
	}

	public AreaInfo GetAreaInfo(int _1)
	{
		List<AreaInfo> areaInfoList = GetAreaInfoList();
		if (areaInfoList != null)
		{
			foreach (AreaInfo item in areaInfoList)
			{
				if (item.m_areaId == _1)
				{
					return item;
				}
			}
		}
		Debug.LogError("GetAreaInfo AreaId: GetAreaInfoList is NULL!!");
		return null;
	}

	public AreaInfo GetAreaInfo(ServerInfo _1)
	{
		if (_1 == null)
		{
			Debug.LogError("GetAreaInfo: Server Info is NULL!!");
			return null;
		}
		List<AreaInfo> areaInfoList = GetAreaInfoList();
		if (areaInfoList != null)
		{
			foreach (AreaInfo item in areaInfoList)
			{
				foreach (ServerInfo serverInfo in item.m_serverInfoList)
				{
					if (serverInfo.m_serverId == _1.m_serverId)
					{
						return item;
					}
				}
			}
		}
		Debug.LogError("GetAreaInfo ServerInfo: GetAreaInfoList is NULL!!");
		return null;
	}

	public List<ServerInfo> GetServerInfoList(int _1)
	{
		return GetAreaInfo(_1)?.m_serverInfoList;
	}

	public ServerInfo GetServerInfo(int _1, string _1)
	{
		List<ServerInfo> serverInfoList = GetServerInfoList(_1);
		if (serverInfoList != null)
		{
			foreach (ServerInfo item in serverInfoList)
			{
				if (item.m_serverId == _1)
				{
					return item;
				}
			}
		}
		return null;
	}

	public ServerInfo GetServerInfo(int _1)
	{
		List<AreaInfo> areaInfoList = GetAreaInfoList();
		if (areaInfoList != null)
		{
			foreach (AreaInfo item in areaInfoList)
			{
				foreach (ServerInfo serverInfo in item.m_serverInfoList)
				{
					if (serverInfo.GetServerId() == _1)
					{
						return serverInfo;
					}
				}
			}
		}
		return null;
	}

	public int GetRecommandAreaIndex()
	{
		List<AreaInfo> areaInfoList = GetAreaInfoList();
		if (areaInfoList != null && areaInfoList.Count > 0)
		{
			return GetAreaInfoList().Count - 1;
		}
		return 0;
	}

	public List<ServerInfo> GetRecommandServerList()
	{
		List<AreaInfo> areaInfoList = GetAreaInfoList();
		List<ServerInfo> list = new List<ServerInfo>();
		if (areaInfoList == null)
		{
			return list;
		}
		foreach (AreaInfo item in areaInfoList)
		{
			list.AddRange(item.m_serverInfoList);
		}
		return list;
	}

	public bool GetServerOpen()
	{
		if (mbServerListInit)
		{
			return mServerList.m_serverOpen;
		}
		Debug.LogError("Init Error");
		return true;
	}

	public string GetServerOpenMsg1()
	{
		if (mbServerListInit)
		{
			return mServerList.m_serverOpenMsg1;
		}
		Debug.LogError("Init Error");
		return "";
	}

	public string GetServerOpenMsg2()
	{
		if (mbServerListInit)
		{
			return mServerList.m_serverOpenMsg2;
		}
		Debug.LogError("Init Error");
		return "";
	}
}
