#define LOG_PUBLISH
#define LOG_WARNING
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Main.Client;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class GuideTutorialPanelController : APanelController
{
	private const int MAX_CLICK_NO_TARGET = 10;

	private const float MAX_FIND_TIME = 3f;

	private MonoGuideTutorialPanelController monoData;

	private NavigationDataController _navigationController;

	private PlayerAimViewComponent _playerAimViewComponent;

	private eMaskShape _curMaskShape;

	private eCheckTurnType _checkSlideType;

	private uint _guideInstructTimerId;

	private uint _fingerSlideTimerId;

	private bool _beginCheckSlide;

	private float _startRotationY;

	private float _targetRotationY;

	private RectTransform _currentClickTargetPath;

	private GuideClickData _currClickGuideData;

	private GuideClickData _nextClickGuideData;

	private float _currentClickGuideFindTime;

	private float _currentClickGuideDelayTime;

	private int _clickNoTargetCount;

	private GuideMask _guideMask;

	private const string RectangleItemPath = "GuideInstructFrameItem";

	private const string RectangleAniIn = "Ani_GuideInstructFrameItem_In";

	private const string RectangleAniIn_InGame = "Ani_GuideInstructFrameItem_In_High";

	private const string RectangleAniIdle = "Ani_GuideInstructFrameItem_idle";

	private const string RectangleAniOut = "Ani_GuideInstructFrameItem_Out";

	private const string RoundItemPath = "GuideInstructRoundItem";

	private const string RoundAniIn = "Ani_GuideInstructRoundItem_In";

	private const string RoundAniIdle = "Ani_GuideInstructRoundItem_idle";

	private const string RoundAniOut = "Ani_GuideInstructRoundItem_Out";

	private const string FingerSlideItemPath = "GuideTouchPanelController";

	private const string FingerSlideAniIn = "Ani_GuideTouchPanelController_In";

	private const string FingerSlideAniIdle = "Ani_GuideTouchPanelController_Idle";

	private const string FingerSlideAniOut = "Ani_GuideTouchPanelController_Out";

	private RectTransform _rectangleRect;

	private RectTransform _roundRect;

	private Animation _rectangleAni;

	private Animation _roundAni;

	private GuideTouchPanelController _fingerSlideRect;

	private Animation _fingerSlideAni;

	private bool needUpdateCheck;

	private const float ToleranceTime = 3f;

	private float currentProgressTime;

	private GuideClickTipItem _guideClickTipItem;

	protected override void OnOpen()
	{
		UIUtils.SetActive(monoData.contentMask.gameObject, flag: true);
		UIUtils.SetActive(monoData.btnTemp.gameObject, flag: false);
		RegisterSignals();
		ProcessInitialData();
		CSnapLogInstance.Publish("[引导][GuideTutorialPanelController] Open");
	}

	protected override void OnClose()
	{
		UnregisterSignals();
		_guideMask?.Clear();
		_guideMask = null;
		CSnapLogInstance.Publish("[引导][GuideTutorialPanelController] Close");
		base.OnClose();
	}

	protected override void OnShow()
	{
		needUpdateCheck = true;
		AddUpdate();
		ResetClickNoTargetCount();
	}

	protected override void OnHide()
	{
		RemoveUpdate();
		ResetGuideState();
		CleanupFingerSlide();
		ResetGuideInteract();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		UpdateSlideCheck();
		UpdateClickGuide();
		UpdateCheck();
		if (_fingerSlideRect != null && _fingerSlideRect.StartUpdate)
		{
			_fingerSlideRect.Update();
		}
	}

	private void RegisterSignals()
	{
		Signals.Get<FlowUISilentClickStartListenSignal>().AddListener(ActiveSilentMask);
		Signals.Get<FlowUIClickStartListenSignal>().AddListener(ActiveMask);
		Signals.Get<FlowFingerSlideStartListenSignal>().AddListener(CreateGestureItem);
		Signals.Get<FlowFingerSlideEndListenSignal>().AddListener(CloseGestureItem);
		Signals.Get<Guide_SetFingerSlideValueSignal>().AddListener(BeginFingerSlideCheck);
		Signals.Get<FlowGuideJumpCurrentClick>().AddListener(ClickJump);
		Signals.Get<FlowForceCompleteCurrentSignal>().AddListener(ForceCloseCurrentGuide);
		Signals.Get<FlowGuideMaskStatusSignal>().AddListener(ChangeEmptyMask);
	}

	private void UnregisterSignals()
	{
		Signals.Get<FlowUISilentClickStartListenSignal>().RemoveListener(ActiveSilentMask);
		Signals.Get<FlowUIClickStartListenSignal>().RemoveListener(ActiveMask);
		Signals.Get<FlowFingerSlideStartListenSignal>().RemoveListener(CreateGestureItem);
		Signals.Get<FlowFingerSlideEndListenSignal>().RemoveListener(CloseGestureItem);
		Signals.Get<Guide_SetFingerSlideValueSignal>().RemoveListener(BeginFingerSlideCheck);
		Signals.Get<FlowGuideJumpCurrentClick>().RemoveListener(ClickJump);
		Signals.Get<FlowForceCompleteCurrentSignal>().RemoveListener(ForceCloseCurrentGuide);
		Signals.Get<FlowGuideMaskStatusSignal>().RemoveListener(ChangeEmptyMask);
	}

	private void ProcessInitialData()
	{
		if (Data is UIGuideTutorialData uIGuideTutorialData)
		{
			ActiveMask(uIGuideTutorialData.data);
			Properties.Data = null;
		}
	}

	private void UpdateSlideCheck()
	{
		if (_beginCheckSlide && CheckSlideValid())
		{
			_beginCheckSlide = false;
			Signals.Get<Guide_FingerSlideDoneSignal>().Dispatch(_targetRotationY);
		}
	}

	private void UpdateClickGuide()
	{
		if (_nextClickGuideData.uiPath != null || _nextClickGuideData.isBattleUI)
		{
			HandleClickGuide();
		}
	}

	private void HandleClickGuide()
	{
		if (_nextClickGuideData.uiPath != null)
		{
			if (_currentClickTargetPath == null)
			{
				_currentClickTargetPath = CSnap.Core.MonoSingleton<UIViewManager>.Instance.FindUINodeByPath(_nextClickGuideData.uiName, _nextClickGuideData.uiPath) as RectTransform;
			}
			_currentClickGuideFindTime += Time.deltaTime;
			if (_currentClickTargetPath == null)
			{
				HandleMissingClickTarget();
			}
			else
			{
				HandleFoundClickTarget();
			}
		}
		else if (_nextClickGuideData.isBattleUI)
		{
			HandleFoundClickTarget();
		}
	}

	private void HandleMissingClickTarget()
	{
		if (_currentClickGuideFindTime >= 3f)
		{
			CSnapLogInstance.Warning($"[引导][GuideTutorialPanelController] ClickPath Not Found guideId:{_nextClickGuideData.guideGroupId} panelName:{_nextClickGuideData.uiName} path:{_nextClickGuideData.uiPath} flowName:{CSnap.Core.MonoSingleton<GuideManager>.Instance.FlowName}");
			ResetClickGuideData();
		}
	}

	private void HandleFoundClickTarget()
	{
		if (_currentClickGuideDelayTime > 0f)
		{
			_currentClickGuideDelayTime -= Time.deltaTime;
			return;
		}
		PullUpMask(_nextClickGuideData, _currentClickTargetPath);
		ResetClickGuideData();
	}

	private void ResetClickGuideData()
	{
		_currentClickGuideFindTime = 0f;
		_nextClickGuideData = default;
		_currentClickTargetPath = null;
	}

	public void ClickCallBack(bool isTarget)
	{
		if (!IsDestroyed)
		{
			if (isTarget)
			{
				UIUtils.SetActive(monoData?.btnTemp.gameObject, flag: false);
			}
		}
		else
		{
			CSnapLogInstance.Error("[引导][GuideTutorialPanelController] 界面关闭了，但是还是有人调用callback");
		}
		ClickJump(isTarget);
		Signals.Get<FlowUIClickSignal>().Dispatch(isTarget);
	}

	public void ClickJump(bool isTarget, int guideGroupId = 0, int guideStepId = 0)
	{
		if (isTarget)
		{
			if (_currClickGuideData.isLeafNode)
			{
				_currClickGuideData = default;
				needUpdateCheck = false;
				currentProgressTime = 0f;
				CloseRequest(this);
			}
			else
			{
				_currClickGuideData = default;
				needUpdateCheck = false;
				currentProgressTime = 0f;
				CloseHighlightBorder();
				_guideMask?.InitEmptyMask();
			}
			UIUtils.SetActive(_guideClickTipItem?.gameObject, flag: false);
		}
	}

	public void ForceCloseCurrentGuide()
	{
		CloseGuideMask();
		CloseGestureItem();
		ResetClickGuideData();
	}

	public void OnBtnSkipCall()
	{
		if (CSnap.Core.MonoSingleton<GuideManager>.Instance.CurGuideTargetMode > 0)
		{
			Tables tables = PbConfigManager.GetTables();
			GameConst gameConst = tables.TbGameConst.Get(10037);
			int value = (tables.TbGameModeLobby.Get((gameConst?.IntData).Value)?.Id).Value;
			Signals.Get<LobbyGameModeChangeSignal>().Dispatch(value, arg2: false);
		}
		CSnap.Core.MonoSingleton<GuideManager>.Instance.FinishAllGuideGroup();
		Close();
	}

	public void OnBtnSkipAllCall()
	{
		Signals.Get<FlowGuideJumpCurrentGuideGroup>().Dispatch();
		Close();
	}

	private void UpdateClickNoTargetCount(bool isTarget)
	{
		_clickNoTargetCount = ((!isTarget) ? (_clickNoTargetCount + 1) : 0);
		if (_clickNoTargetCount > 10)
		{
			_clickNoTargetCount = 0;
			CSnapLogInstance.Publish($"[引导][GuideTutorialPanelController] guideMaskClick Cross {10}");
		}
	}

	private void ResetGuideState()
	{
		_currClickGuideData = default;
		_nextClickGuideData = default;
		_clickNoTargetCount = 0;
		UIUtils.SetActive(monoData.contentMask.gameObject, flag: true);
		monoData.btnSkip.gameObject.SetActive(value: false);
	}

	private void CleanupFingerSlide()
	{
		if (_fingerSlideTimerId != 0)
		{
			CSnap.Core.MonoSingleton<TimerManager>.Instance.RemoveTimer(_fingerSlideTimerId);
		}
		if (_fingerSlideRect != null)
		{
			UIUtils.SetActive(_fingerSlideRect.gameObject, flag: false);
		}
	}

	private void CleanGuideInstructTimer()
	{
		if (_guideInstructTimerId != 0)
		{
			CSnap.Core.MonoSingleton<TimerManager>.Instance.RemoveTimer(_guideInstructTimerId);
			_guideInstructTimerId = 0u;
		}
	}

	private void ResetClickNoTargetCount()
	{
		_clickNoTargetCount = 0;
	}

	private void OpenHighlightBorder(RectTransform targetTrans)
	{
		if (!(targetTrans == null))
		{
			eMaskShape curMaskShape = _curMaskShape;
			if (curMaskShape != eMaskShape.Rectangle && curMaskShape == eMaskShape.Round)
			{
				OpenRoundHighlight(targetTrans);
			}
			else
			{
				OpenRectangleHighlight(targetTrans);
			}
		}
	}

	private void OpenRoundHighlight(RectTransform targetTrans)
	{
		if (_roundRect == null)
		{
			InitializeRoundRect();
		}
		UIUtils.SetActive(_roundRect.gameObject, flag: true);
		SetupHighlightRect(_roundRect, targetTrans);
		_roundAni.Play("Ani_GuideInstructRoundItem_In");
		CleanGuideInstructTimer();
		_guideInstructTimerId = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(AfterGuideInstructIn, _roundAni, "Ani_GuideInstructRoundItem_In");
	}

	private void OpenRectangleHighlight(RectTransform targetTrans)
	{
		if (_rectangleRect == null)
		{
			InitializeRectangleRect();
		}
		UIUtils.SetActive(_rectangleRect.gameObject, flag: true);
		SetupHighlightRect(_rectangleRect, targetTrans);
		CleanGuideInstructTimer();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
		{
			_rectangleAni.Play("Ani_GuideInstructFrameItem_In_High");
			_guideInstructTimerId = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(AfterGuideInstructIn, _rectangleAni, "Ani_GuideInstructFrameItem_In_High");
		}
		else
		{
			_rectangleAni.Play("Ani_GuideInstructFrameItem_In");
			_guideInstructTimerId = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(AfterGuideInstructIn, _rectangleAni, "Ani_GuideInstructFrameItem_In");
		}
	}

	private void InitializeRoundRect()
	{
		_roundRect = LoadGoAsset("GuideInstructRoundItem").transform as RectTransform;
		_roundRect.SetParent(monoData.contentMask);
		_roundRect.localRotation = Quaternion.Euler(0f, 0f, 0f);
		_roundRect.localScale = Vector3.one;
		_roundAni = _roundRect.GetComponent<Animation>();
	}

	private void InitializeRectangleRect()
	{
		_rectangleRect = LoadGoAsset("GuideInstructFrameItem").transform as RectTransform;
		_rectangleRect.SetParent(monoData.contentMask);
		_rectangleRect.localRotation = Quaternion.Euler(0f, 0f, 0f);
		_rectangleRect.localScale = Vector3.one;
		_rectangleAni = _rectangleRect.GetComponent<Animation>();
	}

	private void SetupHighlightRect(RectTransform highlightRect, RectTransform targetTrans)
	{
		highlightRect.pivot = targetTrans.pivot;
		highlightRect.position = targetTrans.position;
		highlightRect.sizeDelta = targetTrans.rect.size;
	}

	private void CloseHighlightBorder()
	{
		eMaskShape curMaskShape = _curMaskShape;
		if (curMaskShape != eMaskShape.Rectangle && curMaskShape == eMaskShape.Round)
		{
			CloseRoundHighlight();
		}
		else
		{
			CloseRectangleHighlight();
		}
	}

	private void CloseRoundHighlight()
	{
		if (_roundRect != null)
		{
			CleanGuideInstructTimer();
			_guideInstructTimerId = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(AfterGuideInstructOut, _roundAni, "Ani_GuideInstructRoundItem_Out");
			_roundAni.Stop();
			_roundAni.Play("Ani_GuideInstructRoundItem_Out");
		}
	}

	private void CloseRectangleHighlight()
	{
		if (_rectangleRect != null)
		{
			CleanGuideInstructTimer();
			_guideInstructTimerId = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(AfterGuideInstructOut, _rectangleAni, "Ani_GuideInstructFrameItem_Out");
			_rectangleAni.Stop();
			_rectangleAni.Play("Ani_GuideInstructFrameItem_Out");
		}
	}

	private void AfterGuideInstructIn()
	{
		_guideInstructTimerId = 0u;
		if (_curMaskShape == eMaskShape.Round)
		{
			_roundAni.Stop();
			_roundAni.Play("Ani_GuideInstructRoundItem_idle");
		}
		else
		{
			_rectangleAni.Stop();
			_rectangleAni.Play("Ani_GuideInstructFrameItem_idle");
		}
	}

	private void AfterGuideInstructOut()
	{
		_guideInstructTimerId = 0u;
		ResetGuideInteract();
	}

	private void ResetGuideInteract()
	{
		CleanGuideInstructTimer();
		if (_roundRect != null)
		{
			UIUtils.SetActive(_roundRect.gameObject, flag: false);
		}
		if (_rectangleRect != null)
		{
			UIUtils.SetActive(_rectangleRect.gameObject, flag: false);
		}
	}

	private void CreateGestureItem(float rotateTargetY)
	{
		if (_fingerSlideRect == null)
		{
			InitializeFingerSlideRect();
		}
		_fingerSlideRect?.Init(rotateTargetY);
		InitializeNavigationController();
		UIUtils.SetActive(_fingerSlideRect.gameObject, flag: true);
		ResetFingerSlideTimer();
		_fingerSlideAni.Stop();
		_fingerSlideAni.Play("Ani_GuideTouchPanelController_In");
		ResetFingerSlideTimer();
		_fingerSlideTimerId = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(AfterGestureIn, _fingerSlideAni, "Ani_GuideTouchPanelController_In");
		gameObject.SetActive(value: true);
		CloseGuideMask();
	}

	private void InitializeFingerSlideRect()
	{
		RectTransform rectTransform = LoadGoAsset("GuideTouchPanelController").transform as RectTransform;
		rectTransform.SetParent(monoData.contentFinger);
		rectTransform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		rectTransform.localScale = Vector3.one;
		rectTransform.localPosition = Vector3.zero;
		rectTransform.sizeDelta = Vector3.zero;
		_fingerSlideRect = rectTransform.GetComponent<GuideTouchPanelController>();
		_fingerSlideAni = rectTransform.GetComponent<Animation>();
	}

	private void InitializeNavigationController()
	{
		if (_navigationController == null)
		{
			HudDataService service = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<HudDataService>("HudDataService");
			_navigationController = service.navigationController;
		}
	}

	private void ResetFingerSlideTimer()
	{
		if (_fingerSlideTimerId != 0)
		{
			CSnap.Core.MonoSingleton<TimerManager>.Instance.RemoveTimer(_fingerSlideTimerId);
			_fingerSlideTimerId = 0u;
		}
	}

	private void AfterGestureIn()
	{
		_fingerSlideTimerId = 0u;
		_fingerSlideAni.Stop();
		_fingerSlideAni.Play("Ani_GuideTouchPanelController_Idle");
	}

	private void AfterGestureOut()
	{
		_fingerSlideTimerId = 0u;
		_fingerSlideAni.Stop();
		UIUtils.SetActive(_fingerSlideRect.gameObject, flag: false);
	}

	private void CloseGestureItem()
	{
		ResetFingerSlideTimer();
		if (_fingerSlideAni != null)
		{
			_fingerSlideAni.Stop();
			_fingerSlideAni.Play("Ani_GuideTouchPanelController_Out");
			ResetFingerSlideTimer();
			_fingerSlideTimerId = CSnap.Core.MonoSingleton<TimerManager>.Instance.AddTimer(AfterGestureOut, _fingerSlideAni, "Ani_GuideTouchPanelController_Out");
		}
		if (_fingerSlideRect != null)
		{
			_fingerSlideRect.Disable();
		}
	}

	private void BeginFingerSlideCheck(eCheckTurnType type, float rotationY)
	{
		_beginCheckSlide = true;
		_checkSlideType = type;
		_targetRotationY = NormalizeAngle(rotationY);
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			_playerAimViewComponent = PawnUtil.LocalRoleEntity(world)?.GetComponent<PlayerAimViewComponent, Game>();
		}
		if (_playerAimViewComponent != null)
		{
			_startRotationY = NormalizeAngle(_playerAimViewComponent.LogicAimRotation.y);
		}
	}

	private bool CheckSlideValid()
	{
		if (_playerAimViewComponent == null)
		{
			CSnapLogInstance.Error("[引导][GuideTutorialPanelController] CheckSlideValid 相关组件不存在：{PlayerAimViewComponent}！");
			return true;
		}
		float rotateY = NormalizeAngle(_playerAimViewComponent.LogicAimRotation.y);
		return _checkSlideType switch
		{
			eCheckTurnType.Target => CheckTargetSlide(rotateY), 
			eCheckTurnType.Offset => CheckOffsetSlide(rotateY), 
			_ => false, 
		};
	}

	private bool CheckTargetSlide(float rotateY)
	{
		return Mathf.Abs(Mathf.Abs(rotateY - _targetRotationY)) < 30f;
	}

	private bool CheckOffsetSlide(float rotateY)
	{
		return Mathf.Abs(Mathf.Abs(_startRotationY - rotateY)) > _targetRotationY;
	}

	private float NormalizeAngle(float angle)
	{
		while (angle > 180f)
		{
			angle -= 360f;
		}
		while (angle < -180f)
		{
			angle += 360f;
		}
		return angle;
	}

	private GameObject LoadGoAsset(string path)
	{
		GameObject gameObject = AssetFacadeAdapter.LoadAsset<GameObject>(path);
		if (!(gameObject != null))
		{
			return null;
		}
		return Object.Instantiate(gameObject);
	}

	private void ChangeEmptyMask(bool openMask)
	{
		if (openMask)
		{
			if ((object)_guideMask == null)
			{
				_guideMask = monoData.contentMask.gameObject.GetComponent<GuideMask>();
			}
			_guideMask.InitEmptyMask();
		}
		else
		{
			_guideMask?.Clear();
		}
	}

	public void ActiveSilentMask(GuideClickData data)
	{
	}

	public void ActiveMask(GuideClickData data)
	{
		UIUtils.SetActive(monoData.contentMask.gameObject, flag: true);
		InitializeClickTarget(data);
		if (data.customBtn)
		{
			UpdateButtonPositionAndSize(data);
		}
		_ = data.guideGroupId;
		if (ShouldDelayMask())
		{
			DelayMask(data);
		}
		else if (data.forcePoint && data.uiPath != null && _currentClickTargetPath == null)
		{
			currentProgressTime = 0f;
			needUpdateCheck = true;
			_currClickGuideData = data;
			ChangeEmptyMask(openMask: true);
		}
		else
		{
			PullUpMask(data, _currentClickTargetPath);
		}
	}

	public void UpdateButtonPositionAndSize(GuideClickData data)
	{
		UIUtils.SetActive(monoData.btnTemp.gameObject, flag: true);
		RectTransform component = monoData.btnTemp.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(data.custiomBtnWidth, data.custiomBtnHeight);
		Vector2 anchoredPosition = new Vector2(data.custiomBtnPosX, data.custiomBtnPosY);
		component.anchoredPosition = anchoredPosition;
	}

	public void UpdateCheck()
	{
		if (!needUpdateCheck)
		{
			return;
		}
		if (_currClickGuideData.guideGroupId == 0)
		{
			needUpdateCheck = false;
			return;
		}
		if (currentProgressTime >= 3f)
		{
			needUpdateCheck = false;
			CSnapLogInstance.ErrorAdditional("[引导][GuideTutorialPanelController] uiPath not found. uiName:" + _currClickGuideData.uiName + ", uiPath:" + _currClickGuideData.uiPath);
			PullUpMask(_currClickGuideData, _currentClickTargetPath);
			return;
		}
		currentProgressTime += Time.deltaTime;
		Transform transform = CSnap.Core.MonoSingleton<UIViewManager>.Instance.FindUINodeByPath(_currClickGuideData.uiName, _currClickGuideData.uiPath);
		_currentClickTargetPath = transform as RectTransform;
		if (_currentClickTargetPath != null)
		{
			needUpdateCheck = false;
			PullUpMask(_currClickGuideData, _currentClickTargetPath);
		}
	}

	private void InitializeClickTarget(GuideClickData data)
	{
		_currentClickTargetPath = null;
		_currentClickGuideDelayTime = (float)data.delayCreateMaskTimeMs / 1000f;
		if (!string.IsNullOrEmpty(data.uiName) || !string.IsNullOrEmpty(data.uiPath))
		{
			Transform transform = CSnap.Core.MonoSingleton<UIViewManager>.Instance.FindUINodeByPath(data.uiName, data.uiPath);
			_currentClickTargetPath = transform as RectTransform;
			if (_currentClickTargetPath == null)
			{
				DelayMask(data);
			}
		}
	}

	private bool ShouldDelayMask()
	{
		if (_currentClickTargetPath != null)
		{
			return _currentClickGuideDelayTime > 0f;
		}
		return false;
	}

	private void DelayMask(GuideClickData data)
	{
		_nextClickGuideData = data;
		if ((object)_guideMask == null)
		{
			_guideMask = monoData.contentMask.gameObject.GetComponent<GuideMask>();
		}
		_guideMask.InitEmptyMask();
		UIUtils.SetActive(monoData.contentTips.gameObject, flag: false);
		UIUtils.SetActive(gameObject, flag: true);
		UIUtils.SetActive(monoData.btnSkip.gameObject, flag: false);
	}

	private void PullUpMask(GuideClickData data, RectTransform rectTrans)
	{
		GameObject targetObj = ((rectTrans == null) ? null : rectTrans.gameObject);
		if (data.customBtn)
		{
			rectTrans = monoData.btnTemp.GetComponent<RectTransform>();
		}
		_currClickGuideData = data;
		ResetGuideInteract();
		RectTransform targetTrans = rectTrans;
		if ((object)_guideMask == null)
		{
			_guideMask = monoData.contentMask.gameObject.GetComponent<GuideMask>();
		}
		InitializeMask(data, targetObj, rectTrans, ref targetTrans);
		SetupSkipButton(data);
		ShowLanguageTip(data, targetTrans);
		_curMaskShape = data.maskShape;
		OpenHighlightBorder(targetTrans);
	}

	private void InitializeMask(GuideClickData data, GameObject targetObj, RectTransform rectTrans, ref RectTransform targetTrans)
	{
		if (rectTrans == null)
		{
			_guideMask.InitMask(ClickCallBack, data.maskShape, targetObj, null, data.uiName, data.forcePoint, data.allowOtherEvent, data.isLeafNode, data.delayTimeMs, noBattleUI: true, data.MaskAlpha);
			return;
		}
		Selectable component = rectTrans.GetComponent<Selectable>();
		if (component != null && component.targetGraphic != null)
		{
			targetTrans = component.targetGraphic.GetComponent<RectTransform>();
		}
		if (data.isBattleUI)
		{
			CSnap.Core.MonoSingleton<GuideManager>.Instance.SetGuideBattleBtn(data.isBattleUIIndex, data.delayTimeMs, data.forcePoint);
			_guideMask.InitBattleUIMask(ClickCallBack, data.isBattleUIKeyCode, data.isBattleUIIndex, data.maskShape, targetObj, targetTrans, data.uiName, data.forcePoint, data.allowOtherEvent, data.isLeafNode, data.delayTimeMs, data.MaskAlpha, data.IsFlowCloseHighLight);
		}
		else
		{
			_guideMask.InitMask(ClickCallBack, data.maskShape, targetObj, targetTrans, data.uiName, data.forcePoint, data.allowOtherEvent, data.isLeafNode, data.delayTimeMs, noBattleUI: true, data.MaskAlpha);
		}
	}

	private void SetupSkipButton(GuideClickData data)
	{
		gameObject.SetActive(value: true);
	}

	private void CreateGuideTipsItem()
	{
		if (!(_guideClickTipItem != null))
		{
			int currentState = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState();
			GameObject gameObject = ((currentState < 5 || currentState == 7) ? AssetFacade4Lobby.InstantiateGameObject("GuideClickTipItem", transform) : AssetFacade4Battle.InstantiateGameObject("GuideClickTipItem", transform));
			_guideClickTipItem = gameObject.GetComponent<GuideClickTipItem>();
		}
	}

	private void ShowLanguageTip(GuideClickData data, RectTransform targetTrans)
	{
		if (data.LanguageId > 0 && targetTrans != null)
		{
			Vector3[] array = new Vector3[4];
			targetTrans.GetWorldCorners(array);
			Vector3 pos = (array[0] + array[2]) / 2f;
			if (_guideClickTipItem == null)
			{
				CreateGuideTipsItem();
			}
			UIUtils.SetActive(_guideClickTipItem.gameObject, flag: true);
			UIUtils.SetActive(monoData.contentTips.gameObject, flag: true);
			_guideClickTipItem.ChangeContent(new GuideClickTipPanelParameterData(data.LanguageId, monoData.contentTips, pos, targetTrans.rect.width / 2f + data.LanguagePosX, data.LanguagePosY, data.LanguagePosXReverse, data.LanguageMinWidth, data.LanguageMaxWidth, data.LanguageMinHeight, data.LanguageMaxHeight, data.LanguageLeftMargin, data.LanguageRightMargin, data.LanguageTopMargin, data.LanguageBottomMargin, data.LanguageCurrentFontSize));
		}
		else
		{
			UIUtils.SetActive(_guideClickTipItem?.gameObject, flag: false);
			UIUtils.SetActive(monoData.contentTips.gameObject, flag: false);
		}
	}

	public void CloseGuideMask()
	{
		monoData.contentMask.gameObject.SetActive(value: false);
		UIUtils.SetActive(monoData.contentTips.gameObject, flag: false);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGuideTutorialPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnSkip.onClick.AddListener(OnBtnSkipCall);
		monoData.btnSkipAll.onClick.AddListener(OnBtnSkipAllCall);
	}

	protected override void RemoveListeners()
	{
		monoData.btnSkip.onClick.RemoveListener(OnBtnSkipCall);
		monoData.btnSkipAll.onClick.RemoveListener(OnBtnSkipAllCall);
	}
}
