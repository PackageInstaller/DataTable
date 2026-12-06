using System.Collections.Generic;
using UnityEngine;

public class SkillNeedGridReadyState : AIBaseState
{
	protected SkillInfo _skill;

	protected List<GridVector> _skillRange;

	protected bool _isActive = true;

	protected bool _dataUIOnShow;

	protected List<MapGridItemCtrl> _selectGridTarget = new List<MapGridItemCtrl>();

	protected AIState _returnState = AIState.AITeleportState;

	private PerformData _performParam;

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
		_returnState = AIState.AITeleportState;
		_skillRange = null;
		BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: false);
		_skill = null;
		_performParam = null;
		_selectGridTarget.Clear();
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
			Cancel();
			break;
		case AIStateEventType.ConfirmIssue:
			GuidePointerCtrl.Inst.Hide();
			ToIssuePerform();
			break;
		case AIStateEventType.SelectOptionGrid:
		{
			BaseSelectGrid selectGrid = (param as SelectOptionGridEventParam).SelectGrid;
			OnSelectPos(selectGrid.pos);
			break;
		}
		case AIStateEventType.SelectUnit:
		{
			SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
			GridVector clickGrid = selectUnitEventParam.ClickGrid;
			if (_skillRange.ContainsGridVector(clickGrid))
			{
				OnSelectPos(clickGrid);
			}
			else
			{
				Cancel();
			}
			break;
		}
		case AIStateEventType.VirtualMoveEnd:
		case AIStateEventType.ClickSkillBtn:
		case AIStateEventType.ClickAppendSkillBtn:
		case AIStateEventType.ClickSpecialSkillBtn:
		case AIStateEventType.CancelReadyAttack:
			break;
		}
	}

	private void Cancel()
	{
		OnCancelPerform();
		_ai.PlaySelectAnimation();
		SelectGridManager.inst.RecycleAll();
		_unit.UnitAI.ShowSelectGrid();
		_ai.FindVirtualTargets();
		BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: true);
		GuidePointerCtrl.Inst.Hide();
		_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
	}

	protected void OnSelectPos(GridVector pos)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		if (byPos == null || _selectGridTarget.Contains(byPos))
		{
			return;
		}
		_selectGridTarget.Clear();
		_selectGridTarget.Add(byPos);
		OnCancelPerform();
		_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
			SelectGridEffect(byPos);
		}
		else
		{
			if (_performParam == null)
			{
				_performParam = ReadyGridIssueComponent.PrepareIssue(_unit, _selectGridTarget, _skill.skBase.ID);
			}
			else
			{
				ReadyGridIssueComponent.PrepareIssue(_performParam, _unit, _selectGridTarget, _skill.skBase.ID);
			}
			SelectGridEffect(byPos);
		}
	}

	private void SelectGridEffect(MapGridItemCtrl gridTarget)
	{
		if (HotApp.inst.IsEditor)
		{
			Debug.LogError("当前选中技能目标格子 :" + gridTarget.data.pos);
		}
		GuidePointerCtrl.Inst.Hide();
		GuidePointerCtrl.Inst.ShowClickGrid(gridTarget.data.pos);
		_unit.ChangeFaceToByTargetPos(gridTarget.data.pos);
	}

	private void ToIssuePerform()
	{
		if (_selectGridTarget.Count == 0)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key81"));
			return;
		}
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

	protected void OnCancelPerform()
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
}
