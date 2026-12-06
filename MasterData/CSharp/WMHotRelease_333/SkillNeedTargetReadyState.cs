using System.Collections.Generic;
using UnityEngine;

public class SkillNeedTargetReadyState : AIBaseState
{
	protected SkillInfo _skill;

	protected List<GridVector> _skillRange;

	protected bool _isActive = true;

	protected List<BaseUnitCtrl> _selectUnitTarget = new List<BaseUnitCtrl>();

	protected AIState _returnState = AIState.AITeleportState;

	private GridVector _clickPos;

	private PerformData _performParam;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		Dictionary<string, object> dictionary = param.TargetStateParam as Dictionary<string, object>;
		_isActive = bool.Parse(dictionary.get_Item("IsActive").ToString());
		_skill = dictionary.get_Item("SkillInfo") as SkillInfo;
		_returnState = param.ReturnState;
		_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		_skillRange = _unit.ShowSkillRange(_skill);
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
			OnCancelPerform();
			_ai.PlaySelectAnimation();
			SelectGridManager.inst.RecycleAll();
			_unit.UnitAI.ShowSelectGrid();
			BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: true);
			GuidePointerCtrl.Inst.Hide();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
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

	protected virtual bool SelectUnitWhenIssueReady(AIEventParam param)
	{
		SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
		BaseUnitCtrl selectUnit = selectUnitEventParam.SelectUnit;
		GridVector clickGrid = selectUnitEventParam.ClickGrid;
		if (_skill.skBase.IsNeedTarget && selectUnit.CanBeSkillSelected(clickGrid))
		{
			OnSelectTarget(selectUnit, clickGrid);
		}
		return true;
	}

	protected virtual void InitSelectUnit()
	{
		SkillBase skBase = _skill.skBase;
		if (!skBase.IsNeedTarget)
		{
			return;
		}
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		list.AddRange(SkillTargetsHelper.GetSkillTargets(_unit.model, skBase, _unit.model.pos));
		BaseUnitCtrl baseUnitCtrl = null;
		BaseUnitCtrl baseUnitCtrl2 = null;
		BaseUnitCtrl baseUnitCtrl3 = null;
		int num = int.MaxValue;
		BaseUnitCtrl baseUnitCtrl4 = null;
		GridVector pos = _unit.model.pos;
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl5 = list.get_Item(i);
			if (!MapCtrl.inst.IsGridVisible(baseUnitCtrl5.model))
			{
				continue;
			}
			int num2 = _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl5.model.pos);
			if (num < num2)
			{
				continue;
			}
			num = num2;
			baseUnitCtrl4 = baseUnitCtrl5;
			GridVector pos2 = baseUnitCtrl5.model.pos;
			if (pos2.y == pos.y)
			{
				if ((_unit.view.GetVirtualFaceTo() == FaceTo.Right && pos2.x > pos.x) || (_unit.view.GetVirtualFaceTo() == FaceTo.Left && pos2.x < pos.x))
				{
					baseUnitCtrl = baseUnitCtrl5;
				}
				else
				{
					baseUnitCtrl2 = baseUnitCtrl5;
				}
			}
			else
			{
				baseUnitCtrl3 = baseUnitCtrl5;
			}
		}
		if (baseUnitCtrl != null && baseUnitCtrl.model.pos.ManhattanDistanceTo(pos) == num)
		{
			baseUnitCtrl4 = baseUnitCtrl;
		}
		else
		{
			baseUnitCtrl4 = ((!(baseUnitCtrl3 != null) || baseUnitCtrl3.model.pos.ManhattanDistanceTo(pos) != num) ? baseUnitCtrl2 : baseUnitCtrl3);
		}
		if (baseUnitCtrl4 != null)
		{
			OnSelectTarget(baseUnitCtrl4, FindTargetHelper.FindNearestHitPos(baseUnitCtrl4.model, _unit.model.pos));
		}
	}

	protected void OnSelectTarget(BaseUnitCtrl tempTarget, GridVector clickPos)
	{
		_clickPos = clickPos;
		if (!(tempTarget != null))
		{
			return;
		}
		if (_selectUnitTarget.Count > 0)
		{
			_selectUnitTarget.get_Item(0)?.SetSkillSelectState(select: false, _unit, _skill, clickPos);
		}
		_selectUnitTarget.Clear();
		_selectUnitTarget.Add(tempTarget);
		_selectUnitTarget.get_Item(0).SetSkillSelectState(select: true, _unit, _skill, clickPos);
		if (tempTarget.model.dynamicId != _unit.model.dynamicId)
		{
			_unit.view.FaceToTarget(tempTarget.model.pos);
		}
		OnCancelPerform();
		_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
			_performParam.TryAddPreviewUnit(tempTarget);
			ShowIssueDataUI(tempTarget, _performParam);
		}
		else
		{
			if (_performParam == null)
			{
				_performParam = ReadyIssueComponent.PrepareIssue(_unit, _selectUnitTarget, _skill, null, clickPos);
			}
			else
			{
				ReadyIssueComponent.PrepareIssue(_performParam, _unit, _selectUnitTarget, _skill, null, clickPos);
			}
			ShowIssueDataUI(tempTarget, _performParam);
		}
	}

	private void ShowIssueDataUI(BaseUnitCtrl target, PerformData performParam)
	{
		BattleUI.inst.SelectUnitUIAnim.ShowIssueDataUI(_unit, target, _skill.skBase.SkillType, performParam);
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
		if (_skill.skBase.SkillType == SkillType.Attack)
		{
			ReplaceAttackedParam eventParamData = BattleDataPool.Inst.GetEventParamData<ReplaceAttackedParam>();
			eventParamData.OriginTarget = _selectUnitTarget.get_Item(0);
			BattleEventSystem.Inst.DispatchEvent(109, eventParamData);
			if (eventParamData.ReplaceTarget != null)
			{
				OnCancelPerform();
				_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
				if (!_unit.model.IsDead && (int)_unit.model.Hp > 0)
				{
					if (_performParam == null)
					{
						_performParam = new PerformData();
					}
					_performParam.TryAddPreviewUnit(_unit);
					BaseUnitCtrl originUnit = _selectUnitTarget.get_Item(0);
					ExchangeUnitPosData exchangeUnitPosData = ReplaceAttackedFriendLogic.ExchangeUnitPosData(_performParam, originUnit, eventParamData.ReplaceTarget);
					exchangeUnitPosData.PreExcute();
					_performParam.AppendPerform(exchangeUnitPosData);
					ReplaceAttackedFriendLogic.ExchangeUnitsLineId(originUnit, eventParamData.ReplaceTarget);
					_selectUnitTarget.Clear();
					_selectUnitTarget.Add(eventParamData.ReplaceTarget);
					ReadyIssueComponent.PrepareIssue(_performParam, _unit, _selectUnitTarget, _skill, null, _clickPos);
				}
			}
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
		}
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
