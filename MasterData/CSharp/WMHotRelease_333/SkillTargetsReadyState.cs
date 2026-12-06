using System.Collections.Generic;
using UnityEngine;

public class SkillTargetsReadyState : AIBaseState
{
	protected SkillInfo _skill;

	protected List<GridVector> _skillRange;

	protected bool _isActive = true;

	protected bool _needTarget;

	protected List<BaseUnitCtrl> _selectUnitTarget = new List<BaseUnitCtrl>();

	protected PerformData _performParam;

	protected AIState _returnState = AIState.AITeleportState;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		Dictionary<string, object> dictionary = param.TargetStateParam as Dictionary<string, object>;
		_isActive = bool.Parse(dictionary.get_Item("IsActive").ToString());
		_skill = dictionary.get_Item("SkillInfo") as SkillInfo;
		_returnState = param.ReturnState;
		if (!string.IsNullOrEmpty(_skill.skBase.SkillReadyStateParam))
		{
			_needTarget = _skill.skBase.SkillReadyStateParam == "1";
		}
		_skillRange = _unit.ShowSkillRange(_skill);
		GameCamera.inst.LookAtSmooth(_unit.transform.position);
		BattleUI.inst.SelectUnitUIAnim.ShowReadyIssueUI(_skill);
		_selectUnitTarget.Clear();
		_selectUnitTarget.AddRange(SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos));
		_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
			ShowSkillEffect(param.clickPos);
		}
		else if (!_needTarget || _selectUnitTarget.Count != 0)
		{
			GridVector clickPos = param.clickPos;
			if (_performParam == null)
			{
				_performParam = ReadyIssueComponent.PrepareIssue(_unit, _selectUnitTarget, _skill, null, clickPos);
			}
			else
			{
				ReadyIssueComponent.PrepareIssue(_performParam, _unit, _selectUnitTarget, _skill, null, clickPos);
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
		_unit.SetSkillSelectState(select: false, _unit, _skill, null);
		_returnState = AIState.AITeleportState;
		_needTarget = false;
		_isActive = true;
		_skillRange = null;
		BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: false);
		_selectUnitTarget.Clear();
		_skill = null;
		_performParam = null;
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
			BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: true);
			GuidePointerCtrl.Inst.Hide();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
			break;
		case AIStateEventType.ConfirmIssue:
			if (_needTarget && _selectUnitTarget.Count == 0)
			{
				string value = string.Empty;
				if (_skill.skBase.SkillTargets.TryGetValue(SkillTargets.FriendsOrEnmies, out value) && (value == "0" || value == "2"))
				{
					AlertManager.ShowMini(WMClientLanguage.GetString("Key1686"));
				}
				else
				{
					AlertManager.ShowMini(WMClientLanguage.GetString("Key865"));
				}
			}
			else
			{
				GuidePointerCtrl.Inst.Hide();
				ToIssuePerform();
			}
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
