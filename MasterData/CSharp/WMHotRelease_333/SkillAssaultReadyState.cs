using System.Collections.Generic;
using UnityEngine;

public class SkillAssaultReadyState : AIBaseState
{
	private SkillInfo _skill;

	private List<GridVector> _skillRange = new List<GridVector>();

	private bool _isInSelect;

	private IndicatorDir _currentDir;

	private FaceTo _orginFaceTo;

	private Dictionary<IndicatorDir, GameObject> _selectDirUI = new Dictionary<IndicatorDir, GameObject>();

	private Dictionary<GridVector, IndicatorDir> _gridPos = new Dictionary<GridVector, IndicatorDir>();

	private Dictionary<MapGridItemCtrl, IndicatorDir> _gridDir = new Dictionary<MapGridItemCtrl, IndicatorDir>();

	protected AIState _returnState = AIState.AITeleportState;

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private GridVector _targetGrid;

	private PerformData _performData;

	public override void InitState(BaseAI rootState, BaseUnitCtrl unit, AIState state)
	{
		base.InitState(rootState, unit, state);
	}

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_orginFaceTo = _unit.view.GetVirtualFaceTo();
		Dictionary<string, object> dictionary = param.TargetStateParam as Dictionary<string, object>;
		_skill = dictionary.get_Item("SkillInfo") as SkillInfo;
		_returnState = param.ReturnState;
		GameCamera.inst.LookAtSmooth(_unit.transform.position);
		BattleUI.inst.SelectUnitUIAnim.ShowReadyIssueUI(_skill);
		ShowDirGrid();
		OnSelectDir((_unit.view.GetVirtualFaceTo() != FaceTo.Right) ? 2 : 3);
	}

	private void OnSelectDir(int dir)
	{
		if (!_isInSelect || dir != (int)_currentDir)
		{
			OnCancelPerform();
			if (_selectDirUI.ContainsKey(_currentDir))
			{
				_selectDirUI.get_Item(_currentDir).SetActive(value: true);
			}
			if (_selectDirUI.ContainsKey((IndicatorDir)dir))
			{
				_selectDirUI.get_Item((IndicatorDir)dir).SetActive(value: false);
			}
			_currentDir = (IndicatorDir)dir;
			_isInSelect = true;
			if (_currentDir == IndicatorDir.Left && _unit.view.GetVirtualFaceTo() == FaceTo.Right)
			{
				_unit.ChangeFaceTo(FaceTo.Left);
			}
			else if (_currentDir == IndicatorDir.Right && _unit.view.GetVirtualFaceTo() == FaceTo.Left)
			{
				_unit.ChangeFaceTo(FaceTo.Right);
			}
			RefreshSkillRange(_skill, (IndicatorDir)dir);
			_unit.RefreshSkillRange(_skill, (IndicatorDir)dir);
			ReadyAttack();
		}
	}

	private void OnCancel()
	{
		OnCancelPerform();
		if (_unit.view.GetVirtualFaceTo() != _orginFaceTo)
		{
			_unit.ChangeFaceTo(_orginFaceTo);
		}
		_ai.PlaySelectAnimation();
		SelectGridManager.inst.RecycleAll();
		_unit.UnitAI.ShowSelectGrid();
		_ai.FindVirtualTargets();
		BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: true);
		_ai.SetNextState(AIEventParam.GetSetAIStateParam(_returnState));
	}

	public override void End()
	{
		_returnState = AIState.AITeleportState;
		_isInSelect = false;
		BattleUI.inst.SelectUnitUIAnim.HideReadyIssueUI(isCancel: false);
		List<IndicatorDir> dirSelectList = Define.DirSelectList;
		for (int i = 0; i < dirSelectList.Count; i++)
		{
			IndicatorDir key = dirSelectList.get_Item(i);
			if (_selectDirUI.ContainsKey(key))
			{
				_selectDirUI.get_Item(key).SetActive(value: false);
			}
		}
		_gridPos.Clear();
		_gridDir.Clear();
		_targets.Clear();
		_targetGrid = null;
		_performData = null;
		RunType = StateRunType.End;
	}

	private void ShowDirGrid()
	{
		_gridPos.Clear();
		_gridDir.Clear();
		List<GridVector> dirSelectGridOffset = Define.GetDirSelectGridOffset(_unit.model.isBigUnit);
		List<IndicatorDir> dirSelectList = Define.DirSelectList;
		for (int i = 0; i < dirSelectList.Count; i++)
		{
			IndicatorDir indicatorDir = dirSelectList.get_Item(i);
			GridVector gridVector = _unit.model.pos + dirSelectGridOffset.get_Item(i);
			if (!_selectDirUI.ContainsKey(indicatorDir))
			{
				ShowOneDirGrid(gridVector, Define.ArrowAngle.get_Item(i), dirSelectList.get_Item(i));
			}
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
			if (byPos == null)
			{
				_selectDirUI.Remove(indicatorDir);
				continue;
			}
			_gridPos.Add(gridVector, indicatorDir);
			_selectDirUI.get_Item(indicatorDir).transform.position = MapGridLayout.inst.ToWorldPosWithHeight(byPos.gridPos, offsetForZFight: true);
			_selectDirUI.get_Item(indicatorDir).SetActive(value: true);
			_gridDir.Add(byPos, indicatorDir);
		}
	}

	private MapGridItemCtrl ShowOneDirGrid(GridVector pos, Vector3 arrowAngle, IndicatorDir dir)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		if (byPos == null)
		{
			return null;
		}
		GameObject gameObject = Object.Instantiate(WMResources.Load<GameObject>("UIPrefabsInMap/SelectGrid/SelectGrid_warning_fiield_dir.prefab"));
		gameObject.transform.position = MapGridLayout.inst.ToWorldPosWithHeight(byPos.gridPos, offsetForZFight: true);
		gameObject.transform.localEulerAngles = arrowAngle;
		gameObject.SetActive(value: true);
		_selectDirUI.Add(dir, gameObject);
		return byPos;
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ClickNormalGrid:
		{
			SelectNormalGridEventParam selectNormalGridEventParam = param as SelectNormalGridEventParam;
			if (_gridDir.ContainsKey(selectNormalGridEventParam.SelectGrid))
			{
				OnSelectDir((int)_gridDir.get_Item(selectNormalGridEventParam.SelectGrid));
			}
			else
			{
				OnCancel();
			}
			break;
		}
		case AIStateEventType.SelectOptionGrid:
		case AIStateEventType.ClickBlank:
			OnCancel();
			break;
		case AIStateEventType.SelectUnit:
		{
			BaseUnitCtrl selectUnit = (param as SelectUnitEventParam).SelectUnit;
			if (selectUnit.model.isBigUnit)
			{
				List<GridVector> curOccupyGrids = selectUnit.model.curOccupyGrids;
				for (int i = 0; i < curOccupyGrids.Count; i++)
				{
					MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(curOccupyGrids.get_Item(i));
					if (_gridDir.ContainsKey(byPos))
					{
						OnSelectDir((int)_gridDir.get_Item(byPos));
						break;
					}
				}
			}
			else
			{
				MapGridItemCtrl byPos2 = MapCtrl.inst.gridCtrl.GetByPos(selectUnit.model.pos);
				if (_gridDir.ContainsKey(byPos2))
				{
					OnSelectDir((int)_gridDir.get_Item(byPos2));
				}
			}
			break;
		}
		case AIStateEventType.CancelReadyIssue:
			break;
		case AIStateEventType.ConfirmIssue:
			if (!_isInSelect)
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key769"));
			}
			else
			{
				ToIssuePerform();
			}
			break;
		default:
			base.OnStateEvent(eventType, param);
			break;
		}
	}

	private void ReadyAttack()
	{
		_targets.Clear();
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		if (skillTargets.Count == 0)
		{
			return;
		}
		bool flag = false;
		BaseUnitCtrl baseUnitCtrl = null;
		_targetGrid = _unit.model.pos;
		for (int i = 0; i < _skillRange.Count; i++)
		{
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(_skillRange.get_Item(i));
			if (byPos == null)
			{
				flag = false;
				_targetGrid = null;
				continue;
			}
			if (!byPos.hasUnit)
			{
				_targetGrid = byPos.gridPos;
				flag = false;
				if (byPos.data.IsCannotStay(_unit.model))
				{
					_targetGrid = null;
				}
				continue;
			}
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
			if (skillTargets.Contains(unitCtrl))
			{
				if (!flag)
				{
					baseUnitCtrl = unitCtrl;
					break;
				}
				flag = true;
			}
			else
			{
				flag = true;
				if (byPos.data.IsCannotStay(_unit.model))
				{
					_targetGrid = null;
				}
			}
		}
		if (baseUnitCtrl != null)
		{
			_targets.Add(baseUnitCtrl);
		}
		else
		{
			Debug.LogError("没有目标");
		}
		if (baseUnitCtrl != null && _targetGrid != null)
		{
			GetPerformData();
		}
	}

	private void RefreshSkillRange(SkillInfo skillinfo, IndicatorDir dir)
	{
		_skillRange.Clear();
		ActiveSkillCtrl activeSkill = _unit.skillCtrl.GetActiveSkill(skillinfo.skBase.ID);
		_skillRange.AddRange(activeSkill.RangeGrids);
		_skillRange.OffsetPositive(_unit.model.pos);
		if (dir != IndicatorDir.Right)
		{
			for (int i = 0; i < _skillRange.Count; i++)
			{
				GridVector value = GridVectorHelper.RotateByDir(_skillRange.get_Item(i), _unit.model.pos, dir);
				_skillRange.set_Item(i, value);
			}
		}
	}

	private void GetPerformData()
	{
		(_unit.skillCtrl.GetActiveSkill(_skill.ID) as AssaultSkillCtrl).SetMoveToPos(_targetGrid);
		_performData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
		}
		else if (_performData == null)
		{
			_performData = ReadyIssueComponent.PrepareIssue(_unit, _targets, _skill, null, null);
		}
		else
		{
			ReadyIssueComponent.PrepareIssue(_performData, _unit, _targets, _skill, null, null);
		}
	}

	private void ReplaceTargetGetPerformData(BaseUnitCtrl originTarget, BaseUnitCtrl replaceTarget)
	{
		(_unit.skillCtrl.GetActiveSkill(_skill.ID) as AssaultSkillCtrl).SetMoveToPos(_targetGrid);
		_performData = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
			return;
		}
		if (_performData == null)
		{
			_performData = new PerformData();
		}
		_performData.TryAddPreviewUnit(_unit);
		ExchangeUnitPosData exchangeUnitPosData = ReplaceAttackedFriendLogic.ExchangeUnitPosData(_performData, originTarget, replaceTarget);
		exchangeUnitPosData.PreExcute();
		_performData.AppendPerform(exchangeUnitPosData);
		ReplaceAttackedFriendLogic.ExchangeUnitsLineId(originTarget, replaceTarget);
		_targets.Clear();
		_targets.Add(replaceTarget);
		ReadyIssueComponent.PrepareIssue(_performData, _unit, _targets, _skill, null, null);
	}

	private void ToIssuePerform()
	{
		if (_targets.Count == 0)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key865"));
			return;
		}
		if (_targetGrid == null)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key868"));
			return;
		}
		if (_performData == null)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key865"));
			return;
		}
		SelectGridManager.inst.SetMaskRevertState(maskRevert: false);
		SelectGridManager.inst.RecycleAll();
		ReplaceAttackedParam eventParamData = BattleDataPool.Inst.GetEventParamData<ReplaceAttackedParam>();
		eventParamData.OriginTarget = _targets.get_Item(0);
		BattleEventSystem.Inst.DispatchEvent(109, eventParamData);
		if (eventParamData.ReplaceTarget != null)
		{
			OnCancelPerform();
			ReplaceTargetGetPerformData(eventParamData.OriginTarget, eventParamData.ReplaceTarget);
		}
		_unit.SetPosTeleportEnd();
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		AIEventParam.SetPerformProcessParam(_unit, _performData, PerformProcessType.Skill, _skill);
	}

	private void OnCancelPerform()
	{
		if (_performData != null)
		{
			_performData.Cancel();
		}
		if (_performData != null)
		{
			_performData.Clear();
		}
		_performData = null;
	}
}
