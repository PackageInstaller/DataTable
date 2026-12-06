using System.Collections.Generic;
using UnityEngine;

public class Skill15076 : ActiveSkillCtrl
{
	private List<GridVector> _bombGrids = new List<GridVector>();

	private List<MapGridItemCtrl> _warningGrids = new List<MapGridItemCtrl>();

	private List<GridVector> _warningGridsPos = new List<GridVector>();

	private List<MapGridItemCtrl> _flagGrid = new List<MapGridItemCtrl>();

	private List<MapGridItemCtrl> _randomGrids = new List<MapGridItemCtrl>();

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private Dictionary<int, int> _damagePercent = new Dictionary<int, int>();

	private List<Transform> _skillWarningEffect = new List<Transform>();

	private SkillFlag _skillFlag;

	private int _buffId = 379;

	private int _flagGridbuffId = 443;

	private int _forcePercent = 75;

	private bool _show;

	private List<int> _selfRecords = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		if (!_skillFlag.GetFlag())
		{
			RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, "Skill_1", DamageType.None);
			GetFlagGrid(data);
			_bombGrids.Clear();
			_warningGrids.Clear();
			_warningGridsPos.Clear();
			for (int i = 0; i < _flagGrid.Count; i++)
			{
				MapGridItemCtrl mapGridItemCtrl = _flagGrid.get_Item(i);
				_bombGrids.Add(mapGridItemCtrl.gridPos);
				if (!_warningGrids.Contains(mapGridItemCtrl))
				{
					_warningGrids.Add(mapGridItemCtrl);
				}
				List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(1, mapGridItemCtrl.gridPos);
				for (int j = 0; j < rangeGrids.Count; j++)
				{
					GridVector pos = rangeGrids.get_Item(j);
					MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
					if (byPos != null && (byPos.data.HasEffect(GridEffect.DX01) || byPos.data.HasEffect(GridEffect.DX03)))
					{
						if (!_warningGrids.Contains(byPos))
						{
							_warningGrids.Add(byPos);
						}
						if (!_warningGridsPos.ContainsGridVector(byPos.gridPos))
						{
							_warningGridsPos.Add(byPos.gridPos);
						}
					}
				}
			}
			ShowWarningGrids();
			_skillFlag.RawSetFlag(data, value: true);
			for (int k = 0; k < _flagGrid.Count; k++)
			{
				MapGridItemCtrl target = _flagGrid.get_Item(k);
				RawAddBuffCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.BuffData.get_Item(0));
			}
		}
		else
		{
			HideWarningGrids();
			RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, "Skill_1b", DamageType.SkillDamage);
			for (int l = 0; l < _flagGrid.Count; l++)
			{
				MapGridItemCtrl mapGridItemCtrl2 = _flagGrid.get_Item(l);
				if (mapGridItemCtrl2.hasUnit)
				{
					BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(mapGridItemCtrl2.curUnit.dynamicId);
					CheckAddTargetAndForcePercent(unitCtrl);
					List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(mapGridItemCtrl2.curUnit, 1);
					for (int m = 0; m < surroundingUnits.Count; m++)
					{
						BaseUnitCtrl target2 = surroundingUnits.get_Item(m);
						CheckAddTargetAndForcePercent(target2);
					}
				}
			}
			GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData.TimelineEvent = "bombOnGrids";
			battleData.CreateRandomBomb(_unit, _bombGrids, string.Empty);
			data.AppendPerform(battleData);
			GridBombPerformData battleData2 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData2.TimelineEvent = "bombOnGrids";
			battleData2.CreateRandomBomb(_unit, _warningGridsPos, string.Empty);
			data.AppendPerform(battleData2);
			DamagePerform(data, hitPos);
			DamagePerform(data, hitPos);
			_skillFlag.RawSetFlag(data, value: false);
			for (int n = 0; n < _flagGrid.Count; n++)
			{
				MapGridItemCtrl gridTarget = _flagGrid.get_Item(n);
				RawRemoveBuffCommand.CreateAndExcute(data, null, gridTarget, SkillInfo.skBase.BuffData.get_Item(0).Id);
			}
			_bombGrids.Clear();
			_targets.Clear();
			_damagePercent.Clear();
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	public override void SkillEnterCD(PerformData performData)
	{
		if (_skillFlag.GetFlag())
		{
			base.SkillEnterCD(performData);
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	protected override void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
		for (int i = 0; i < _skillWarningEffect.Count; i++)
		{
			Object.Destroy(_skillWarningEffect.get_Item(i).gameObject);
		}
		_skillWarningEffect.Clear();
	}

	private void GetFlagGrid(PerformData data)
	{
		_flagGrid.Clear();
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		for (int num = allAliveEnemy.Count - 1; num >= 0; num--)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(allAliveEnemy.get_Item(num).model.pos);
			if (!byPos.BuffContainer.CheckHadBuff(_flagGridbuffId))
			{
				if (allAliveEnemy.get_Item(num).BuffContainer.CheckHadBuff(_buffId))
				{
					_flagGrid.Add(byPos);
				}
				if (_flagGrid.Count == 3)
				{
					break;
				}
			}
		}
		BigCrabAnimGroup bigCrabAnimGroup = BaseBattleScene.inst.unitAnimGroup as BigCrabAnimGroup;
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls(_unit.model.dynamicId, exceptBlock: true);
		if (_flagGrid.Count < 3)
		{
			for (int i = 0; i < allAliveUnitCtrls.Count; i++)
			{
				if (!bigCrabAnimGroup.CheckIsSelf(allAliveUnitCtrls.get_Item(i).model.dynamicId))
				{
					MapGridItemCtrl byPos2 = MapGridLayout.inst.GetByPos(allAliveUnitCtrls.get_Item(i).model.pos);
					if (!byPos2.BuffContainer.CheckHadBuff(_flagGridbuffId) && (_flagGrid.Count <= 0 || !_flagGrid.Contains(byPos2)))
					{
						_randomGrids.Add(byPos2);
					}
				}
			}
			int num2 = 3 - _flagGrid.Count;
			if (_randomGrids.Count <= num2)
			{
				for (int j = 0; j < _randomGrids.Count; j++)
				{
					MapGridItemCtrl item = _randomGrids.get_Item(j);
					_flagGrid.Add(item);
				}
			}
			else
			{
				for (int k = 0; k < num2; k++)
				{
					ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
					int randomInt = probabilityTriggerData.GetRandomInt(0, _randomGrids.Count);
					MapGridItemCtrl item2 = _randomGrids.get_Item(randomInt);
					_flagGrid.Add(item2);
					_randomGrids.RemoveAt(randomInt);
				}
			}
		}
		_randomGrids.Clear();
		if (_flagGrid.Count >= 3)
		{
			return;
		}
		List<MapGridItemCtrl> gridsByAreaId = MapGridLayout.inst.GetGridsByAreaId(0);
		for (int l = 0; l < gridsByAreaId.Count; l++)
		{
			MapGridItemCtrl mapGridItemCtrl = gridsByAreaId.get_Item(l);
			if ((!mapGridItemCtrl.hasUnit || !bigCrabAnimGroup.CheckIsSelf(mapGridItemCtrl.curUnit.dynamicId)) && (mapGridItemCtrl.data.HasEffect(GridEffect.DX01) || mapGridItemCtrl.data.HasEffect(GridEffect.DX03)) && !mapGridItemCtrl.BuffContainer.CheckHadBuff(_flagGridbuffId) && (_flagGrid.Count <= 0 || !_flagGrid.Contains(gridsByAreaId.get_Item(l))))
			{
				_randomGrids.Add(mapGridItemCtrl);
			}
		}
		int num3 = 3 - _flagGrid.Count;
		for (int m = 0; m < num3; m++)
		{
			ProbabilityTriggerData probabilityTriggerData2 = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt2 = probabilityTriggerData2.GetRandomInt(0, _randomGrids.Count);
			MapGridItemCtrl item3 = _randomGrids.get_Item(randomInt2);
			_flagGrid.Add(item3);
			_randomGrids.RemoveAt(randomInt2);
		}
		_randomGrids.Clear();
	}

	private void CheckAddTargetAndForcePercent(BaseUnitCtrl target)
	{
		if (_unit.model.IsEnemyForce(target.model))
		{
			int num = _forcePercent;
			if (target.BuffContainer.CheckHadBuff(109))
			{
				num = _forcePercent * 2;
			}
			if (_damagePercent.ContainsKey(target.model.dynamicId))
			{
				_damagePercent.get_Item(target.model.dynamicId) += num;
				return;
			}
			_damagePercent.Add(target.model.dynamicId, num);
			_targets.Add(target);
		}
	}

	private void DamagePerform(PerformData data, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < _targets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = _targets.get_Item(i);
			if (!baseUnitCtrl.model.IsDead)
			{
				previewUnit.RefreshAttribute(_unit);
				previewUnit.SetAttribute(AttributeType.ForcePercent, _damagePercent.get_Item(baseUnitCtrl.model.dynamicId));
				string timelineEvent = string.Empty;
				if (i == 0)
				{
					timelineEvent = "damage";
				}
				DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
			}
		}
	}

	private void ShowWarningGrids()
	{
		_show = true;
		Transform markGridsAnchor = MapCtrl.inst.MarkGridsAnchor;
		for (int i = 0; i < _warningGrids.Count; i++)
		{
			while (_skillWarningEffect.Count <= i)
			{
				GameObject gameObject = Object.Instantiate(WMResources.Load(SkillInfo.skBase.warningGrid) as GameObject);
				Transform transform = gameObject.transform;
				transform.SetParent(markGridsAnchor);
				transform.localScale = Vector3.one;
				_skillWarningEffect.Add(transform);
			}
			Transform transform2 = _skillWarningEffect.get_Item(i);
			transform2.gameObject.SetActive(value: true);
			transform2.position = MapGridLayout.inst.ToWorldPosWithHeight(_warningGrids.get_Item(i).gridPos, offsetForZFight: true);
			BaseSelectGrid.ResetGridAngleAndScale(transform2);
			BaseSelectGrid.GridProcessWithSlope(_warningGrids.get_Item(i).data, transform2, needAnim: true);
		}
		_warningGrids.Clear();
	}

	private void HideWarningGrids()
	{
		_show = false;
		for (int i = 0; i < _skillWarningEffect.Count; i++)
		{
			_skillWarningEffect.get_Item(i).position = Define.HIDE_POS;
			_skillWarningEffect.get_Item(i).gameObject.SetActive(value: false);
		}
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
		if (flag != _show)
		{
			if (flag)
			{
				ShowWarningGrids();
			}
			else
			{
				HideWarningGrids();
			}
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(_show ? 1 : 0);
	}
}
