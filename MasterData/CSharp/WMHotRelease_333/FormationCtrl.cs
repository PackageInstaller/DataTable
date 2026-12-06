using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class FormationCtrl : HotBehaviour
{
	private enum SelectUnitType
	{
		self,
		enemy,
		block
	}

	private static FormationCtrl _inst;

	private Dictionary<int, BaseUnitCtrl> _inTempPosUnit = new Dictionary<int, BaseUnitCtrl>();

	private bool _enableDrag;

	private BaseUnitCtrl _showDetailInfoUnit;

	private BaseUnitCtrl _selectedUnit;

	private bool _dragScreen;

	private GameObject _lastDragSelectGrid;

	private SelectUnitType _lastSelectUnitType;

	private bool _dragUnit;

	private bool _showDetailInfo;

	public bool IsInFormation { get; private set; }

	public static FormationCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public List<GridVector> formationGrids { get; private set; }

	public bool canDragCardToBattle { get; set; }

	public BaseUnitCtrl selectedUnit
	{
		[CompilerGenerated]
		get
		{
			return _selectedUnit;
		}
	}

	private void Awake()
	{
		_inst = this;
	}

	private void OnDestroy()
	{
		_inst = null;
	}

	private void OnEnable()
	{
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Combine(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Combine(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
	}

	private void OnDisable()
	{
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Remove(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Remove(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
	}

	private bool IsEnableForm(MapGridItemData itemData)
	{
		return itemData.enableForm;
	}

	public void InitFormation()
	{
		_enableDrag = false;
		IsInFormation = true;
		List<MapGridItemCtrl> byFilters = MapCtrl.inst.gridCtrl.GetByFilters((MapGridItemCtrl item) => IsEnableForm(item.data));
		List<GridVector> list = new List<GridVector>();
		for (int num = 0; num < byFilters.Count; num++)
		{
			list.Add(byFilters.get_Item(num).data.pos);
		}
		formationGrids = list;
		canDragCardToBattle = true;
	}

	public void CompleteFormation()
	{
		IsInFormation = false;
		MapCtrl.inst.selectGrids.HideAllFormation();
		MapCtrl.inst.selectGrids.RecycleAll();
		OnBattleStart();
		canDragCardToBattle = false;
	}

	public void OnScreenDownUp(PointerEventData eventData, bool isDown)
	{
		if (!_enableDrag)
		{
			return;
		}
		if (!IsInFormation)
		{
			_selectedUnit = null;
			return;
		}
		if (isDown)
		{
			if (Input.touchCount > 1)
			{
				return;
			}
			_selectedUnit = null;
			_showDetailInfoUnit = null;
			_dragUnit = false;
			_dragScreen = false;
			Camera camera3D = BaseBattleScene.inst.cameraCtrl.camera3D;
			Ray ray = camera3D.ScreenPointToRay(eventData.position);
			if (!Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerUnit) || !(hitInfo.transform != null))
			{
				return;
			}
			GridVector pos = MapGridLayout.inst.ToGridPos(hitInfo.transform.position);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
			if (byPos == null)
			{
				return;
			}
			if (byPos.hasUnit)
			{
				_showDetailInfoUnit = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
				if (_showDetailInfoUnit != null && UnitForcesManager.Inst.IsPlayerCorps(_showDetailInfoUnit.model.unitForcesData) && !MapCtrl.inst.mapData.fixedCardModes.ContainsKey(_showDetailInfoUnit.model.cardId) && !_showDetailInfoUnit.model.isFromMap)
				{
					_selectedUnit = _showDetailInfoUnit;
				}
			}
			else if (byPos.block != null)
			{
				_showDetailInfoUnit = byPos.block;
			}
			return;
		}
		if (Input.touchCount <= 1)
		{
			GameCamera.inst.zoomGuesture.enableScale = true;
		}
		if (eventData.pointerId > 0)
		{
			return;
		}
		if (_selectedUnit != null && _dragUnit)
		{
			if (eventData.hovered != null)
			{
				for (int i = 0; i < eventData.hovered.Count; i++)
				{
					if (!(eventData.hovered.get_Item(i).name != "HeadIcon"))
					{
						BattleUnitIconCtrl hotComponentInParent = eventData.hovered.get_Item(i).GetHotComponentInParent<BattleUnitIconCtrl>();
						if (hotComponentInParent != null)
						{
							OnUnitBackToList();
							return;
						}
					}
				}
			}
			GridVector originPos = _selectedUnit.model.OriginPos;
			Camera camera3D2 = BaseBattleScene.inst.cameraCtrl.camera3D;
			Ray ray2 = camera3D2.ScreenPointToRay(eventData.position);
			if (Physics.Raycast(ray2, out var hitInfo2, 1000f, 1 << LayerDefine.LayerSelectGrid))
			{
				GridVector newGridPos = MapCtrl.ToGridPos(hitInfo2.point);
				MapGridItemCtrl byPos2 = MapCtrl.inst.gridCtrl.GetByPos(newGridPos);
				if (byPos2 == null || !IsEnableForm(byPos2.data))
				{
					OnUnitBackToList();
					return;
				}
				BaseUnitCtrl baseUnitCtrl = UnitManager.Inst.SelectUnitCtrl((BaseUnitModel unit) => UnitForcesManager.Inst.IsPlayerCorps(unit.unitForcesData) && unit.OriginPos == newGridPos);
				if (baseUnitCtrl != null)
				{
					baseUnitCtrl.model.UpdatePosition(originPos);
					baseUnitCtrl.model.UpdateOriginPosition();
					baseUnitCtrl.transform.DOMove(MapCtrl.ToWorldPosWithHeight(originPos), 0.5f);
					MapGridItemData data = MapGridLayout.inst.GetByPos(originPos).data;
					if (data.enableForm)
					{
						baseUnitCtrl.ChangeFaceTo(data.faceTo);
						_selectedUnit.model.UpdateOriginFaceTo();
					}
				}
				_selectedUnit.model.UpdatePosition(newGridPos);
				_selectedUnit.model.UpdateOriginPosition();
				_selectedUnit.transform.DOMove(MapCtrl.ToWorldPosWithHeight(newGridPos), 0.5f);
				MapGridItemData data2 = MapGridLayout.inst.GetByPos(newGridPos).data;
				if (data2.enableForm)
				{
					_selectedUnit.ChangeFaceTo(data2.faceTo);
					_selectedUnit.model.UpdateOriginFaceTo();
				}
				RemoveTempUnitInfo(_selectedUnit);
				_selectedUnit = null;
				if (_lastDragSelectGrid != null)
				{
					MapCtrl.inst.selectGrids.ResetFormationGrid(_lastDragSelectGrid);
					_lastDragSelectGrid = null;
				}
			}
			else
			{
				OnUnitBackToList();
			}
		}
		else if (_showDetailInfoUnit != null && !_dragScreen)
		{
			ShowDetail(_showDetailInfoUnit);
		}
		else if (_showDetailInfo)
		{
			CancleShowDetail();
		}
	}

	private void OnUnitBackToList()
	{
		BattleUnitIconCtrl iconCtrlByCardId = BattleUnitIcons.inst.GetIconCtrlByCardId(_selectedUnit.model.cardId);
		if (iconCtrlByCardId == null)
		{
			UnitCancelDrag(_selectedUnit.model.OriginPos);
			return;
		}
		iconCtrlByCardId.SetIconState(BattleUnitIcons.UnitIconState.Substitude);
		HotBehaviour.Destroy(_selectedUnit.gameObject);
		DestroyUnit(_selectedUnit.model.dynamicId);
		RemoveTempUnitInfo(_selectedUnit);
		_selectedUnit = null;
		BattleUI.inst.ShowUnitNumBeforeBattle();
	}

	private void DestroyUnit(int unitDynamicId)
	{
		UnitManager.Inst.Remove(unitDynamicId, needDestroy: true);
	}

	private void UnitCancelDrag(GridVector oldGridPos)
	{
		if (!_inTempPosUnit.ContainsKey(_selectedUnit.model.dynamicId))
		{
			_inTempPosUnit.Add(_selectedUnit.model.dynamicId, _selectedUnit);
		}
		_selectedUnit = null;
		if (_lastDragSelectGrid != null)
		{
			MapCtrl.inst.selectGrids.ResetFormationGrid(_lastDragSelectGrid);
			_lastDragSelectGrid = null;
		}
	}

	private void RemoveTempUnitInfo(BaseUnitCtrl unit)
	{
		if (_inTempPosUnit.ContainsKey(unit.model.dynamicId))
		{
			unit.view.SetColor(UnitSpineColorType.Origin);
			_inTempPosUnit.Remove(unit.model.dynamicId);
		}
	}

	public void OnBattleStart()
	{
		if (_inTempPosUnit.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, BaseUnitCtrl> item in _inTempPosUnit)
		{
			Vector3 position = MapCtrl.ToWorldPosWithHeight(item.Value.model.OriginPos);
			item.Value.transform.position = position;
		}
	}

	public bool CheckIsInTempPos(int dynamicId)
	{
		return _inTempPosUnit.ContainsKey(dynamicId);
	}

	public void OnScreenDrag(PointerEventData eventData)
	{
		_dragScreen = true;
		if (_showDetailInfo || !_enableDrag || !MapCtrl.inst.formCtrl.IsInFormation || _selectedUnit == null || eventData.pointerId > 0)
		{
			return;
		}
		_dragUnit = true;
		GameCamera.inst.zoomGuesture.enableScale = false;
		Camera camera3D = BaseBattleScene.inst.cameraCtrl.camera3D;
		Ray ray = camera3D.ScreenPointToRay(eventData.position);
		if (!Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap))
		{
			return;
		}
		GridVector pos = MapCtrl.ToGridPos(hitInfo.point);
		MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(pos);
		if (byPos == null)
		{
			return;
		}
		if (Physics.Raycast(ray, out var hitInfo2, 1000f, 1 << LayerDefine.LayerSelectGrid))
		{
			GameObject gameObject = hitInfo2.transform.gameObject;
			if (_lastDragSelectGrid != null && _lastDragSelectGrid != gameObject)
			{
				MapCtrl.inst.selectGrids.ResetFormationGrid(_lastDragSelectGrid);
			}
			if (_lastDragSelectGrid != gameObject)
			{
				MapCtrl.inst.selectGrids.HighlightFormationGrid(gameObject);
			}
			_lastDragSelectGrid = gameObject;
		}
		Vector3 position = _selectedUnit.transform.position;
		position.x = hitInfo.point.x;
		position.z = hitInfo.point.z;
		_selectedUnit.transform.position = new Vector3(position.x, byPos.height, position.z);
	}

	public void SetDragState(bool enable)
	{
		_enableDrag = enable;
	}

	private void CancleShowDetail()
	{
		BattleUI.inst.SelectUnitUIAnim.ShowNoSelectUnitUI();
		BattleUI.inst.BeforeBattleUIAnchor.SetActive(value: true);
		SelectGridManager.inst.RecycleAll();
		HideSelectInfo();
		_showDetailInfo = false;
		SelectGridManager.inst.ShowFormationGrids(formationGrids);
	}

	private void HideSelectInfo()
	{
		if (_showDetailInfo)
		{
			if (_lastSelectUnitType == SelectUnitType.self)
			{
				BattleUI.inst.SelectUnitUIAnim.HideStaticSelectSelfUnitUI();
			}
			else if (_lastSelectUnitType == SelectUnitType.enemy)
			{
				BattleUI.inst.SelectUnitUIAnim.HideSelectEnemyUnitUI();
			}
			else
			{
				BattleUI.inst.SelectUnitUIAnim.HideSelectBlockUnitUI();
			}
		}
	}

	private void ShowDetail(BaseUnitCtrl unit)
	{
		BattleUI.inst.SelectUnitUIAnim.HideNoSelectUnitUI();
		BattleUI.inst.BeforeBattleUIAnchor.SetActive(value: false);
		_showDetailInfo = true;
		unit.UnitAI.ShowSelectGrid();
		if (Define.CardIdIsSelf(unit.model.cardId))
		{
			if (_lastSelectUnitType != SelectUnitType.self)
			{
				HideSelectInfo();
			}
			_lastSelectUnitType = SelectUnitType.self;
			BattleUI.inst.SelectUnitUIAnim.ShowStaticSelectSelfUnitUI(unit);
		}
		else if (Define.CardIdIsMonster(unit.model.cardId))
		{
			if (_lastSelectUnitType != SelectUnitType.enemy)
			{
				HideSelectInfo();
			}
			_lastSelectUnitType = SelectUnitType.enemy;
			BattleUI.inst.SelectUnitUIAnim.ShowSelectEnemyUnitUI(unit);
		}
		else
		{
			if (_lastSelectUnitType != SelectUnitType.block)
			{
				HideSelectInfo();
			}
			_lastSelectUnitType = SelectUnitType.block;
			BattleUI.inst.SelectUnitUIAnim.ShowSelectBlockUnitUI(unit as BlockUnitCtrl);
		}
	}
}
