using System.Collections.Generic;
using UnityEngine;

public class Skill15036 : ActiveSkillCtrl, ITrigger
{
	private int _scaleRange = 2;

	private int _statusId = 220;

	private int _damage = 5000;

	private int _subDamgePercentd = 50;

	private bool _inReady;

	private bool _subBuffLayer;

	private MapGridItemCtrl _targetGrid;

	private SkillSearchUnitAroundPos _searchComponent;

	private List<GameObject> _warnPosUI = new List<GameObject>();

	private Queue<GameObject> _hidePosUI = new Queue<GameObject>();

	private GameObject _readyEffect;

	private List<Dictionary<string, object>> _selfRecords = new List<Dictionary<string, object>>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_damage = int.Parse(skill.skBase.SkillParameter[0]);
		_subDamgePercentd = int.Parse(skill.skBase.SkillParameter[1]);
		_statusId = int.Parse(skill.skBase.SkillParameter[2]);
		_searchComponent = new SkillSearchUnitAroundPos(_scaleRange, isManhattan: true);
		BattleEventSystem.Inst.AddEventListener(72, OnForceAttackCheck, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
		BattleEventSystem.Inst.AddEventListener(52, OnProcessInterruptCheck, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		DamageType damageType = DamageType.SkillDamage;
		if (_inReady)
		{
			RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 3, null, finishOnTrigger: false);
			_unit.view.SetDefaultAnim(AnimState.idle);
			if (targets.Count == 0)
			{
				PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, "Skill_1b", damageType);
				AppendBombInGridsCenterPerform(data);
				AppendBombInGridsCenterPerform(data);
				AppendBombPerform(data);
			}
			else
			{
				PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), "Skill_1b", damageType);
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
						RawUnitDeadCommand.CreateAndExcute(data, baseUnitCtrl2, dynamicId, damageType, forceDead: false);
					}
				}
			}
		}
		else
		{
			BaseSkillStatus status = _unit.BuffContainer.GetStatus(_statusId);
			if (status != null)
			{
				RawReduceBuffLayerCommand.CreateAndExcute(data, _unit, _statusId, 1);
				RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 0, null, finishOnTrigger: false);
			}
			PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), "Skill_1", damageType);
			BaseUnitCtrl baseUnitCtrl3 = targets.get_Item(0);
			_targetGrid = MapCtrl.inst.gridCtrl.GetByPos(baseUnitCtrl3.model.pos);
			_unit.view.SetDefaultAnim(AnimState.skill01a);
			RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 2, null, finishOnTrigger: false);
		}
		_phaseList.Clear();
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnForceAttackCheck(int eventId, IParam param)
	{
		if (!_inReady || RoundManager.inst.CurCorpsTurn.forces != _unit.model.unitForce || _unit.UnitAI.AlreadyActed || _unit.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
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
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, _unit, TriggerFrom.ActiveSkill, SkillInfo.ID, 1, null, finishOnTrigger: false);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_subBuffLayer = true;
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_subBuffLayer = false;
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 1:
			_inReady = false;
			HideWarningGrid();
			_unit.view.PlayAnim(AnimState.idle);
			if (_readyEffect != null)
			{
				_unit.view.RecycleBuffEffect(_readyEffect);
			}
			break;
		case 2:
			_inReady = true;
			_unit.SetCanPlayHit(canPlayHit: false);
			ShowWarningGrid();
			_readyEffect = _unit.view.ShowBuffEffect("VFX_ju2x3");
			break;
		case 3:
			_inReady = false;
			_subBuffLayer = false;
			HideWarningGrid();
			_unit.view.PlayAnim(AnimState.idle);
			_unit.SetCanPlayHit(canPlayHit: true);
			if (_readyEffect != null)
			{
				_unit.view.RecycleBuffEffect(_readyEffect);
			}
			break;
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		if (_inReady && _subBuffLayer)
		{
			BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
			if (beforeDamageParam.Target.model.dynamicId == _unit.model.dynamicId)
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent -= _subDamgePercentd;
			}
		}
	}

	private void OnProcessInterruptCheck(int id, IParam param)
	{
		if (_inReady)
		{
			ProcessInterruptCheckParam processInterruptCheckParam = param as ProcessInterruptCheckParam;
			if ((processInterruptCheckParam.Type == PerformProcessType.AttackBack || processInterruptCheckParam.Type == PerformProcessType.SkillBack) && processInterruptCheckParam.Target.model.dynamicId == _unit.model.dynamicId)
			{
				processInterruptCheckParam.IsInterrupt = true;
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		HideWarningGrid();
		BattleEventSystem.Inst.RemoveEventListener(72, OnForceAttackCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.RemoveEventListener(43, OnBeforeDamage, this);
		BattleEventSystem.Inst.RemoveEventListener(52, OnProcessInterruptCheck, this);
	}

	private void ShowWarningGrid()
	{
		List<MapGridItemCtrl> list = _searchComponent.OnGetGrid(_targetGrid.gridPos);
		list.Add(_targetGrid);
		for (int i = 0; i < list.Count; i++)
		{
			MapGridItemCtrl mapGridItemCtrl = list.get_Item(i);
			if (mapGridItemCtrl.data.isAttackRange)
			{
				ShowGridUI(mapGridItemCtrl);
			}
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

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecords.Undo();
		if (dictionary == null)
		{
			return;
		}
		bool flag = dictionary.get_Item("_inReady").ToString() == "1";
		if (flag != _inReady)
		{
			if (flag)
			{
				_inReady = true;
				_unit.SetCanPlayHit(canPlayHit: false);
				ShowWarningGrid();
				_readyEffect = _unit.view.ShowBuffEffect("VFX_ju2x3");
			}
			else
			{
				_inReady = false;
				_subBuffLayer = false;
				HideWarningGrid();
				_unit.view.PlayAnim(AnimState.idle);
				_unit.SetCanPlayHit(canPlayHit: true);
				if (_readyEffect != null)
				{
					_unit.view.RecycleBuffEffect(_readyEffect);
				}
			}
		}
		bool flag2 = dictionary.get_Item("_subBuffLayer").ToString() == "1";
		if (flag2 != _subBuffLayer)
		{
			_subBuffLayer = flag2;
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(new Dictionary<string, object>
		{
			{
				"_inReady",
				_inReady ? 1 : 0
			},
			{
				"_subBuffLayer",
				_subBuffLayer ? 1 : 0
			}
		});
	}
}
