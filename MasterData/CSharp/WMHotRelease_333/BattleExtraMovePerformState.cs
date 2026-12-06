using System;
using UnityEngine;

public class BattleExtraMovePerformState : BattleBaseState
{
	private BattleUnitSelectCtrl _unitSelect = new BattleUnitSelectCtrl();

	protected BaseUnitCtrl _attacker;

	private int _oldMoveValue = -1;

	private int _newMoveValue = -1;

	public int SkillId { get; private set; } = -1;

	public int StatusId { get; private set; } = -1;

	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		try
		{
			ExtraMoveEventParam extraMoveEventParam = param as ExtraMoveEventParam;
			_attacker = extraMoveEventParam.Attacker;
			UnitHelper.RefreshEnemiesDangerSign(_attacker);
			if (_attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.SelectUnitState, null);
				End();
				return;
			}
			if (!_attacker.model.unitForcesData.CanOperate)
			{
				AIStateParam setAIStateParam = AIEventParam.GetSetAIStateParam(AIState.AISearchMoveState);
				setAIStateParam.intParam = extraMoveEventParam.MoveValue;
				_attacker.UnitAI.SetNextState(setAIStateParam);
				return;
			}
			SkillId = extraMoveEventParam.SkillId;
			StatusId = extraMoveEventParam.StatusId;
			_unitSelect.RegistEvent();
			_unitSelect.RegistCallBack(SelectEvent);
			_newMoveValue = extraMoveEventParam.MoveValue;
			_oldMoveValue = _attacker.model.MoveValue;
			_attacker.model.SetDynamic(AttributeType.MoveValue, _newMoveValue);
			BaseBattleScene.inst.SkillShow.ShowEnd();
			GameCamera.inst.RevertLookAtAndZoomIn(OnSelectUnit);
		}
		catch (Exception ex)
		{
			if (_oldMoveValue == -1)
			{
				_oldMoveValue = _attacker.model.MoveValue;
			}
			Debug.LogError("进入BattleSkill30029PerformState表演阶段出错,直接跳出该状态" + ex.ToString());
			End();
		}
	}

	public override void End()
	{
		if (UnitForcesManager.Inst.IsPlayerFriend(_attacker.model.unitForce))
		{
			OnSelectEnd();
			WMInt moveValue = _attacker.model.MoveValue;
			if ((int)moveValue != _newMoveValue)
			{
				_oldMoveValue = (int)moveValue - _newMoveValue + _oldMoveValue;
			}
			_attacker.model.SetDynamic(AttributeType.MoveValue, _oldMoveValue);
			_unitSelect.ClearEvent();
			_unitSelect.Clear();
			_oldMoveValue = -1;
			_newMoveValue = -1;
			SkillId = -1;
			StatusId = -1;
		}
		_attacker = null;
		UnitHelper.HideEnemiesDangerSign();
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		if (eventType == BattleStateEventType.OptionEnd)
		{
			End();
		}
	}

	private void OnSelectUnit()
	{
		MapLightCtrl.inst.LightOnForRole(_attacker);
		_attacker.ShowWalkableGrids();
		_attacker.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIExtraMoveTeleportState));
		PlayVoiceUtil.PlayVoiceOnSelectUnitInBattle(_attacker.model.cardId, _attacker.model.skinId);
		PathIndicator.inst.SetView(_attacker.view);
		_attacker.view.showPathIndicator = true;
		MapCtrl.inst.selectGrids.GetByPos(_attacker.model.OriginPos)?.SetGridStyle(MapGridType.VirtualMoveOrigin);
		UnitSignCtrl.inst.SetCanBeAttackUnitsHPBarState(show: true);
		BattleEventParam.OnlyUnitIdEvtParam.dynamicId = _attacker.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(80, BattleEventParam.OnlyUnitIdEvtParam);
	}

	private void OnSelectEnd()
	{
		MapLightCtrl.inst.LightOffForRole();
		SelectGridManager.inst.SetMaskRevertState(maskRevert: true);
		MapCtrl.inst.selectGrids.RecycleAll();
		_attacker.model.UpdateClickState(canClick: true);
		PathIndicator.inst.Hide();
		_attacker.view.showPathIndicator = false;
		BattleEventParam.BattleVirtualMoveStateEndParam.DynamicId = _attacker.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(37, BattleEventParam.BattleVirtualMoveStateEndParam);
		UnitManager.Inst.SetAllUnitsHpBarState(show: true);
		GameCamera.inst.StopFollow();
	}

	private void SelectEvent(UnitSelectEventType type, object data, GridVector clickPos)
	{
		switch (type)
		{
		case UnitSelectEventType.Unit:
		{
			BaseUnitCtrl baseUnitCtrl = data as BaseUnitCtrl;
			if (baseUnitCtrl.model.dynamicId == _attacker.model.dynamicId)
			{
				PlayVoiceUtil.PlayVoiceOnSelectUnitInBattle(_attacker.model.cardId, _attacker.model.skinId);
			}
			break;
		}
		case UnitSelectEventType.OptionGrid:
		{
			SelectOptionGridEventParam selectOptionGridEventParam = new SelectOptionGridEventParam();
			selectOptionGridEventParam.SelectGrid = data as BaseSelectGrid;
			_attacker.UnitAI.SetAIStateEvent(AIStateEventType.SelectOptionGrid, selectOptionGridEventParam);
			break;
		}
		case UnitSelectEventType.NormalGrid:
		case UnitSelectEventType.Blank:
			break;
		}
	}
}
