using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Azur.Gameplay.PlayerModule;

public class PlayerDataCenter
{
	public MyPlayerData myPlayerData = new MyPlayerData();

	public Dictionary<uint, AzurPlayerData> allPlayerDatas = new Dictionary<uint, AzurPlayerData>();

	public HashSet<uint> presentPlayerIds = new HashSet<uint>(10);

	public uint myPlayerId => myPlayerData.playerId;

	public ulong myDisplayPlayerId => myPlayerData.displayPlayerId;

	internal OtherPlayerData GetOtherPlayerData(uint playerId, bool needCreate = false)
	{
		if (allPlayerDatas.TryGetValue(playerId, out var value))
		{
			return value as OtherPlayerData;
		}
		if (needCreate)
		{
			value = new OtherPlayerData(playerId);
			allPlayerDatas.Add(playerId, value);
			return value as OtherPlayerData;
		}
		return null;
	}

	public AzurPlayerData GetPlayerData(uint playerId)
	{
		if (allPlayerDatas.TryGetValue(playerId, out var value))
		{
			return value;
		}
		return null;
	}

	internal void OnCreate()
	{
		myPlayerData.Initialize();
	}

	internal MyPlayerData CreateMyPlayer()
	{
		bool flag = false;
		if (myPlayerId == 0 && !flag)
		{
			MJLog.LogError("playerId未正确同步", ELogModule.PlayerUnit);
		}
		myPlayerData.modeType = EPlayerModeType.MainPlayer;
		allPlayerDatas.Clear();
		allPlayerDatas.Add(myPlayerData.playerId, myPlayerData);
		return myPlayerData;
	}

	public void ClearAllOtherPlayerData()
	{
		List<uint> list = new List<uint>();
		foreach (AzurPlayerData value in allPlayerDatas.Values)
		{
			if (!value.isMainPlayer)
			{
				value.Clear();
				list.Add(value.playerId);
			}
		}
		foreach (uint item in list)
		{
			allPlayerDatas.Remove(item);
		}
		myPlayerData.heroData.RemoveAllOtherPlayerHero();
		presentPlayerIds.Clear();
	}

	internal void OnDispose()
	{
		foreach (AzurPlayerData value in allPlayerDatas.Values)
		{
			value.Clear();
		}
		allPlayerDatas.Clear();
		myPlayerData.Clear();
		presentPlayerIds.Clear();
	}
}
