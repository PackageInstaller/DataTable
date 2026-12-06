using System.Collections.Generic;
using UnityEngine;

public class Skill15031 : ActiveSkillCtrl, ITrigger
{
	private int _scaleRange = 2;

	private int _damage = 5000;

	private bool _inReady;

	private MapGridItemCtrl _targetGrid;

	private SkillSearchUnitAroundPos _searchComponent;

	private List<GameObject> _warnPosUI = new List<GameObject>();

	private Queue<GameObject> _hidePosUI = new Queue<GameObject>();

	private GameObject _chargeEff;

	private List<int> _selfRecords = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_searchComponent = new SkillSearchUnitAroundPos(_scaleRange, isManhattan: true);
		BattleEventSystem.Inst.AddEventListener(72, OnForceAttackCheck, this);
		BattleEventSystem.Inst.AddEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		if (_inReady)
		{
			if (targets.Count == 0)
			{
				DamageType damageType = DamageType.SkillDamage;
				PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, "Skill_1b", damageType);
				AppendBombInGridsCenterPerform(data);
				AppendBombInGridsCenterPerform(data);
				AppendBombPerform(data);
			}
			else
			{
				DamageType damageType2 = DamageType.SkillDamage;
				BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
				PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, "Skill_1b", damageType2);
				AppendBombInGridsCenterPerform(data);
				AppendBombInGridsCenterPerform(data);
				AppendBombPerform(data);
				bool flag = true;
				for (int i = 0; i < targets.Count; i++)
				{
					BaseUnitCtrl baseUnitCtrl = targets.get_Item(i);
					if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
					{
						data.TryAddPreviewUnit(baseUnitCtrl);
						DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
						battleData.DataType = PerformDataType.Damage;
						battleData.TimelineEvent = ((!flag) ? string.Empty : "damage");
						flag = false;
						battleData.IsCombo = false;
						data.AppendPerform(battleData);
						battleData.AttackerId = _unit.model.dynamicId;
						battleData.Target = baseUnitCtrl;
						battleData.SetDamage(data, _damage, onlyHp: false, onlyArmor: false);
						battleData.damageShowType = DamageValueAnimType.DotNum;
						battleData.PreExcute();
					}
				}
				for (int j = 0; j < targets.Count; j++)
				{
					BaseUnitCtrl baseUnitCtrl2 = targets.get_Item(j);
					int dynamicId = _unit.model.dynamicId;
					if ((int)baseUnitCtrl2.model.Hp <= 0)
					{
						RawUnitDeadCommand.CreateAndExcute(data, baseUnitCtrl2, dynamicId, damageType2, forceDead: false);
					}
				}
			}
			RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 3, null, finishOnTrigger: false);
		}
		else
		{
			PlayAnimData.RawPlayUnitAnim(data, _unit, AnimState.skill01a);
			_chargeEff = _unit.view.ShowOneEffect("VFX_kuosan", float.MaxValue);
			DamageType damageType3 = DamageType.SkillDamage;
			PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), "Skill_1", damageType3);
			BaseUnitCtrl baseUnitCtrl3 = targets.get_Item(0);
			_targetGrid = MapCtrl.inst.gridCtrl.GetByPos(baseUnitCtrl3.model.pos);
			RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 2, null, finishOnTrigger: false);
		}
		_phaseList.Clear();
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void AppendBombPerform(PerformData performData)
	{
		List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(_scaleRange, _targetGrid.gridPos);
		GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData.TimelineEvent = "bombOnGrids";
		battleData.CreateDiffuseBomb(_unit, rangeGrids, _targetGrid.gridPos);
		performData.AppendPerform(battleData);
	}

	private void AppendBombInGridsCenterPerform(PerformData performData)
	{
		BombInGridsCenterPerformData battleData = BattleDataPool.Inst.GetBattleData<BombInGridsCenterPerformData>();
		battleData.TimelineEvent = "bombInGridsCenter";
		battleData.Init(_unit, _targetGrid);
		performData.AppendPerform(battleData);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (!_inReady)
		{
			base.CheckAddBuff(data, targets);
		}
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		if (_inReady)
		{
			OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
			if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId && _unit.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				_inReady = false;
				RawTriggerCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
			}
		}
	}

	private void OnForceAttackCheck(int eventId, IParam param)
	{
		if (!_inReady || RoundManager.inst.CurCorpsTurn.forces != _unit.model.unitForce || _unit.UnitAI.AlreadyActed)
		{
			return;
		}
		ForceActionCheckParam forceActionCheckParam = param as ForceActionCheckParam;
		if (!(forceActionCheckParam.Attacker == null))
		{
			return;
		}
		List<int> list = _searchComponent.OnSearch(_targetGrid.gridPos);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i), onlyAlive: true);
			if (!(unitCtrl == null) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
			{
				forceActionCheckParam.Targets.Add(unitCtrl);
			}
		}
		if (_targetGrid.hasUnit)
		{
			BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(_targetGrid.curUnit.dynamicId, onlyAlive: true);
			if (unitCtrl2 != null)
			{
				forceActionCheckParam.Targets.Add(unitCtrl2);
			}
		}
		forceActionCheckParam.GridTargets.Add(_targetGrid);
		forceActionCheckParam.Attacker = _unit;
		forceActionCheckParam.Skill = SkillInfo;
		forceActionCheckParam.Type = PerformProcessType.Skill;
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.victimDynamicId == _unit.model.dynamicId && _inReady)
		{
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 1:
			_inReady = false;
			break;
		case 2:
			_inReady = true;
			ShowWarningGrid();
			break;
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 1:
			_inReady = true;
			break;
		case 2:
			_inReady = false;
			HideWarningGrid();
			break;
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		if (index != 2)
		{
			_inReady = false;
			_unit.view.PlayAnim(AnimState.idle);
			_unit.view.SetDefaultAnim(AnimState.idle);
			HideWarningGrid();
			if ((bool)_chargeEff)
			{
				RoleEffectPool.Recycle(_chargeEff);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		HideWarningGrid();
		BattleEventSystem.Inst.RemoveEventListener(67, OnStatusAdd, this);
		BattleEventSystem.Inst.RemoveEventListener(72, OnForceAttackCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
	}

	private void ShowWarningGrid()
	{
		List<MapGridItemCtrl> list = _searchComponent.OnGetGrid(_targetGrid.gridPos);
		for (int i = 0; i < list.Count; i++)
		{
			MapGridItemCtrl mapGridItemCtrl = list.get_Item(i);
			if (mapGridItemCtrl.data.isAttackRange)
			{
				ShowGridUI(mapGridItemCtrl);
			}
		}
		if (_targetGrid.data.isAttackRange)
		{
			ShowGridUI(_targetGrid);
		}
	}

	private void HideWarningGrid()
	{
		for (int i = 0; i < _warnPosUI.Count; i++)
		{
			GameObject gameObject = _warnPosUI.get_Item(i);
			gameObject.transform.position = Define.HIDE_POS;
			_hidePosUI.Enqueue(gameObject);
		}
		_warnPosUI.Clear();
	}

	private void ShowGridUI(MapGridItemCtrl grid)
	{
		GameObject gridUI = GetGridUI();
		Vector3 position = MapGridLayout.inst.ToWorldPosWithHeight(grid.gridPos, offsetForZFight: true);
		Transform transform = gridUI.transform;
		transform.position = position;
		_warnPosUI.Add(gridUI);
	}

	private GameObject GetGridUI()
	{
		if (_hidePosUI.Count == 0)
		{
			GameObject gameObject = Object.Instantiate(WMResources.Load<GameObject>("UIPrefabsInMap/SelectGrid/SelectGrid_warning_field_grid.prefab"));
			gameObject.transform.position = Define.HIDE_POS;
			_hidePosUI.Enqueue(gameObject);
		}
		return _hidePosUI.Dequeue();
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _selfRecords.Undo();
		if (num == -1)
		{
			return;
		}
		bool flag = num == 1;
		if (flag == _inReady)
		{
			return;
		}
		if (flag)
		{
			ShowWarningGrid();
		}
		else
		{
			_inReady = false;
			_unit.view.PlayAnim(AnimState.idle);
			_unit.view.SetDefaultAnim(AnimState.idle);
			HideWarningGrid();
			if ((bool)_chargeEff)
			{
				RoleEffectPool.Recycle(_chargeEff);
			}
		}
		_inReady = flag;
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(_inReady ? 1 : 0);
	}
}
