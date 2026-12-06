using UnityEngine;

public class AIReadyAttackState : AIBaseState
{
	protected BaseUnitCtrl _currentTarget;

	protected PerformData _performParam;

	protected AIState _returnState = AIState.None;

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		BaseUnitCtrl baseUnitCtrl = param.TargetStateParam as BaseUnitCtrl;
		_returnState = param.ReturnState;
		_currentTarget = baseUnitCtrl;
		_unit.view.PlayReady(baseUnitCtrl);
		_unit.view.FaceToTarget(baseUnitCtrl);
		ShowAttackRightNow(baseUnitCtrl, param.clickPos);
		_unit.RefreshSetCannotAttackSign();
	}

	public override void End()
	{
		BattleUI.inst.SelectUnitUIAnim.HideReadyAttackBtnUI();
		if ((object)_currentTarget != null)
		{
			_currentTarget.SetAttackSelectState(select: false, _unit, attackBack: false, GridVector.zero);
		}
		_currentTarget = null;
		_performParam = null;
		_returnState = AIState.None;
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		case AIStateEventType.ClickBlank:
		case AIStateEventType.CancelReadyAttack:
			OnCancelPerform();
			_ai.PlaySelectAnimation();
			BattleUI.inst.SelectUnitUIAnim.HideReadyAttackUI();
			_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
			break;
		case AIStateEventType.ConfirmAttack:
			ToAttackPerform();
			break;
		case AIStateEventType.SelectUnit:
		{
			SelectUnitEventParam selectUnitEventParam = param as SelectUnitEventParam;
			BaseUnitCtrl selectUnit = selectUnitEventParam.SelectUnit;
			_currentTarget.view.HideVirtualBloodBar();
			_unit.view.HideVirtualBloodBar();
			SelectUnit(selectUnit, selectUnitEventParam.ClickGrid);
			break;
		}
		case AIStateEventType.SelectOptionGrid:
		{
			BaseSelectGrid selectGrid = (param as SelectOptionGridEventParam).SelectGrid;
			SelectOptionGrid(selectGrid);
			break;
		}
		case AIStateEventType.VirtualMoveEnd:
		case AIStateEventType.ClickSkillBtn:
		case AIStateEventType.ClickAppendSkillBtn:
		case AIStateEventType.ClickSpecialSkillBtn:
		case AIStateEventType.CancelReadyIssue:
		case AIStateEventType.ConfirmIssue:
			break;
		}
	}

	protected virtual void SelectOptionGrid(BaseSelectGrid selectGridCtrl)
	{
		if (selectGridCtrl.gridType == MapGridType.Walkable || selectGridCtrl.gridType == MapGridType.VirtualMoveOrigin)
		{
			OnCancelPerform();
			AIState followingState = ((_returnState != AIState.None) ? _returnState : AIState.AITeleportState);
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIVirtualMoveState, selectGridCtrl.pos, followingState);
			setAIStateParam.isGridVector = true;
			setAIStateParam.clickPos = selectGridCtrl.pos;
			_ai.SetNextState(setAIStateParam);
		}
	}

	protected void ShowAttackRightNow(BaseUnitCtrl temp, GridVector hitPos)
	{
		if ((object)_currentTarget != null)
		{
			_currentTarget.SetAttackSelectState(select: false, _unit, attackBack: false, hitPos);
		}
		_currentTarget = temp;
		_currentTarget.SetAttackSelectState(select: true, _unit, attackBack: false, hitPos);
		float num = 0f;
		float num2 = 0f;
		_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
			_performParam.PreviewUnits.get_Item(_unit.model.dynamicId).RefreshAttribute(_unit);
			num = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.WeaponForce);
			num2 = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.Defense);
			_performParam.TryAddPreviewUnit(temp);
			BattleUI.inst.SelectUnitUIAnim.ShowReadyAttackUI(_unit, num, num2, temp, _performParam, isRepair: false);
			return;
		}
		bool isRepair = false;
		if (_unit.model.ArmySoldier == ArmySoldier.RepairVehicle || _unit.model.ArmySoldier == ArmySoldier.AirTransport)
		{
			if (_performParam == null)
			{
				num = (int)_unit.model.WeaponForce;
				num2 = (int)_unit.model.Defense;
				_performParam = ReadyRepairComponent.PrepareRepair(_unit, _currentTarget);
			}
			else
			{
				_performParam.PreviewUnits.get_Item(_unit.model.dynamicId).RefreshAttribute(_unit);
				num = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.WeaponForce);
				num2 = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.Defense);
				ReadyRepairComponent.PrepareRepair(_performParam, _unit, _currentTarget);
			}
			isRepair = true;
		}
		else if (_performParam == null)
		{
			num = (int)_unit.model.WeaponForce;
			num2 = (int)_unit.model.Defense;
			_performParam = ReadyAttackComponent.PrepareAttack(_unit, _currentTarget, hitPos);
		}
		else
		{
			_performParam.PreviewUnits.get_Item(_unit.model.dynamicId).RefreshAttribute(_unit);
			num = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.WeaponForce);
			num2 = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.Defense);
			ReadyAttackComponent.PrepareAttack(_performParam, _unit, _currentTarget, hitPos);
		}
		BattleUI.inst.SelectUnitUIAnim.ShowReadyAttackUI(_unit, num, num2, temp, _performParam, isRepair);
	}

	protected void ShowHadReplaceTargetAttack(BaseUnitCtrl temp, GridVector hitPos)
	{
		float num = 0f;
		float num2 = 0f;
		_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
			_performParam.PreviewUnits.get_Item(_unit.model.dynamicId).RefreshAttribute(_unit);
			num = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.WeaponForce);
			num2 = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.Defense);
			_performParam.TryAddPreviewUnit(temp);
			BattleUI.inst.SelectUnitUIAnim.ShowReadyAttackUI(_unit, num, num2, temp, _performParam, isRepair: false);
			return;
		}
		if (_performParam == null)
		{
			_performParam = new PerformData();
		}
		_performParam.TryAddPreviewUnit(_unit);
		ExchangeUnitPosData exchangeUnitPosData = ReplaceAttackedFriendLogic.ExchangeUnitPosData(_performParam, _currentTarget, temp);
		exchangeUnitPosData.PreExcute();
		_performParam.AppendPerform(exchangeUnitPosData);
		if ((object)_currentTarget != null)
		{
			_currentTarget.SetAttackSelectState(select: false, _unit, attackBack: false, hitPos);
		}
		_currentTarget = temp;
		_currentTarget.SetAttackSelectState(select: true, _unit, attackBack: false, hitPos);
		num = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.WeaponForce);
		num2 = _performParam.PreviewUnits.get_Item(_unit.model.dynamicId).AttributeDic.get_Item(AttributeType.Defense);
		ReadyAttackComponent.PrepareAttack(_performParam, _unit, _currentTarget, hitPos);
		BattleUI.inst.SelectUnitUIAnim.ShowReadyAttackUI(_unit, num, num2, temp, _performParam, isRepair: false);
	}

	protected virtual void SelectUnit(BaseUnitCtrl temp, GridVector clickPos)
	{
		OnCancelPerform();
		if (temp.CanBeAttackedRightNow(clickPos))
		{
			_unit.view.PlayReady(temp);
			_unit.view.FaceToTarget(temp);
			ShowAttackRightNow(temp, clickPos);
		}
		else if (temp.CanBeAttacked(clickPos))
		{
			AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AIVirtualMoveState, temp, AIState.AIReadyAttackState, temp);
			setAIStateParam.ReturnState = _returnState;
			setAIStateParam.clickPos = clickPos;
			_ai.SetNextState(setAIStateParam);
		}
		else
		{
			_unit.RevertPosAndFaceToOrigin();
			OneUnitEventParam oneUnitEventParam = new OneUnitEventParam();
			oneUnitEventParam.Unit = temp;
			OneUnitEventParam param = oneUnitEventParam;
			GameCtrl.inst.SetBattleStateEvent(BattleStateEventType.ChangeSelectUnit, param);
		}
	}

	private void ToAttackPerform()
	{
		ReplaceAttackedParam eventParamData = BattleDataPool.Inst.GetEventParamData<ReplaceAttackedParam>();
		eventParamData.OriginTarget = _currentTarget;
		BattleEventSystem.Inst.DispatchEvent(109, eventParamData);
		if (eventParamData.ReplaceTarget != null)
		{
			OnCancelPerform();
			ShowHadReplaceTargetAttack(eventParamData.ReplaceTarget, eventParamData.ReplaceTarget.model.pos);
		}
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		_unit.SetPosTeleportEnd();
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		AIEventParam.SetPerformProcessParam(_unit, _performParam, PerformProcessType.Attack);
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
