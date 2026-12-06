using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class BattleUnitSelectCtrl
{
	public static Vector3 ClickPos;

	private MapGridItemCtrl _tempSelectedMapGrid;

	private BaseSelectGrid _tempSelectedOptionGrid;

	private BaseUnitCtrl _tempSelectedUnit;

	private BaseUnitCtrl _currentUnit;

	private UnitSelectEventCallBack _onSelect;

	private GridVector _clickPos;

	private bool _onDrag;

	private Vector3 tempPos = Vector3.zero;

	private BaseUnitCtrl CurrentUnit
	{
		get
		{
			return _currentUnit;
		}
		set
		{
			if (!(_currentUnit == value))
			{
				_currentUnit = value;
			}
		}
	}

	public void RegistEvent()
	{
		BaseBattleScene.inst.SetGuestureCtrlCallBack(OnClick, OnBeginDrag, OnDrag, OnEndDrag);
	}

	public void ClearEvent()
	{
		BaseBattleScene.inst.ClearGuestureCtrlCallBack();
	}

	public void RegistCallBack(UnitSelectEventCallBack onSelect)
	{
		if (BaseBattleScene.inst.FromVideo)
		{
			BattleVideoManager.Inst.Player.RegistUnitSelectCallBack(onSelect);
		}
		else
		{
			_onSelect = onSelect;
		}
	}

	private RaycastHit GestureRayCast(PointerEventData eventData, bool isCastUnit = true)
	{
		_tempSelectedUnit = null;
		_tempSelectedMapGrid = null;
		_tempSelectedOptionGrid = null;
		Camera camera3D = BaseBattleScene.inst.cameraCtrl.camera3D;
		Ray ray = camera3D.ScreenPointToRay(eventData.position);
		BattleClickFilter clickFilter = BaseBattleScene.inst.ClickFilter;
		if (Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap) && hitInfo.transform != null)
		{
			ClickPos = hitInfo.point;
			GridVector gridVector = MapGridLayout.inst.ToGridPos(ClickPos);
			DispatchClickGridEvent(ClickPos);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
			if (byPos != null && byPos.hasUnit && !clickFilter.IsFilterClickUnit(gridVector))
			{
				_tempSelectedUnit = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
				if (MapCtrl.inst.IsGridVisible(_tempSelectedUnit.model))
				{
					return hitInfo;
				}
				_tempSelectedUnit = null;
			}
		}
		if (isCastUnit && Physics.Raycast(ray, out hitInfo, 1000f, 1 << LayerDefine.LayerUnit) && hitInfo.transform != null)
		{
			_tempSelectedUnit = hitInfo.transform.gameObject.GetHotComponent<BaseUnitCtrl>();
			if (_tempSelectedUnit == null)
			{
				_tempSelectedUnit = hitInfo.transform.gameObject.GetHotComponentInParent<BaseUnitCtrl>();
			}
			ClickPos = hitInfo.point;
			GridVector pos = _tempSelectedUnit.model.pos;
			DispatchClickGridEvent(hitInfo.point);
			if (clickFilter.IsFilterClickUnit(pos) || !MapCtrl.inst.IsGridVisible(_tempSelectedUnit.model))
			{
				_tempSelectedUnit = null;
				return hitInfo;
			}
			return hitInfo;
		}
		if (Physics.Raycast(ray, out hitInfo, 1000f, 1 << LayerDefine.LayerSelectGrid) && hitInfo.transform != null)
		{
			GridVector gridVector2 = MapGridLayout.inst.ToGridPos(hitInfo.transform.position);
			MapGridItemCtrl byPos2 = MapGridLayout.inst.GetByPos(gridVector2);
			if (byPos2 != null && byPos2.hasUnit)
			{
				ClickPos = hitInfo.transform.position;
				DispatchClickGridEvent(hitInfo.point);
				if (clickFilter.IsFilterClickUnit(gridVector2) || !MapCtrl.inst.IsGridVisible(byPos2.curUnit))
				{
					_tempSelectedUnit = null;
				}
				else
				{
					_tempSelectedUnit = UnitManager.Inst.GetUnitCtrl(byPos2.curUnit.dynamicId);
				}
				return hitInfo;
			}
			_tempSelectedOptionGrid = MapCtrl.inst.selectGrids.GetGridCtrlByGO(hitInfo.transform.gameObject);
			if (_tempSelectedOptionGrid == null)
			{
				return hitInfo;
			}
			if ((_tempSelectedOptionGrid.gridType == MapGridType.Attackable && clickFilter.IsFilterClickAttackableGrid(gridVector2)) || ((_tempSelectedOptionGrid.gridType == MapGridType.Walkable || _tempSelectedOptionGrid.gridType == MapGridType.VirtualMoveOrigin) && clickFilter.IsFilterClickWalkableGrid(gridVector2)) || (MapCtrl.inst.hasFOW && BattleFogOfWarLogic.inst.IsInFOW(gridVector2)))
			{
				_tempSelectedOptionGrid = null;
				return hitInfo;
			}
			ClickPos = hitInfo.point;
			DispatchClickGridEvent(gridVector2);
			return hitInfo;
		}
		if (Physics.Raycast(ray, out hitInfo, 1000f, 1 << LayerDefine.LayerMap) && hitInfo.transform != null)
		{
			GridVector gridVector3 = MapGridLayout.inst.ToGridPos(hitInfo.point);
			ClickPos = hitInfo.point;
			DispatchClickGridEvent(gridVector3);
			_tempSelectedMapGrid = MapGridLayout.inst.GetByPos(gridVector3);
			if (clickFilter.IsFilterClickNormalGrid(gridVector3))
			{
				_tempSelectedMapGrid = null;
				return hitInfo;
			}
			return hitInfo;
		}
		return hitInfo;
	}

	private void OnClick(object data)
	{
		if (Input.GetMouseButtonUp(1))
		{
			return;
		}
		try
		{
			PointerEventData eventData = data as PointerEventData;
			if (RoundManager.inst.CurCorpsTurn.CanOperate)
			{
				GestureRayCast(eventData);
				OnClickBattleGrid();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("点击操作流程中有报错,直接调用CancelAll(),继续后面流程,错误信息: " + ex.ToString());
			Clear();
		}
	}

	private void OnClickBattleGrid()
	{
		BattleClickUnitEventParam battleClickUnitEventParam = BattleEventParam.BattleClickUnitEventParam;
		battleClickUnitEventParam.clickToReplaceUnit = false;
		if (_tempSelectedUnit != null)
		{
			battleClickUnitEventParam.unitPos = _tempSelectedUnit.model.pos;
			battleClickUnitEventParam.dynamicId = _tempSelectedUnit.model.dynamicId;
			battleClickUnitEventParam.cardId = _tempSelectedUnit.model.cardId;
			battleClickUnitEventParam.clickGridPos = _clickPos;
			battleClickUnitEventParam.clickGrid = false;
			BattleEventSystem.Inst.DispatchEvent(35, battleClickUnitEventParam);
			if (battleClickUnitEventParam.clickToReplaceUnit)
			{
				_tempSelectedUnit = null;
				OnClickBlank();
			}
			else
			{
				OnClickUnit(_tempSelectedUnit);
			}
			return;
		}
		battleClickUnitEventParam.clickGrid = true;
		battleClickUnitEventParam.clickGridPos = _clickPos;
		BattleEventSystem.Inst.DispatchEvent(35, battleClickUnitEventParam);
		if (_tempSelectedOptionGrid != null)
		{
			OnClickOperateGrid(_tempSelectedOptionGrid);
			return;
		}
		if (_tempSelectedMapGrid != null)
		{
			OnClickMapGrid(_tempSelectedMapGrid);
			return;
		}
		BattleClickFilter clickFilter = BaseBattleScene.inst.ClickFilter;
		if (!clickFilter.IsFilterClickNormalGrid())
		{
			OnClickBlank();
		}
	}

	private void OnClickBlank()
	{
		RecordVideo(UnitSelectEventType.Blank, string.Empty);
		if (_onSelect != null)
		{
			_onSelect(UnitSelectEventType.Blank, null, _clickPos);
		}
	}

	private void OnClickUnit(BaseUnitCtrl unit)
	{
		if (CurrentUnit == null)
		{
			BattleUI.inst.SelectUnitUIAnim.HideNoSelectUnitUI();
			ClickActiveUnit(unit);
			return;
		}
		RecordVideo(UnitSelectEventType.Unit, _clickPos.ToString());
		if (_onSelect != null)
		{
			_onSelect(UnitSelectEventType.Unit, unit, _clickPos);
		}
	}

	private void ClickActiveUnit(BaseUnitCtrl unit)
	{
		RecordVideo(UnitSelectEventType.Unit, _clickPos.ToString());
		if (_onSelect != null)
		{
			_onSelect(UnitSelectEventType.Unit, unit, _clickPos);
		}
		CurrentUnit = unit;
	}

	private void OnClickMapGrid(MapGridItemCtrl gridCtrl)
	{
		RecordVideo(UnitSelectEventType.NormalGrid, _clickPos.ToString());
		if (_onSelect != null)
		{
			_onSelect(UnitSelectEventType.NormalGrid, gridCtrl, _clickPos);
		}
	}

	private void OnClickOperateGrid(BaseSelectGrid optionGrid)
	{
		RecordVideo(UnitSelectEventType.OptionGrid, _clickPos.ToString());
		if (_onSelect != null)
		{
			_onSelect(UnitSelectEventType.OptionGrid, optionGrid, _clickPos);
		}
	}

	private void RecordVideo(UnitSelectEventType type, string pos)
	{
		BattleVideoManager.Inst.Recorder.RecordBattleUnitSelect(type, pos);
	}

	private void DispatchClickGridEvent(Vector3 hitPos)
	{
		GridVector grid = MapGridLayout.inst.ToGridPos(hitPos);
		DispatchClickGridEvent(grid);
	}

	private void DispatchClickGridEvent(GridVector grid)
	{
		_clickPos = grid;
		ClickGridParam clickGridParam = BattleEventParam.ClickGridParam;
		clickGridParam.grid = grid;
		BattleEventSystem.Inst.DispatchEvent(104, clickGridParam);
	}

	private void OnBeginDrag(object data)
	{
	}

	private void OnDrag(object data)
	{
		PointerEventData eventData = data as PointerEventData;
		if (_onDrag)
		{
			float y = 0.3f;
			RaycastHit raycastHit = GestureRayCast(eventData, isCastUnit: false);
			if (_tempSelectedMapGrid != null)
			{
				GridVector gridPos = _tempSelectedMapGrid.gridPos;
				MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(gridPos);
				y = byPos.height;
			}
			else if (_tempSelectedOptionGrid != null)
			{
				GridVector pos = _tempSelectedOptionGrid.pos;
				MapGridItemCtrl byPos2 = MapCtrl.inst.gridCtrl.GetByPos(pos);
				y = byPos2.height;
			}
			tempPos.x = raycastHit.point.x;
			tempPos.z = raycastHit.point.z;
			tempPos.y = y;
			CurrentUnit.transform.position = tempPos;
		}
	}

	private void OnEndDrag(object data)
	{
	}

	public void ClearSelectInfo()
	{
		CurrentUnit = null;
		_tempSelectedMapGrid = null;
		_tempSelectedOptionGrid = null;
		_tempSelectedUnit = null;
	}

	public void Clear(bool needHideUI = true)
	{
		ClearSelectInfo();
		if (BaseBattleScene.inst.FromVideo)
		{
			BattleVideoManager.Inst.Player.UnregistUnitSelectCallBack();
		}
		else
		{
			_onSelect = null;
		}
	}
}
