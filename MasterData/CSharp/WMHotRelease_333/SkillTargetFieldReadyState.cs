using System.Collections.Generic;
using UnityEngine;

public class SkillTargetFieldReadyState : AIBaseState
{
	protected SkillInfo _skill;

	protected List<GridVector> _skillRange;

	protected bool _isActive = true;

	protected BaseUnitCtrl _centerTarget;

	protected List<BaseUnitCtrl> _selectUnitTarget = new List<BaseUnitCtrl>();

	protected AIState _returnState = AIState.AITeleportState;

	private string _skillRangeStr;

	private List<GridVector> _rangeGrids;

	private PerformData _performParam;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		Dictionary<string, object> dictionary = param.TargetStateParam as Dictionary<string, object>;
		_isActive = bool.Parse(dictionary.get_Item("IsActive").ToString());
		_skill = dictionary.get_Item("SkillInfo") as SkillInfo;
		_returnState = param.ReturnState;
		_skillRangeStr = _skill.skBase.SkillReadyStateParam;
		_rangeGrids = MapGridRange.CalcRange(_skillRangeStr);
		_skillRange = _unit.ShowSkillRange(_skill);
		GameCamera.inst.LookAtSmooth(_unit.transform.position);
		BattleUI.inst.SelectUnitUIAnim.ShowReadyIssueUI(_skill);
		BattleUI.inst.ShowSkillReadyUIEff();
	}

	public override void End()
	{
		_returnState = AIState.AITeleportState;
		_skillRange = null;
		BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: false);
		BattleUI.inst.SelectUnitUIAnim.HideIssueDataUI(_skill.skBase.SkillType);
		_skill = null;
		_performParam = null;
		if (_selectUnitTarget.Count > 0 && _selectUnitTarget.get_Item(0) != null)
		{
			_selectUnitTarget.get_Item(0).SetSkillSelectState(select: false, _unit, _skill, null);
		}
		_selectUnitTarget.Clear();
		BattleUI.inst.HideSkillReadyUIEff();
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
		case AIStateEventType.CancelReadyIssue:
			OnCancel();
			break;
		case AIStateEventType.ConfirmIssue:
			GuidePointerCtrl.Inst.Hide();
			ToIssuePerform();
			break;
		case AIStateEventType.SelectOptionGrid:
			break;
		case AIStateEventType.SelectUnit:
			SelectUnitWhenIssueReady(param);
			break;
		case AIStateEventType.VirtualMoveEnd:
		case AIStateEventType.ClickSkillBtn:
		case AIStateEventType.ClickAppendSkillBtn:
		case AIStateEventType.ClickSpecialSkillBtn:
		case AIStateEventType.CancelReadyAttack:
			break;
		}
	}

	private void OnCancel()
	{
		if (_centerTarget == null)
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
			OnCancelPerform();
			_centerTarget = null;
			_skillRange = _unit.ShowSkillRange(_skill);
			GameCamera.inst.LookAtSmooth(_unit.transform.position);
		}
		_selectUnitTarget.Clear();
	}

	protected virtual bool SelectUnitWhenIssueReady(AIEventParam param)
	{
		SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
		BaseUnitCtrl selectUnit = selectUnitEventParam.SelectUnit;
		GridVector clickGrid = selectUnitEventParam.ClickGrid;
		if (selectUnit.CanBeSkillSelected(clickGrid))
		{
			OnCancelPerform();
			OnSelectTarget(selectUnit, selectUnitEventParam.ClickGrid);
		}
		return true;
	}

	protected void OnSelectTarget(BaseUnitCtrl tempTarget, GridVector clickPos)
	{
		if (!(tempTarget != null))
		{
			return;
		}
		_centerTarget = tempTarget;
		_selectUnitTarget.Clear();
		if (tempTarget.model.dynamicId != _unit.model.dynamicId)
		{
			_unit.view.FaceToTarget(clickPos);
		}
		IndicatorDir dir = ((_unit.model.faceTo != FaceTo.Right) ? IndicatorDir.Left : IndicatorDir.Right);
		_unit.model.ChangeIndicatorDir(dir);
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _rangeGrids, clickPos, isNeedTarget: false);
		_selectUnitTarget.AddRange(skillTargets);
		_selectUnitTarget.Add(tempTarget);
		_skillRange = SkillIndicator.ShowSecondSkillRange(_unit, _skill.skBase, _selectUnitTarget, dir, clickPos, _rangeGrids);
		OnCancelPerform();
		_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
		}
		else if (_performParam == null)
		{
			_performParam = ReadyIssueComponent.PrepareIssue(_unit, _selectUnitTarget, _skill, null, clickPos);
		}
		else
		{
			ReadyIssueComponent.PrepareIssue(_performParam, _unit, _selectUnitTarget, _skill, null, clickPos);
		}
	}

	private void OnCancelPerform()
	{
		if (_performParam != null)
		{
			_performParam.Cancel();
		}
		if (_performParam != null)
		{
			_performParam.Clear();
		}
		_performParam = null;
	}

	protected virtual void ToIssuePerform()
	{
		if (_selectUnitTarget.Count == 0)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key81"));
			return;
		}
		List<BaseUnitCtrl> canBeSkillSelectedUnits = UnitSignCtrl.inst.canBeSkillSelectedUnits;
		for (int i = 0; i < canBeSkillSelectedUnits.Count; i++)
		{
			if (!_selectUnitTarget.Contains(canBeSkillSelectedUnits.get_Item(i)))
			{
				BattleMask.inst.PrepareDark(canBeSkillSelectedUnits.get_Item(i).view);
				BattleMask.inst.CancelPrepareLit(canBeSkillSelectedUnits.get_Item(i).view);
			}
		}
		BattleMask.inst.BakeWithActor(_unit.view);
		SelectGridManager.inst.SetMaskRevertState(maskRevert: false);
		SelectGridManager.inst.RecycleAll();
		_unit.SetPosTeleportEnd();
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		if (_skill.skBase.isReckonInAction)
		{
			AIEventParam.SetPerformProcessParam(_unit, _performParam, PerformProcessType.Skill, _skill);
		}
		else
		{
			AIEventParam.CommandSetPerformProcessParam(_unit, _performParam, PerformProcessType.Skill, _skill);
		}
	}
}
