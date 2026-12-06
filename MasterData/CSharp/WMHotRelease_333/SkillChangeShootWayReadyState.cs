using System.Collections.Generic;

public class SkillChangeShootWayReadyState : SkillNeedTargetReadyState
{
	private WeaponShootWay _shootWay = WeaponShootWay.Undefined;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		Dictionary<string, object> dictionary = param.TargetStateParam as Dictionary<string, object>;
		_isActive = bool.Parse(dictionary.get_Item("IsActive").ToString());
		_skill = dictionary.get_Item("SkillInfo") as SkillInfo;
		BattleEventSystem.Inst.AddEventListener(57, OnBeforeSearchTarget, this);
		_shootWay = _skill.skBase.GetSkillWeaponShootWay(_unit.model);
		_unit.view.SetDefaultIndicatorDir();
		_skillRange = SkillIndicator.ShowSkillRange(_unit, _skill, _unit.model.curIndicatorDir, _shootWay);
		GameCamera.inst.LookAtSmooth(_unit.transform.position);
		BattleUI.inst.SelectUnitUIAnim.ShowReadyIssueUI(_skill);
		InitSelectUnit();
		if (!_skill.skBase.SkillTargets.ContainsKey(SkillTargets.Self))
		{
			BattleUI.inst.ShowSkillReadyUIEff();
		}
		else
		{
			_unit.SetSkillSelectState(select: true, _unit, _skill, param.clickPos);
		}
	}

	public override void End()
	{
		BattleEventSystem.Inst.RemoveEventListener(57, OnBeforeSearchTarget, this);
		base.End();
	}

	private void OnBeforeSearchTarget(int id, IParam param)
	{
		BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
		if (beforeSearchPararm.Attacker.dynamicId == _unit.model.dynamicId && beforeSearchPararm.SkillId == _skill.ID)
		{
			beforeSearchPararm.IgnoreBlock = _shootWay == WeaponShootWay.Curve;
		}
	}
}
