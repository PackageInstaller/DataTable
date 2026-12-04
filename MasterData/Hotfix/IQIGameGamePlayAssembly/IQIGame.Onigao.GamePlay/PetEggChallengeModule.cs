using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class PetEggChallengeModule : Singleton<PetEggChallengeModule>, CNetPetEggChallenge, INetClientModule
{
	private int _settlementPetEggChallengeCid;

	private bool _petEggChallengeRequestInFlight;

	private bool _hasPendingSettlementReturn;

	private bool _petEggChallengeInputLockHeld;

	private PetEggChallengeModuleData _petEggChallengeModuleData => GameDataCenter.PlayerData?.petEggChallenge;

	public static CNetPetEggChallenge NetCore => Singleton<PetEggChallengeModule>.Instance;

	private PetEggChallengeModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.petEggChallenge = PetEggChallengeModuleData.Create(playerPOD.lastChallengePetEggTime);
		MsgDispatcher.AddListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnPetEggChallengeBattleViewStart);
	}

	public bool TryPrepareSettlementReturn(int petEggChallengeCid)
	{
		if (petEggChallengeCid <= 0)
		{
			LogGame.LogError($"宠物蛋挑战进入参数无效，petEggChallengeCid = {petEggChallengeCid}");
			return false;
		}
		if (_petEggChallengeRequestInFlight || _hasPendingSettlementReturn)
		{
			return false;
		}
		ManagerCenter.UI.LockUIInput(5);
		_petEggChallengeInputLockHeld = true;
		_petEggChallengeRequestInFlight = true;
		_hasPendingSettlementReturn = true;
		_settlementPetEggChallengeCid = petEggChallengeCid;
		return true;
	}

	public void CompleteChallengeRequest(bool keepSettlementReturn)
	{
		_petEggChallengeRequestInFlight = false;
		if (!keepSettlementReturn)
		{
			ClearSettlementReturn();
		}
	}

	public void ClearSettlementReturn()
	{
		_petEggChallengeRequestInFlight = false;
		_hasPendingSettlementReturn = false;
		_settlementPetEggChallengeCid = 0;
		if (_petEggChallengeInputLockHeld)
		{
			_petEggChallengeInputLockHeld = false;
			ManagerCenter.UI.UnlockUIInput(5);
		}
	}

	private void OnPetEggChallengeBattleViewStart(BattleEnterPOD battleEnterPOD)
	{
		if (battleEnterPOD != null && battleEnterPOD.battleType == BattleType.PetEggChallenge && _petEggChallengeInputLockHeld)
		{
			_petEggChallengeInputLockHeld = false;
			ManagerCenter.UI.UnlockUIInput(5);
		}
	}

	public async UniTask RestoreSettlementUI(UD_BattleSettlement settlementData)
	{
		_ = 2;
		try
		{
			await ManagerCenter.UI.ShowWindowAsync<UIBattleSettlement>(settlementData);
			int petEggChallengeCid = _settlementPetEggChallengeCid;
			if (petEggChallengeCid <= 0)
			{
				LogGame.LogError($"宠物蛋挑战结算返回参数无效，petEggChallengeCid = {petEggChallengeCid}");
				return;
			}
			await ManagerCenter.UI.ShowWindowAsync<UITrial>(UD_UITrial.NewFromPool().Sync(TrialTabEnumType.PetEggChallenge, 0, 0, petEggChallengeCid));
			await ManagerCenter.UI.ShowWindowAsync<UIPetEggChallengeLevel>(UD_UIPetEggChallengeLevel.Create(petEggChallengeCid));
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

	public void OnPetEggChallengeBattleEnd(BattleSettlementPOD battleSettlementPOD)
	{
		BattlePetEggChallengeSettlementPOD battlePetEggChallengeSettlementPOD = battleSettlementPOD.battlePetEggChallengeSettlementPOD;
		_petEggChallengeModuleData.lastChallengePetEggTime = battlePetEggChallengeSettlementPOD.lastChallengePetEggTime;
		CfgPetEggChallengeLevel cfgPetEggChallengeLevel = TableCenter.petEggChallengeLevel.Get(battlePetEggChallengeSettlementPOD.levelCid);
		int recommendedCombatPower = 0;
		if (cfgPetEggChallengeLevel != null)
		{
			_settlementPetEggChallengeCid = cfgPetEggChallengeLevel.ChallengeType;
			recommendedCombatPower = cfgPetEggChallengeLevel.CombatPower;
		}
		RestoreSettlementUI(UD_BattleSettlement.Create(BattleSettlementData.Parse(battleSettlementPOD, recommendedCombatPower))).Forget();
	}

	public bool TryGetPetEggChallengeData(int petEggChallengeId, out PetEggChallengeData petEggChallengeData)
	{
		petEggChallengeData = null;
		foreach (PetEggChallengeData petEggChallengeData2 in _petEggChallengeModuleData.petEggChallengeDatas)
		{
			if (petEggChallengeData2.petEggChallengeCid == petEggChallengeId)
			{
				petEggChallengeData = petEggChallengeData2;
				return true;
			}
		}
		return false;
	}

	public TimeSpan GetPetEggChallengeCD()
	{
		long serverTimeMillis = Singleton<GameServerModule>.Instance.ServerTimeMillis;
		DateTime dateTime = Singleton<GameServerModule>.Instance.GetDateTime(serverTimeMillis);
		long timeMillis = _petEggChallengeModuleData.nextChallengeTime.SecToMilliTimestamp();
		return Singleton<GameServerModule>.Instance.GetDateTime(timeMillis) - dateTime;
	}

	public void ClearModule()
	{
		MsgDispatcher.RemoveListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnPetEggChallengeBattleViewStart);
		_petEggChallengeModuleData.Clear();
		ClearSettlementReturn();
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
