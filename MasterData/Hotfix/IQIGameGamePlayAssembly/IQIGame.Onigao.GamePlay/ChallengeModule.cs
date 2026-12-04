using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class ChallengeModule : Singleton<ChallengeModule>, CNetChallenge, INetClientModule
{
	public List<int> finishedChallengeLevels = new List<int>();

	private int _settlementChallengeType;

	private bool _challengeRequestInFlight;

	private bool _hasPendingSettlementReturn;

	private bool _trialChallengeInputLockHeld;

	public static CNetChallenge NetCore => Singleton<ChallengeModule>.Instance;

	private ChallengeModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		finishedChallengeLevels.AddRange(playerPOD.finishedChallengeLevels);
		MsgDispatcher.AddListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnChallengeBattleViewStart);
	}

	public void ClearModule()
	{
		MsgDispatcher.RemoveListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnChallengeBattleViewStart);
		finishedChallengeLevels.Clear();
		ClearSettlementReturn();
	}

	public void AddFinishedChallengeLevel(int level)
	{
		if (!finishedChallengeLevels.Contains(level))
		{
			finishedChallengeLevels.Add(level);
		}
	}

	public bool HaveFinishedChallengeLevel(int level)
	{
		return finishedChallengeLevels.Contains(level);
	}

	public bool CheckChallengeLevelUnlock(int levelCid)
	{
		CfgChallengeLevel cfgChallengeLevel = TableCenter.challengeLevel.Get(levelCid);
		int level = GameDataCenter.PlayerData.level;
		bool flag = true;
		if (cfgChallengeLevel.PreLevel > 0)
		{
			flag = HaveFinishedChallengeLevel(cfgChallengeLevel.PreLevel);
		}
		return (level >= cfgChallengeLevel.Unlock) & flag;
	}

	public bool TryPrepareSettlementReturn(int challengeType)
	{
		if (challengeType <= 0)
		{
			LogGame.LogError($"挑战进入参数无效，challengeType = {challengeType}");
			return false;
		}
		if (_challengeRequestInFlight || _hasPendingSettlementReturn)
		{
			return false;
		}
		ManagerCenter.UI.LockUIInput(3);
		_trialChallengeInputLockHeld = true;
		_challengeRequestInFlight = true;
		_hasPendingSettlementReturn = true;
		_settlementChallengeType = challengeType;
		return true;
	}

	public void CompleteChallengeRequest(bool keepSettlementReturn)
	{
		_challengeRequestInFlight = false;
		if (!keepSettlementReturn)
		{
			ClearSettlementReturn();
		}
	}

	public void ClearSettlementReturn()
	{
		_challengeRequestInFlight = false;
		_hasPendingSettlementReturn = false;
		_settlementChallengeType = 0;
		if (_trialChallengeInputLockHeld)
		{
			_trialChallengeInputLockHeld = false;
			ManagerCenter.UI.UnlockUIInput(3);
		}
	}

	private void OnChallengeBattleViewStart(BattleEnterPOD battleEnterPOD)
	{
		if (battleEnterPOD != null && battleEnterPOD.battleType == BattleType.Challenge && _trialChallengeInputLockHeld)
		{
			_trialChallengeInputLockHeld = false;
			ManagerCenter.UI.UnlockUIInput(3);
		}
	}

	public async UniTask RestoreSettlementUI(UD_BattleSettlement ud)
	{
		_ = 2;
		try
		{
			await ManagerCenter.UI.ShowWindowAsync<UIBattleSettlement>(ud);
			int challengeType = _settlementChallengeType;
			if (challengeType <= 0)
			{
				LogGame.LogError($"挑战结算返回参数无效，challengeType = {challengeType}");
				return;
			}
			await ManagerCenter.UI.ShowWindowAsync<UITrial>(UD_UITrial.NewFromPool().Sync(TrialTabEnumType.Challenge, challengeType));
			await ManagerCenter.UI.ShowWindowAsync<UIChallengeLevel>(UD_UIChallengeLevel.Create(challengeType));
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			ClearSettlementReturn();
		}
	}

	public void OnChallengeBattleEnd(BattleSettlementPOD battleSettlementPOD)
	{
		if (battleSettlementPOD.playerWin)
		{
			AddFinishedChallengeLevel(battleSettlementPOD.challengeSettlementPOD.levelCid);
		}
		CfgChallengeLevel cfgChallengeLevel = TableCenter.challengeLevel.Get(battleSettlementPOD.challengeSettlementPOD.levelCid);
		int recommendedCombatPower = 0;
		if (cfgChallengeLevel != null)
		{
			_settlementChallengeType = cfgChallengeLevel.ChallengeType;
			recommendedCombatPower = TableCenter.monsterTeamGroup.Get(cfgChallengeLevel.MonsterTeamGroup).MonsterTeamPower;
		}
		RestoreSettlementUI(UD_BattleSettlement.Create(BattleSettlementData.Parse(battleSettlementPOD, recommendedCombatPower))).Forget();
	}

	ISession CNetChallenge.GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
