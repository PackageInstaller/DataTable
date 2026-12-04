using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CSnap.Performance;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.EventSystems;
using cfg.common;

namespace CSnap.Client;

public sealed class InputService_Mobile : IInputService, IService, IExecuteableService, IUpdateableService
{
	private InputHandler4CameraRotate _inputHandler4CameraRotate;

	private bool _enableInput;

	private World _currentWorld;

	private List<RaycastResult> cacheRaycastResults = new List<RaycastResult>();

	private List<PlayerMobileInput> m_playerInputList = new List<PlayerMobileInput>();

	private List<PlayerMobileInput> m_playerInputListMono = new List<PlayerMobileInput>();

	private readonly Dictionary<int, int> _fingerId2Index = new Dictionary<int, int>();

	private readonly Dictionary<int, int> _fingerId2IndexMono = new Dictionary<int, int>();

	private const int MovementFingerID = 0;

	private const int CameraRotationFingerID = 1;

	private const int extraFingerID = 2;

	private const int extraFingerID3 = 3;

	private const int extraFingerID4 = 4;

	private const int extraFingerID5 = 5;

	private const int extraFingerID6 = 6;

	private const int extraFingerID7 = 7;

	private const int extraFingerID8 = 8;

	private const int extraFingerID9 = 9;

	private int LastExecuteMonoFrame;

	private MobileGameHandle _mobileGameHandle;

	private InputConfigS0 InputConfigS0;

	private InputConfigCopy InputConfigCopy;

	public float continuousTouchTime = 2f;

	private EInGameInputMode inGameInputMode;

	private Quaternion LastFrameGyroInput;

	private KalmanFilter2D GyroInputKalmanFilter = new KalmanFilter2D();

	private bool mixFireAimBtn;

	private bool mixFireAimFinish;

	private bool mixFireAimskip;

	private bool mixFireAimBreak;

	private bool mixFireAimState;

	private bool waitingCancelStateFire;

	private const float MovRotInputAreaCheckInterval = 10f;

	private float curMRCheckVal;

	public bool InHotAreaPauseing { get; set; }

	public EInGameInputMode InGameInputMode
	{
		get
		{
			return inGameInputMode;
		}
		set
		{
			inGameInputMode = value;
		}
	}

	public bool EnableInput
	{
		get
		{
			return _enableInput;
		}
		set
		{
			_enableInput = value;
		}
	}

	public EServiceType ServiceType => EServiceType.Input;

	public void PauseHotAreaInput()
	{
		InHotAreaPauseing = true;
	}

	public void RecoverHotAreaInput()
	{
		InHotAreaPauseing = false;
	}

	public InputService_Mobile(World currentWorld)
	{
		if (currentWorld != null)
		{
			_currentWorld = currentWorld;
		}
	}

