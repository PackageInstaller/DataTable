using System.Collections.Generic;

public class Skill45266 : PassiveSkillCtrl
{
	private int _addMoveValue = 99;

	private int _checkStatusId = 479;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addMoveValue = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(81, OnBeforeAddStatus, this);
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 81);
		_skillEventListener.RawAddListener(performData, 0);
		RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
	}

	private void OnBeforeAddStatus(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			int statusId = onStatusAddParam.StatusId;
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(statusId);
			if (skillStatusInfo.Tags.Contains(BuffTag.ControlTag))
			{
				onStatusAddParam.IsImmune = true;
			}
		}
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		List<BaseUnitCtrl> allAliveEnemy = UnitManager.Inst.GetAllAliveEnemy(_unit.model.unitForce);
		bool flag = false;
		BaseUnitCtrl baseUnitCtrl = null;
		int num = 99;
		for (int i = 0; i < allAliveEnemy.Count; i++)
		{
			if (allAliveEnemy.get_Item(i).BuffContainer.CheckHadBuff(_checkStatusId))
			{
				flag = true;
				break;
			}
			int num2 = allAliveEnemy.get_Item(i).model.pos.ManhattanDistanceTo(_unit.model.pos);
			if (num2 < num)
			{
				num = num2;
				baseUnitCtrl = allAliveEnemy.get_Item(i);
			}
		}
		if (!flag && baseUnitCtrl != null)
		{
			RawShowEffectCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, baseUnitCtrl, "Vbuff_emengCS", isRepair: false);
			RawShowEffectCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, baseUnitCtrl, "Vbuff_emengCS_loop", isRepair: false);
			RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, baseUnitCtrl, _skill.skBase.BuffData.get_Item(0));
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
		_skillEventListener.RawRemoveListener(performData, 81);
		_skillEventListener.RawRemoveListener(performData, 0);
		RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MoveValue, _addMoveValue);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
