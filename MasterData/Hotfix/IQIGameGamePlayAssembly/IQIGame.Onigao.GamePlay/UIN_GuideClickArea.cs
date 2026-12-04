using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GuideClickArea : UIBaseNode
{
	protected class UIB_UIN_GuideClickArea
	{
		public EventTriggerListener triggerListener { get; protected set; }

		public GameObject talkPos1 { get; protected set; }

		public GameObject talkPos2 { get; protected set; }

		public GameObject talkPos3 { get; protected set; }

		public GameObject talkPos4 { get; protected set; }

		public GameObject talkPos5 { get; protected set; }

		public RectTransform buttonRect { get; protected set; }

		public ExImage buttonImg { get; protected set; }

		public ImageHollowOut imageHollowOut { get; protected set; }

		public ExImage image { get; protected set; }

		public ExText text { get; protected set; }

		public ExCanvas clickAreaCanvas { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<EventTriggerListener>("triggerListener", out var value);
			triggerListener = value;
			__binding.TryGetVariableValue<GameObject>("talkPos1", out var value2);
			talkPos1 = value2;
			__binding.TryGetVariableValue<GameObject>("talkPos2", out var value3);
			talkPos2 = value3;
			__binding.TryGetVariableValue<GameObject>("talkPos3", out var value4);
			talkPos3 = value4;
			__binding.TryGetVariableValue<GameObject>("talkPos4", out var value5);
			talkPos4 = value5;
			__binding.TryGetVariableValue<GameObject>("talkPos5", out var value6);
			talkPos5 = value6;
			__binding.TryGetVariableValue<RectTransform>("buttonRect", out var value7);
			buttonRect = value7;
			__binding.TryGetVariableValue<ExImage>("buttonImg", out var value8);
			buttonImg = value8;
			__binding.TryGetVariableValue<ImageHollowOut>("imageHollowOut", out var value9);
			imageHollowOut = value9;
			__binding.TryGetVariableValue<ExImage>("image", out var value10);
			image = value10;
			__binding.TryGetVariableValue<ExText>("text", out var value11);
			text = value11;
			__binding.TryGetVariableValue<ExCanvas>("clickAreaCanvas", out var value12);
			clickAreaCanvas = value12;
		}
	}

	private struct GuideStepClickAreaRuntimeData
	{
		public string centerImagePath;

		public string punchImagePath;

		public int imgWidth;

		public int imgHeight;

		public string guidePath;

		public float offsetX;

		public float offsetY;

		public int startTime;

		public int closeTime;

		public float alpha;

		public int showPos;

		public int npcID;

		public int bubbleID;

		public string btnText;

		public float yOffset;

		public bool longPress;

		public static GuideStepClickAreaRuntimeData Create(GuideStepClickAreaTemplateData data)
		{
			return new GuideStepClickAreaRuntimeData
			{
				centerImagePath = data.centerImagePath,
				punchImagePath = data.punchImagePath,
				imgWidth = data.imgWidth,
				imgHeight = data.imgHeight,
				guidePath = data.guidePath,
				offsetX = data.offsetX,
				offsetY = data.offsetY,
				startTime = data.startTime,
				closeTime = data.closeTime,
				alpha = data.alpha,
				showPos = data.showPos,
				npcID = data.npcID,
				bubbleID = data.bubbleID,
				btnText = data.btnText,
				yOffset = data.yOffset,
				longPress = data.longPress
			};
		}
	}

	private GameObject targetObject;

	private Dictionary<int, UIN_GuideClickAreaTalk> guideClickAreaTalks;

	private const float PressTimeThreshold = 0.5f;

	private bool _pressStart;

	private float _pressedTimeLeft;

	private float _closeDelayTime;

	private uint _delayShowTimer;

	private bool _hasLastRect;

	private uint _showVersion;

	private RectTransform _buttonParent;

	private Canvas _targetCanvas;

	private Canvas _guideCanvas;

	private Camera _targetCamera;

	private Camera _guideCamera;

	private Vector3 _lastTargetWorldPosition;

	private Vector3 _lastButtonParentPosition;

	private Quaternion _lastButtonParentRotation;

	private Vector3 _lastButtonParentScale;

	private Vector3 _lastTargetCameraPosition;

	private Quaternion _lastTargetCameraRotation;

	private Matrix4x4 _lastTargetCameraProjectionMatrix;

	private Rect _lastTargetCameraPixelRect;

	private Vector3 _lastGuideCameraPosition;

	private Quaternion _lastGuideCameraRotation;

	private Matrix4x4 _lastGuideCameraProjectionMatrix;

	private Rect _lastGuideCameraPixelRect;

	private int _lastScreenWidth;

	private int _lastScreenHeight;

	private bool _positionContextInitialized;

	private bool _hasPositionState;

	private bool _hollowClipEnabled;

	private int guideId { get; set; }

	private int guideSubId { get; set; }

	private GuideStepClickAreaRuntimeData runtimeData { get; set; }

	private Rect lastRect { get; set; }

	protected UIB_UIN_GuideClickArea ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GuideClickArea();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		guideClickAreaTalks = DictionaryPool<int, UIN_GuideClickAreaTalk>.Get();
		guideClickAreaTalks.Add(1, InitChildNode<UIN_GuideClickAreaTalk>(ui.talkPos1));
		guideClickAreaTalks.Add(2, InitChildNode<UIN_GuideClickAreaTalk>(ui.talkPos2));
		guideClickAreaTalks.Add(3, InitChildNode<UIN_GuideClickAreaTalk>(ui.talkPos3));
		guideClickAreaTalks.Add(4, InitChildNode<UIN_GuideClickAreaTalk>(ui.talkPos4));
		guideClickAreaTalks.Add(5, InitChildNode<UIN_GuideClickAreaTalk>(ui.talkPos5));
		ui.triggerListener.onClick += OnPointerClick;
		ui.triggerListener.onDown += OnPointerDown;
		ui.triggerListener.onUp += OnPointerUp;
	}

	protected override void OnShow()
	{
		ui.clickAreaCanvas.UpdateSortingOrderByParent();
		ui.imageHollowOut.SetHollowClipEnable(v: false);
		_hollowClipEnabled = false;
		ResetPositionContext();
		RefreshPosition();
		SetBtnSize();
		_hasLastRect = false;
		RefreshImgHollowOut();
		ShowGuideTalk();
		ShowBtnGuideLabel();
		ui.text.rectTransform.anchoredPosition = new Vector2(0f, 0f - runtimeData.yOffset);
		if (runtimeData.closeTime > 0)
		{
			_closeDelayTime = Time.time + (float)runtimeData.closeTime;
		}
		else
		{
			_closeDelayTime = 0f;
		}
	}

	protected override void OnHide()
	{
		CancelPendingShow();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		CancelPendingShow();
		DictionaryPool<int, UIN_GuideClickAreaTalk>.Put(guideClickAreaTalks);
		ui.triggerListener.onClick -= OnPointerClick;
		ui.triggerListener.onDown -= OnPointerDown;
		ui.triggerListener.onUp -= OnPointerUp;
	}

	protected override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (_pressStart)
		{
			_pressedTimeLeft -= deltaTime;
			if (_pressedTimeLeft < 0f)
			{
				_pressStart = false;
				GuideSubEnd();
			}
		}
		if (_closeDelayTime > 0f && Time.time > _closeDelayTime)
		{
			SimulateTargetClick();
		}
		if (!(targetObject == null) && RefreshPosition())
		{
			RefreshImgHollowOut();
		}
	}

	private void SimulateTargetClick()
	{
		ExecuteEvents.Execute(targetObject, new PointerEventData(EventSystem.current), ExecuteEvents.submitHandler);
		GuideSubEnd();
	}

	private void GuideSubEnd()
	{
		base.CloseParentWindow();
		Singleton<GuideModule>.Instance.GuideSubEnd(guideSubId).Forget();
	}

	private void OnPointerDown(GameObject go, PointerEventData eventData)
	{
		if (!runtimeData.longPress)
		{
			return;
		}
		_pressStart = true;
		_pressedTimeLeft = 0.5f;
		if (targetObject != null)
		{
			EventTriggerListener eventTriggerListener = EventTriggerListener.Get(targetObject);
			if (eventTriggerListener != null)
			{
				eventTriggerListener.OnPointerDown(eventData);
			}
		}
	}

	private void OnPointerUp(GameObject go, PointerEventData eventData)
	{
		if (!runtimeData.longPress)
		{
			return;
		}
		_pressStart = false;
		if (targetObject != null)
		{
			EventTriggerListener eventTriggerListener = EventTriggerListener.Get(targetObject);
			if (eventTriggerListener != null)
			{
				eventTriggerListener.OnPointerUp(eventData);
			}
		}
	}

	private void OnPointerClick(GameObject go, PointerEventData eventData)
	{
		if (!runtimeData.longPress)
		{
			SimulateTargetClick();
		}
	}

	private bool RefreshPosition()
	{
		if (targetObject == null)
		{
			return false;
		}
		if (_buttonParent == null)
		{
			_buttonParent = ui.buttonRect.parent as RectTransform;
			if (_buttonParent == null)
			{
				return false;
			}
		}
		if (!_positionContextInitialized)
		{
			_targetCanvas = targetObject.GetComponentInParent<Canvas>();
			_targetCamera = ((_targetCanvas == null) ? ManagerCenter.UI.MainCamera : GetCanvasCamera(_targetCanvas));
			_guideCanvas = _buttonParent.GetComponentInParent<Canvas>();
			_guideCamera = GetCanvasCamera(_guideCanvas);
			_positionContextInitialized = true;
		}
		Vector3 position = targetObject.transform.position;
		if (!IsPositionDirty(position))
		{
			return false;
		}
		Vector3 worldPoint = position + new Vector3(runtimeData.offsetX, runtimeData.offsetY, 0f);
		Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(_targetCamera, worldPoint);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_buttonParent, screenPoint, _guideCamera, out var localPoint))
		{
			ui.buttonRect.anchoredPosition = localPoint;
			SavePositionState(position);
			return true;
		}
		return false;
	}

	private bool IsPositionDirty(Vector3 targetWorldPosition)
	{
		if (!_hasPositionState)
		{
			return true;
		}
		if (targetWorldPosition != _lastTargetWorldPosition || _buttonParent.position != _lastButtonParentPosition || _buttonParent.rotation != _lastButtonParentRotation || _buttonParent.lossyScale != _lastButtonParentScale || _lastScreenWidth != Screen.width || _lastScreenHeight != Screen.height)
		{
			return true;
		}
		if (_targetCamera != null && (_targetCamera.transform.position != _lastTargetCameraPosition || _targetCamera.transform.rotation != _lastTargetCameraRotation || !_targetCamera.projectionMatrix.Equals(_lastTargetCameraProjectionMatrix) || !_targetCamera.pixelRect.Equals(_lastTargetCameraPixelRect)))
		{
			return true;
		}
		if (_guideCamera != null)
		{
			if (!(_guideCamera.transform.position != _lastGuideCameraPosition) && !(_guideCamera.transform.rotation != _lastGuideCameraRotation) && _guideCamera.projectionMatrix.Equals(_lastGuideCameraProjectionMatrix))
			{
				return !_guideCamera.pixelRect.Equals(_lastGuideCameraPixelRect);
			}
			return true;
		}
		return false;
	}

	private void SavePositionState(Vector3 targetWorldPosition)
	{
		_lastTargetWorldPosition = targetWorldPosition;
		_lastButtonParentPosition = _buttonParent.position;
		_lastButtonParentRotation = _buttonParent.rotation;
		_lastButtonParentScale = _buttonParent.lossyScale;
		_lastScreenWidth = Screen.width;
		_lastScreenHeight = Screen.height;
		if (_targetCamera != null)
		{
			_lastTargetCameraPosition = _targetCamera.transform.position;
			_lastTargetCameraRotation = _targetCamera.transform.rotation;
			_lastTargetCameraProjectionMatrix = _targetCamera.projectionMatrix;
			_lastTargetCameraPixelRect = _targetCamera.pixelRect;
		}
		if (_guideCamera != null)
		{
			_lastGuideCameraPosition = _guideCamera.transform.position;
			_lastGuideCameraRotation = _guideCamera.transform.rotation;
			_lastGuideCameraProjectionMatrix = _guideCamera.projectionMatrix;
			_lastGuideCameraPixelRect = _guideCamera.pixelRect;
		}
		_hasPositionState = true;
	}

	private void ResetPositionContext()
	{
		_buttonParent = null;
		_targetCanvas = null;
		_guideCanvas = null;
		_targetCamera = null;
		_guideCamera = null;
		_positionContextInitialized = false;
		_hasPositionState = false;
	}

	private void SetBtnSize()
	{
		Vector2 sizeDelta = new Vector2(runtimeData.imgWidth, runtimeData.imgHeight);
		ui.buttonRect.sizeDelta = sizeDelta;
	}

	private static Camera GetCanvasCamera(Canvas canvas)
	{
		if (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			return null;
		}
		if (!(canvas.worldCamera != null))
		{
			return ManagerCenter.UI.UICamera;
		}
		return canvas.worldCamera;
	}

	private void LoadCenterImg()
	{
		string atlasSpritePath = PathConstant.GetAtlasSpritePath("UIGuide", runtimeData.centerImagePath);
		SetImageSprite(ui.buttonImg, atlasSpritePath);
		Color color = ui.buttonImg.color;
		color.a = runtimeData.alpha;
		ui.buttonImg.color = color;
	}

	private async UniTask LoadHoleImg(uint showVersion)
	{
		string texturePath = PathConstant.GetTexturePath(runtimeData.punchImagePath);
		Texture2D hollowTex = await resLoader.LoadABAssetAwait<Texture2D>(texturePath);
		if (IsShowVersionValid(showVersion))
		{
			ui.imageHollowOut.SetHollowTex(hollowTex);
		}
	}

	private void RefreshImgHollowOut()
	{
		Vector2 vector = ui.buttonRect.sizeDelta + new Vector2(20f, 20f);
		Vector2 anchoredPosition = ui.buttonRect.anchoredPosition;
		Rect rect = new Rect(anchoredPosition.x - vector.x / 2f, anchoredPosition.y - vector.y / 2f, vector.x, vector.y);
		bool num = !_hasLastRect || rect != lastRect;
		if (!_hollowClipEnabled)
		{
			ui.imageHollowOut.SetHollowClipEnable(v: true);
			_hollowClipEnabled = true;
		}
		if (num)
		{
			ui.imageHollowOut.SetHollowRect(rect);
			lastRect = rect;
			_hasLastRect = true;
		}
	}

	private void ShowBtnGuideLabel()
	{
		if (string.IsNullOrEmpty(runtimeData.btnText))
		{
			ui.text.gameObject.SetActive(value: false);
			return;
		}
		ui.text.gameObject.SetActive(value: true);
		ui.text.text = runtimeData.btnText;
	}

	private void ShowGuideTalk()
	{
		int showPos = runtimeData.showPos;
		foreach (int key in guideClickAreaTalks.Keys)
		{
			if (key == showPos)
			{
				guideClickAreaTalks.get_Item(key).Show(runtimeData.npcID, runtimeData.bubbleID);
			}
			else
			{
				guideClickAreaTalks.get_Item(key).Hide();
			}
		}
	}

	private async UniTask DelayShowClickAreaGuide(uint showVersion)
	{
		StopTimer();
		if (runtimeData.startTime > 0)
		{
			try
			{
				_delayShowTimer = ManagerCenter.Timer.StartOneTimer(runtimeData.startTime);
				await _delayShowTimer.AwaitTimer();
			}
			catch (OperationCanceledException)
			{
				return;
			}
			catch (Exception)
			{
			}
			_delayShowTimer = 0u;
		}
		IsShowVersionValid(showVersion);
	}

	public async UniTask Show(int guideId, int guideSubId, GuideStepClickAreaTemplateData templateData)
	{
		uint showVersion = ++_showVersion;
		this.guideId = guideId;
		this.guideSubId = guideSubId;
		runtimeData = GuideStepClickAreaRuntimeData.Create(templateData);
		targetObject = null;
		_hasLastRect = false;
		ResetPositionContext();
		try
		{
			GameObject gameObject = await Singleton<GuideModule>.Instance.FindTargetObject(GuideStepTemplateType.ClickArea, runtimeData.guidePath);
			if (!IsShowVersionValid(showVersion))
			{
				return;
			}
			targetObject = gameObject;
		}
		catch (OperationCanceledException)
		{
			return;
		}
		catch (Exception ex2)
		{
			LogGame.LogError($"点击区域引导显示失败: {ex2.Message}，引导ID: {guideId} 子引导ID： {guideSubId}");
			base.CloseParentWindow();
			return;
		}
		LoadCenterImg();
		await LoadHoleImg(showVersion);
		if (IsShowVersionValid(showVersion))
		{
			await DelayShowClickAreaGuide(showVersion);
			if (IsShowVersionValid(showVersion))
			{
				Show();
			}
		}
	}

	public void CancelPendingShow()
	{
		_showVersion++;
		StopTimer();
		targetObject = null;
		_closeDelayTime = 0f;
		_hasLastRect = false;
		ResetPositionContext();
		ui.imageHollowOut.SetHollowClipEnable(v: false);
		_hollowClipEnabled = false;
	}

	private bool IsShowVersionValid(uint showVersion)
	{
		if (showVersion == _showVersion && !isDisposed && belongWindow != null)
		{
			return belongWindow.isActive;
		}
		return false;
	}

	private void StopTimer()
	{
		if (_delayShowTimer != 0)
		{
			_delayShowTimer.StopTimer();
			_delayShowTimer = 0u;
		}
	}
}
