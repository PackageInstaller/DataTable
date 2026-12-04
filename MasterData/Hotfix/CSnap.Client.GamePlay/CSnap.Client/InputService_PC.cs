using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CSnap.Client;

public sealed class InputService_PC : IInputService, IService, IExecuteableService, IUpdateableService
{
	private InputHandler4CameraRotate _inputHandler4CameraRotate;

	private bool _enableInput;

	private PCGameHandle _pcGameHandle;

	private static bool MouseRotationMode;

	private World _currentWorld;

	private readonly List<PlayerPCInput> m_playerInputList = new List<PlayerPCInput>();

	private readonly Dictionary<KeyCode, int> _keyCode2Index = new Dictionary<KeyCode, int>();

	private bool mixFireAimBtn;

	private bool mixFireAimFinish;

	private bool mixFireAimskip;

	private bool mixFireAimBreak;

	private bool mixFireAimState;

	private bool waitingCancelStateFire;

	private InputConfigS0 InputConfigS0;

	private InputConfigCopy InputConfigCopy;

	private int LastExecuteMonoFrame;

	private KeyCode[] _allKeyCodes;

	private KeyCode Mirror = KeyCode.Mouse1;

	private EKeyCode eMirror = EKeyCode.Mouse1;

	private KeyCode mainFire = KeyCode.Mouse0;

	private EKeyCode emainFire = EKeyCode.Mouse0;

	private KeyCode subFire = KeyCode.Mouse2;

	private EKeyCode esubFire = EKeyCode.Mouse2;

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

	public EInGameInputMode InGameInputMode { get; set; }

	public bool InHotAreaPauseing { get; set; }

	public void SetInputRotationMode(ERotationInputAccType inputAccType)
	{
		if (InputConfigCopy != null)
		{
			InputConfigCopy.InputAccType = inputAccType;
		}
	}

	public void SetInGameInputMode(EInGameInputMode inGameInputMode)
	{
	}

	public void PreGetInput()
	{
	}

	public void RefreshInputSetting()
	{
		GetSettingDefaultValue();
	}

	public void PauseHotAreaInput()
	{
	}

	public void SetMixAimFireEnable(bool value)
	{
		mixFireAimBtn = value;
	}