	public bool HasLeftInput()
	{
		foreach (PlayerMobileInput playerInput in m_playerInputList)
		{
			if (playerInput.CurrentPosition.x < (float)Screen.width / 2f)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasRightInput()
	{
		foreach (PlayerMobileInput playerInput in m_playerInputList)
		{
			if (playerInput.CurrentPosition.x > (float)Screen.width / 2f)
			{
				return true;
			}
		}
		return false;
	}

	public void SetGyroInputOpen(bool state)
	{
		Input.gyro.enabled = state;
		InputConfigCopy.bIsOpenGyroscope = state;
	}

	public void SetGyroWpTypeEnabled(bool state)
	{
		InputConfigCopy.GyroWpTypeEnabled = state;
	}

	public void SetGyroXReverse(bool state)
	{
		InputConfigCopy.GyroscopeYawReversal = state;
	}

	public void SetGyroYReverse(bool state)
	{
		InputConfigCopy.GyroscopePitchReversal = state;
	}

	public void SetInputRotationMode(ERotationInputAccType inputAccType)
	{
		if (InputConfigCopy != null)
		{
			InputConfigCopy.InputAccType = inputAccType;
		}
	}

	public void SetInGameInputMode(EInGameInputMode inGameInputMode)
	{
		InGameInputMode = inGameInputMode;
	}

	public void PreGetInput()
	{
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (currentWeaponEntity != null)
		{
			WeaponParamLocalComponent component = currentWeaponEntity.GetComponent<WeaponParamLocalComponent, Game>();
			if (component != null && _mobileGameHandle.GetIsButtonDown(PlayerInputType.ZoomButton))
			{
				component.CachedScopeState = !component.CachedScopeState;
			}
		}
	}

	public void RefreshInputSetting()
	{
		GetSettingDefaultValue();
	}

	public void Initialize()
	{
		EnableInput = true;
		_inputHandler4CameraRotate = new InputHandler4CameraRotate();
		_inputHandler4CameraRotate.Init();
		_mobileGameHandle = new MobileGameHandle();
		_mobileGameHandle.Init(this);
		InputConfigS0 = AssetFacade4Battle.LoadAsset<InputConfigS0>("InputConfig");
		_ = InputConfigS0 == null;
		InputConfigCopy = new InputConfigCopy();
		InputConfigCopy.InitByInputConfigSO(InputConfigS0);
		Input.multiTouchEnabled = true;
		GetSettingDefaultValue();
		MonoSingleton<QualityManager>.Instance.OnResolutionChanged += OnQualityChange;
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		_inputHandler4CameraRotate?.Clear();
		EnableInput = false;
		MonoSingleton<QualityManager>.Instance.OnResolutionChanged -= OnQualityChange;
	}

	public void Reset()
	{
	}

	public void Update(float deltaTime)
	{
		if (_enableInput)
		{
			UpdateMobileInput(deltaTime);
			CheckMovementInput(deltaTime);
		}
	}

	public void SetIgnoreInputTime(float time)
	{
		_mobileGameHandle?.SetIgnoreTime(time);
	}

	public void SetButtonOnly(PlayerInputType inputType)
	{
		_mobileGameHandle?.SetButtonOnly(inputType);
	}

	private void CheckMovementInput(float deltaTime)
	{
		curMRCheckVal += deltaTime;
		if (curMRCheckVal >= 10f)
		{
			curMRCheckVal = 0f;
			_mobileGameHandle.UpdateMovementInputArea();
			_mobileGameHandle.UpdateRotationInputArea();
		}
	}

	public void Execute(float deltaTime)
	{
		if (EnableInput && LastExecuteMonoFrame < Time.frameCount)
		{
			ClearOutdatedInputs();
			ExecutePlayerInput(deltaTime);
			_mobileGameHandle.OnExecute(deltaTime);
		}
	}

	public void PostExecute(float deltaTime)
	{
	}

	public bool GetFiringWithoutAimManagerLogic()
	{
		if (!FiringInputWithoutAimLogic() && !SubFiringInputWithoutAimLogic())
		{
			return LeftFiringInputWithoutAimLogic();
		}
		return true;
	}

	private void UpdateMobileInput(float deltaTime)
	{
		int touchCount = Input.touchCount;
		for (int i = 0; i < touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.phase != TouchPhase.Began && touch.phase != TouchPhase.Moved && touch.phase != TouchPhase.Stationary)
			{
				continue;
			}
			PlayerMobileInput playerMobileInput;
			if (_fingerId2Index.TryGetValue(touch.fingerId, out var value))
			{
				playerMobileInput = m_playerInputList.get_Item(value);
				playerMobileInput.DeltaPosition = touch.position - playerMobileInput.CurrentPosition;
			}
			else
			{
				playerMobileInput = GenericPool<PlayerMobileInput>.Get();
				playerMobileInput.Setup(touch.fingerId, touch.position, Time.frameCount, Time.time);
				playerMobileInput.DeltaPosition = touch.deltaPosition;
				m_playerInputList.Add(playerMobileInput);
				value = m_playerInputList.Count - 1;
				_fingerId2Index.Add(touch.fingerId, value);
			}
			playerMobileInput.DeltaTime = touch.deltaTime;
			playerMobileInput.CurrentPosition = touch.position;
			playerMobileInput.Phase = (InputPhase)touch.phase;
			if (touch.phase == TouchPhase.Began)
			{
				playerMobileInput.InitFrameNum = Time.frameCount;
				playerMobileInput.InitTime = Time.time;
				playerMobileInput.InitialPosition = touch.position;
				playerMobileInput.DeltaPosition = touch.deltaPosition;
				if (MonoSingleton<GuideManager>.Instance.CheckHaveGuideBattleBtn())
				{
					if (!MonoSingleton<GuideManager>.Instance.CheckGuideBattleBtn(touch.position))
					{
						playerMobileInput.isOverGo = true;
					}
				}
				else if (MonoSingleton<UIViewManager>.Instance.Guidemask_allowOtherEvent)
				{
					if (EventSystem.current.currentInputModule.IsPointerOverGameObject(touch.fingerId, MonoSingleton<UIViewManager>.Instance.GuideMask_Go, cacheRaycastResults))
					{
						playerMobileInput.isOverGo = true;
					}
				}
				else if (EventSystem.current.currentInputModule.IsPointerOverGameObject(touch.fingerId))
				{
					playerMobileInput.isOverGo = true;
				}
			}
			playerMobileInput.LastUpdateFrameNum = Time.frameCount;
		}
		foreach (PlayerMobileInput playerInput in m_playerInputList)
		{
			if (playerInput.LastUpdateFrameNum != Time.frameCount && playerInput.MiddleTouchUpFrameNum == 0)
			{
				playerInput.MiddleTouchUpFrameNum = Time.frameCount;
			}
		}
		for (int j = 0; j < touchCount; j++)
		{
			Touch touch2 = Input.GetTouch(j);
			if (touch2.phase != TouchPhase.Began && touch2.phase != TouchPhase.Moved && touch2.phase != TouchPhase.Stationary)
			{
				continue;
			}
			PlayerMobileInput playerMobileInput2;
			if (_fingerId2IndexMono.TryGetValue(touch2.fingerId, out var value2))
			{
				playerMobileInput2 = m_playerInputListMono.get_Item(value2);
				playerMobileInput2.DeltaPosition = touch2.position - playerMobileInput2.CurrentPosition;
			}
			else
			{
				playerMobileInput2 = GenericPool<PlayerMobileInput>.Get();
				playerMobileInput2.Setup(touch2.fingerId, touch2.position, Time.frameCount, Time.time);
				playerMobileInput2.DeltaPosition = touch2.deltaPosition;
				m_playerInputListMono.Add(playerMobileInput2);
				value2 = m_playerInputListMono.Count - 1;
				_fingerId2IndexMono.Add(touch2.fingerId, value2);
			}
			playerMobileInput2.DeltaTime = touch2.deltaTime;
			playerMobileInput2.CurrentPosition = touch2.position;
			playerMobileInput2.Phase = (InputPhase)touch2.phase;
			playerMobileInput2.LastUpdateFrameNum = Time.frameCount;
			if (touch2.phase != TouchPhase.Began)
			{
				continue;
			}
			if (MonoSingleton<GuideManager>.Instance.CheckHaveGuideBattleBtn())
			{
				if (!MonoSingleton<GuideManager>.Instance.CheckGuideBattleBtn(touch2.position))
				{
					playerMobileInput2.isOverGo = true;
				}
			}
			else if (MonoSingleton<UIViewManager>.Instance.Guidemask_allowOtherEvent)
			{
				if (EventSystem.current.currentInputModule.IsPointerOverGameObject(touch2.fingerId, MonoSingleton<UIViewManager>.Instance.GuideMask_Go, cacheRaycastResults))
				{
					playerMobileInput2.isOverGo = true;
				}
			}
			else if (EventSystem.current.currentInputModule.IsPointerOverGameObject(touch2.fingerId))
			{
				playerMobileInput2.isOverGo = true;
			}
		}
		ClearOutdatedInputsMono();
		_mobileGameHandle?.UpdateRotation(m_playerInputListMono, deltaTime);
	}

	private void ClearOutdatedInputsMono()
	{
		_fingerId2IndexMono.Clear();
		int frameCount = Time.frameCount;
		for (int num = m_playerInputListMono.Count - 1; num >= 0; num--)
		{
			PlayerMobileInput playerMobileInput = m_playerInputListMono.get_Item(num);
			if (playerMobileInput.LastUpdateFrameNum != frameCount)
			{
				m_playerInputListMono.RemoveAt(num);
				GenericPool<PlayerMobileInput>.Release(playerMobileInput, collectionCheck: false);
			}
		}
		for (int i = 0; i < m_playerInputListMono.Count; i++)
		{
			PlayerMobileInput playerMobileInput2 = m_playerInputListMono.get_Item(i);
			_fingerId2IndexMono.Add(playerMobileInput2.FingerID, i);
		}
	}

	private void UpdateMobileInputTestOnEditor(float deltaTime)
	{
		PlayerMobileInput playerMobileInput = null;
		if (_fingerId2Index.TryGetValue(0, out var value))
		{
			playerMobileInput = m_playerInputList.get_Item(value);
		}
		if (Input.GetMouseButton(0))
		{
			Vector2 vector = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
			Vector2 deltaPosition = Vector2.zero;
			if (playerMobileInput == null)
			{
				if (MonoSingleton<GuideManager>.Instance.CheckHaveGuideBattleBtn())
				{
					if (!MonoSingleton<GuideManager>.Instance.CheckGuideBattleBtn(vector))
					{
						return;
					}
				}
				else if (MonoSingleton<UIViewManager>.Instance.Guidemask_allowOtherEvent)
				{
					if (EventSystem.current.currentInputModule.IsPointerOverGameObject(-1, MonoSingleton<UIViewManager>.Instance.GuideMask_Go, cacheRaycastResults))
					{
						return;
					}
				}
				else if (EventSystem.current.currentInputModule.IsPointerOverGameObject(-1))
				{
					return;
				}
				playerMobileInput = GenericPool<PlayerMobileInput>.Get();
				playerMobileInput.Setup(0, vector, Time.frameCount, Time.time);
				playerMobileInput.Phase = InputPhase.Began;
				m_playerInputList.Add(playerMobileInput);
				value = m_playerInputList.Count - 1;
				_fingerId2Index.Add(0, value);
			}
			else
			{
				playerMobileInput.Phase = InputPhase.Moved;
				deltaPosition = vector - playerMobileInput.CurrentPosition;
			}
			playerMobileInput.CurrentPosition = vector;
			playerMobileInput.DeltaPosition = deltaPosition;
			if (Time.frameCount - playerMobileInput.LastUpdateFrameNum > 1)
			{
				playerMobileInput.InitFrameNum = Time.frameCount;
				playerMobileInput.InitTime = Time.time;
				playerMobileInput.InitialPosition = vector;
			}
			playerMobileInput.LastUpdateFrameNum = Time.frameCount;
		}
		else if (playerMobileInput != null && playerMobileInput.MiddleTouchUpFrameNum == 0)
		{
			playerMobileInput.MiddleTouchUpFrameNum = Time.frameCount;
		}
		if (Input.GetMouseButton(0))
		{
			Vector2 vector2 = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
			Vector2 deltaPosition2 = Vector2.zero;
			PlayerMobileInput playerMobileInput2;
			if (_fingerId2IndexMono.TryGetValue(1, out var value2))
			{
				playerMobileInput2 = m_playerInputListMono.get_Item(value2);
				playerMobileInput2.Phase = InputPhase.Moved;
				deltaPosition2 = vector2 - playerMobileInput2.CurrentPosition;
			}
			else
			{
				playerMobileInput2 = GenericPool<PlayerMobileInput>.Get();
				playerMobileInput2.Setup(1, vector2, Time.frameCount, Time.time);
				playerMobileInput2.Phase = InputPhase.Began;
				m_playerInputListMono.Add(playerMobileInput2);
				value2 = m_playerInputListMono.Count - 1;
				_fingerId2IndexMono.Add(1, value2);
			}
			playerMobileInput2.CurrentPosition = vector2;
			playerMobileInput2.DeltaPosition = deltaPosition2;
			playerMobileInput2.LastUpdateFrameNum = Time.frameCount;
		}
		InputButtonInfo inputButton = _mobileGameHandle.GetInputButton(PlayerInputType.LeftFireButton);
		InputButtonInfo inputButton2 = _mobileGameHandle.GetInputButton(PlayerInputType.FireButton);
		InputButtonInfo inputButton3 = _mobileGameHandle.GetInputButton(PlayerInputType.BigSkill);
		InputButtonInfo inputButton4 = _mobileGameHandle.GetInputButton(PlayerInputType.CancelBigSkill);
		InputButtonInfo inputButton5 = _mobileGameHandle.GetInputButton(PlayerInputType.ReloadButton);
		InputButtonInfo inputButton6 = _mobileGameHandle.GetInputButton(PlayerInputType.JumpButton);
		InputButtonInfo inputButton7 = _mobileGameHandle.GetInputButton(PlayerInputType.ZoomButton);
		InputButtonInfo inputButton8 = _mobileGameHandle.GetInputButton(PlayerInputType.SprintButton);
		SetExtraInput(KeyCode.W, inputButton.Position, 2);
		SetExtraInput(KeyCode.E, inputButton2.Position, 3);
		SetExtraInput(KeyCode.Q, inputButton3.Position, 4);
		SetExtraInput(KeyCode.A, inputButton4.Position, 5);
		SetExtraInput(KeyCode.R, inputButton5.Position, 6);
		SetExtraInput(KeyCode.Space, inputButton6.Position, 7);
		SetExtraInput(KeyCode.F, inputButton7.Position, 8);
		SetExtraInput(KeyCode.Z, inputButton8.Position, 9);
		ClearOutdatedInputsMono();
		_mobileGameHandle?.UpdateRotation(m_playerInputListMono, deltaTime);
	}

	private void SetExtraInput(KeyCode code, Vector2 mousePos, int fingerID)
	{
		if (!Input.GetKey(code))
		{
			return;
		}
		Vector2 deltaPosition = Vector2.zero;
		PlayerMobileInput playerMobileInput = null;
		if (_fingerId2Index.TryGetValue(fingerID, out var value))
		{
			playerMobileInput = m_playerInputList.get_Item(value);
		}
		if (playerMobileInput == null)
		{
			if (EventSystem.current.IsPointerOverGameObject())
			{
				return;
			}
			playerMobileInput = GenericPool<PlayerMobileInput>.Get();
			playerMobileInput.Setup(fingerID, mousePos, Time.frameCount, Time.time);
			playerMobileInput.Phase = InputPhase.Began;
			m_playerInputList.Add(playerMobileInput);
			value = m_playerInputList.Count - 1;
			_fingerId2Index.Add(fingerID, value);
		}
		else
		{
			playerMobileInput.Phase = InputPhase.Moved;
			deltaPosition = mousePos - playerMobileInput.CurrentPosition;
		}
		playerMobileInput.CurrentPosition = mousePos;
		playerMobileInput.DeltaPosition = deltaPosition;
		if (Time.frameCount - playerMobileInput.LastUpdateFrameNum > 1)
		{
			playerMobileInput.InitFrameNum = Time.frameCount;
			playerMobileInput.InitTime = Time.time;
			playerMobileInput.InitialPosition = mousePos;
		}
		playerMobileInput.LastUpdateFrameNum = Time.frameCount;
	}

	private void ExecutePlayerInput(float deltaTime)
	{
		CalculateLogicDeltaPos();
		_mobileGameHandle?.ExecuteInput(m_playerInputList, deltaTime);
		LastExecuteMonoFrame = Time.frameCount;
		foreach (PlayerMobileInput playerInput in m_playerInputList)
		{
			playerInput.MiddleTouchUpFrameNum = 0;
		}
	}

	private void CalculateLogicDeltaPos()
	{
		foreach (PlayerMobileInput playerInput in m_playerInputList)
		{
			playerInput.DeltaPosition = playerInput.CurrentPosition - playerInput.LastPosition;
			playerInput.LastPosition = playerInput.CurrentPosition;
		}
	}

	private void ClearOutdatedInputs()
	{
		_fingerId2Index.Clear();
		for (int num = m_playerInputList.Count - 1; num >= 0; num--)
		{
			PlayerMobileInput playerMobileInput = m_playerInputList.get_Item(num);
			if (playerMobileInput.LastUpdateFrameNum <= LastExecuteMonoFrame)
			{
				m_playerInputList.RemoveAt(num);
				GenericPool<PlayerMobileInput>.Release(playerMobileInput, collectionCheck: false);
			}
		}
		for (int i = 0; i < m_playerInputList.Count; i++)
		{
			PlayerMobileInput playerMobileInput2 = m_playerInputList.get_Item(i);
			_fingerId2Index.Add(playerMobileInput2.FingerID, i);
		}
	}

	private bool SubFiringInputWithoutAimLogic()
	{
		bool flag = false;
		if (IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot))
		{
			return false;
		}
		return IsSubFireBtnPress();
	}

