using System.Collections.Generic;
using UnityEngine;

public class Skill45268 : PassiveSkillCtrl
{
	private int _armorPercent;

	private int _hpPercent;

	private int _summonCardId = 10148;

	private int _checkStatusId = 479;

	private SkillEventListener _skillEventListener;

	private GridVector _targetGrid;

	private GridVector _originGrid;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_armorPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_hpPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_summonCardId = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.PerformData != null && unitHpAndArmorChangeEvtParam.PerformData.PreviewUnits != null && unitHpAndArmorChangeEvtParam.PerformData.PreviewUnits.ContainsKey(_unit.model.dynamicId) && unitHpAndArmorChangeEvtParam.DynamicId == _unit.model.dynamicId && unitHpAndArmorChangeEvtParam.NewHp > 0)
		{
			int num = Mathf.RoundToInt((float)((int)_unit.model.MaxArmor * _armorPercent) * 0.01f);
			int num2 = Mathf.RoundToInt((float)((int)_unit.model.MaxHp * _hpPercent) * 0.01f);
			if ((unitHpAndArmorChangeEvtParam.NewArmor <= num && unitHpAndArmorChangeEvtParam.OldArmor > num) || (unitHpAndArmorChangeEvtParam.NewHp <= num2 && unitHpAndArmorChangeEvtParam.OldHp > num2))
			{
				ChangePosAndSummonEnemy(unitHpAndArmorChangeEvtParam.PerformData);
				RawShowEffectCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, "VFX_BL013_mengyan", isRepair: false);
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			}
		}
	}

	private void ChangePosAndSummonEnemy(PerformData data)
	{
		_targetGrid = null;
		_originGrid = null;
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		GridVector gridVector = null;
		int num = 0;
		for (int i = 0; i < allAliveEnemy.Count; i++)
		{
			if (allAliveEnemy.get_Item(i).BuffContainer.CheckHadBuff(_checkStatusId))
			{
				gridVector = allAliveEnemy.get_Item(i).model.pos;
				break;
			}
			int num2 = allAliveEnemy.get_Item(i).model.pos.ManhattanDistanceTo(_unit.model.pos);
			if (num2 > num)
			{
				num = num2;
				gridVector = allAliveEnemy.get_Item(i).model.pos;
			}
		}
		if (gridVector == null)
		{
			return;
		}
		for (int j = 0; j < 10; j++)
		{
			ManhattanSearch(gridVector, j);
			if (_targetGrid != null)
			{
				break;
			}
		}
		if (!(_targetGrid == null))
		{
			_originGrid = _unit.model.pos;
			MovePerformPlanData(data, _targetGrid);
			if (CheckPosCanMoveOrSummon(_originGrid))
			{
				SummonUnit(data);
			}
		}
	}

	private void ManhattanSearch(GridVector originPos, int distance)
	{
		int num = distance * -1;
		int num2 = distance * -1;
		for (int i = num; i <= distance; i++)
		{
			for (int j = num2; j <= distance; j++)
			{
				if (j == 0 && i == 0)
				{
					continue;
				}
				int num3 = Mathf.Abs(i) + Mathf.Abs(j);
				if (num3 <= distance)
				{
					GridVector gridVector = new GridVector(originPos.x + i, originPos.y + j);
					if (CheckPosCanMoveOrSummon(gridVector))
					{
						_targetGrid = gridVector;
						break;
					}
				}
			}
			if (_targetGrid != null)
			{
				break;
			}
		}
	}

	private bool CheckPosCanMoveOrSummon(GridVector checkPos)
	{
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(checkPos);
		if (byPos == null)
		{
			return false;
		}
		if (byPos.hasUnit || !byPos.data.isAttackRange)
		{
			return false;
		}
		if (!byPos.data.HasEffect(GridEffect.DX01))
		{
			return false;
		}
		return true;
	}

	private void MovePerformPlanData(PerformData data, GridVector targetGrid)
	{
		GridVector pos = _unit.model.pos;
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.IsTimelineMove = false;
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(pos, targetGrid);
		battleData.AddEffect("VFX_BL013_xiao", pos);
		battleData.AddEffect("VFX_BL013_chu", targetGrid);
		battleData.PreExcute();
		data.AppendPerform(battleData);
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = new BattleUnitLeaveEvtParam();
		battleUnitLeaveEvtParam.dynamicId = _dynamicId;
		battleUnitLeaveEvtParam.leavePos = pos;
		battleUnitLeaveEvtParam.toPos = targetGrid;
		battleUnitLeaveEvtParam.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(22, battleUnitLeaveEvtParam);
		BattleReachGridEvtParam battleReachGridEvtParam = new BattleReachGridEvtParam();
		battleReachGridEvtParam.dynamicId = _dynamicId;
		battleReachGridEvtParam.grids = new List<GridVector> { targetGrid };
		battleReachGridEvtParam.isChangePos = true;
		battleReachGridEvtParam.leavePos = pos;
		battleReachGridEvtParam.toPos = targetGrid;
		battleReachGridEvtParam.PerformData = data;
		BattleEventSystem.Inst.DispatchEvent(3, battleReachGridEvtParam);
		TriggerParam battleData2 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData2.SetGridVectorToList(targetGrid);
		battleData2.SetGridVectorToList(pos);
		RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, battleData2, finishOnTrigger: false);
		CameraFollowData battleData3 = BattleDataPool.Inst.GetBattleData<CameraFollowData>();
		battleData3.Target = _unit;
		data.AppendPerform(battleData3);
	}

	protected void SummonUnit(PerformData data)
	{
		int recommendElite = GameCtrl.inst.MapInfo.recommendElite;
		int recommendLevel = GameCtrl.inst.MapInfo.recommendLevel;
		BaseUnitCtrl target = RawSummonCommand.CreateAndExcute(data, _unit, _originGrid, _skill.ID, _summonCardId, isMonster: true, recommendElite, recommendLevel);
		RawShowEffectCommand.CreateAndExcute(data, _unit, target, "VFX_tuoweiS_ghostfire", isRepair: false);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 1)
		{
			_unit.model.UpdatePosition(param.GridVectorList.get_Item(0));
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 1)
		{
			_unit.model.UpdatePosition(param.GridVectorList.get_Item(1));
		}
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 1)
		{
			_unit.model.UpdateOriginPosition();
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
