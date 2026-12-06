using System.Collections.Generic;
using UnityEngine;

public class SkillStatus520 : BaseSkillStatus
{
	private int _baseForcePercent = 100;

	private int _totalForcePercent = 200;

	private UnitForces _attackerForce = UnitForces.Forces1;

	private SkillSearchUnitAroundPos _searchComponent;

	private Dictionary<AttributeType, float> _attackAttribute = new Dictionary<AttributeType, float>();

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private string _modelName = string.Empty;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_baseForcePercent = int.Parse(_statusInfo.ParamArr[0]);
		_totalForcePercent = int.Parse(_statusInfo.ParamArr[1]);
		_searchComponent = new SkillSearchUnitAroundPos(3, isManhattan: true);
		BaseUnitModel model = attacker.model;
		_attackerForce = model.unitForce;
		_modelName = model.ModelName;
		_attackAttribute.Add(AttributeType.SecondWeaponForce, (int)model.SecondWeaponForce);
		_attackAttribute.Add(AttributeType.WeaponForce, (int)model.WeaponForce);
		_attackAttribute.Add(AttributeType.Destroy, (int)model.Destroy);
		_attackAttribute.Add(AttributeType.SecondDestroy, (int)model.SecondDestroy);
		_attackAttribute.Add(AttributeType.Crit, model.Crit);
		_attackAttribute.Add(AttributeType.Causal, (int)model.Causal);
		_attackAttribute.Add(AttributeType.FireCtrl, (int)model.FireCtrl);
		_attackAttribute.Add(AttributeType.SecondFireCtrl, (int)model.SecondFireCtrl);
		_attackAttribute.Add(AttributeType.MotorValue, (int)model.MotorValue);
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 88);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 88);
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		RawPlayTimeLineCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, GridTarget, _modelName, "Skill_2a");
		CameraFocusData battleData = BattleDataPool.Inst.GetBattleData<CameraFocusData>();
		battleData.focusPos = GridTarget.gridPos;
		battleData.TimelineEvent = "cameraFocus";
		beforeChangeRoundParam.PerformData.AppendPerform(battleData);
		GetTargets();
		List<GridVector> list = new List<GridVector>();
		list.Add(GridTarget.gridPos);
		GridBombPerformData battleData2 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData2.TimelineEvent = "bombInGridsCenter";
		battleData2.CreateRandomBomb(null, list, string.Empty);
		beforeChangeRoundParam.PerformData.AppendPerform(battleData2);
		list.Clear();
		list.Add(GridTarget.gridPos);
		GridBombPerformData battleData3 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData3.TimelineEvent = "bombInGridsCenter";
		battleData3.CreateRandomBomb(null, list, string.Empty);
		beforeChangeRoundParam.PerformData.AppendPerform(battleData3);
		list.Clear();
		List<MapGridItemCtrl> list2 = _searchComponent.OnSearchGrid(GridTarget.gridPos);
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2.get_Item(i).gridPos);
		}
		GridBombPerformData battleData4 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData4.TimelineEvent = "bombOnGrids";
		battleData4.CreateDiffuseBomb(null, list, GridTarget.gridPos);
		beforeChangeRoundParam.PerformData.AppendPerform(battleData4);
		if (_targets.Count != 0)
		{
			int num = _baseForcePercent + Mathf.RoundToInt(_totalForcePercent / _targets.Count);
			_attackAttribute.set_Item(AttributeType.ForcePercent, (float)num);
			beforeChangeRoundParam.PerformData.TryAddPreviewUnit(_attackAttribute);
			for (int j = 0; j < _targets.Count; j++)
			{
				BaseUnitCtrl baseUnitCtrl = _targets.get_Item(j);
				beforeChangeRoundParam.PerformData.PreviewUnits.get_Item(-1).RefreshAttribute(_attackAttribute);
				beforeChangeRoundParam.PerformData.TryAddPreviewUnit(baseUnitCtrl);
				DamageCheck.DamageDataWithoutAttacker(beforeChangeRoundParam.PerformData, baseUnitCtrl, DamageType.SkillDamage);
				DamageCheck.CheckTargetDefeat(beforeChangeRoundParam.PerformData, baseUnitCtrl, -1, addCheckPoint: false);
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, -1, needWaitFinish: true);
		RawRemoveBuffCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, null, GridTarget, StatusId);
	}

	private void GetTargets()
	{
		_targets.Clear();
		List<int> list = _searchComponent.OnSearch(GridTarget.gridPos);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i), onlyAlive: true);
			if (!(unitCtrl == null) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && unitCtrl.model.IsEnemyForce(_attackerForce))
			{
				_targets.Add(unitCtrl);
			}
		}
		if (GridTarget.hasUnit && !list.Contains(GridTarget.curUnit.dynamicId))
		{
			BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(GridTarget.curUnit.dynamicId, onlyAlive: true);
			if (unitCtrl2 != null && unitCtrl2.model.ArmyTypes.Contains(ArmyType.Land) && unitCtrl2.model.IsEnemyForce(_attackerForce))
			{
				_targets.Add(unitCtrl2);
			}
		}
	}
}
