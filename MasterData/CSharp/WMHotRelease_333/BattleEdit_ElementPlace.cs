using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class BattleEdit_ElementPlace : HotBehaviour
{
	private GameObject _block;

	private GameCamera _cameraCtrl;

	private bool _drag;

	private string _curBlockId = "-1";

	private void Start()
	{
		_cameraCtrl = UIRootCtrl.inst.defaultCamera.gameObject.RequireHotComponent<GameCamera>();
	}

	public override void Update()
	{
		if (BattleEditScene.inst.editType != BattleEditScene.EditType.Logic)
		{
			return;
		}
		if (BattleEditScene.selectElementId == string.Empty && _block != null)
		{
			UnityEngine.Object.Destroy(_block);
		}
		if (BattleEditScene.IsElementPlacing() && (_block == null || _curBlockId != BattleEditScene.selectElementId))
		{
			CreateTempBlock();
		}
		if (!(_block != null))
		{
			return;
		}
		bool canBeDestroy = MapGridElementsData.inst.GetById(_curBlockId).canBeDestroy;
		Ray ray = _cameraCtrl.camera3D.ScreenPointToRay(Input.mousePosition);
		if (!Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap) || !(hitInfo.transform != null))
		{
			return;
		}
		GridVector gridVector = MapGridLayout.inst.ToGridPos(hitInfo.point);
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
		if (byPos != null)
		{
			_block.transform.position = new Vector3(hitInfo.point.x, byPos.height + 0.01f, hitInfo.point.z);
			BattleEditUtils.ClearAllColor();
			if ((canBeDestroy && BattleEditScene.inst.HasUnitOrBlock(gridVector)) || (!canBeDestroy && BattleEditScene.inst.HasBlock(gridVector)))
			{
				BattleEditUtils.SetGridDisableColor(gridVector);
			}
			else
			{
				BattleEditUtils.SetGridEnableColor(gridVector);
			}
		}
	}

	private void CreateTempBlock()
	{
		UnityEngine.Object.Destroy(_block);
		MapPointBlockData mapPointBlockData = new MapPointBlockData();
		mapPointBlockData.cardId = int.Parse(BattleEditScene.selectElementId);
		_block = BattleEditMapPointBlock.CreateBlock(mapPointBlockData, Vector3.zero);
		_curBlockId = BattleEditScene.selectElementId;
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

	public void OnScreenDownUp(PointerEventData eventData, bool isDown)
	{
		if (BattleEditScene.inst.editType != BattleEditScene.EditType.Logic || !BattleEditScene.IsElementPlacing())
		{
			return;
		}
		if (isDown)
		{
			_drag = false;
			if (Input.GetMouseButtonDown(1))
			{
				BattleEditScene.CancelPlaceElement();
				BattleEditUtils.ClearAllColor();
				if ((bool)_block)
				{
					UnityEngine.Object.Destroy(_block);
				}
			}
		}
		else
		{
			if (_drag)
			{
				return;
			}
			Ray ray = _cameraCtrl.camera3D.ScreenPointToRay(Input.mousePosition);
			if (!Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap) || !(hitInfo.transform != null))
			{
				return;
			}
			GridVector gridVector = MapGridLayout.inst.ToGridPos(hitInfo.point);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
			if (byPos != null)
			{
				bool canBeDestroy = MapGridElementsData.inst.GetById(_curBlockId).canBeDestroy;
				_block.transform.position = new Vector3(hitInfo.point.x, byPos.height, hitInfo.point.z);
				if ((canBeDestroy && BattleEditScene.inst.HasUnitOrBlock(gridVector)) || (!canBeDestroy && BattleEditScene.inst.HasBlock(gridVector)))
				{
					AlertManager.ShowMini("当前位置不能摆放元件");
					return;
				}
				BattleEditScene.PlaceElementSuccese(gridVector);
				HotBehaviour.Destroy(_block);
			}
		}
	}

	public void OnScreenDrag(PointerEventData eventData)
	{
		_drag = true;
	}
}
