using System.Collections.Generic;
using CSnap.Client;

namespace Model;

public struct BattleSettleData
{
	public bool isLocalSettleData;

	public ulong guid;

	public uint roomId;

	public int battleId;

	public int mapId;

	public int battleType;

	public int modeLobbyId;

	public E_Battle_Room_Type comBatType;

	public int showPlayerNum;

	public eBattleResult battleResult;

	public long gameTotalTime;

	public long settleTime;

	public int ownerCamp;

	public List<BattleUserData> userDatas;

	public List<BattleUserData> userDatas_enemy;

	public Dictionary<int, BattleTeamData> teamDatas;

	public int addExp;

	public List<RewardData> rewardList;

	public List<RewardData> exRewardList;

	public List<BattleStageData> stageInfoList;

	public int roomType;
}
