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

public class TowerModule : Singleton<TowerModule>, CNetTower, INetClientModule
{
	private int _settlementTowerFloorCid;

	private bool _towerRequestInFlight;

	private bool _hasPendingSettlementReturn;

	private bool _towerInputLockHeld;

	private TowerModuleData _towerModuleData => GameDataCenter.PlayerData?.tower;

	public static CNetTower NetCore => Singleton<TowerModule>.Instance;

	private TowerModule()
	{
	}

	public void InitModule(PlayerPOD playerPOD)
	{
		GameDataCenter.PlayerData.tower = TowerModuleData.Create(playerPOD.towerFloor);
		MsgDispatcher.AddListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnTowerBattleViewStart);
	}

	public bool TryGetOpenTowers(List<CfgTower> openTowers)
	{
		openTowers.Clear();
		if (_towerModuleData.towerLayers.Count == 0)
		{
			return false;
		}
		foreach (int key in _towerModuleData.towerLayers.Keys)
		{
			openTowers.Add(TableCenter.tower.Get(key));
		}
		return true;
	}

	public int GetCurrentFloorArea(int tower)
	{
		int num = 1;
		if (_towerModuleData.towerFloor.TryGetValue(tower, out var value))
		{
			num = value;
			if (_towerModuleData.openedTowerFloorMax.TryGetValue(tower, out var value2) && value < value2)
			{
				num++;
			}
		}
		if (TryGetTowerLayerDataByFloor(tower, num, out var towerData))
		{
			return towerData.GetCfgData().Area;
		}
		return 1;
	}

	public int GetMaxFloorArea(int tower)
	{
		int currentFloorArea = GetCurrentFloorArea(tower);
		if (_towerModuleData.towerFloor.TryGetValue(tower, out var value) && TryGetTowerLayerDataByFloor(tower, value + 1, out var towerData) && towerData.GetCfgData().Area > currentFloorArea)
		{
			return towerData.GetCfgData().Area;
		}
		return currentFloorArea;
	}

	public void GetTowerDatasByArea(int tower, int area, List<TowerLayerData> towerDatas)
	{
		towerDatas.Clear();
		List<TowerLayerData> list = ListPool<TowerLayerData>.Get();
		if (_towerModuleData.towerLayers.TryGetValue(tower, out var value))
		{
			foreach (TowerLayerData item in value)
			{
				if (item.GetCfgData().Area == area)
				{
					list.Add(item);
				}
			}
		}
		if (list.Count > 0)
		{
			list.Sort((TowerLayerData a, TowerLayerData b) => a.GetCfgData().Floor.CompareTo(b.GetCfgData().Floor));
			towerDatas.AddRange(list);
		}
		ListPool<TowerLayerData>.Put(list);
	}

	private bool TryGetTowerLayerDataByFloor(int tower, int floor, out TowerLayerData towerData)
	{
		towerData = null;
		if (_towerModuleData.towerLayers.TryGetValue(tower, out var value))
		{
			foreach (TowerLayerData item in value)
			{
				if (item.GetCfgData().Floor == floor)
				{
					towerData = item;
					return true;
				}
			}
		}
		return false;
	}

	public int GetChallengeMaxLayer(int tower)
	{
		if (_towerModuleData.towerFloor.TryGetValue(tower, out var value))
		{
			int floor = value + 1;
			if (TryGetTowerLayerDataByFloor(tower, floor, out var towerData))
			{
				return towerData.GetCfgData().Floor;
			}
			return value;
		}
		return 1;
	}

	public bool IsPass(int tower, int floor)
	{
		if (_towerModuleData.towerFloor.TryGetValue(tower, out var value))
		{
			return value >= floor;
		}
		return false;
	}

	public bool TryPrepareSettlementReturn(int towerFloorCid)
	{
		if (towerFloorCid <= 0)
		{
			LogGame.LogError($"爬塔进入参数无效，towerFloorCid = {towerFloorCid}");
			return false;
		}
		if (_towerRequestInFlight || _hasPendingSettlementReturn)
		{
			return false;
		}
		ManagerCenter.UI.LockUIInput(4);
		_towerInputLockHeld = true;
		_towerRequestInFlight = true;
		_hasPendingSettlementReturn = true;
		_settlementTowerFloorCid = towerFloorCid;
		return true;
	}

	public void CompleteChallengeRequest(bool keepSettlementReturn)
	{
		_towerRequestInFlight = false;
		if (!keepSettlementReturn)
		{
			ClearSettlementReturn();
		}
	}

	public void ClearSettlementReturn()
	{
		_towerRequestInFlight = false;
		_hasPendingSettlementReturn = false;
		_settlementTowerFloorCid = 0;
		if (_towerInputLockHeld)
		{
			_towerInputLockHeld = false;
			ManagerCenter.UI.UnlockUIInput(4);
		}
	}

	private void OnTowerBattleViewStart(BattleEnterPOD battleEnterPOD)
	{
		if (battleEnterPOD != null && battleEnterPOD.battleType == BattleType.Tower && _towerInputLockHeld)
		{
			_towerInputLockHeld = false;
			ManagerCenter.UI.UnlockUIInput(4);
		}
	}

	public async UniTask RestoreSettlementUIAsync(UD_BattleSettlement settlementData)
	{
		_ = 2;
		try
		{
			await ManagerCenter.UI.ShowWindowAsync<UIBattleSettlement>(settlementData);
			int settlementTowerFloorCid = _settlementTowerFloorCid;
			if (settlementTowerFloorCid <= 0)
			{
				LogGame.LogError($"爬塔结算返回参数无效，towerFloorCid = {settlementTowerFloorCid}");
				return;
			}
			CfgTowerFloor cfgFloor = TableCenter.towerFloor.Get(settlementTowerFloorCid);
			await ManagerCenter.UI.ShowWindowAsync<UITrial>(UD_UITrial.NewFromPool().Sync(TrialTabEnumType.Tower, 0, settlementTowerFloorCid));
			await ManagerCenter.UI.ShowWindowAsync<UITower>(UD_UITower.NewFromPool().Sync(cfgFloor.Tower));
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

	public void OnTowerBattleEnd(BattleSettlementPOD battleSettlementPOD)
	{
		_settlementTowerFloorCid = battleSettlementPOD.BattleTowerSettlementPOD.towerFloorCid;
		if (battleSettlementPOD.resultType == BattleResultType.Success)
		{
			UpdateTowerData(_settlementTowerFloorCid);
		}
		int recommendedCombatPower = 0;
		if (_settlementTowerFloorCid > 0)
		{
			CfgTowerFloor cfgTowerFloor = TableCenter.towerFloor.Get(_settlementTowerFloorCid);
			if (cfgTowerFloor != null)
			{
				CfgMonsterTeamGroup cfgMonsterTeamGroup = TableCenter.monsterTeamGroup.Get(cfgTowerFloor.MonsterTeamGroup);
				if (cfgMonsterTeamGroup != null)
				{
					recommendedCombatPower = cfgMonsterTeamGroup.MonsterTeamPower;
				}
			}
		}
		RestoreSettlementUIAsync(UD_BattleSettlement.Create(BattleSettlementData.Parse(battleSettlementPOD, recommendedCombatPower))).Forget();
	}

	private void UpdateTowerData(int floorID)
	{
		CfgTowerFloor cfgTowerFloor = TableCenter.towerFloor.Get(floorID);
		if (_towerModuleData.towerFloor.TryGetValue(cfgTowerFloor.Tower, out var value))
		{
			if (value < cfgTowerFloor.Floor)
			{
				_towerModuleData.towerFloor.set_Item(cfgTowerFloor.Tower, cfgTowerFloor.Floor);
			}
		}
		else
		{
			_towerModuleData.towerFloor.Add(cfgTowerFloor.Tower, cfgTowerFloor.Floor);
		}
	}

	public void ClearModule()
	{
		MsgDispatcher.RemoveListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnTowerBattleViewStart);
		_towerModuleData.Clear();
		ClearSettlementReturn();
	}

	public ISession GetSession()
	{
		return Singleton<GameServerModule>.Instance.CurrSession;
	}
}
