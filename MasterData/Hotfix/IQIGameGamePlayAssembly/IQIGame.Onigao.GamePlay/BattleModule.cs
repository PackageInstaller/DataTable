using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleModule : Singleton<BattleModule>, CNetBattle, INetClientModule
{
	public static CNetBattle NetCore => Singleton<BattleModule>.Instance;

	private BattleModule()
	{
	}

	void CNetBattle.SC_localNotifyCreateBattle(ISession session, LogicPlayerPOD playerPOD, CreateBattlePOD battlePOD)
	{
		CreateLocalBattle(playerPOD, battlePOD);
	}

	public void CreateLocalBattle(LogicPlayerPOD playerPod, CreateBattlePOD battlePod)
	{
		LogicHelper.OnPlayerEnterBattle = (long pid, long battleId) =>
		{
			NetCore.CS_localNotifyBattleStart(battleId);
		};
		LogicHelper.OnPlayerLeaveBattle = (long pid, long battleId) =>
		{
			NetCore.CS_localNotifyBattleExit(battleId);
		};
		LogicHelper.OnBattleEnd = OnBattleEnd;
		Singleton<CBattleLogicModule>.Instance.InitLocalBattle(battlePod, playerPod);
	}

	private void OnBattleEnd(BattleEndData battleEndData)
	{
		if (battleEndData.battleType != BattleType.Level)
		{
			NetCore.CS_localNotifyBattleEnd(battleEndData.battleID, battleEndData.GeneratePOD() as BattleEndPOD, battleEndData.GenStatisticPOD(0L));
		}
	}

	void CNetBattle.SC_localNotifyShutdownBattle(ISession session, long battleId)
	{
		Singleton<CBattleLogicModule>.Instance.ShutdownLocalBattle();
	}

	ISession CNetBattle.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}

	void CNetBattle.SC_notifyBattleSettlement(ISession session, BattleSettlementPOD battleSettlementPOD)
	{
		switch (battleSettlementPOD.battleType)
		{
		case BattleType.Test:
		{
			LogGame.LogWarning($"SC_notifyBattleSettlement pod = {battleSettlementPOD}");
			BattleSettlementData settlementData2 = BattleSettlementData.Parse(battleSettlementPOD);
			ManagerCenter.UI.ShowWindow<UIBattleSettlement>(UD_BattleSettlement.Create(settlementData2));
			break;
		}
		case BattleType.Level:
			LogGame.LogError($"Not Support battleSettlement battleType = {battleSettlementPOD.battleType}");
			break;
		case BattleType.MainCity:
		{
			BattleSettlementData settlementData = BattleSettlementData.Parse(battleSettlementPOD);
			ManagerCenter.UI.ShowWindow<UIBattleSettlement>(UD_BattleSettlement.Create(settlementData));
			break;
		}
		case BattleType.Challenge:
			Singleton<ChallengeModule>.Instance.OnChallengeBattleEnd(battleSettlementPOD);
			break;
		case BattleType.Tower:
			Singleton<TowerModule>.Instance.OnTowerBattleEnd(battleSettlementPOD);
			break;
		case BattleType.PetEggChallenge:
			Singleton<PetEggChallengeModule>.Instance.OnPetEggChallengeBattleEnd(battleSettlementPOD);
			break;
		case BattleType.WorldBoss:
			Singleton<OpEventWorldBossModule>.Instance.OnWorldBossBattleEnd(battleSettlementPOD);
			break;
		default:
			LogGame.LogError($"Not Support battleSettlement battleType = {battleSettlementPOD.battleType}");
			break;
		}
	}
}
