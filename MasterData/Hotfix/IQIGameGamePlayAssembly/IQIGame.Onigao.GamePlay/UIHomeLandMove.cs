using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIHomeLandMove : UIEntityWindow
{
	protected class UIB_UIHomeLandBuildingMove
	{
		public ExButton close { get; protected set; }

		public ExButton furnitureBtn { get; protected set; }

		public ExButton pillarBtn { get; protected set; }

		public GameObject selectRect { get; protected set; }

		public GameObject editRect { get; protected set; }

		public ExButton editBtn { get; protected set; }

		public ExButton funcBtn { get; protected set; }

		public ExButton removeBtn { get; protected set; }

		public ExButton cancelBtn { get; protected set; }

		public ExButton rotateBtn { get; protected set; }

		public ExButton saveBtn { get; protected set; }

		public ExButton wallFurnitureBtn { get; protected set; }

		public ExButton doorBtn { get; protected set; }

		public GameObject dropdownCheckBox { get; protected set; }

		public GameObject wallShowMode { get; protected set; }

		public GameObject floorTileBrush { get; protected set; }

		public ExButton editStateBtn { get; protected set; }

		public ExButton cancelEditBtn { get; protected set; }

		public ExButton npcBtn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("close", out var value);
			close = value;
			__binding.TryGetVariableValue<ExButton>("furnitureBtn", out var value2);
			furnitureBtn = value2;
			__binding.TryGetVariableValue<ExButton>("pillarBtn", out var value3);
			pillarBtn = value3;
			__binding.TryGetVariableValue<GameObject>("selectRect", out var value4);
			selectRect = value4;
			__binding.TryGetVariableValue<GameObject>("editRect", out var value5);
			editRect = value5;
			__binding.TryGetVariableValue<ExButton>("editBtn", out var value6);
			editBtn = value6;
			__binding.TryGetVariableValue<ExButton>("funcBtn", out var value7);
			funcBtn = value7;
			__binding.TryGetVariableValue<ExButton>("removeBtn", out var value8);
			removeBtn = value8;
			__binding.TryGetVariableValue<ExButton>("cancelBtn", out var value9);
			cancelBtn = value9;
			__binding.TryGetVariableValue<ExButton>("rotateBtn", out var value10);
			rotateBtn = value10;
			__binding.TryGetVariableValue<ExButton>("saveBtn", out var value11);
			saveBtn = value11;
			__binding.TryGetVariableValue<ExButton>("wallFurnitureBtn", out var value12);
			wallFurnitureBtn = value12;
			__binding.TryGetVariableValue<ExButton>("doorBtn", out var value13);
			doorBtn = value13;
			__binding.TryGetVariableValue<GameObject>("dropdownCheckBox", out var value14);
			dropdownCheckBox = value14;
			__binding.TryGetVariableValue<GameObject>("wallShowMode", out var value15);
			wallShowMode = value15;
			__binding.TryGetVariableValue<GameObject>("floorTileBrush", out var value16);
			floorTileBrush = value16;
			__binding.TryGetVariableValue<ExButton>("editStateBtn", out var value17);
			editStateBtn = value17;
			__binding.TryGetVariableValue<ExButton>("cancelEditBtn", out var value18);
			cancelEditBtn = value18;
			__binding.TryGetVariableValue<ExButton>("npcBtn", out var value19);
			npcBtn = value19;
		}
	}

	private const string FurnitureDragHandleSpritePath = "Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_01_01.png";

	private const string PillarStretchHandleSpritePath = "Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_01_02.png";

	private static readonly Vector2 FurnitureDragHandleSize = new Vector2(94f, 94f);

	private const float FurnitureDragHandleGap = 8f;

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIHomeLandMove",
		parentPath = "HomeLand",
		layer = EUILayer.LowerNormal,
		businessType = 1
	};

	private static readonly int[] FloorTileBrushCids = new int[3] { 0, 2, 1 };

	private UIN_CommonDropdown _modeDropdown;

	private UIN_CommonDropdown _floorTileBrushDropdown;

	private HomeLandEditCtrl _homeLandEditCtrl;

	private HomeLandNpcCtrl _homeLandNpcCtrl;

	private UIN_CommonDropdown wallShowMode;

	private ExText _editStateText;

	private ExText _cancelEditText;

	private bool _isChangingEditState;

	private CanvasGroup _editModeCanvasGroup;

	private RectTransform _furnitureDragHandle;

	private RectTransform _pillarStretchHandle;

	private ExButton _cornerWallBtn;

	private ExButton _tJunctionWallBtn;

	private ExButton _crossWallBtn;

	private BaseHomeLandEntity _dragHandleLayoutEntity;

	private Camera _dragHandleLayoutWorldCamera;

	private Vector3 _dragHandleLayoutEntityPosition;

	private Quaternion _dragHandleLayoutEntityRotation;

	private Matrix4x4 _dragHandleLayoutWorldToCameraMatrix;

	private Matrix4x4 _dragHandleLayoutProjectionMatrix;

	private Rect _dragHandleLayoutCameraPixelRect;

	private Rect _dragHandleLayoutSafeArea;

	private Rect _dragHandleLayoutScreenBounds;

	private Vector2 _cachedPillarDragHandleScreenPosition;

	private Vector2 _cachedPillarStretchHandleScreenPosition;

	private bool _hasDragHandleLayout;

	private bool _hasEvaluatedPillarStretchHandlePosition;

	private bool _hasCachedPillarStretchHandlePosition;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIHomeLandBuildingMove ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event Action<HomeLandEditMode> onClickEditMode;

	public event Action onClickEdit;

	public event Action onClickFunc;

	public event Action onClickRemove;

	public event Action onClickCancel;

	public event Action onClickRotate;

	public event Action onClickSave;

	protected override void BeforeInit()
	{
		ui = new UIB_UIHomeLandBuildingMove();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_modeDropdown = InitChildNode<UIN_CommonDropdown>(ui.dropdownCheckBox, showFollowParent: true);
		_modeDropdown.onValueChanged += OnTypeDropdownValueChanged;
		_modeDropdown.SetValues(new List<string> { "无编辑", "装饰编辑", "家具编辑", "柱子编辑", "地砖编辑" }, isRadio: true);
		_editModeCanvasGroup = ui.dropdownCheckBox.GetComponent<CanvasGroup>();
		if (_editModeCanvasGroup == null)
		{
			_editModeCanvasGroup = ui.dropdownCheckBox.AddComponent<CanvasGroup>();
		}
		wallShowMode = InitChildNode<UIN_CommonDropdown>(ui.wallShowMode, showFollowParent: true);
		wallShowMode.onValueChanged += OnWallShowModeChanged;
		wallShowMode.SetValues(new List<string> { "全显示", "动态显示", "不显示" }, isRadio: true);
		_floorTileBrushDropdown = InitChildNode<UIN_CommonDropdown>(ui.floorTileBrush, showFollowParent: true);
		_floorTileBrushDropdown.onValueChanged += OnFloorTileBrushChanged;
		_floorTileBrushDropdown.SetValues(new List<string> { "消除地砖", "红色地砖", "原色地砖" }, isRadio: true);
		_editStateText = ui.editStateBtn.GetComponentInChildren<ExText>();
		_cancelEditText = ui.cancelEditBtn.GetComponentInChildren<ExText>();
		CreateFurnitureDragHandle();
		CreatePillarStretchHandle();
		CreateWallShapeButtons();
	}

	protected override void OnShow(UIBaseData data)
	{
		_homeLandEditCtrl = Singleton<HomeLandModule>.Instance.homeLandController.editCtrl;
		_homeLandNpcCtrl = Singleton<HomeLandModule>.Instance.homeLandController.npcCtrl;
		RefreshEditUI(Singleton<HomeLandModule>.Instance.HomeData.IsEditing);
		HideFurnitureDragHandle();
	}

	protected override void OnHide()
	{
		HideFurnitureDragHandle();
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.close.onClick.AddListener(OnClickClose);
		ui.furnitureBtn.onClick.AddListener(OnClickFurniture);
		ui.pillarBtn.onClick.AddListener(() =>
		{
			OnClickPillar(HomeLandWallShape.Straight);
		});
		_cornerWallBtn.onClick.AddListener(() =>
		{
			OnClickPillar(HomeLandWallShape.Corner);
		});
		_tJunctionWallBtn.onClick.AddListener(() =>
		{
			OnClickPillar(HomeLandWallShape.TJunction);
		});
		_crossWallBtn.onClick.AddListener(() =>
		{
			OnClickPillar(HomeLandWallShape.Cross);
		});
		ui.wallFurnitureBtn.onClick.AddListener(OnClickWallFurniture);
		ui.doorBtn.onClick.AddListener(OnClickDoor);
		ui.editBtn.onClick.AddListener(OnClickEditBtn);
		ui.funcBtn.onClick.AddListener(OnClickFuncBtn);
		ui.removeBtn.onClick.AddListener(OnClickRemoveBtn);
		ui.cancelBtn.onClick.AddListener(OnClickCancelBtn);
		ui.rotateBtn.onClick.AddListener(OnClickRotateBtn);
		ui.saveBtn.onClick.AddListener(OnClickSaveBtn);
		ui.editStateBtn.onClick.AddListener(OnClickEditState);
		ui.cancelEditBtn.onClick.AddListener(OnClickCancelAllEdit);
		ui.npcBtn.onClick.AddListener(OnClickAddNpc);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		onClickEditMode = null;
		onClickEdit = null;
		onClickFunc = null;
		onClickRemove = null;
		onClickCancel = null;
		onClickRotate = null;
		onClickSave = null;
		_homeLandEditCtrl = null;
		_homeLandNpcCtrl = null;
		_floorTileBrushDropdown = null;
		_editStateText = null;
		_cancelEditText = null;
		_furnitureDragHandle = null;
		_pillarStretchHandle = null;
		InvalidateDragHandleLayout();
	}

	private void OnClickClose()
	{
		SaveAndLeaveHomeLand().Forget();
	}

	private async UniTaskVoid SaveAndLeaveHomeLand()
	{
		if (await Singleton<HomeLandModule>.Instance.SaveAndExitEditMode())
		{
			Close();
			Singleton<GameplayAreaManager>.Instance.SwitchAwait(GameplayAreaType.MainCity, new EnterMainCityData
			{
				regionCid = GameDataCenter.PlayerData.mainCityData.curRegionCid,
				portalMcid = 0
			}).Forget();
		}
	}

	private void OnClickEditBtn()
	{
		ui.selectRect.SetActive(value: false);
		ui.editRect.SetActive(value: true);
		SetEditModeInteractable(interactable: false);
		onClickEdit?.Invoke();
	}

	private void OnClickFuncBtn()
	{
		onClickFunc?.Invoke();
	}

	private void OnClickRemoveBtn()
	{
		onClickRemove?.Invoke();
	}

	private void OnClickCancelBtn()
	{
		ui.selectRect.SetActive(value: true);
		ui.editRect.SetActive(value: false);
		SetEditModeInteractable(interactable: true);
		onClickCancel?.Invoke();
	}

	private void OnClickRotateBtn()
	{
		onClickRotate?.Invoke();
	}

	private void OnClickSaveBtn()
	{
		onClickSave?.Invoke();
	}

	private void OnTypeDropdownValueChanged(IReadOnlyList<int> obj)
	{
		if (Singleton<HomeLandModule>.Instance.HomeData.IsEditing)
		{
			HomeLandEditMode obj2 = (HomeLandEditMode)obj.get_Item(0);
			onClickEditMode?.Invoke(obj2);
			HomeLandEditMode currentEditMode = _homeLandEditCtrl.CurrentEditMode;
			RefreshAddEntityButtons(isEditing: true, currentEditMode);
			ui.floorTileBrush.SetActive(currentEditMode == HomeLandEditMode.FloorTile);
			ui.npcBtn.gameObject.SetActive(currentEditMode != HomeLandEditMode.FloorTile);
			ui.editRect.SetActive(value: false);
			ui.selectRect.SetActive(currentEditMode != HomeLandEditMode.None && currentEditMode != HomeLandEditMode.FloorTile);
		}
	}

	private void OnFloorTileBrushChanged(IReadOnlyList<int> choices)
	{
		if (choices != null && choices.Count != 0)
		{
			int num = choices.get_Item(0);
			if ((uint)num < FloorTileBrushCids.Length)
			{
				_homeLandEditCtrl.SetFloorTileBrushCid(FloorTileBrushCids[num]);
			}
		}
	}

	private void OnWallShowModeChanged(IReadOnlyList<int> choices)
	{
		if (choices != null && choices.Count != 0)
		{
			int num = choices.get_Item(0);
			Singleton<HomeLandModule>.Instance.SetWallShowMode(num switch
			{
				0 => WallShowMode.AlwaysShow, 
				1 => WallShowMode.Auto, 
				_ => WallShowMode.AlwaysHide, 
			});
		}
	}

	private void OnClickFurniture()
	{
		_homeLandEditCtrl.AddFurniture();
	}

	private void OnClickPillar(HomeLandWallShape wallShape)
	{
		_homeLandEditCtrl.AddPillar(wallShape);
	}

	private void OnClickWallFurniture()
	{
		_homeLandEditCtrl.AddWallFurniture();
	}

	private void OnClickDoor()
	{
		_homeLandEditCtrl.AddDoor();
	}

	private void OnClickAddNpc()
	{
		if (Singleton<HomeLandModule>.Instance.HomeData.IsEditing && _homeLandEditCtrl.CurrentEditMode != HomeLandEditMode.FloorTile)
		{
			_homeLandNpcCtrl.AddNpc().Forget();
		}
	}

	private void OnClickEditState()
	{
		ChangeEditState().Forget();
	}

	private void OnClickCancelAllEdit()
	{
		CancelAllEdit().Forget();
	}

	private async UniTaskVoid ChangeEditState()
	{
		if (_isChangingEditState)
		{
			return;
		}
		_isChangingEditState = true;
		ui.editStateBtn.interactable = false;
		try
		{
			if (!Singleton<HomeLandModule>.Instance.HomeData.IsEditing)
			{
				if (Singleton<HomeLandModule>.Instance.EnterEditMode())
				{
					RefreshEditUI(isEditing: true);
				}
			}
			else if (await Singleton<HomeLandModule>.Instance.SaveAndExitEditMode())
			{
				RefreshEditUI(isEditing: false);
			}
		}
		finally
		{
			ui.editStateBtn.interactable = true;
			_isChangingEditState = false;
		}
	}

	private async UniTaskVoid CancelAllEdit()
	{
		if (_isChangingEditState || !Singleton<HomeLandModule>.Instance.HomeData.IsEditing)
		{
			return;
		}
		_isChangingEditState = true;
		ui.cancelEditBtn.interactable = false;
		try
		{
			if (await Singleton<HomeLandModule>.Instance.CancelEditMode())
			{
				RefreshEditUI(isEditing: false);
			}
		}
		finally
		{
			ui.cancelEditBtn.interactable = true;
			_isChangingEditState = false;
		}
	}

	private void RefreshEditUI(bool isEditing)
	{
		ui.dropdownCheckBox.SetActive(isEditing);
		ui.wallShowMode.SetActive(isEditing);
		ui.floorTileBrush.SetActive(isEditing && _homeLandEditCtrl.CurrentEditMode == HomeLandEditMode.FloorTile);
		RefreshAddEntityButtons(isEditing, _homeLandEditCtrl.CurrentEditMode);
		ui.npcBtn.gameObject.SetActive(isEditing && _homeLandEditCtrl.CurrentEditMode != HomeLandEditMode.FloorTile);
		ui.cancelEditBtn.gameObject.SetActive(isEditing);
		ui.editRect.SetActive(value: false);
		ui.selectRect.SetActive(isEditing && _homeLandEditCtrl.CurrentEditMode != HomeLandEditMode.None && _homeLandEditCtrl.CurrentEditMode != HomeLandEditMode.FloorTile);
		SetEditModeInteractable(interactable: true);
		if (_editStateText != null)
		{
			_editStateText.text = (isEditing ? "完成编辑" : "开始编辑");
		}
		if (_cancelEditText != null)
		{
			_cancelEditText.text = "取消编辑";
		}
	}

	public void ShowSelectMenu(bool show)
	{
		ui.selectRect.SetActive(show && _homeLandEditCtrl.CurrentEditMode != HomeLandEditMode.FloorTile);
	}

	public void ShowEditMenu(bool show)
	{
		bool flag = show && _homeLandEditCtrl.CurrentEditMode != HomeLandEditMode.FloorTile;
		ui.editRect.SetActive(flag);
		SetEditModeInteractable(!flag);
	}

	public void UpdateFurnitureDragHandle(BaseHomeLandEntity entity, Camera worldCamera, bool showPillarStretchHandle)
	{
		if (_furnitureDragHandle == null)
		{
			CreateFurnitureDragHandle();
		}
		if (showPillarStretchHandle && _pillarStretchHandle == null)
		{
			CreatePillarStretchHandle();
		}
		Canvas canvas = canvasEx?.currCav;
		if (_furnitureDragHandle == null || canvas == null || !TryGetDragHandleScreenBounds(entity, worldCamera, out var screenBounds, out var layoutChanged))
		{
			HideFurnitureDragHandle();
			return;
		}
		Vector2 vector = new Vector2(screenBounds.center.x, screenBounds.yMax + 8f + FurnitureDragHandleSize.y * 0.5f);
		if (entity is HomeLandPillarEntity)
		{
			if (layoutChanged)
			{
				_cachedPillarDragHandleScreenPosition = GetPillarDragHandleScreenPosition(entity, worldCamera, screenBounds, vector);
				_hasEvaluatedPillarStretchHandlePosition = false;
				_hasCachedPillarStretchHandlePosition = false;
			}
			vector = _cachedPillarDragHandleScreenPosition;
		}
		Camera cam = ((canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera);
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(transform, vector, cam, out var localPoint))
		{
			HideFurnitureDragHandle();
			return;
		}
		SetDragHandleVisible(_furnitureDragHandle, visible: true);
		_furnitureDragHandle.anchoredPosition = localPoint;
		if (!showPillarStretchHandle || !(entity is HomeLandPillarEntity) || _pillarStretchHandle == null)
		{
			SetDragHandleVisible(_pillarStretchHandle, visible: false);
			return;
		}
		if (!_hasEvaluatedPillarStretchHandlePosition)
		{
			_hasEvaluatedPillarStretchHandlePosition = true;
			_hasCachedPillarStretchHandlePosition = TryGetPillarStretchHandleScreenPosition(worldCamera, vector, out _cachedPillarStretchHandleScreenPosition);
		}
		if (!_hasCachedPillarStretchHandlePosition)
		{
			SetDragHandleVisible(_pillarStretchHandle, visible: false);
			return;
		}
		Vector2 cachedPillarStretchHandleScreenPosition = _cachedPillarStretchHandleScreenPosition;
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(transform, cachedPillarStretchHandleScreenPosition, cam, out var localPoint2))
		{
			SetDragHandleVisible(_pillarStretchHandle, visible: false);
			return;
		}
		SetDragHandleVisible(_pillarStretchHandle, visible: true);
		_pillarStretchHandle.anchoredPosition = localPoint2;
	}

	private bool TryGetDragHandleScreenBounds(BaseHomeLandEntity entity, Camera worldCamera, out Rect screenBounds, out bool layoutChanged)
	{
		screenBounds = default;
		layoutChanged = false;
		if (entity?.PresentationEntity == null || worldCamera == null)
		{
			return false;
		}
		HomeLandPresentationEntity presentationEntity = entity.PresentationEntity;
		if (!presentationEntity.IsLoaded)
		{
			return false;
		}
		Vector3 unityPosOfData = entity.unityPosOfData;
		Quaternion dirEulerQuaternion = HomeLandUtils.GetDirEulerQuaternion(entity.Direction);
		Rect safeArea = Screen.safeArea;
		Matrix4x4 worldToCameraMatrix = worldCamera.worldToCameraMatrix;
		Matrix4x4 projectionMatrix = worldCamera.projectionMatrix;
		Rect pixelRect = worldCamera.pixelRect;
		if (_hasDragHandleLayout && _dragHandleLayoutEntity == entity && _dragHandleLayoutWorldCamera == worldCamera && _dragHandleLayoutEntityPosition == unityPosOfData && _dragHandleLayoutEntityRotation == dirEulerQuaternion && _dragHandleLayoutWorldToCameraMatrix.Equals(worldToCameraMatrix) && _dragHandleLayoutProjectionMatrix.Equals(projectionMatrix) && _dragHandleLayoutCameraPixelRect.Equals(pixelRect) && _dragHandleLayoutSafeArea.Equals(safeArea))
		{
			screenBounds = _dragHandleLayoutScreenBounds;
			return true;
		}
		if (!presentationEntity.TryGetScreenBounds(worldCamera, out screenBounds))
		{
			InvalidateDragHandleLayout();
			return false;
		}
		_dragHandleLayoutEntity = entity;
		_dragHandleLayoutWorldCamera = worldCamera;
		_dragHandleLayoutEntityPosition = unityPosOfData;
		_dragHandleLayoutEntityRotation = dirEulerQuaternion;
		_dragHandleLayoutWorldToCameraMatrix = worldToCameraMatrix;
		_dragHandleLayoutProjectionMatrix = projectionMatrix;
		_dragHandleLayoutCameraPixelRect = pixelRect;
		_dragHandleLayoutSafeArea = safeArea;
		_dragHandleLayoutScreenBounds = screenBounds;
		_hasDragHandleLayout = true;
		_hasEvaluatedPillarStretchHandlePosition = false;
		_hasCachedPillarStretchHandlePosition = false;
		layoutChanged = true;
		return true;
	}

	private static Vector2 GetPillarDragHandleScreenPosition(BaseHomeLandEntity entity, Camera worldCamera, Rect screenBounds, Vector2 topPosition)
	{
		if (IsPillarDragHandlePositionValid(worldCamera, topPosition))
		{
			return topPosition;
		}
		float num = FurnitureDragHandleSize.x * 0.5f;
		float num2 = FurnitureDragHandleSize.y * 0.5f;
		Vector2 vector = new Vector2(screenBounds.center.x, screenBounds.yMin - 8f - num2);
		if (IsPillarDragHandlePositionValid(worldCamera, vector))
		{
			return vector;
		}
		Vector2 vector2 = new Vector2(screenBounds.xMin - 8f - num, screenBounds.center.y);
		if (IsPillarDragHandlePositionValid(worldCamera, vector2))
		{
			return vector2;
		}
		Vector2 vector3 = new Vector2(screenBounds.xMax + 8f + num, screenBounds.center.y);
		if (IsPillarDragHandlePositionValid(worldCamera, vector3))
		{
			return vector3;
		}
		Vector3 vector4 = worldCamera.WorldToScreenPoint(entity.unityPosOfData);
		Rect safeArea = Screen.safeArea;
		return new Vector2(Mathf.Clamp(vector4.x, safeArea.xMin + num, safeArea.xMax - num), Mathf.Clamp(vector4.y, safeArea.yMin + num2, safeArea.yMax - num2));
	}

	private static bool IsPillarDragHandlePositionValid(Camera worldCamera, Vector2 screenPosition)
	{
		if (worldCamera == null)
		{
			return false;
		}
		float num = FurnitureDragHandleSize.x * 0.5f;
		float num2 = FurnitureDragHandleSize.y * 0.5f;
		Rect safeArea = Screen.safeArea;
		if (screenPosition.x >= safeArea.xMin + num && screenPosition.x <= safeArea.xMax - num && screenPosition.y >= safeArea.yMin + num2)
		{
			return screenPosition.y <= safeArea.yMax - num2;
		}
		return false;
	}

	private static bool TryGetPillarStretchHandleScreenPosition(Camera worldCamera, Vector2 dragHandlePosition, out Vector2 position)
	{
		float num = FurnitureDragHandleSize.x + 8f;
		float num2 = FurnitureDragHandleSize.y + 8f;
		position = dragHandlePosition + Vector2.right * num;
		if (IsPillarDragHandlePositionValid(worldCamera, position))
		{
			return true;
		}
		position = dragHandlePosition + Vector2.left * num;
		if (IsPillarDragHandlePositionValid(worldCamera, position))
		{
			return true;
		}
		position = dragHandlePosition + Vector2.up * num2;
		if (IsPillarDragHandlePositionValid(worldCamera, position))
		{
			return true;
		}
		position = dragHandlePosition + Vector2.down * num2;
		if (IsPillarDragHandlePositionValid(worldCamera, position))
		{
			return true;
		}
		Rect safeArea = Screen.safeArea;
		if (TryGetSeparatedClampedPosition(dragHandlePosition + Vector2.right * num, dragHandlePosition, safeArea, num, num2, out position))
		{
			return true;
		}
		if (TryGetSeparatedClampedPosition(dragHandlePosition + Vector2.left * num, dragHandlePosition, safeArea, num, num2, out position))
		{
			return true;
		}
		if (TryGetSeparatedClampedPosition(dragHandlePosition + Vector2.up * num2, dragHandlePosition, safeArea, num, num2, out position))
		{
			return true;
		}
		return TryGetSeparatedClampedPosition(dragHandlePosition + Vector2.down * num2, dragHandlePosition, safeArea, num, num2, out position);
	}

	private static bool TryGetSeparatedClampedPosition(Vector2 candidate, Vector2 dragHandlePosition, Rect safeArea, float horizontalStep, float verticalStep, out Vector2 position)
	{
		float num = FurnitureDragHandleSize.x * 0.5f;
		float num2 = FurnitureDragHandleSize.y * 0.5f;
		position = new Vector2(Mathf.Clamp(candidate.x, safeArea.xMin + num, safeArea.xMax - num), Mathf.Clamp(candidate.y, safeArea.yMin + num2, safeArea.yMax - num2));
		Vector2 vector = position - dragHandlePosition;
		if (!(Mathf.Abs(vector.x) >= horizontalStep - 0.01f))
		{
			return Mathf.Abs(vector.y) >= verticalStep - 0.01f;
		}
		return true;
	}

	public bool IsFurnitureDragHandleHit(Vector2 screenPosition)
	{
		if (_furnitureDragHandle == null || !_furnitureDragHandle.gameObject.activeInHierarchy)
		{
			return false;
		}
		Canvas canvas = canvasEx?.currCav;
		if (canvas == null)
		{
			return false;
		}
		Camera cam = ((canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera);
		return RectTransformUtility.RectangleContainsScreenPoint(_furnitureDragHandle, screenPosition, cam);
	}

	public bool IsPillarStretchHandleHit(Vector2 screenPosition)
	{
		if (_pillarStretchHandle == null || !_pillarStretchHandle.gameObject.activeInHierarchy)
		{
			return false;
		}
		Canvas canvas = canvasEx?.currCav;
		if (canvas == null)
		{
			return false;
		}
		Camera cam = ((canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera);
		return RectTransformUtility.RectangleContainsScreenPoint(_pillarStretchHandle, screenPosition, cam);
	}

	public void HideFurnitureDragHandle()
	{
		SetDragHandleVisible(_furnitureDragHandle, visible: false);
		SetDragHandleVisible(_pillarStretchHandle, visible: false);
		InvalidateDragHandleLayout();
	}

	private static void SetDragHandleVisible(RectTransform handle, bool visible)
	{
		if (!(handle == null) && handle.gameObject.activeSelf != visible)
		{
			handle.gameObject.SetActive(visible);
			if (visible)
			{
				handle.SetAsLastSibling();
			}
		}
	}

	private void InvalidateDragHandleLayout()
	{
		_dragHandleLayoutEntity = null;
		_dragHandleLayoutWorldCamera = null;
		_hasDragHandleLayout = false;
		_hasEvaluatedPillarStretchHandlePosition = false;
		_hasCachedPillarStretchHandlePosition = false;
	}

	private void CreateFurnitureDragHandle()
	{
		GameObject gameObject = new GameObject("FurnitureDragHandle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
		_furnitureDragHandle = gameObject.GetComponent<RectTransform>();
		_furnitureDragHandle.SetParent(transform, worldPositionStays: false);
		_furnitureDragHandle.anchorMin = transform.pivot;
		_furnitureDragHandle.anchorMax = transform.pivot;
		_furnitureDragHandle.pivot = new Vector2(0.5f, 0.5f);
		_furnitureDragHandle.sizeDelta = FurnitureDragHandleSize;
		Image component = gameObject.GetComponent<Image>();
		component.sprite = resLoader.LoadABAsset<Sprite>("Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_01_01.png");
		component.preserveAspect = true;
		component.raycastTarget = false;
		gameObject.SetActive(value: false);
	}

	private void CreatePillarStretchHandle()
	{
		GameObject gameObject = new GameObject("PillarStretchHandle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
		_pillarStretchHandle = gameObject.GetComponent<RectTransform>();
		_pillarStretchHandle.SetParent(transform, worldPositionStays: false);
		_pillarStretchHandle.anchorMin = transform.pivot;
		_pillarStretchHandle.anchorMax = transform.pivot;
		_pillarStretchHandle.pivot = new Vector2(0.5f, 0.5f);
		_pillarStretchHandle.sizeDelta = FurnitureDragHandleSize;
		Image component = gameObject.GetComponent<Image>();
		component.sprite = resLoader.LoadABAsset<Sprite>("Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_01_02.png") ?? resLoader.LoadABAsset<Sprite>("Res/05_Images/Sprite/UIQuestTrack/UIQuestTrack_Mission_01_01.png");
		component.preserveAspect = true;
		component.raycastTarget = false;
		gameObject.SetActive(value: false);
	}

	private void CreateWallShapeButtons()
	{
		RectTransform rectTransform = ui.pillarBtn.transform as RectTransform;
		if (!(rectTransform == null))
		{
			ConfigureWallShapeButton(ui.pillarBtn, "直墙", new Vector2(-279f, 466f));
			_cornerWallBtn = CloneWallShapeButton(rectTransform, "PillarCornerBtn", "转角墙", new Vector2(-102.6f, 466f));
			_tJunctionWallBtn = CloneWallShapeButton(rectTransform, "PillarTJunctionBtn", "T型墙", new Vector2(-279f, 426f));
			_crossWallBtn = CloneWallShapeButton(rectTransform, "PillarCrossBtn", "十字墙", new Vector2(-102.6f, 426f));
		}
	}

	private ExButton CloneWallShapeButton(RectTransform source, string name, string label, Vector2 anchoredPosition)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(source.gameObject, source.parent, worldPositionStays: false);
		gameObject.name = name;
		ExButton component = gameObject.GetComponent<ExButton>();
		ConfigureWallShapeButton(component, label, anchoredPosition);
		gameObject.SetActive(value: false);
		return component;
	}

	private static void ConfigureWallShapeButton(ExButton button, string label, Vector2 anchoredPosition)
	{
		if (!(button == null))
		{
			if (button.transform is RectTransform rectTransform)
			{
				rectTransform.anchoredPosition = anchoredPosition;
			}
			ExText componentInChildren = button.GetComponentInChildren<ExText>(includeInactive: true);
			if (componentInChildren != null)
			{
				componentInChildren.text = label;
			}
		}
	}

	private void RefreshAddEntityButtons(bool isEditing, HomeLandEditMode editMode)
	{
		ui.wallFurnitureBtn.gameObject.SetActive(isEditing && editMode == HomeLandEditMode.WallFurniture);
		ui.doorBtn.gameObject.SetActive(isEditing && editMode == HomeLandEditMode.WallFurniture);
		ui.furnitureBtn.gameObject.SetActive(isEditing && editMode == HomeLandEditMode.Furniture);
		bool active = isEditing && editMode == HomeLandEditMode.Pillar;
		ui.pillarBtn.gameObject.SetActive(active);
		_cornerWallBtn?.gameObject.SetActive(active);
		_tJunctionWallBtn?.gameObject.SetActive(active);
		_crossWallBtn?.gameObject.SetActive(active);
	}

	private void SetEditModeInteractable(bool interactable)
	{
		if (_editModeCanvasGroup != null)
		{
			_editModeCanvasGroup.interactable = interactable;
		}
	}
}
