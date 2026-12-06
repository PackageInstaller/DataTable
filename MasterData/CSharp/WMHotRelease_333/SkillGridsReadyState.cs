using System.Collections.Generic;
using UnityEngine;

public class SkillGridsReadyState : AIBaseState
{
	protected SkillInfo _skill;

	protected List<GridVector> _skillRange;

	protected bool _isActive = true;

	protected bool _dataUIOnShow;

	private List<MapGridItemCtrl> _selectGridTarget = new List<MapGridItemCtrl>();

	private PerformData _performParam;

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
		_selectGridTarget.Clear();
		_selectGridTarget.AddRange(SkillTargetsHelper.GetSkillGridTargets(_unit.model, _unit.model.pos, _skill.skBase));
		_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
			ShowSkillEffect(param.clickPos);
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
			ShowSkillEffect(param.clickPos);
		}
	}

	private void ShowSkillEffect(GridVector clickPos)
	{
		if (!_skill.skBase.SkillTargets.ContainsKey(SkillTargets.Self))
		{
			BattleUI.inst.ShowSkillReadyUIEff();
		}
		else
		{
			_unit.SetSkillSelectState(select: true, _unit, _skill, clickPos);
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
			if (_performParam != null)
			{
				_performParam.Cancel();
			}
			if (_performParam != null)
			{
				_performParam.Clear();
			}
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
}
