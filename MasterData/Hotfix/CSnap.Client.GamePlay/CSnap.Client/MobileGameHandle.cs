#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using CSnap.Performance;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class MobileGameHandle : GameHandle
{
	private InputService_Mobile _inputServiceMobile;

	public static float dpi;

	public static float defaultDpi = 320f;

	public static Dictionary<PlayerInputType, InputButtonInfo> m_InputButtonList = new Dictionary<PlayerInputType, InputButtonInfo>();

	public static List<PlayerInputType> m_InputButtonLayerList = new List<PlayerInputType>();

	public static InputConfig m_InputConfig;

	private static bool existTouchUpBeforeTouch = false;

	private ELockInputState _lockInputState;

	private float _ignoreTime;

	private PlayerInputType _onlyPlayerInput = PlayerInputType.ButtonNum;

	public PlayerMobileInput s_MovementInput;

	public PlayerMobileInput s_RotationInput;

	public PlayerMobileInput s_FireInput;

	private Vector2 s_RotationVector;

	private Vector2 s_LastRotationVector;

	private Vector2 S_RotationSpeed;

	private Vector2 s_RotationInputDistance;

	private Vector2 s_MovementVector;

	public Vector2 s_LastRotateDelta;

	public Vector2 s_LastFOVZoomData;

	protected int m_EffectiveFrameCount;

	protected InputPhase s_LastRotationInputPhase = InputPhase.Canceled;

	private int m_ZeroRotateTimes;

	public override void OnInit(IInputService inputService)
	{
		List<(PlayerInputType, int)> list = new List<(PlayerInputType, int)>();
		foreach (SettingCustomizeConfig data in PbConfigManager.GetTables().TbSettingCustomizeConfig.DataList)
		{
			if (data.CodeMapping != PlayerInputType.RotationButton && data.CodeMapping != PlayerInputType.MoveArea)
			{
				list.Add((data.CodeMapping, data.Layer));
			}
		}
		m_InputButtonLayerList = (from x in list
			orderby x.Item2 descending
			select x.Item1).ToList();
		_onlyPlayerInput = PlayerInputType.ButtonNum;
		m_InputButtonList.Clear();
		existTouchUpBeforeTouch = false;
		_inputServiceMobile = inputService as InputService_Mobile;
		m_InputConfig = new InputConfig
		{
			inputButtonConfigs = new List<InputButtonConfig>()
		};
		m_InputConfig.inputButtonConfigs.Add(new InputButtonConfig(PlayerInputType.MoveArea, 0.5f, 1f, EBtnShapeType.Box, isFixed: false));
		m_InputConfig.inputButtonConfigs.Add(new InputButtonConfig(PlayerInputType.FireButton, 50f, 50f, EBtnShapeType.Circle, isFixed: false));
		m_InputConfig.inputButtonConfigs.Add(new InputButtonConfig(PlayerInputType.RotationButton, 0.5f, 1f, EBtnShapeType.Box, isFixed: false));
		for (int num = 3; num < 23; num++)
		{
			m_InputConfig.inputButtonConfigs.Add(new InputButtonConfig((PlayerInputType)num, 50f, 50f, EBtnShapeType.Box, isFixed: false));
		}
		foreach (InputButtonConfig inputButtonConfig in m_InputConfig.inputButtonConfigs)
		{
			InitInputButton(inputButtonConfig.id, inputButtonConfig);
		}
		UpdateInputArea();
	}

	private void InitInputButton(PlayerInputType index, InputButtonConfig config)
	{
		bool flag = false;
		if (!m_InputButtonList.ContainsKey(index))
		{
			flag = true;
			m_InputButtonList.Add(index, new InputButtonInfo());
		}
		InputButtonInfo inputButton = GetInputButton(index);
		if (inputButton != null && config != null)
		{
			if (!config.isFixed)
			{
				float x = config.xSize * (float)Screen.width;
				float y = config.ySize * (float)Screen.height;
				inputButton.Size = new Vector2(x, y);
			}
			inputButton.ButtonType = config.type;
			if (flag)
			{
				inputButton.Enable = false;
			}
			inputButton.IsFixed = config.isFixed;
		}
	}

	public void UpdateInputArea(bool isFull = false)
	{
		if (m_InputConfig != null)
		{
			UpdateTouchNumClearVar();
			if (_lockInputState != ELockInputState.ClampMovementInput)
			{
				UpdateMovementInputArea(isFull);
			}
			UpdateRotationInputArea();
		}
	}

	private void UpdateTouchNumClearVar()
	{
		if (Input.touchCount != 2)
		{
			s_LastFOVZoomData = default;
			_lockInputState = ELockInputState.None;
		}
	}

	public void UpdateMovementInputArea(bool isFull = false)
	{
		InputButtonConfig inputButtonConfig = null;
		foreach (InputButtonConfig inputButtonConfig2 in m_InputConfig.inputButtonConfigs)
		{
			if (inputButtonConfig2.id == PlayerInputType.MoveArea)
			{
				inputButtonConfig = inputButtonConfig2;
			}
		}
		if (inputButtonConfig == null)
		{
			Log.Error("MobileGameHandle didn't have MovementButtonConfig,Please Check!!");
			return;
		}
		float num = (isFull ? 0f : inputButtonConfig.xSize);
		Vector2 pos = new Vector2(inputButtonConfig.xSize * 0.5f * (float)Screen.width, inputButtonConfig.ySize * 0.5f * (float)Screen.height);
		Vector2 size = new Vector2(num * (float)Screen.width, inputButtonConfig.ySize * (float)Screen.height);
		InitBtn(PlayerInputType.MoveArea, pos, size, setEnable: true);
	}

	public void SetIgnoreTime(float time)
	{
		_ignoreTime = time;
	}

	public void SetButtonOnly(PlayerInputType inputType)
	{
		_onlyPlayerInput = inputType;
	}

	public void UpdateRotationInputArea(bool isFullArea = false)
	{
		if (m_InputConfig == null)
		{
			return;
		}
		InputButtonConfig inputButtonConfig = null;
		foreach (InputButtonConfig inputButtonConfig2 in m_InputConfig.inputButtonConfigs)
		{
			if (inputButtonConfig2.id == PlayerInputType.RotationButton)
			{
				inputButtonConfig = inputButtonConfig2;
			}
		}
		if (inputButtonConfig == null)
		{
			Log.Error("MobileGameHandle didn't have RotationButtonConfig,Please Check!!");
			return;
		}
		float num = MonoSingleton<QualityManager>.Instance.ScreenWidth;
		float num2 = MonoSingleton<QualityManager>.Instance.ScreenHeight;
		float num3 = (isFullArea ? 0.5f : (1f - inputButtonConfig.xSize * 0.5f));
		Vector2 pos = new Vector2(num3 * num, inputButtonConfig.ySize * 0.5f * num2);
		float num4 = (isFullArea ? 1f : inputButtonConfig.xSize);
		Vector2 size = new Vector2(num4 * num, inputButtonConfig.ySize * num2);
		InitBtn(PlayerInputType.RotationButton, pos, size, setEnable: true);
	}

	public InputButtonInfo InitBtn(PlayerInputType index, Vector2 pos, Vector2 size)
	{
		InputButtonInfo inputButton = GetInputButton(index);
		if (inputButton != null)
		{
			inputButton.Position = pos;
			inputButton.Size = size;
		}
		return inputButton;
	}

	public InputButtonInfo InitBtn(PlayerInputType index, Vector2 pos, Vector2 size, bool setEnable)
	{
		InputButtonInfo inputButton = GetInputButton(index);
		if (inputButton != null)
		{
			inputButton.Position = pos;
			inputButton.Size = size;
			inputButton.Enable = setEnable;
		}
		return inputButton;
	}

	public void SetBtnEnable(PlayerInputType index, bool setEnable)
	{
		InputButtonInfo inputButton = GetInputButton(index);
		if (inputButton != null)
		{
			inputButton.Enable = setEnable;
		}
	}

	public bool InBtnArea(PlayerInputType index, Vector2 pos)
	{
		if (!CheckInBtnArea(index, pos))
		{
			return false;
		}
		if (index == PlayerInputType.MoveArea || index == PlayerInputType.RotationButton)
		{
			_DoInBtnArea(index);
			return true;
		}
		if (!m_InputButtonLayerList.Contains(index))
		{
			_DoInBtnArea(index);
			return true;
		}
		foreach (PlayerInputType inputButtonLayer in m_InputButtonLayerList)
		{
			if (inputButtonLayer == index)
			{
				_DoInBtnArea(index);
				return true;
			}
			if (CheckInBtnArea(inputButtonLayer, pos))
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckInBtnArea(PlayerInputType index, Vector2 pos)
	{
		InputButtonInfo inputButton = GetInputButton(index);
		if (inputButton != null && inputButton.Enable && !inputButton.bIsLock)
		{
			return inputButton.InButtonRange(pos);
		}
		return false;
	}

	private void _DoInBtnArea(PlayerInputType index)
	{
		InputButtonInfo inputButton = GetInputButton(index);
		if (existTouchUpBeforeTouch)
		{
			inputButton.bLastState = false;
		}
		inputButton.bState = true;
	}

	public void ExecuteInput(List<PlayerMobileInput> playerInputList, float deltaTime)
	{
		int num = ((s_MovementInput != null) ? s_MovementInput.FingerID : (-1));
		ResetAllInputButtonState();
		s_FireInput = null;
		s_MovementInput = null;
		s_MovementVector = Vector2.zero;
		HibernationOnLogic(deltaTime);
		for (int i = 0; i < playerInputList.Count; i++)
		{
			if (playerInputList.get_Item(i).isOverGo || CheckIgnore(playerInputList.get_Item(i)) || (_onlyPlayerInput != PlayerInputType.ButtonNum && !InBtnArea(_onlyPlayerInput, playerInputList.get_Item(i).CurrentPosition)))
			{
				continue;
			}
			Vector2 initialPosition = playerInputList.get_Item(i).InitialPosition;
			existTouchUpBeforeTouch = playerInputList.get_Item(i).ExistTouchUpBeforeTouch();
			bool flag = false;
			if (!LevelUtils.CheckInOperLockTime(MonoSingleton<UIViewManager>.Instance.GetWorld()))
			{
				return;
			}
			foreach (PlayerInputType key in m_InputButtonList.Keys)
			{
				switch (key)
				{
				case PlayerInputType.FireButton:
				case PlayerInputType.LeftFireButton:
				{
					bool num2 = GetButtonState(PlayerInputType.FireButton) || GetButtonState(PlayerInputType.LeftFireButton);
					InFireArea(playerInputList.get_Item(i));
					bool flag2 = GetButtonState(PlayerInputType.FireButton) || GetButtonState(PlayerInputType.LeftFireButton);
					if (!num2 & flag2)
					{
						flag = true;
					}
					break;
				}
				case PlayerInputType.AutoRunButton:
				case PlayerInputType.LAutoSprintButton:
				case PlayerInputType.RAutoSprintButton:
					InBtnArea(key, playerInputList.get_Item(i).CurrentPosition);
					break;
				case PlayerInputType.MoveArea:
					InBtnArea(key, initialPosition);
					break;
				default:
				{
					bool buttonState = GetButtonState(key);
					InBtnArea(key, initialPosition);
					bool buttonState2 = GetButtonState(key);
					if (!buttonState & buttonState2)
					{
						flag = true;
					}
					break;
				}
				}
			}
			if ((GetButtonState(PlayerInputType.FireButton) || GetButtonState(PlayerInputType.LeftFireButton)) && s_FireInput == null)
			{
				s_FireInput = playerInputList.get_Item(i);
				if (!playerInputList.get_Item(i).IsFinalInTouch())
				{
					SimulateButtonUp(PlayerInputType.FireButton);
					SimulateButtonUp(PlayerInputType.LeftFireButton);
				}
			}
			if (!flag && InMovementArea(initialPosition) && (s_MovementInput == null || playerInputList.get_Item(i).FingerID == num))
			{
				s_MovementInput = playerInputList.get_Item(i);
			}
		}
		existTouchUpBeforeTouch = false;
		CalcMovementRoll();
		CalcButtonState(deltaTime);
		CalcMovementVector();
	}

	public bool CheckIgnore(PlayerMobileInput playerMobileInput)
	{
		if (playerMobileInput.InitTime < _ignoreTime)
		{
			return true;
		}
		return false;
	}

	public void UpdateRotation(List<PlayerMobileInput> playerInputList, float deltaTime)
	{
		s_LastRotationVector = s_RotationVector;
		s_RotationVector = Vector2.zero;
		S_RotationSpeed = Vector2.zero;
		s_RotationInput = null;
		s_RotationInputDistance = Vector2.zero;
		float num = 0f;
		for (int i = 0; i < playerInputList.Count; i++)
		{
			PlayerMobileInput playerMobileInput = playerInputList.get_Item(i);
			if (playerMobileInput.isOverGo || CheckIgnore(playerMobileInput))
			{
				continue;
			}
			Vector2 initialPosition = playerMobileInput.InitialPosition;
			if (!InBtnArea(PlayerInputType.RotationButton, initialPosition))
			{
				continue;
			}
			if (playerMobileInput.Phase == InputPhase.Began)
			{
				m_EffectiveFrameCount = 0;
			}
			if (playerMobileInput.LastUpdateFrameNum - playerMobileInput.InitFrameNum >= 0)
			{
				float sqrMagnitude = playerMobileInput.DeltaPosition.sqrMagnitude;
				if (sqrMagnitude >= num)
				{
					s_RotationInput = playerMobileInput;
					num = sqrMagnitude;
				}
			}
		}
		ProcessRotateInput(deltaTime);
	}

	protected void ProcessRotateInput(float deltaTime)
	{
		if (s_RotationInput != null)
		{
			HibernationOffLogic();
			ProcessRotation(deltaTime);
			s_LastRotationInputPhase = s_RotationInput.Phase;
		}
		else
		{
			m_ZeroRotateTimes++;
			s_LastRotateDelta = Vector2.zero;
		}
	}

	private void ProcessRotation(float deltaTime)
	{
		Vector2 deltaPosition = s_RotationInput.DeltaPosition;
		UpdateDpi();
		float num = 1f / dpi;
		deltaPosition *= num;
		if (s_LastRotateDelta.magnitude > 0.0001f)
		{
			s_RotationVector = (deltaPosition + s_LastRotateDelta) / 2f;
			CorrectInput();
		}
		else
		{
			s_RotationVector = deltaPosition;
		}
		m_EffectiveFrameCount++;
		Vector2 vector = s_RotationVector;
		S_RotationSpeed.x = Mathf.Abs(vector.x) / deltaTime;
		S_RotationSpeed.y = Mathf.Abs(vector.y) / deltaTime;
		s_RotationInputDistance = s_RotationInput.CurrentPosition * num - s_RotationInput.InitialPosition * num;
		s_RotationVector.Normalize();
		s_LastRotateDelta = deltaPosition;
	}

	private void CorrectInput()
	{
		if (s_LastRotationInputPhase != InputPhase.Stationary && s_RotationInput.Phase == InputPhase.Stationary)
		{
			s_RotationVector = s_LastRotateDelta * 0.5f;
		}
	}

	private void UpdateDpi()
	{
		if (math.abs(dpi - Screen.dpi) > 3f)
		{
			dpi = Screen.dpi;
			if (Screen.dpi == 0f)
			{
				dpi = defaultDpi;
			}
		}
	}

	public InputButtonInfo GetInputButton(PlayerInputType index)
	{
		if (!m_InputButtonList.TryGetValue(index, out var value))
		{
			return null;
		}
		return value;
	}

	public bool GetIsButtonDown(PlayerInputType index)
	{
		return GetInputButton(index)?.bIsDown ?? false;
	}

	public bool GetIsButtonUp(PlayerInputType index)
	{
		return GetInputButton(index)?.bIsUp ?? false;
	}

	protected bool InMovementArea(Vector2 pos)
	{
		return InBtnArea(PlayerInputType.MoveArea, pos);
	}

	public void ResetAllInputButtonState()
	{
		foreach (InputButtonInfo value in m_InputButtonList.Values)
		{
			value.bLastState = value.bState;
			value.bState = false;
			value.bIsDown = false;
			value.bIsUp = false;
		}
	}

	public void ResetAllInputButtonUpState()
	{
		foreach (KeyValuePair<PlayerInputType, InputButtonInfo> inputButton in m_InputButtonList)
		{
			inputButton.Value.bLastState = inputButton.Value.bState;
			inputButton.Value.bState = false;
			inputButton.Value.bIsDown = false;
			inputButton.Value.bIsUp = true;
		}
	}

	protected bool InFireArea(PlayerMobileInput input)
	{
		bool flag = InBtnArea(PlayerInputType.FireButton, input.InitialPosition);
		bool flag2 = InBtnArea(PlayerInputType.LeftFireButton, input.InitialPosition);
		return flag | flag2;
	}

	public bool GetButtonState(PlayerInputType index)
	{
		return GetInputButton(index)?.bState ?? false;
	}

	public void SetLockInputState(ELockInputState lockInputState)
	{
		_lockInputState = lockInputState;
	}

	public void SimulateButtonUp(PlayerInputType index)
	{
		InputButtonInfo inputButton = GetInputButton(index);
		if (inputButton != null)
		{
			inputButton.bLastState = true;
			inputButton.bState = false;
		}
	}

	public void CalcButtonState(float deltaTime)
	{
		foreach (PlayerInputType key in m_InputButtonList.Keys)
		{
			InputButtonInfo inputButtonInfo = m_InputButtonList.get_Item(key);
			inputButtonInfo.bIsDown = !inputButtonInfo.bLastState && inputButtonInfo.bState;
			inputButtonInfo.bIsUp = inputButtonInfo.bLastState && !inputButtonInfo.bState;
			if (inputButtonInfo.bIsDown)
			{
				Signals.Get<MobileInputDownSignal>().Dispatch((int)key);
			}
			if (inputButtonInfo.bIsUp)
			{
				Signals.Get<MobileInputUpSignal>().Dispatch((int)key);
			}
		}
	}

	protected void CalcMovementVector()
	{
		if (s_MovementInput != null)
		{
			s_MovementVector = s_MovementInput.CurrentPosition - s_MovementInput.InitialPosition;
			InputConfigS0 inputConfigSO = _inputServiceMobile.GetInputConfigSO();
			float moveInputDeadAreaRadius = inputConfigSO.MoveInputDeadAreaRadius;
			if (s_MovementVector.magnitude <= moveInputDeadAreaRadius)
			{
				s_MovementVector = Vector2.zero;
			}
			if (s_MovementVector.x >= 0f && Vector2.Dot(s_MovementVector.normalized, new Vector2(1f, 0f)) >= Mathf.Cos(inputConfigSO.MoveInputAngleThreshold * (MathF.PI / 180f)))
			{
				s_MovementVector = new Vector2(1f, 0f);
			}
			else if (s_MovementVector.x <= 0f && Vector2.Dot(s_MovementVector.normalized, new Vector2(-1f, 0f)) >= Mathf.Cos(inputConfigSO.MoveInputAngleThreshold * (MathF.PI / 180f)))
			{
				s_MovementVector = new Vector2(-1f, 0f);
			}
			else if (s_MovementVector.y >= 0f && Vector2.Dot(s_MovementVector.normalized, new Vector2(0f, 1f)) >= Mathf.Cos(inputConfigSO.MoveInputAngleThreshold * (MathF.PI / 180f)))
			{
				s_MovementVector = new Vector2(0f, 1f);
			}
			else if (s_MovementVector.y <= 0f && Vector2.Dot(s_MovementVector.normalized, new Vector2(0f, -1f)) >= Mathf.Cos(inputConfigSO.MoveInputAngleThreshold * (MathF.PI / 180f)))
			{
				s_MovementVector = new Vector2(0f, -1f);
			}
		}
	}

	protected void CalcMovementRoll()
	{
		if (s_MovementInput == null)
		{
			return;
		}
		float magnitude = (s_MovementInput.CurrentPosition - s_MovementInput.InitialPosition).magnitude;
		float num = 1f / Screen.dpi;
		magnitude *= num;
		InputConfigS0 inputConfigSO = _inputServiceMobile.GetInputConfigSO();
		if (inputConfigSO.IsOpenMoveAreaRoll)
		{
			InputButtonInfo inputButton = GetInputButton(PlayerInputType.SprintButton);
			if (magnitude >= inputConfigSO.RollDistance)
			{
				inputButton.bState = true;
			}
		}
	}

	public Vector2 GetMoveVector()
	{
		return s_MovementVector;
	}

	public Vector2 GetRotateVector()
	{
		return s_RotationVector;
	}

	public Vector2 GetRotateSpeed()
	{
		return S_RotationSpeed;
	}

	public Vector2 GetRotateInputDistance()
	{
		return s_RotationInputDistance;
	}
}
