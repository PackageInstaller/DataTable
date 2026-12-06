using System.Collections.Generic;
using UnityEngine;

public class SkillDX54_ResPointBuff : BaseSkillStatus
{
	private GameObject _box;

	private List<int> _cardIds = new List<int>();

	private int _id;

	public SkillDX54_ResPointBuff(string param, GameObject box, MapGridItemCtrl gridTarget)
	{
		UndoCtrl.inst.Add(this);
		GridTarget = gridTarget;
		StatusId = 10054;
		InitParamInfo(param);
		_box = box;
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	private void InitParamInfo(string param)
	{
		string[] array = param.Split(';');
		_id = int.Parse(array[0]);
		if (array.Length > 1)
		{
			string[] array2 = array[1].Split('#');
			for (int i = 0; i < array2.Length; i++)
			{
				_cardIds.Add(int.Parse(array2[i]));
			}
		}
		else
		{
			_cardIds.Add(0);
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	public override void Destroy()
	{
		base.Destroy();
		if (_box != null)
		{
			_box.SetActive(value: false);
		}
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.toPos != GridTarget.gridPos)
		{
			return;
		}
		BaseUnitModel curUnit = GridTarget.curUnit;
		if (curUnit == null || curUnit.IsDead || !UnitForcesManager.Inst.IsPlayerFriend(curUnit.unitForce) || (!_cardIds.Contains(curUnit.cardId) && !_cardIds.Contains(0)))
		{
			return;
		}
		MapData mapData = MapCtrl.inst.mapData;
		string resString = string.Empty;
		if (MapData.wzdServerRecord.Contains(_id))
		{
			if (!mapData.wzdOtherAward.ContainsKey(_id))
			{
				Debug.LogError("配置表未配置");
			}
			else
			{
				resString = mapData.wzdOtherAward.get_Item(_id);
			}
		}
		else if (!mapData.wzdFirstAward.ContainsKey(_id))
		{
			Debug.LogError("配置表未配置");
		}
		else
		{
			resString = mapData.wzdFirstAward.get_Item(_id);
		}
		DX54PerformData battleData = BattleDataPool.Inst.GetBattleData<DX54PerformData>();
		battleData.Init(GridTarget, resString, _id);
		battleData.PreExcute();
		battleReachGridEvtParam.PerformData.AppendPerform(battleData);
		RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, null, GridTarget, StatusId);
	}

	public override void OnUndoDestroy(PerformData performData)
	{
		base.OnUndoDestroy(performData);
		_box.SetActive(value: true);
		BattleUI.inst.UndoGetOneWZD();
		MapCtrl.inst.mapData.currentGetWZD?.Remove(_id);
		if (MapCtrl.inst.mapData.currentGetWZD != null && MapCtrl.inst.mapData.currentGetWZD.Count == 0)
		{
			MapCtrl.inst.mapData.currentGetWZD = null;
		}
	}
}