	private bool IsAimMixOpen()
	{
		Entity currentWeapon = GetCurrentWeapon();
		if (currentWeapon == null)
		{
			return false;
		}
		if (HudConfig.IsQuickAimAndFireActive(WeaponTypeUtil.GetMainWeaponSubType2(currentWeapon)))
		{
			return mixFireAimBtn;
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

	public bool GetMixAimFireFinish()
	{
		return mixFireAimFinish;
	}

	public bool GetMixAimFireBreaked()
	{
		return mixFireAimBreak;
	}

	public void SetMixAimFireFinish(bool value)
	{
		if ((!mixFireAimFinish & value) && waitingCancelStateFire)
		{
			mixFireAimState = false;
		}
		mixFireAimFinish = value;
	}

	public bool GetMixAimFireFinishDirect()
	{
		return mixFireAimskip;
	}

	public bool GetMixAimFireRaising()
	{
		return IsFireBtnStateTrue();
	}

	public void RecoverHotAreaInput()
	{
	}

	public InputService_PC(World currentWorld)
	{
		if (currentWorld != null)
		{
			_currentWorld = currentWorld;
			_allKeyCodes = (KeyCode[])Enum.GetValues(typeof(KeyCode));
		}
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Initialize()
	{
		EnableInput = true;
		_inputHandler4CameraRotate = new InputHandler4CameraRotate();
		_inputHandler4CameraRotate.Init();
		_pcGameHandle = new PCGameHandle();
		_pcGameHandle.Init(this);
		InputConfigS0 = AssetFacade4Battle.LoadAsset<InputConfigS0>("InputConfig");
		InputConfigCopy = new InputConfigCopy();
		_ = InputConfigS0 == null;
		InputConfigCopy.InitByInputConfigSO(InputConfigS0);
		GetSettingDefaultValue();
	}

	public void Shutdown()
	{
		_inputHandler4CameraRotate?.Clear();
		EnableInput = false;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}

	public void Reset()
	{
	}

	public void Update(float deltaTime)
	{
		if (!_enableInput)
		{
			return;
		}
		if (Input.GetKeyUp(KeyCode.CapsLock))
		{
			MouseRotationMode = !MouseRotationMode;
			if (MouseRotationMode)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
			}
			else
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
		}
		if (Input.GetKeyUp(KeyCode.F1))
		{
			_currentWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(20000u, 1);
		}
		if (Input.GetKeyUp(KeyCode.F2))
		{
			_currentWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(20000u, 0);
		}
		if (Input.GetKeyUp(KeyCode.M))
		{
			_currentWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(20001u);
		}
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			_currentWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(20002u);
		}
		if (Input.GetKeyUp(KeyCode.B))
		{
			_currentWorld.GetService<IMessageSystem>("MessageService")?.DoBroadCast(20003u);
		}
		UpdatePCInput(deltaTime);
		if (_inputHandler4CameraRotate != null && _inputHandler4CameraRotate.Update(_currentWorld, deltaTime, InputConfigCopy))
		{
			_pcGameHandle.HibernationOffLogic();
		}
	}

	public void Execute(float deltaTime)
	{
		if (EnableInput)
		{
			ClearOutdatedInputs();
			ExecutePlayerInput(deltaTime);
			_pcGameHandle.OnExecute(deltaTime);
		}
	}

	public void PostExecute(float deltaTime)
	{
	}

	public bool GetFiringWithoutAimManagerLogic()
	{
		if (!FiringInputWithoutAimLogic())
		{
			return SubFiringInputWithoutAimLogic();
		}
		return true;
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
		case EInputParam.kJumpBtnDownInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockJump) && GetKey(EKeyCode.Space);
			break;
		case EInputParam.kJumpBtnUpInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockJump) && GetKeyUp_Execute(KeyCode.Space);
			break;
		case EInputParam.kCrouchInput:
			flag = GetKey(EKeyCode.C);
			break;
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
			if (IsFireBtnDown_Original())
			{
				mixFireAimskip = false;
				mixFireAimBreak = false;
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
				_pcGameHandle.HibernationOffLogic();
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
				_pcGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kAimBtnUpInput:
			flag = IsAimBtnUp();
			break;
		case EInputParam.kAimBtnDownInput:
			flag = IsAimBtnDown();
			break;
		case EInputParam.kIsAimingInput:
			flag = IsAimBtnStateTrue();
			break;
		case EInputParam.kOpenAimInput:
			flag = IsAimOpen();
			if (flag)
			{
				_pcGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kCloseAimInput:
			flag = IsAimClose();
			if (flag)
			{
				ClearMixSkip();
			}
			break;
		case EInputParam.kReAmmoBtnDownInput:
			flag = _pcGameHandle.GetExtraCommand(moveParam) || GetKeyDown_Execute(KeyCode.R);
			if (flag)
			{
				_pcGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kReAmmoBtnUpInput:
			flag = GetKeyUp_Execute(KeyCode.R);
			break;
		case EInputParam.kSprintBtnDownInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockDash) && GetKeyDown_Execute(KeyCode.LeftShift);
			break;
		case EInputParam.kSprintBtnUpInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockDash) && GetKeyUp_Execute(KeyCode.LeftShift);
			break;
		case EInputParam.kSprintPressInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockDash) && GetKey(EKeyCode.LeftShift);
			break;
		case EInputParam.kInteractiveBtnDownInput:
			flag = GetKeyDown_Execute(KeyCode.E);
			break;
		case EInputParam.kSwitchRoleButtonDownInput_1:
			flag = GetKeyDown_Execute(KeyCode.Alpha1);
			break;
		case EInputParam.KSwitchRoleButtonUpInput_1:
			flag = GetKeyUp_Execute(KeyCode.Alpha1);
			break;
		case EInputParam.kSwitchRoleButtonDownInput_2:
			flag = GetKeyDown_Execute(KeyCode.Alpha2);
			break;
		case EInputParam.KSwitchRoleButtonUpInput_2:
			flag = GetKeyUp_Execute(KeyCode.Alpha2);
			break;
		case EInputParam.kSwitchRoleButtonDownInput_3:
			flag = GetKeyDown_Execute(KeyCode.Alpha3);
			break;
		case EInputParam.KSwitchRoleButtonUpInput_3:
			flag = GetKeyUp_Execute(KeyCode.Alpha3);
			break;
		case EInputParam.kSwitchWeaponDownInput_4:
			flag = GetKeyDown_Execute(KeyCode.Alpha4);
			break;
		case EInputParam.kBigSkillBtnDownInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockBigAbility) && GetKeyDown_Execute(KeyCode.Q);
			if (flag)
			{
				_pcGameHandle.HibernationOffLogic();
			}
			break;
		case EInputParam.kBigSkillBtnUpInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockBigAbility) && GetKeyUp_Execute(KeyCode.Q);
			break;
		case EInputParam.kBigSkillBtnPressInput:
			flag = !IsBlockedByIsInStatusEffect(EStatusEffectType.BlockBigAbility) && GetKey(EKeyCode.Q);
			break;
		case EInputParam.kBigSkillCancelBtnDownInput:
		case EInputParam.kCancelChargeBtnDownInput:
			flag = GetKeyDown_Execute(KeyCode.P);
			break;
		case EInputParam.kAutoRunButtonPressInput:
			flag = GetKey(EKeyCode.LeftAlt) && !GetKey(EKeyCode.S);
			break;
		}
		if (flag)
		{
			Signals.Get<PlayerInputClickSignal>().Dispatch(moveParam, null);
		}
		return flag;
	}

	private bool IsBlockedByIsInStatusEffect(EStatusEffectType statusEffectType)
	{
		return false;
	}

	public void ChangeInputServiceState(bool state)
	{
		EnableInput = state;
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
		if (InputConfigCopy != null)
		{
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
			}
		}
	}

	public float2 GetMoveInputParam(EInputParam moveparam)
	{
		if (!_enableInput)
		{
			return float2.zero;
		}
		switch (moveparam)
		{
		case EInputParam.kMovementInput:
		{
			if (IsBlockedByIsInStatusEffect(EStatusEffectType.BlockMove))
			{
				return float2.zero;
			}
			float axisRaw = Input.GetAxisRaw("Horizontal");
			float axisRaw2 = Input.GetAxisRaw("Vertical");
			return new float2(axisRaw, axisRaw2);
		}
		case EInputParam.kRotationInput:
			return _inputHandler4CameraRotate.RotationVector.ToFloat2();
		case EInputParam.kFreeFOVZoomInput:
		{
			Vector2 mouseScrollDelta = Input.mouseScrollDelta;
			return new float2(mouseScrollDelta.x, mouseScrollDelta.y);
		}
		default:
			return float2.zero;
		}
	}

	public GameHandle GetGameHandle()
	{
		return _pcGameHandle;
	}

	public void SetIgnoreInputTime(float time)
	{
	}

	private void UpdatePCInput(float DeltaTime)
	{
		KeyCode[] allKeyCodes = _allKeyCodes;
		foreach (KeyCode keyCode in allKeyCodes)
		{
			int value2;
			if (Input.GetKeyDown(keyCode))
			{
				PlayerPCInput playerPCInput = null;
				if (_keyCode2Index.TryGetValue(keyCode, out var value))
				{
					playerPCInput = m_playerInputList.get_Item(value);
				}
				else
				{
					playerPCInput = GenericPool<PlayerPCInput>.Get();
					playerPCInput.KeyCode = keyCode;
					playerPCInput.InitTime = Time.time;
					playerPCInput.InitFrameNum = Time.frameCount;
					m_playerInputList.Add(playerPCInput);
					value = m_playerInputList.Count - 1;
					_keyCode2Index.Add(keyCode, value);
				}
				playerPCInput.LastUpdateDownFrame = Time.frameCount;
			}
			else if (Input.GetKeyUp(keyCode) && _keyCode2Index.TryGetValue(keyCode, out value2))
			{
				PlayerPCInput playerPCInput2 = m_playerInputList.get_Item(value2);
				if (playerPCInput2.MiddleUpFrameNum == 0)
				{
					playerPCInput2.MiddleUpFrameNum = Time.frameCount;
				}
				playerPCInput2.LastUpdateUpFrame = Time.frameCount;
			}
		}
	}

	private void ClearOutdatedInputs()
	{
		_keyCode2Index.Clear();
		for (int num = m_playerInputList.Count - 1; num >= 0; num--)
		{
			PlayerPCInput playerPCInput = m_playerInputList.get_Item(num);
			if (playerPCInput.LastUpdateUpFrame != 0 && playerPCInput.LastUpdateUpFrame <= LastExecuteMonoFrame)
			{
				m_playerInputList.RemoveAt(num);
				GenericPool<PlayerPCInput>.Release(playerPCInput, collectionCheck: false);
			}
		}
		for (int i = 0; i < m_playerInputList.Count; i++)
		{
			PlayerPCInput playerPCInput2 = m_playerInputList.get_Item(i);
			_keyCode2Index.Add(playerPCInput2.KeyCode, i);
		}
	}

	private void ExecutePlayerInput(float deltaTime)
	{
		_pcGameHandle?.ExecuteInput(m_playerInputList, deltaTime);
		LastExecuteMonoFrame = Time.frameCount;
	}

	private bool GetKeyDown_Execute(KeyCode keyCode)
	{
		return _pcGameHandle.GetPlayerPCInputInfo(keyCode).bIsDown;
	}

	private bool GetKeyUp_Execute(KeyCode keyCode)
	{
		return _pcGameHandle.GetPlayerPCInputInfo(keyCode).bIsUp;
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

	private bool IsFireBtnDown()
	{
		Entity currentWeapon = GetCurrentWeapon();
		if (currentWeapon == null)
		{
			return false;
		}
		if ((WeaponTypeUtil.IsShotGun(currentWeapon) || WeaponTypeUtil.IsSniperGun(currentWeapon)) && HudConfig.IsBtnUpFire4SingleFire(WeaponTypeUtil.GetMainWeaponSubType2(currentWeapon)) && WeaponFireTypeUtil.IsSingleFireWeapon(_currentWorld, currentWeapon))
		{
			return IsInputFireBtnUp();
		}
		return IsFireBtnDown_Original();
	}

	private bool IsFireBtnDown_Original()
	{
		if (PCFireDown())
		{
			return !EventSystem.current.IsPointerOverGameObject();
		}
		return false;
	}

	private bool IsFireBtnUp()
	{
		return IsInputFireBtnUp();
	}

	private bool IsInputFireBtnUp()
	{
		return PCFireUp();
	}

	private bool IsInputFireBtnUp_original()
	{
		return PCFireUp();
	}

	private bool IsFireBtnStateTrue()
	{
		if (PCFireKey())
		{
			return !EventSystem.current.IsPointerOverGameObject();
		}
		return false;
	}

	private bool IsAimBtnStateTrue()
	{
		Entity currentWeapon = GetCurrentWeapon();
		if (currentWeapon == null)
		{
			return false;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeapon);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType))
		{
			return PCFireKey();
		}
		return false;
	}

	private bool PCFireDown()
	{
		return GetKeyDown_Execute(mainFire);
	}

	private bool PCFireKey()
	{
		return GetKey(emainFire);
	}

	private bool PCFireUp()
	{
		return GetKeyDown_Execute(mainFire);
	}

	private bool IsSubFireBtnDown()
	{
		return GetKeyDown_Execute(subFire);
	}

	private bool IsSubFireBtnUp()
	{
		return GetKeyUp_Execute(subFire);
	}

	private bool IsSubFireBtnPress()
	{
		return GetKey(esubFire);
	}

	private bool IsAimOpen()
	{
		if (IsAimMixOpen() && !mixFireAimBreak)
		{
			bool flag = !WeaponStateUtil.GetWeaponIsAimState(PawnUtil.GetCurrentWeaponEntity(PawnUtil.LocalRoleEntity(_currentWorld), _currentWorld));
			if (!mixFireAimFinish | flag)
			{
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
		Entity currentWeapon = GetCurrentWeapon();
		if (IsAimBtnDown())
		{
			if (currentWeapon == null)
			{
				return false;
			}
			return !WeaponStateUtil.GetWeaponIsAimState(currentWeapon);
		}
		if (currentWeapon == null)
		{
			return false;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeapon);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType))
		{
			WeaponParamLocalComponent component = currentWeapon.GetComponent<WeaponParamLocalComponent, Game>();
			if (component != null && !component.CachedScopeState && PCFireDown())
			{
				return true;
			}
		}
		return false;
	}

	private bool CancelMixFireAim()
	{
		return GetKeyDown_Execute(KeyCode.F);
	}

	private Entity GetCurrentWeapon()
	{
		if (_currentWorld == null)
		{
			return null;
		}
		Entity entity = PawnUtil.LocalRoleEntity(_currentWorld);
		if (entity != null)
		{
			return PawnUtil.GetCurrentWeaponEntity(entity, _currentWorld);
		}
		return null;
	}

	private void ClearMixSkip()
	{
		mixFireAimskip = false;
	}

	private bool IsAimClose()
	{
		if (IsAimMixOpen() && mixFireAimFinish && !mixFireAimState && IsInputFireBtnUp_original())
		{
			return true;
		}
		if (IsAimMixOpen() && CancelMixFireAim())
		{
			mixFireAimBreak = true;
			mixFireAimState = false;
			return true;
		}
		Entity currentWeapon = GetCurrentWeapon();
		if (IsAimBtnDown())
		{
			if (currentWeapon == null)
			{
				return false;
			}
			return WeaponStateUtil.GetWeaponIsAimState(currentWeapon);
		}
		if (currentWeapon == null)
		{
			return false;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeapon);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType))
		{
			WeaponParamLocalComponent component = currentWeapon.GetComponent<WeaponParamLocalComponent, Game>();
			if (component != null && !component.CachedScopeState && PCFireUp())
			{
				return true;
			}
		}
		return false;
	}

	private bool IsAimBtnDown()
	{
		if (GetKeyDown_Execute(Mirror))
		{
			return true;
		}
		return false;
	}

	private bool IsAimBtnUp()
	{
		if (GetKeyUp_Execute(Mirror))
		{
			return true;
		}
		Entity currentWeapon = GetCurrentWeapon();
		if (currentWeapon == null)
		{
			return false;
		}
		MainWeaponSubType2 mainWeaponSubType = WeaponTypeUtil.GetMainWeaponSubType2(currentWeapon);
		if (CheckQuickAimFireWithAimMixInstead(mainWeaponSubType))
		{
			return PCFireUp();
		}
		return false;
	}

	public int TouchCount()
	{
		return 0 + (Input.GetMouseButton(0) ? 1 : 0) + (Input.GetMouseButton(1) ? 1 : 0);
	}
}
