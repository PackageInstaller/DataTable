using System.Collections.Generic;

public class MultiRaidModeCtrl : NormalModeCtrl
{
	private Dictionary<int, int> _allUnitAddBuffList = new Dictionary<int, int>();

	private Dictionary<int, int> _friendUnitAddBuffList = new Dictionary<int, int>();

	private Dictionary<int, int> _enemyUnitAddBuffList = new Dictionary<int, int>();

	private Dictionary<int, int> _bossUnitAddBuffList = new Dictionary<int, int>();

	private MapData _mapData;

	public MultiRaidModeCtrl()
	{
		_mapData = MapCtrl.inst.mapData;
		IReadOnlyDictionary<string, string> multiRaidAddBuff = MultiRaidSceneCtrl.GetMultiRaidAddBuff(_mapData.id);
		if (multiRaidAddBuff.Count != 0)
		{
			if (!string.IsNullOrEmpty(multiRaidAddBuff.get_Item("all_add_buff")))
			{
				string[] array = multiRaidAddBuff.get_Item("all_add_buff").Split(';');
				foreach (string text in array)
				{
					string[] array2 = text.Split('_');
					int key = int.Parse(array2[0]);
					int value = ((array2.Length <= 1) ? 1 : int.Parse(array2[1]));
					_allUnitAddBuffList.Add(key, value);
				}
			}
			if (!string.IsNullOrEmpty(multiRaidAddBuff.get_Item("player_add_buff")))
			{
				string[] array3 = multiRaidAddBuff.get_Item("player_add_buff").Split(';');
				foreach (string text2 in array3)
				{
					string[] array4 = text2.Split('_');
					int key2 = int.Parse(array4[0]);
					int value2 = ((array4.Length <= 1) ? 1 : int.Parse(array4[1]));
					_friendUnitAddBuffList.Add(key2, value2);
				}
			}
			if (!string.IsNullOrEmpty(multiRaidAddBuff.get_Item("little_enemy_add_buff")))
			{
				string[] array5 = multiRaidAddBuff.get_Item("little_enemy_add_buff").Split(';');
				foreach (string text3 in array5)
				{
					string[] array6 = text3.Split('_');
					int key3 = int.Parse(array6[0]);
					int value3 = ((array6.Length <= 1) ? 1 : int.Parse(array6[1]));
					_enemyUnitAddBuffList.Add(key3, value3);
				}
			}
			if (!string.IsNullOrEmpty(multiRaidAddBuff.get_Item("boss_add_buff")))
			{
				string[] array7 = multiRaidAddBuff.get_Item("boss_add_buff").Split(';');
				foreach (string text4 in array7)
				{
					string[] array8 = text4.Split('_');
					int key4 = int.Parse(array8[0]);
					int value4 = ((array8.Length <= 1) ? 1 : int.Parse(array8[1]));
					_bossUnitAddBuffList.Add(key4, value4);
				}
			}
		}
		BattleEventSystem.Inst.AddEventListener(0, OnRoundBegin, this);
		BattleEventSystem.Inst.AddEventListener(8, OnRoleEnter, this);
	}

	private void OnRoundBegin(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (battleRoundEvtParam.currentRound != 1)
		{
			return;
		}
		AddGlobalBuff(battleRoundEvtParam.PerformData, MapCtrl.inst.mapData.globalBuff);
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock: true);
		foreach (BaseUnitCtrl item in allAliveUnitByType)
		{
			UnitAddBuff(battleRoundEvtParam.PerformData, item);
		}
		List<BaseUnitCtrl> allAliveUnitByType2 = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.enemyUnitForces, exceptBlock: true);
		foreach (BaseUnitCtrl item2 in allAliveUnitByType2)
		{
			UnitAddBuff(battleRoundEvtParam.PerformData, item2);
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		UnitAddBuff(battleRoleEnterEvtParam.PerformData, unitCtrl);
		if (!unitCtrl.model.IsSummoned && MapCtrl.inst.mapData.globalBuff != -1)
		{
			StatusData statusData = new StatusData();
			statusData.Id = MapCtrl.inst.mapData.globalBuff;
			statusData.TargetIsSelf = false;
			RawAddBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, null, unitCtrl, statusData);
		}
	}

	private void UnitAddBuff(PerformData performData, BaseUnitCtrl baseUnit)
	{
		foreach (KeyValuePair<int, int> allUnitAddBuff in _allUnitAddBuffList)
		{
			StatusData statusData = new StatusData();
			statusData.Id = allUnitAddBuff.Key;
			statusData.Layer = allUnitAddBuff.Value;
			statusData.TargetIsSelf = false;
			RawAddBuffCommand.CreateAndExcute(performData, null, baseUnit, statusData);
		}
		if (UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, baseUnit.model.unitForce))
		{
			if (baseUnit.model.isBoss)
			{
				foreach (KeyValuePair<int, int> bossUnitAddBuff in _bossUnitAddBuffList)
				{
					StatusData statusData2 = new StatusData();
					statusData2.Id = bossUnitAddBuff.Key;
					statusData2.Layer = bossUnitAddBuff.Value;
					statusData2.TargetIsSelf = false;
					RawAddBuffCommand.CreateAndExcute(performData, null, baseUnit, statusData2);
				}
				return;
			}
			{
				foreach (KeyValuePair<int, int> enemyUnitAddBuff in _enemyUnitAddBuffList)
				{
					StatusData statusData3 = new StatusData();
					statusData3.Id = enemyUnitAddBuff.Key;
					statusData3.Layer = enemyUnitAddBuff.Value;
					statusData3.TargetIsSelf = false;
					RawAddBuffCommand.CreateAndExcute(performData, null, baseUnit, statusData3);
				}
				return;
			}
		}
		foreach (KeyValuePair<int, int> friendUnitAddBuff in _friendUnitAddBuffList)
		{
			StatusData statusData4 = new StatusData();
			statusData4.Id = friendUnitAddBuff.Key;
			statusData4.Layer = friendUnitAddBuff.Value;
			statusData4.TargetIsSelf = false;
			RawAddBuffCommand.CreateAndExcute(performData, null, baseUnit, statusData4);
		}
	}

	public override void OnDestroy()
	{
		BattleEventSystem.Inst.RemoveEventListener(0, OnRoundBegin, this);
		BattleEventSystem.Inst.RemoveEventListener(8, OnRoleEnter, this);
		base.OnDestroy();
	}

	private void AddGlobalBuff(PerformData performData, int buffId)
	{
		if (buffId != -1)
		{
			StatusData statusData = new StatusData();
			statusData.Id = buffId;
			statusData.TargetIsSelf = false;
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock: true);
			for (int i = 0; i < allAliveUnitByType.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(performData, null, allAliveUnitByType.get_Item(i), statusData);
			}
		}
	}
}