	private bool LeftFiringInputWithoutAimLogic()
	{
		bool flag = false;
		if (IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot))
		{
			return false;
		}
		return IsLeftFireBtnPress();
	}

	private bool FiringInputWithoutAimLogic()
	{
		bool flag = false;
		if (IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot))
		{
			return false;
		}
		return IsFireBtnStateTrue();
	}

	public bool GetInput(EInputParam moveParam)
	{
		bool flag = false;
		if (!_enableInput)
		{
			return false;
		}
		switch (moveParam)
		{
		case EInputParam.kFireBtnDownInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && IsFireBtnDown();
			if (AimHelperSystemUtil.AimForbiddenFiring(_currentWorld))
			{
				flag = false;
			}
			if (!IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && AimHelperSystemUtil.TryUseAimTriggerFiring(_currentWorld))
			{
				flag = true;
			}
			if (!IsAimMixOpen() || mixFireAimFinish)
			{
				break;
			}
			if (IsInputFireBtnDown())
			{
				mixFireAimBreak = false;
				mixFireAimskip = false;
				Entity entity = PawnUtil.LocalRoleEntity(_currentWorld);
				if (entity != null && WeaponStateUtil.GetWeaponIsAimState(PawnUtil.GetCurrentWeaponEntity(entity, _currentWorld)))
				{
					mixFireAimskip = true;
				}
			}
			flag = false;
			break;
		case EInputParam.kFireBtnUpInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && IsFireBtnUp();
			if (flag)
			{
				waitingCancelStateFire = false;
				mixFireAimBreak = false;
			}
			break;
		case EInputParam.kIsFiringInput:
			flag = FiringInputWithoutAimLogic();
			if (AimHelperSystemUtil.AimForbiddenFiring(_currentWorld))
			{
				flag = false;
			}
			if (!IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && AimHelperSystemUtil.TryUseAimTriggerFiring(_currentWorld))
			{
				flag = true;
			}
			if (IsAimMixOpen() && !mixFireAimBreak && !mixFireAimFinish)
			{
				flag = false;
			}
			if (IsAimMixOpen() && mixFireAimBreak)
			{
				flag = false;
			}
			if (flag)
			{
				_mobileGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kAimBtnDownInput:
			flag = IsAimBtnDown();
			break;
		case EInputParam.kAimBtnUpInput:
			flag = IsAimBtnUp();
			break;
		case EInputParam.kOpenAimInput:
			flag = IsAimOpen();
			break;
		case EInputParam.kCloseAimInput:
			flag = IsAimClose();
			if (flag)
			{
				ClearMixSkip();
			}
			if (flag)
			{
				_mobileGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kJumpBtnDownInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockJump) && IsJumpBtnDown();
			break;
		case EInputParam.kJumpBtnUpInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockJump) && IsJumpBtnUp();
			break;
		case EInputParam.kReAmmoBtnDownInput:
			flag = _mobileGameHandle.GetExtraCommand(moveParam) || GetReloadAmmoDown();
			if (flag)
			{
				_mobileGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kReAmmoBtnUpInput:
			flag = GetReloadAmmoUp();
			break;
		case EInputParam.kIsAimingInput:
			flag = IsAimBtnStateTrue();
			break;
		case EInputParam.kSprintBtnUpInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockDash) && IsSprintBtnUp();
			break;
		case EInputParam.kSprintBtnDownInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockDash) && IsSprintBtnDown();
			break;
		case EInputParam.kSprintPressInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockDash) && IsSprintBtnPress();
			break;
		case EInputParam.kInteractiveBtnDownInput:
			flag = IsInteractiveBtnDown();
			break;
		case EInputParam.kAutoRunButtonDownInput:
			flag = IsAutoRunBtnDown();
			break;
		case EInputParam.kAutoRunButtonUpInput:
			flag = IsAutoRunBtnUp();
			break;
		case EInputParam.kAutoRunButtonPressInput:
			flag = IsAutoRunBtnPress();
			break;
		case EInputParam.kSwitchRoleButtonDownInput_1:
			flag = IsSwitchRoleBtnDown(PlayerInputType.SwitchRoleButton_1);
			break;
		case EInputParam.KSwitchRoleButtonUpInput_1:
			flag = IsSwitchRoleBtnUp(PlayerInputType.SwitchRoleButton_1);
			break;
		case EInputParam.kSwitchRoleButtonDownInput_2:
			flag = IsSwitchRoleBtnDown(PlayerInputType.SwitchRoleButton_2);
			break;
		case EInputParam.KSwitchRoleButtonUpInput_2:
			flag = IsSwitchRoleBtnUp(PlayerInputType.SwitchRoleButton_2);
			break;
		case EInputParam.kSwitchRoleButtonDownInput_3:
			flag = IsSwitchRoleBtnDown(PlayerInputType.SwitchRoleButton_3);
			break;
		case EInputParam.KSwitchRoleButtonUpInput_3:
			flag = IsSwitchRoleBtnUp(PlayerInputType.SwitchRoleButton_3);
			break;
		case EInputParam.kSwitchWeaponDownInput_4:
			flag = false;
			break;
		case EInputParam.kLAutoSprintBtnDownInput:
			flag = false;
			break;
		case EInputParam.kLAutoSprintBtnUpInput:
			flag = false;
			break;
		case EInputParam.kLAutoSprintBtnPressInput:
			flag = false;
			break;
		case EInputParam.kRAutoSprintBtnDownInput:
			flag = false;
			break;
		case EInputParam.kRAutoSprintBtnUpInput:
			flag = false;
			break;
		case EInputParam.kRAutoSprintBtnPressInput:
			flag = false;
			break;
		case EInputParam.kBigSkillBtnDownInput:
			flag = IsBigSkillBtnDown();
			if (flag)
			{
				_mobileGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kBigSkillBtnUpInput:
			flag = IsBigSkillBtnUp();
			break;
		case EInputParam.kBigSkillBtnPressInput:
			flag = IsBigSkillBtnPress();
			break;
		case EInputParam.kLeftFireBtnDownInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && IsLeftFireBtnDown();
			if (AimHelperSystemUtil.AimForbiddenFiring(_currentWorld))
			{
				flag = false;
			}
			if (!IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && AimHelperSystemUtil.TryUseAimTriggerFiring(_currentWorld))
			{
				flag = true;
			}
			break;
		case EInputParam.kLeftFireBtnUpInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && IsLeftFireBtnUp();
			break;
		case EInputParam.kLeftIsFiringInput:
			flag = LeftFiringInputWithoutAimLogic();
			if (AimHelperSystemUtil.AimForbiddenFiring(_currentWorld))
			{
				flag = false;
			}
			if (!IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && AimHelperSystemUtil.TryUseAimTriggerFiring(_currentWorld))
			{
				flag = true;
			}
			if (flag)
			{
				_mobileGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kSubFireBtnDownInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && IsSubFireBtnDown();
			if (AimHelperSystemUtil.AimForbiddenFiring(_currentWorld))
			{
				flag = false;
			}
			if (!IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && AimHelperSystemUtil.TryUseAimTriggerFiring(_currentWorld))
			{
				flag = true;
			}
			break;
		case EInputParam.kSubFireBtnUpInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && IsSubFireBtnUp();
			break;
		case EInputParam.kSubIsFiringInput:
			flag = SubFiringInputWithoutAimLogic();
			if (AimHelperSystemUtil.AimForbiddenFiring(_currentWorld))
			{
				flag = false;
			}
			if (!IsBlockedByIsInStatusEffect(EStatusEffectType.BlockShoot) && AimHelperSystemUtil.TryUseAimTriggerFiring(_currentWorld))
			{
				flag = true;
			}
			if (flag)
			{
				_mobileGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kCancelChargeBtnDownInput:
			flag = IsCancelChargeBtnDown();
			break;
		case EInputParam.kBigSkillCancelBtnDownInput:
			flag = IsCancelBigSkillBtnDown();
			break;
		}
		if (flag)
		{
			Signals.Get<PlayerInputClickSignal>().Dispatch(moveParam, null);
		}
		return flag;
	}

	public bool GetKeyDown(EKeyCode keyCode)
	{
		if (!_enableInput)
		{
			return false;
		}
		return Input.GetKeyDown((KeyCode)keyCode);
	}

	public bool GetKeyUp(EKeyCode keyCode)
	{
		if (!_enableInput)
		{
			return false;
		}
		return Input.GetKeyUp((KeyCode)keyCode);
	}

	public bool GetKey(EKeyCode keyCode)
	{
		if (!_enableInput)
		{
			return false;
		}
		return Input.GetKey((KeyCode)keyCode);
	}

	public void SetSubBtnFire(bool value)
	{
		InputConfigCopy.SubBtnFire = value;
	}

	public void SetSubBtnFireMode(int value)
	{
		InputConfigCopy.SubBtnFireMode = value;
	}

	public void SetInputSensitivity(float2 newValue, EInputSensitivityType inputSensitivityType)
	{
		if (InputConfigCopy == null)
		{
			return;
		}
		switch (inputSensitivityType)
		{
		case EInputSensitivityType.Common:
			InputConfigCopy.InputSensitivity = newValue.ToVector2();
			break;
		case EInputSensitivityType.Zoom:
			InputConfigCopy.ZoomInputSensitivity = newValue.ToVector2();
			break;
		case EInputSensitivityType.OpenMirror:
			InputConfigCopy.OpenMirrorSensitivity = newValue.ToVector2();
			break;
		case EInputSensitivityType.FOVCoe:
			InputConfigCopy.FovCoe = newValue.x;
			break;
		case EInputSensitivityType.SpeedModeCoe:
			InputConfigCopy.SpeedModeCoe = newValue;
			break;
		case EInputSensitivityType.GyroscopeSensitivity:
			if (newValue.x > 0f)
			{
				InputConfigCopy.GyroscopeYawRotateSpeed = newValue.x;
			}
			if (newValue.y > 0f)
			{
				InputConfigCopy.GyroscopePitchRotateSpeed = newValue.y;
			}
			break;
		}
	}

	public void SetGyroSmooth(float newValue)
	{
		InputConfigCopy.GyroSmooth = newValue;
		GyroInputKalmanFilter.SetMeasurementNoise(newValue);
	}

	public void SetGyroDeadZone(float newValue)
	{
		InputConfigCopy.GyroDeadZone = newValue;
	}

	public void SetInputGyroSubSensitivity(float newValue, MainWeaponSubType2 inputSensitivityType)
	{
		switch (inputSensitivityType)
		{
		case MainWeaponSubType2.RifleGun:
			InputConfigCopy.GyroSensAR = newValue;
			break;
		case MainWeaponSubType2.SubMachineGun:
			InputConfigCopy.GyroSensSMG = newValue;
			break;
		case MainWeaponSubType2.ShotGun:
			InputConfigCopy.GyroSensSG = newValue;
			break;
		case MainWeaponSubType2.MachineGun:
			InputConfigCopy.GyroSensMG = newValue;
			break;
		case MainWeaponSubType2.Pistol:
			InputConfigCopy.GyroSensP = newValue;
			break;
		case MainWeaponSubType2.SniperGun:
			InputConfigCopy.GyroSensSR = newValue;
			break;
		}
	}

	public float2 GetMoveInputParam(EInputParam moveparam)
	{
		if (!_enableInput)
		{
			return float2.zero;
		}
		return InGameInputMode switch
		{
			EInGameInputMode.Normal => GetNormalInputResult(moveparam), 
			EInGameInputMode.Relax => GetRelaxInputResult(moveparam), 
			_ => float2.zero, 
		};
	}

	private float2 GetRelaxInputResult(EInputParam moveparam)
	{
		bool flag = false;
		if (Input.touchCount == 2)
		{
			flag = true;
			if (_mobileGameHandle != null && _mobileGameHandle.s_MovementInput != null && _mobileGameHandle.s_RotationInput != null && Mathf.Abs(_mobileGameHandle.s_MovementInput.InitTime - _mobileGameHandle.s_RotationInput.InitTime) > continuousTouchTime)
			{
				flag = false;
			}
		}
		if (flag)
		{
			switch (moveparam)
			{
			case EInputParam.kFreeFOVZoomInput:
			{
				Vector2 position = Input.GetTouch(0).position;
				Vector2 position2 = Input.GetTouch(1).position;
				if (_mobileGameHandle.s_LastFOVZoomData == default(Vector2))
				{
					_mobileGameHandle.s_LastFOVZoomData = ((position2.x >= position.x) ? (position2 - position) : (position - position2));
					return default;
				}
				Vector2 vector = ((position2.x >= position.x) ? (position2 - position) : (position - position2));
				Vector2 v = vector - _mobileGameHandle.s_LastFOVZoomData;
				_mobileGameHandle.s_LastFOVZoomData = vector;
				_mobileGameHandle.SetLockInputState(ELockInputState.ClampMovementInput);
				return v.ToFloat2();
			}
			case EInputParam.kRotationInput:
				return GetRotateVectorWithSensitivity();
			}
		}
		else
		{
			switch (moveparam)
			{
			case EInputParam.kMovementInput:
				if (IsBlockedByIsInStatusEffect(EStatusEffectType.BlockMove))
				{
					return float2.zero;
				}
				return _mobileGameHandle.GetMoveVector().ToFloat2();
			case EInputParam.kRotationInput:
				return GetRotateVectorWithSensitivity();
			}
		}
		return float2.zero;
	}

	public float2 GetNormalInputResult(EInputParam moveparam)
	{
		switch (moveparam)
		{
		case EInputParam.kMovementInput:
			if (IsBlockedByIsInStatusEffect(EStatusEffectType.BlockMove))
			{
				return float2.zero;
			}
			return _mobileGameHandle.GetMoveVector().ToFloat2();
		case EInputParam.kRotationInput:
			return GetRotateVectorWithSensitivity();
		default:
			return float2.zero;
		}
	}

	public void InitBtn(PlayerInputType index, Vector2 inPos, Vector2 inSize)
	{
		_mobileGameHandle?.InitBtn(index, inPos, inSize);
	}

	public void InitBtn(PlayerInputType index, Vector2 inPos, Vector2 inSize, bool setEnable)
	{
		_mobileGameHandle?.InitBtn(index, inPos, inSize, setEnable);
	}

	public void SetBtnEnable(PlayerInputType index, bool setEnable)
	{
		_mobileGameHandle?.SetBtnEnable(index, setEnable);
	}

	public MobileGameHandle GetMobileGameHandle()
	{
		return _mobileGameHandle;
	}

	public InputConfigS0 GetInputConfigSO()
	{
		return InputConfigS0;
	}

	private void OnQualityChange(ResolutionLevel resolutionLevel)
	{
		_mobileGameHandle.UpdateMovementInputArea();
		_mobileGameHandle.UpdateRotationInputArea();
	}

	public void ChangeInputServiceState(bool state)
	{
		_enableInput = state;
	}

	private bool IsFireBtnDown()
	{
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (currentWeaponEntity == null)
		{
			return false;
		}
		if ((WeaponTypeUtil.IsShotGun(currentWeaponEntity) || WeaponTypeUtil.IsSniperGun(currentWeaponEntity)) && HudConfig.IsBtnUpFire4SingleFire(WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity)) && WeaponFireTypeUtil.IsSingleFireWeapon(_currentWorld, currentWeaponEntity))
		{
			return IsInputFireBtnUp();
		}
		return IsInputFireBtnDown();
	}

	public bool IsFireBtnStateTrue()
	{
		if (_mobileGameHandle.GetButtonState(PlayerInputType.FireButton))
		{
			return true;
		}
		return false;
	}

	public bool IsFireBtnUp()
	{
		return IsInputFireBtnUp();
	}

	public bool IsInputFireBtnUp()
	{
		if (_mobileGameHandle.GetIsButtonUp(PlayerInputType.FireButton))
		{
			return true;
		}
		return false;
	}

	public bool IsInputFireBtnDown()
	{
		if (_mobileGameHandle.GetIsButtonDown(PlayerInputType.FireButton))
		{
			return true;
		}
		return false;
	}

	private bool IsAimBtnStateTrue()
	{
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (currentWeaponEntity == null)
		{
			return false;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType))
		{
			return _mobileGameHandle.GetButtonState(PlayerInputType.FireButton);
		}
		return false;
	}

	private bool CheckQuickAimFireWithAimMixInstead(MainWeaponSubType2 mainWeaponType)
	{
		if (HudConfig.IsQuickAimAndFireActive(mainWeaponType))
		{
			if (mixFireAimBtn)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool IsAimMixOpen()
	{
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (currentWeaponEntity == null)
		{
			return false;
		}
		if (HudConfig.IsQuickAimAndFireActive(WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity)))
		{
			return mixFireAimBtn;
		}
		return false;
	}

	private bool IsAimOpen()
	{
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (IsAimMixOpen() && !mixFireAimBreak)
		{
			Entity entity = PawnUtil.LocalRoleEntity(_currentWorld);
			if (entity == null)
			{
				return false;
			}
			if (!WeaponStateUtil.GetWeaponIsAimState(PawnUtil.GetCurrentWeaponEntity(entity, _currentWorld)))
			{
				if (mixFireAimFinish)
				{
					return true;
				}
				if (IsFireBtnStateTrue())
				{
					if (!mixFireAimState)
					{
						waitingCancelStateFire = true;
					}
					mixFireAimState = true;
					return true;
				}
				if (mixFireAimState)
				{
					return true;
				}
			}
		}
		if (IsAimBtnDown())
		{
			if (currentWeaponEntity == null)
			{
				return false;
			}
			return !WeaponStateUtil.GetWeaponIsAimState(currentWeaponEntity);
		}
		if (currentWeaponEntity == null)
		{
			return false;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType))
		{
			WeaponParamLocalComponent component = currentWeaponEntity.GetComponent<WeaponParamLocalComponent, Game>();
			if (component != null && !component.CachedScopeState && _mobileGameHandle.GetIsButtonDown(PlayerInputType.FireButton))
			{
				return true;
			}
		}
		return false;
	}

	private bool CancelMixFireAim()
	{
		if (!_mobileGameHandle.GetIsButtonDown(PlayerInputType.CancelMixFireAim))
		{
			return _mobileGameHandle.GetIsButtonDown(PlayerInputType.RightCancelMixFireAim);
		}
		return true;
	}

	private void ClearMixSkip()
	{
		mixFireAimskip = false;
	}

	private bool IsAimClose()
	{
		if (IsAimMixOpen() && mixFireAimFinish && !mixFireAimState && IsFireBtnUp())
		{
			return true;
		}
		if (IsAimMixOpen() && CancelMixFireAim())
		{
			mixFireAimBreak = true;
			mixFireAimState = false;
			return true;
		}
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (IsAimBtnDown())
		{
			if (currentWeaponEntity == null)
			{
				return false;
			}
			return WeaponStateUtil.GetWeaponIsAimState(currentWeaponEntity);
		}
		if (currentWeaponEntity == null)
		{
			return false;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType))
		{
			WeaponParamLocalComponent component = currentWeaponEntity.GetComponent<WeaponParamLocalComponent, Game>();
			if (component != null && !component.CachedScopeState && _mobileGameHandle.GetIsButtonUp(PlayerInputType.FireButton))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsAimBtnDown()
	{
		if (_mobileGameHandle.GetIsButtonDown(PlayerInputType.ZoomButton))
		{
			return true;
		}
		return false;
	}

	private bool IsAimBtnUp()
	{
		if (_mobileGameHandle.GetIsButtonUp(PlayerInputType.ZoomButton))
		{
			return true;
		}
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (currentWeaponEntity == null)
		{
			return false;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType))
		{
			return _mobileGameHandle.GetIsButtonUp(PlayerInputType.FireButton);
		}
		return false;
	}

	private bool IsScopeOpen()
	{
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (currentWeaponEntity == null)
		{
			return false;
		}
		if (_mobileGameHandle.GetIsButtonDown(PlayerInputType.ZoomButton))
		{
			return true;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType) && !WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(currentWeaponEntity))
		{
			return _mobileGameHandle.GetIsButtonDown(PlayerInputType.FireButton);
		}
		return false;
	}

	private bool IsScopeClose()
	{
		Entity currentWeaponEntity = XSingleton<HudDataManager>.Instance.GetCurrentWeaponEntity();
		if (currentWeaponEntity == null)
		{
			return false;
		}
		if (_mobileGameHandle.GetIsButtonDown(PlayerInputType.ZoomButton))
		{
			return true;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType) && !WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(currentWeaponEntity))
		{
			return _mobileGameHandle.GetIsButtonUp(PlayerInputType.FireButton);
		}
		return false;
	}

	private bool GetReloadAmmoDown()
	{
		return _mobileGameHandle.GetIsButtonDown(PlayerInputType.ReloadButton);
	}

	private bool GetReloadAmmoUp()
	{
		return _mobileGameHandle.GetIsButtonUp(PlayerInputType.ReloadButton);
	}

	private bool IsJumpBtnDown()
	{
		return _mobileGameHandle.GetIsButtonDown(PlayerInputType.JumpButton);
	}

	private bool IsJumpBtnUp()
	{
		return _mobileGameHandle.GetIsButtonUp(PlayerInputType.JumpButton);
	}

	private bool IsSprintBtnUp()
	{
		return _mobileGameHandle.GetIsButtonUp(PlayerInputType.SprintButton);
	}

	private bool IsSprintBtnDown()
	{
		return _mobileGameHandle.GetIsButtonDown(PlayerInputType.SprintButton);
	}

	private bool IsSprintBtnPress()
	{
		return _mobileGameHandle.GetButtonState(PlayerInputType.SprintButton);
	}

	public void SetMixAimFireEnable(bool value)
	{
		mixFireAimBtn = value;
	}

	public bool GetMixAimFireFinish()
	{
		return mixFireAimFinish;
	}

	public bool GetMixFireAimState()
	{
		return mixFireAimState;
	}

	public bool GetWaitingCancelStateFire()
	{
		return waitingCancelStateFire;
	}

	public bool GetMixAimFireBreaked()
	{
		return mixFireAimBreak;
	}

	public bool GetMixAimFireFinishDirect()
	{
		return mixFireAimskip;
	}

	public void SetMixAimFireFinish(bool value)
	{
		if ((!mixFireAimFinish & value) && waitingCancelStateFire)
		{
			mixFireAimState = false;
		}
		_ = mixFireAimFinish;
		mixFireAimFinish = value;
	}

	public bool GetMixAimFireRaising()
	{
		return _mobileGameHandle.GetButtonState(PlayerInputType.FireButton);
	}

	private bool IsInteractiveBtnDown()
	{
		return _mobileGameHandle.GetIsButtonDown(PlayerInputType.InteractiveButton);
	}

	private bool IsAutoRunBtnDown()
	{
		return _mobileGameHandle.GetIsButtonDown(PlayerInputType.AutoRunButton);
	}

	private bool IsAutoRunBtnUp()
	{
		return _mobileGameHandle.GetIsButtonUp(PlayerInputType.AutoRunButton);
	}

	private bool IsAutoRunBtnPress()
	{
		return _mobileGameHandle.GetButtonState(PlayerInputType.AutoRunButton);
	}

	private bool IsSwitchRoleBtnDown(PlayerInputType btn)
	{
		return _mobileGameHandle.GetIsButtonDown(btn);
	}

	private bool IsSwitchRoleBtnUp(PlayerInputType btn)
	{
		return _mobileGameHandle.GetIsButtonUp(btn);
	}

	private bool IsLAutoSprintBtnDown()
	{
		return _mobileGameHandle.GetIsButtonDown(PlayerInputType.LAutoSprintButton);
	}

	private bool IsLAutoSprintSprintBtnUp()
	{
		return _mobileGameHandle.GetIsButtonUp(PlayerInputType.LAutoSprintButton);
	}

	private bool IsLAutoSprintSprintBtnPress()
	{
		return _mobileGameHandle.GetButtonState(PlayerInputType.LAutoSprintButton);
	}

	private bool IsRAutoSprintBtnDown()
	{
		return _mobileGameHandle.GetIsButtonDown(PlayerInputType.RAutoSprintButton);
	}

	private bool IsRAutoSprintSprintBtnUp()
	{
		return _mobileGameHandle.GetIsButtonUp(PlayerInputType.RAutoSprintButton);
	}

	private bool IsRAutoSprintSprintBtnPress()
	{
		return _mobileGameHandle.GetButtonState(PlayerInputType.RAutoSprintButton);
	}

	private bool IsBlockedByIsInStatusEffect(EStatusEffectType statusEffectType)
	{
		Entity entity = PawnUtil.LocalRoleEntity(_currentWorld);
		if (entity != null)
		{
			return GamePlayStaticUtils.IsInStatusEffect(_currentWorld, entity.ID, statusEffectType);
		}
		return false;
	}

	private bool IsBigSkillBtnDown()
	{
		return _mobileGameHandle.GetIsButtonDown(PlayerInputType.BigSkill);
	}

	private bool IsBigSkillBtnUp()
	{
		return _mobileGameHandle.GetIsButtonUp(PlayerInputType.BigSkill);
	}

	private bool IsBigSkillBtnPress()
	{
		return _mobileGameHandle.GetButtonState(PlayerInputType.BigSkill);
	}

	private bool IsLeftFireBtnDown()
	{
		if (InputConfigCopy.SubBtnFire)
		{
			if (InputConfigCopy.SubBtnFireMode == 0)
			{
				return _mobileGameHandle.GetIsButtonDown(PlayerInputType.LeftFireButton);
			}
			return _mobileGameHandle.GetIsButtonUp(PlayerInputType.LeftFireButton);
		}
		return false;
	}

	private bool IsLeftFireBtnUp()
	{
		if (InputConfigCopy.SubBtnFire)
		{
			if (InputConfigCopy.SubBtnFireMode == 0)
			{
				return _mobileGameHandle.GetIsButtonUp(PlayerInputType.LeftFireButton);
			}
			return _mobileGameHandle.GetIsButtonDown(PlayerInputType.LeftFireButton);
		}
		return false;
	}

	private bool IsLeftFireBtnPress()
	{
		if (InputConfigCopy.SubBtnFire)
		{
			if (InputConfigCopy.SubBtnFireMode == 0)
			{
				return _mobileGameHandle.GetButtonState(PlayerInputType.LeftFireButton);
			}
			return _mobileGameHandle.GetIsButtonUp(PlayerInputType.LeftFireButton);
		}
		return false;
	}

	private bool IsSubFireBtnDown()
	{
		return _mobileGameHandle.GetIsButtonDown(PlayerInputType.SubFireButton);
	}

	private bool IsSubFireBtnUp()
	{
		return _mobileGameHandle.GetIsButtonUp(PlayerInputType.SubFireButton);
	}

	private bool IsSubFireBtnPress()
	{
		return _mobileGameHandle.GetButtonState(PlayerInputType.SubFireButton);
	}

	private bool IsCancelChargeBtnDown()
	{
		if (!_mobileGameHandle.GetIsButtonDown(PlayerInputType.CancelCharge))
		{
			return _mobileGameHandle.GetIsButtonDown(PlayerInputType.RightCancelCharge);
		}
		return true;
	}

	private bool IsCancelBigSkillBtnDown()
	{
		if (!_mobileGameHandle.GetIsButtonDown(PlayerInputType.CancelBigSkill))
		{
			return _mobileGameHandle.GetIsButtonDown(PlayerInputType.RightCancelBigSkill);
		}
		return true;
	}

	private float2 GetRotationSpeedSensitivity()
	{
		Vector2 rotateSpeed = _mobileGameHandle.GetRotateSpeed();
		Vector2 zero = Vector2.zero;
		if (InputConfigCopy.InputAccType == ERotationInputAccType.ENormalMode)
		{
			zero.x = InputConfigCopy.InputRotationYawCurve_Normal.Evaluate(rotateSpeed.x);
			zero.y = InputConfigCopy.InputRotationPitchCurve_Normal.Evaluate(rotateSpeed.y);
		}
		else if (InputConfigCopy.InputAccType == ERotationInputAccType.EVelocityMode)
		{
			zero.x = InputConfigCopy.InputRotationYawCurve_Velocity.Evaluate(rotateSpeed.x);
			zero.y = InputConfigCopy.InputRotationPitchCurve_Velocity.Evaluate(rotateSpeed.y);
			zero.x = zero.x * (1f + InputConfigCopy.SpeedModeCoe.x) / 2f;
			zero.y = zero.y * (1f + InputConfigCopy.SpeedModeCoe.y) / 2f;
		}
		else if (InputConfigCopy.InputAccType == ERotationInputAccType.EDistanceMode)
		{
			zero.x = InputConfigCopy.InputRotationYawCurve_Distance.Evaluate(rotateSpeed.x) * (1f + InputConfigCopy.SpeedModeCoe.x) / 2f;
			zero.y = InputConfigCopy.InputRotationPitchCurve_Distance.Evaluate(rotateSpeed.y) * (1f + InputConfigCopy.SpeedModeCoe.y) / 2f;
		}
		return zero.ToFloat2();
	}

	private float GetRotationRealDistancePercent()
	{
		float time = math.abs(_mobileGameHandle.GetRotateInputDistance().x) / ((float)Screen.width / 2f);
		float num = InputConfigCopy.InputRotationDistanceCurve.Evaluate(time);
		float distanceRotateMode_DistanceFactor = InputConfigCopy.DistanceRotateMode_DistanceFactor;
		if ((double)distanceRotateMode_DistanceFactor <= 1E-05)
		{
			return 1f;
		}
		return num * distanceRotateMode_DistanceFactor;
	}

	private float2 GetRotateVectorWithSensitivity()
	{
		float2 result = float2.zero;
		if (InputConfigCopy.InputAccType == ERotationInputAccType.ENormalMode)
		{
			result = _mobileGameHandle.GetRotateVector().ToFloat2() * GetRotationSpeedSensitivity();
		}
		else if (InputConfigCopy.InputAccType == ERotationInputAccType.EVelocityMode)
		{
			result = _mobileGameHandle.GetRotateVector().ToFloat2() * GetRotationSpeedSensitivity();
		}
		else if (InputConfigCopy.InputAccType == ERotationInputAccType.EDistanceMode)
		{
			result = _mobileGameHandle.GetRotateVector().ToFloat2() * GetRotationSpeedSensitivity() * GetRotationRealDistancePercent();
		}
		result.x *= InputConfigCopy.InputSensitivity.x;
		result.y *= InputConfigCopy.InputSensitivity.y;
		Entity entity = PawnUtil.LocalRoleEntity(_currentWorld);
		if (entity == null)
		{
			return result;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity, _currentWorld);
		if (WeaponStateUtil.GetWeaponIsInGeneralAdsOrAimState(currentWeaponEntity))
		{
			result.x *= InputConfigCopy.ZoomInputSensitivity.x;
			result.y *= InputConfigCopy.ZoomInputSensitivity.y;
		}
		if (WeaponStateUtil.GetWeaponIsInGeneralAdsState(currentWeaponEntity))
		{
			result.x *= InputConfigCopy.OpenMirrorSensitivity.x;
			result.y *= InputConfigCopy.OpenMirrorSensitivity.y;
		}
		Entity cameraEntity = CameraUtil.GetCameraEntity(_currentWorld);
		if (cameraEntity != null && cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera != null)
		{
			Camera camera = cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera;
			if ((object)camera != null)
			{
				float fieldOfView = camera.fieldOfView;
				float num = InputConfigCopy.FovCoe * (fieldOfView - InputConfigCopy.StartFov);
				result.x *= 1f + num;
				result.y *= 1f + num;
			}
		}
		if (InputConfigCopy.bIsOpenGyroscope)
		{
			float num2 = 2f;
			Quaternion attitude = Input.gyro.attitude;
			Quaternion quaternion2 = Quaternion.Slerp(b: new Quaternion(attitude.x, attitude.y, 0f - attitude.z, 0f - attitude.w), a: LastFrameGyroInput, t: 0.8f);
			Vector3 eulerAngles = (Quaternion.Inverse(LastFrameGyroInput) * quaternion2).eulerAngles;
			float x = Mathf.DeltaAngle(0f, eulerAngles.y);
			float y = Mathf.DeltaAngle(0f, eulerAngles.x);
			Vector2 measurement = new Vector2(x, y);
			measurement = GyroInputKalmanFilter.Filter(measurement);
			int num3 = (InputConfigCopy.GyroscopeYawReversal ? 1 : (-1));
			int num4 = ((!InputConfigCopy.GyroscopePitchReversal) ? 1 : (-1));
			MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeaponEntity);
			float curWeaponSens = GetCurWeaponSens(mainWeaponSubType);
			result.x += measurement.x * InputConfigCopy.GyroscopeYawRotateSpeed * num2 * curWeaponSens * -1f * (float)num3;
			result.y += measurement.y * InputConfigCopy.GyroscopePitchRotateSpeed * num2 * curWeaponSens * -1f * (float)num4;
			LastFrameGyroInput = quaternion2;
		}
		return result;
	}

	private float GetCurWeaponSens(MainWeaponSubType2 wpType)
	{
		if (InputConfigCopy.GyroWpTypeEnabled)
		{
			switch (wpType)
			{
			case MainWeaponSubType2.RifleGun:
				return InputConfigCopy.GyroSensAR;
			case MainWeaponSubType2.SubMachineGun:
				return InputConfigCopy.GyroSensSMG;
			case MainWeaponSubType2.ShotGun:
				return InputConfigCopy.GyroSensSG;
			case MainWeaponSubType2.MachineGun:
				return InputConfigCopy.GyroSensMG;
			case MainWeaponSubType2.Pistol:
				return InputConfigCopy.GyroSensP;
			case MainWeaponSubType2.SniperGun:
				return InputConfigCopy.GyroSensSR;
			}
		}
		return 1f;
	}

	private void GetSettingDefaultValue()
	{
		SetCommonSensitivity();
		SetZoomSensitivity();
		SetOpenMirrorSensitivity();
		SetRotationAccelerationType();
		SetSubBtnFire();
	}

	private void SetSubBtnFire()
	{
		InputConfigCopy.SubBtnFire = MonoSingleton<GameSettingManager>.Instance.s_SubBtnFire != 0;
		InputConfigCopy.SubBtnFireMode = MonoSingleton<GameSettingManager>.Instance.s_SubBtnFireMode;
	}

	private void SetRotationAccelerationType()
	{
		int settingInitialValue = MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationType, getDefault: false);
		SetInputRotationMode((ERotationInputAccType)settingInitialValue);
		SetTouchAccSensitive();
	}

	private void SetTouchAccSensitive()
	{
		float num = MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationX, getDefault: false);
		float num2 = MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXGame_PerspectiveRotationAccelerationY, getDefault: false);
		float2 newValue = new float2(num * 0.01f, num2 * 0.01f);
		SetInputSensitivity(newValue, EInputSensitivityType.SpeedModeCoe);
	}

	private void SetOpenMirrorSensitivity()
	{
		float num = (float)MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXGame_MirrorLookSensitivity, getDefault: false) * 0.01f;
		float2 newValue = new float2(num, num);
		SetInputSensitivity(newValue, EInputSensitivityType.OpenMirror);
	}

	private void SetZoomSensitivity()
	{
		float num = (float)MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXGame_AimSensitivity, getDefault: false) * 0.01f;
		float2 newValue = new float2(num, num);
		SetInputSensitivity(newValue, EInputSensitivityType.Zoom);
	}

	private void SetCommonSensitivity()
	{
		float x = (float)MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXGame_XAxisSensitivity, getDefault: false) * 0.01f;
		float y = (float)MonoSingleton<GameSettingManager>.Instance.GetSettingInitialValue(XGameSettingDefine.KXGame_YAxisSensitivity, getDefault: false) * 0.01f;
		float2 newValue = new float2(x, y);
		SetInputSensitivity(newValue, EInputSensitivityType.Common);
	}

	public void ResetAllInputButtonUpState()
	{
		_fingerId2Index.Clear();
		_fingerId2IndexMono.Clear();
		m_playerInputList.Clear();
		m_playerInputListMono.Clear();
		_mobileGameHandle.ResetAllInputButtonUpState();
	}

	public int TouchCount()
	{
		return Input.touchCount;
	}
}
