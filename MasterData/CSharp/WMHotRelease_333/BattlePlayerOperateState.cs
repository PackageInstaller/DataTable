using System.Collections.Generic;

public class BattlePlayerOperateState : BattleBaseState
{
	private BattleUnitSelectCtrl _unitSelect = new BattleUnitSelectCtrl();

	private BaseUnitCtrl _selectedUnit;

	private const float DelayAfterFocus = 0.1f;

	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		_unitSelect.RegistEvent();
		_unitSelect.RegistCallBack(SelectEvent);
		CheckSelectSelfUnit();
	}

	public override void End()
	{
		_unitSelect.ClearEvent();
		_unitSelect.Clear();
		OnClearSelect();
		RunType = StateRunType.End;
	}

	private void CheckSelectSelfUnit()
	{
		List<BaseUnitCtrl> allUnitByType = UnitManager.Inst.GetAllUnitByType(RoundManager.inst.CurCorpsTurn.forces);
		bool flag = true;
		bool flag2 = true;
		for (int i = 0; i < allUnitByType.Count; i++)
		{
			if (allUnitByType.get_Item(i).UnitAI.AlreadyActed || allUnitByType.get_Item(i).model.IsDead)
			{
				flag = false;
				break;
			}
			if (!allUnitByType.get_Item(i).model.IsSummoned)
			{
				flag2 = false;
			}
		}
		if (!UndoCtrl.inst.IsUndoToPlayerOperateState() && (!flag || flag2))
		{
			AutoSelectOneSelfActiveUnit();
			return;
		}
		BaseBattleScene.inst.SkillShow.ShowEnd();
		GameCamera.inst.RevertLookAtAndZoomIn(null);
		BattleUI.inst.SelectUnitUIAnim.ShowNoSelectUnitUI();
		if (allUnitByType.Count > 0 && !GameCamera.inst.isInDrag && RoundManager.inst.CurRound != 1)
		{
			GameCamera.inst.LookAtSmooth(allUnitByType.get_Item(0).transform.position);
		}
		if (UnitManager.Inst.GetAliveCountByUnitForce(RoundManager.inst.CurCorpsTurn.forces) == 0)
		{
			GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.ChangeTurnState, null);
			End();
		}
	}

	private void SelectEvent(UnitSelectEventType type, object data, GridVector clickPos)
	{
		switch (type)
		{
		case UnitSelectEventType.Unit:
		{
			BaseUnitCtrl baseUnitCtrl = data as BaseUnitCtrl;
			if (_selectedUnit == null)
			{
				BattleUI.inst.SelectUnitUIAnim.HideNoSelectUnitUI();
				OnSeletUnit(baseUnitCtrl, autoSelect: false);
				break;
			}
			if (baseUnitCtrl.model.dynamicId == _selectedUnit.model.dynamicId)
			{
				PlayVoice();
				break;
			}
			SelectUnitEventParam selectUnitEventParam = new SelectUnitEventParam();
			selectUnitEventParam.SelectUnit = baseUnitCtrl;
			selectUnitEventParam.ClickGrid = clickPos;
			_selectedUnit.UnitAI.SetAIStateEvent(AIStateEventType.SelectUnit, selectUnitEventParam);
			break;
		}
		case UnitSelectEventType.OptionGrid:
		{
			SelectOptionGridEventParam selectOptionGridEventParam = new SelectOptionGridEventParam();
			selectOptionGridEventParam.SelectGrid = data as BaseSelectGrid;
			_selectedUnit.UnitAI.SetAIStateEvent(AIStateEventType.SelectOptionGrid, selectOptionGridEventParam);
			break;
		}
		case UnitSelectEventType.NormalGrid:
		{
			SelectNormalGridEventParam selectNormalGridEventParam = new SelectNormalGridEventParam();
			selectNormalGridEventParam.SelectGrid = data as MapGridItemCtrl;
			SelectNormalGridEventParam param = selectNormalGridEventParam;
			if ((object)_selectedUnit != null)
			{
				_selectedUnit.UnitAI.SetAIStateEvent(AIStateEventType.ClickNormalGrid, param);
			}
			break;
		}
		case UnitSelectEventType.Blank:
			if ((object)_selectedUnit != null)
			{
				_selectedUnit.UnitAI.SetAIStateEvent(AIStateEventType.ClickBlank, null);
			}
			break;
		}
	}

	private void OnSeletUnit(BaseUnitCtrl unit, bool autoSelect)
	{
		if (autoSelect)
		{
			CheckAutoBattleChangeEvtParam eventParamData = BattleDataPool.Inst.GetEventParamData<CheckAutoBattleChangeEvtParam>();
			BattleEventSystem.Inst.DispatchEvent(136, eventParamData);
			if (eventParamData.isTrigger || BattleAutoCtrl.inst.isAutoOnUI)
			{
				return;
			}
		}
		BattleTimeScale.inst.Play();
		_selectedUnit = unit;
		if (_selectedUnit.model.ArmySoldier == ArmySoldier.Barbette && autoSelect)
		{
			_selectedUnit.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AISearchState));
			return;
		}
		BattleUI.inst.BtnAutoBattle.SetActive(value: false);
		if (_selectedUnit.UnitAI.AlreadyActed || _selectedUnit.model.unitForcesData != RoundManager.inst.CurCorpsTurn || _selectedUnit.model.isBlock || _selectedUnit.model.ArmySoldier == ArmySoldier.Barbette)
		{
			OnEnterStaticSelect();
		}
		else
		{
			OnEnterTeleport();
		}
	}

	private void OnEnterTeleport()
	{
		BattleUI.inst.ShowClickBlankBackToBattleTip(show: true);
		_selectedUnit.UnitAI.PlaySelectAnimation();
		GameCamera.inst.LookAtSmooth(_selectedUnit.transform.position);
		_selectedUnit.view.ShowEffect(EffectDefine.EffectType.Ready);
		MapLightCtrl.inst.LightOnForRole(_selectedUnit);
		_selectedUnit.UnitAI.ShowSelectGrid();
		_selectedUnit.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AITeleportState));
		_selectedUnit.OnReady();
		PlayVoice();
		PathIndicator.inst.SetView(_selectedUnit.view);
		_selectedUnit.view.showPathIndicator = true;
		MapCtrl.inst.selectGrids.GetByPos(_selectedUnit.model.OriginPos)?.SetGridStyle(MapGridType.VirtualMoveOrigin);
		BattleEventParam.OnlyUnitIdEvtParam.dynamicId = _selectedUnit.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(80, BattleEventParam.OnlyUnitIdEvtParam);
		UnitHelper.RefreshEnemiesDangerSign(_selectedUnit);
	}

	private void OnEnterStaticSelect()
	{
		MapLightCtrl.inst.LightOnForRole(_selectedUnit);
		_selectedUnit.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIStaticSelectState));
		_selectedUnit.UnitAI.ShowSelectGrid();
		PlayVoice();
	}

	private void OnDeseletUnit()
	{
		if (!(_selectedUnit == null))
		{
			if (_selectedUnit.UnitAI.State == AIState.AIStaticSelectState || !UnitForcesManager.Inst.IsPlayerFriend(_selectedUnit.model.unitForce))
			{
				OnLeaveStaticSelect();
			}
			else
			{
				OnLeaveTeleport();
			}
			_selectedUnit = null;
			BattleUI.inst.BtnAutoBattle.SetActive(value: true);
		}
	}

	private void OnClearSelect()
	{
		if (!(_selectedUnit == null))
		{
			if (_selectedUnit.UnitAI.State == AIState.AIStaticSelectState || !UnitForcesManager.Inst.IsPlayerFriend(_selectedUnit.model.unitForce))
			{
				ClearStaticSelect();
			}
			else
			{
				ClearSelectShow();
			}
			_selectedUnit = null;
		}
	}

	private void OnLeaveTeleport()
	{
		ClearSelectShow();
		_selectedUnit.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIIdleState));
	}

	private void OnLeaveStaticSelect()
	{
		ClearStaticSelect();
		_selectedUnit.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIIdleState));
	}

	private void ClearSelectShow()
	{
		MapLightCtrl.inst.LightOffForRole();
		SelectGridManager.inst.SetMaskRevertState(maskRevert: true);
		MapCtrl.inst.selectGrids.RecycleAll();
		_selectedUnit.model.UpdateClickState(canClick: true);
		PathIndicator.inst.Hide();
		_selectedUnit.view.showPathIndicator = false;
		BattleEventParam.BattleVirtualMoveStateEndParam.DynamicId = _selectedUnit.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(37, BattleEventParam.BattleVirtualMoveStateEndParam);
		UnitManager.Inst.SetAllUnitsHpBarState(show: true);
		GameCamera.inst.StopFollow();
		UnitHelper.HideEnemiesDangerSign();
		BattleUI.inst.ShowClickBlankBackToBattleTip(show: false);
	}

	private void ClearStaticSelect()
	{
		MapLightCtrl.inst.LightOffForRole();
		MapCtrl.inst.selectGrids.RecycleAll();
		_selectedUnit.model.UpdateClickState(canClick: true);
		GameCamera.inst.StopFollow();
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		switch (eventType)
		{
		case BattleStateEventType.OnClickNextTurn:
			OnClickNextTurn();
			break;
		case BattleStateEventType.CurrentUnitDeselect:
			BattleUI.inst.SelectUnitUIAnim.ShowNoSelectUnitUI();
			OnDeseletUnit();
			break;
		case BattleStateEventType.ChangeSelectUnit:
			OnChangeSelectUnit((param as OneUnitEventParam).Unit);
			break;
		case BattleStateEventType.OptionEnd:
			End();
			break;
		case BattleStateEventType.SelectSkillTarget:
		case BattleStateEventType.SelectSkillGridTarget:
		case BattleStateEventType.SelectAttackTarget:
			break;
		}
	}

	private void OnChangeSelectUnit(BaseUnitCtrl newUnit)
	{
		if (newUnit.model.IsEnemyForce(_selectedUnit.model))
		{
			BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		}
		OnDeseletUnit();
		OnSeletUnit(newUnit, autoSelect: false);
		_unitSelect.ClearSelectInfo();
	}

	protected void PlayVoice()
	{
		PlayVoiceUtil.PlayVoiceOnSelectUnitInBattle(_selectedUnit.model.cardId, _selectedUnit.model.skinId);
	}

	private void OnClickNextTurn()
	{
		foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in UnitManager.Inst.DicUnits)
		{
			if (dicUnit.Value.model.unitForcesData == RoundManager.inst.CurCorpsTurn && !dicUnit.Value.UnitAI.AlreadyActed)
			{
				AlertManager.ShowModal(WMClientLanguage.GetString("Key80"), () =>
				{
					BattleUI.inst.HideMonsterInfoMini();
					BeforeChangeTurn();
					End();
				}, null, string.Empty, string.Empty);
				return;
			}
		}
		GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.ChangeTurnState, null);
		End();
	}

	private void BeforeChangeTurn()
	{
		PerformData battleData = BattleDataPool.Inst.GetBattleData<PerformData>();
		List<BaseUnitCtrl> allAliveUnitInCorps = UnitManager.Inst.GetAllAliveUnitInCorps(RoundManager.inst.CurCorpsTurn);
		for (int i = 0; i < allAliveUnitInCorps.Count; i++)
		{
			if (!allAliveUnitInCorps.get_Item(i).UnitAI.AlreadyActed && !allAliveUnitInCorps.get_Item(i).model.IsSummoned)
			{
				allAliveUnitInCorps.get_Item(i).UnitAI.SetActed();
				BattleUnitActEndAddBuff battleUnitActEndAddBuff = new BattleUnitActEndAddBuff();
				battleUnitActEndAddBuff.Type = PerformProcessType.Idle;
				battleUnitActEndAddBuff.ProcessAttacker = allAliveUnitInCorps.get_Item(i);
				battleUnitActEndAddBuff.Attacker = allAliveUnitInCorps.get_Item(i);
				battleUnitActEndAddBuff.PerformData = battleData;
				BattleEventSystem.Inst.DispatchEvent(91, battleUnitActEndAddBuff);
				if (!DamageCheck.CheckTargetDefeat(battleData, allAliveUnitInCorps.get_Item(i)))
				{
					BattleUnitActEndEvtParam battleUnitActEndEvtParam = new BattleUnitActEndEvtParam();
					battleUnitActEndEvtParam.dynamicId = allAliveUnitInCorps.get_Item(i).model.dynamicId;
					battleUnitActEndEvtParam.Type = PerformProcessType.Idle;
					battleUnitActEndEvtParam.PerformData = battleData;
					BattleEventSystem.Inst.DispatchEvent(15, battleUnitActEndEvtParam);
					BattleUnitActEndAddBuff battleUnitActEndAddBuff2 = new BattleUnitActEndAddBuff();
					battleUnitActEndAddBuff2.Type = PerformProcessType.Idle;
					battleUnitActEndAddBuff2.PerformData = battleData;
					battleUnitActEndAddBuff2.ProcessAttacker = allAliveUnitInCorps.get_Item(i);
					battleUnitActEndAddBuff2.Attacker = allAliveUnitInCorps.get_Item(i);
					BattleEventSystem.Inst.DispatchEvent(85, battleUnitActEndAddBuff2);
				}
			}
		}
		if (battleData.GetPerformList().Count > 0)
		{
			GameCtrl.inst.ClearStateQueue();
			GameCtrl.inst.AddStateToQueue(BattleStateType.PerformState, battleData);
			GameCtrl.inst.AddStateToQueue(BattleStateType.EndCheckState, battleData);
			GameCtrl.inst.AddStateToQueue(BattleStateType.SelectUnitState, null);
		}
		else
		{
			BattleDataPool.Inst.ClearBattleData(battleData);
			GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.SelectUnitState, null);
		}
	}

	private void AutoSelectOneSelfActiveUnit()
	{
		BaseUnitCtrl next = UnitManager.Inst.GetNextAliveActiveUnit(RoundManager.inst.CurCorpsTurn, GameCamera.inst.GetCurFocusPos());
		BaseBattleScene.inst.SkillShow.ShowEnd();
		GameCamera.inst.RevertLookAtAndZoomIn(() =>
		{
			if (next != null)
			{
				BattleEventParam.AutoSelectSelfUnitParam.willSelectUnit = next;
				BattleEventParam.AutoSelectSelfUnitParam.interruptSelect = false;
				BattleEventSystem.Inst.DispatchEvent(125, BattleEventParam.AutoSelectSelfUnitParam);
				if (!BattleEventParam.AutoSelectSelfUnitParam.interruptSelect)
				{
					BattleUI.inst.SelectUnitUIAnim.HideNoSelectUnitUI();
					BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
					GameCamera.inst.LookAtSmooth(next.transform.position, () =>
					{
						OnSeletUnit(next, autoSelect: true);
					});
				}
			}
			else
			{
				BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
				BaseUnitCtrl nextSelfAttackableDecoration = AutoSelectOneAttackableDecoration(RoundManager.inst.CurCorpsTurn.forces);
				if (nextSelfAttackableDecoration == null)
				{
					GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.ChangeTurnState, null);
					End();
				}
				else
				{
					GameCamera.inst.LookAtSmooth(nextSelfAttackableDecoration.transform.position, () =>
					{
						WMTimer.Delay(0.1f, () =>
						{
							nextSelfAttackableDecoration.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AISearchState));
						}, useRealTime: false, BaseBattleScene.inst);
					});
				}
			}
		});
	}

	private BaseUnitCtrl AutoSelectOneAttackableDecoration(UnitForces force)
	{
		List<BaseUnitCtrl> activeAttackableDecorations = UnitManager.Inst.GetActiveAttackableDecorations(force);
		if (activeAttackableDecorations.Count == 0)
		{
			return null;
		}
		GridVector gridVector = activeAttackableDecorations.get_Item(0).model.pos;
		BaseUnitCtrl result = activeAttackableDecorations.get_Item(0);
		for (int i = 1; i < activeAttackableDecorations.Count; i++)
		{
			GridVector pos = activeAttackableDecorations.get_Item(i).model.pos;
			if (gridVector.x > pos.x)
			{
				gridVector = pos;
				result = activeAttackableDecorations.get_Item(i);
			}
			else if (gridVector.x == pos.x && gridVector.y > pos.y)
			{
				gridVector = pos;
				result = activeAttackableDecorations.get_Item(i);
			}
		}
		return result;
	}
}
