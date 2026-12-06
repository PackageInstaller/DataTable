using System.Collections.Generic;

public class CommandSkillReadyState : AIBaseState
{
	protected SkillInfo _skill;

	protected List<GridVector> _skillRange;

	protected bool _isActive = true;

	protected MapGridItemCtrl _selectGridTarget;

	protected BaseUnitCtrl _selectUnitTarget;

	protected AIState _returnState = AIState.AITeleportState;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		Dictionary<string, object> dictionary = param.TargetStateParam as Dictionary<string, object>;
		_isActive = bool.Parse(dictionary.get_Item("IsActive").ToString());
		_skill = dictionary.get_Item("SkillInfo") as SkillInfo;
		_returnState = param.ReturnState;
		_skillRange = _unit.ShowSkillRange(_skill);
		GameCamera.inst.LookAtSmooth(_unit.transform.position);
		BattleUI.inst.SelectUnitUIAnim.ShowReadyIssueUI(_skill);
		_unit.SetSkillSelectState(select: true, _unit, _skill, param.clickPos);
	}

	public override void End()
	{
		_returnState = AIState.AITeleportState;
		_skillRange = null;
		BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: false);
		_selectGridTarget = null;
		_selectUnitTarget = null;
		_skill = null;
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
		case AIStateEventType.CancelReadyIssue:
			_ai.PlaySelectAnimation();
			SelectGridManager.inst.RecycleAll();
			_unit.UnitAI.ShowSelectGrid();
			_ai.FindVirtualTargets();
			BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: true);
			GuidePointerCtrl.Inst.Hide();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
			break;
		case AIStateEventType.ConfirmIssue:
			GuidePointerCtrl.Inst.Hide();
			ToIssuePerform();
			break;
		case AIStateEventType.SelectUnit:
		case AIStateEventType.SelectOptionGrid:
			break;
		case AIStateEventType.VirtualMoveEnd:
		case AIStateEventType.ClickSkillBtn:
		case AIStateEventType.ClickAppendSkillBtn:
		case AIStateEventType.ClickSpecialSkillBtn:
		case AIStateEventType.CancelReadyAttack:
			break;
		}
	}

	protected virtual void ToIssuePerform()
	{
		SelectGridManager.inst.RecycleAll();
		_unit.SetPosTeleportEnd();
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
	}
}
