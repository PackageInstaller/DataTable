using System.Collections.Generic;
using UnityEngine;

public class SkillDirTargetsReadyState : SkillTargetsReadyState
{
	private bool _isInSelect;

	private IndicatorDir _currentDir;

	private FaceTo _orginFaceTo;

	private Dictionary<IndicatorDir, GameObject> _selectDirUI = new Dictionary<IndicatorDir, GameObject>();

	private Dictionary<GridVector, IndicatorDir> _gridPos = new Dictionary<GridVector, IndicatorDir>();

	private Dictionary<MapGridItemCtrl, IndicatorDir> _gridDir = new Dictionary<MapGridItemCtrl, IndicatorDir>();

	public override void InitState(BaseAI rootState, BaseUnitCtrl unit, AIState state)
	{
		base.InitState(rootState, unit, state);
	}

	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_orginFaceTo = _unit.view.GetVirtualFaceTo();
		Dictionary<string, object> dictionary = param.TargetStateParam as Dictionary<string, object>;
		_isActive = bool.Parse(dictionary.get_Item("IsActive").ToString());
		_skill = dictionary.get_Item("SkillInfo") as SkillInfo;
		_returnState = param.ReturnState;
		if (!string.IsNullOrEmpty(_skill.skBase.SkillReadyStateParam))
		{
			_needTarget = _skill.skBase.SkillReadyStateParam == "1";
		}
		GameCamera.inst.LookAtSmooth(_unit.transform.position);
		BattleUI.inst.SelectUnitUIAnim.ShowReadyIssueUI(_skill);
		ShowDirGrid();
		OnSelectDir((_unit.view.GetVirtualFaceTo() != FaceTo.Right) ? 2 : 3);
	}

	private void OnSelectDir(int dir)
	{
		if (_isInSelect && dir == (int)_currentDir)
		{
			return;
		}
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
		if (_performParam != null)
		{
			_performParam.Cancel();
		}
		if (_performParam != null)
		{
			_performParam.Clear();
		}
		_unit.RefreshSkillRange(_skill, (IndicatorDir)dir);
		_selectUnitTarget.Clear();
		_selectUnitTarget.AddRange(SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos));
		_unit.model.SelectedWarningFieldDir = _currentDir;
		_performParam = ReadyCharacterMoveComponent.PrepareMove(_unit, _unit.model.pos, setActed: false);
		if (_unit.model.IsDead || (int)_unit.model.Hp <= 0)
		{
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("移动期间可能会被警戒击败");
			}
			return;
		}
		SkillDynamicParam battleData = BattleDataPool.Inst.GetBattleData<SkillDynamicParam>();
		battleData.Init(_currentDir);
		if (_performParam == null)
		{
			_performParam = ReadyIssueComponent.PrepareIssue(_unit, _selectUnitTarget, _skill, battleData, null);
		}
		else
		{
			ReadyIssueComponent.PrepareIssue(_performParam, _unit, _selectUnitTarget, _skill, battleData, null);
		}
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private bool OnConfirm()
	{
		if (!_isInSelect)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key769"));
			return true;
		}
		_unit.model.SelectedWarningFieldDir = _currentDir;
		return false;
	}

	private void OnCancel()
	{
		_unit.model.SelectedWarningFieldDir = IndicatorDir.None;
		if (_performParam != null)
		{
			_performParam.Cancel();
		}
		if (_performParam != null)
		{
			_performParam.Clear();
		}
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
		base.End();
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
		_isInSelect = false;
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
		case AIStateEventType.ClickBlank:
			OnCancel();
			break;
		case AIStateEventType.SelectOptionGrid:
			break;
		case AIStateEventType.SelectUnit:
		{
			BaseUnitCtrl selectUnit = (param as SelectUnitEventParam).SelectUnit;
			for (int i = 0; i < selectUnit.model.curOccupyGrids.Count; i++)
			{
				MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(selectUnit.model.curOccupyGrids.get_Item(i));
				if (_gridDir.ContainsKey(byPos))
				{
					OnSelectDir((int)_gridDir.get_Item(byPos));
					return;
				}
			}
			OnCancel();
			break;
		}
		case AIStateEventType.CancelReadyIssue:
			OnCancel();
			break;
		case AIStateEventType.ConfirmIssue:
			if (!OnConfirm())
			{
				base.OnStateEvent(eventType, param);
			}
			else if (_needTarget && _selectUnitTarget.Count == 0)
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
				ToIssuePerform();
			}
			break;
		default:
			base.OnStateEvent(eventType, param);
			break;
		}
	}
}
