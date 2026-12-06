using System.Collections.Generic;

public class SkillAddMoveValueReadyState : SkillNeedTargetReadyState
{
	private int _oldMoveValue = 1;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		Dictionary<string, object> dictionary = param.TargetStateParam as Dictionary<string, object>;
		_isActive = bool.Parse(dictionary.get_Item("IsActive").ToString());
		_skill = dictionary.get_Item("SkillInfo") as SkillInfo;
		GameCamera.inst.LookAtSmooth(_unit.transform.position);
		BattleUI.inst.SelectUnitUIAnim.ShowReadyIssueUI(_skill);
		_oldMoveValue = _unit.model.MoveValue;
		int num = int.Parse(_skill.skBase.SkillReadyStateParam);
		_unit.model.SetDynamic(AttributeType.MoveValue, _oldMoveValue + num);
		_unit.UnitAI.ShowSelectGrid();
		_unit.ShowSkillRange(_skill);
	}

	public override void End()
	{
		_oldMoveValue = 1;
		base.End();
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickBlank:
		case AIStateEventType.CancelReadyIssue:
		case AIStateEventType.ConfirmIssue:
			_unit.model.SetDynamic(AttributeType.MoveValue, _oldMoveValue);
			base.OnStateEvent(eventType, param);
			break;
		default:
			base.OnStateEvent(eventType, param);
			break;
		}
	}
}
