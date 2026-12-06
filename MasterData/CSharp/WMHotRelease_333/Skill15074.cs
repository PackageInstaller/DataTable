using System.Collections.Generic;

public class Skill15074 : ActiveSkillCtrl
{
	private int _forcePercent = 150;

	private int _splashPercent = 75;

	private int _searchRange = 1;

	private bool _splashIsManhattan;

	private List<GridVector> _warningCenterPos = new List<GridVector>();

	private List<GridVector> _warningSurroundPos = new List<GridVector>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_splashPercent = int.Parse(skill.skBase.SkillParameter[1]);
		_splashIsManhattan = skill.skBase.SkillParameter[2] == "1";
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		SkillStatus382 skillStatus = _unit.BuffContainer.GetStatus(382) as SkillStatus382;
		_warningCenterPos.AddRange(skillStatus.TargetGrids);
		CameraFocusData battleData = BattleDataPool.Inst.GetBattleData<CameraFocusData>();
		battleData.focusPos = _warningCenterPos.get_Item(0);
		battleData.TimelineEvent = "cameraFocus";
		data.AppendPerform(battleData);
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
		List<BaseUnitCtrl> list3 = new List<BaseUnitCtrl>();
		for (int i = 0; i < _warningCenterPos.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_warningCenterPos.get_Item(i));
			if (i == 0)
			{
				_unit.ChangeFaceToByTargetPos(_warningCenterPos.get_Item(i));
			}
			if (byPos != null)
			{
				if (byPos.hasUnit)
				{
					BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
					list.Add(unitCtrl);
					list2.Add(unitCtrl);
				}
				List<GridVector> collection = ((!_splashIsManhattan) ? GridVectorHelper.GetSudokuGrids(_searchRange, byPos.gridPos) : GridVectorHelper.GetRangeGrids(_searchRange, byPos.gridPos));
				_warningSurroundPos.AddRange(collection);
			}
		}
		for (int j = 0; j < _warningSurroundPos.Count; j++)
		{
			MapGridItemCtrl byPos2 = MapGridLayout.inst.GetByPos(_warningSurroundPos.get_Item(j));
			if (byPos2 != null && byPos2.hasUnit)
			{
				BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(byPos2.curUnit.dynamicId);
				if (!list.Contains(unitCtrl2) && unitCtrl2.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.IsEnemyForce(unitCtrl2.model))
				{
					list.Add(unitCtrl2);
					list3.Add(unitCtrl2);
				}
			}
		}
		BombInGridsCenterPerformData battleData2 = BattleDataPool.Inst.GetBattleData<BombInGridsCenterPerformData>();
		battleData2.TimelineEvent = "bombInGridsCenter";
		battleData2.Init(_unit, _warningCenterPos);
		data.AppendPerform(battleData2);
		GridBombPerformData battleData3 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData3.TimelineEvent = "bombOnGrids";
		battleData3.CreateRandomBomb(_unit, _warningSurroundPos, string.Empty);
		data.AppendPerform(battleData3);
		if (list.Count > 0)
		{
			HitEffectData battleData4 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
			battleData4.Init(_unit, list, "hit", isRepair: false);
			data.AppendPerform(battleData4);
		}
		if (list2.Count > 0)
		{
			DamageCheck.GetSkillFieldDamageData(data, _unit, list2, _forcePercent, 0, SkillInfo.ID);
		}
		bool needTimelineEvent = true;
		for (int k = 0; k < list3.Count; k++)
		{
			RawSplashAttackCommand.CreateAndExcute(data, _unit, list3.get_Item(k), _splashPercent, needTimelineEvent, string.Empty);
			needTimelineEvent = false;
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		_warningCenterPos.Clear();
		_warningSurroundPos.Clear();
	}

	public override void Clear()
	{
		base.Clear();
	}
}
