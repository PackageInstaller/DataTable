public class Skill20110ReadyState : SkillNeedGridReadyState
{
	public MapGridItemCtrl _unitBeforeGrid;

	private BaseUnitCtrl _target;

	private int _range;

	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		_target = _unit;
		_unitBeforeGrid = MapGridLayout.inst.GetByPos(_unit.model.pos);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
	}

	public override void End()
	{
		base.End();
		GuidePointerCtrl.Inst.Hide();
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.ClickNormalGrid || eventType == AIStateEventType.ClickBlank || eventType == AIStateEventType.CancelReadyIssue)
		{
			OnCancelPerform();
			_ai.PlaySelectAnimation();
			SelectGridManager.inst.RecycleAll();
			_unit.UnitAI.ShowSelectGrid();
			BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: true);
			GuidePointerCtrl.Inst.Hide();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
		}
		else
		{
			base.OnStateEvent(eventType, param);
		}
	}

	private void OnSelectEnd()
	{
		MapLightCtrl.inst.LightOffForRole();
		MapCtrl.inst.selectGrids.RecycleAll();
	}
}
