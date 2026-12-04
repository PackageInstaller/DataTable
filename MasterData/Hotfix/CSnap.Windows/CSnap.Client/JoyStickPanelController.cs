using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class JoyStickPanelController : InputBattleBasePanelController
{
	[Header("策划配置 - Roller移动半径")]
	public float m_RollerRadius = 200f;

	[Header("AutoRun 出现的预设距离")]
	public float m_AutoRunRadius = 120f;

	[Header("自动冲刺 出现的预设距离")]
	public float m_AuroSprintRadius = 50f;

	[Header("策划配置 - ArrowMove移动半径")]
	public float m_ArrowMoveRadius = 50f;

	[SerializeField]
	private Image img_LAutoSprintBG;

	[SerializeField]
	private Image img_LAutoSprint;

	[SerializeField]
	private Image img_RAutoSprintBG;

	[SerializeField]
	private Image img_RAutoSprint;

	[SerializeField]
	private RectTransform m_autoRunRectTrans;

	private Vector3 m_deltaPos = Vector2.zero;

	private InputService_Mobile inputServiceMobile;

	private MobileGameHandle _mobileGameHandle;

	private bool m_bEnterAutoRun;

	private bool m_bAutoRunActive;

	private SpecialMoveComponent m_specialMoveComponent;

	private bool m_bTouchInit;

	private int m_fingerID;

	private HudState _hudState = HudState.Count | HudState.GameResultHideUI | HudState.TimelineHideUI;

	private MonoJoyStickPanelController monoData;

	protected override EPropertyEnum Property => EPropertyEnum.None;

	private bool bAutoRunActive
	{
		get
		{
			if (m_specialMoveComponent != null)
			{
				return m_specialMoveComponent.IsAutoRunning;
			}
			return m_bAutoRunActive;
		}
	}

	protected override void OnBattleDelayOpen()
	{
		base.OnBattleDelayOpen();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world != null)
			{
				inputServiceMobile = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IInputService>(EServiceType.Input) as InputService_Mobile;
				world.GetService<IMessageSystem>("MessageService")?.AddListenerCB<uint, uint>(5001u, ChangeCharacterNotify);
			}
			if (inputServiceMobile != null)
			{
				_mobileGameHandle = inputServiceMobile.GetMobileGameHandle();
			}
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				m_specialMoveComponent = entity.GetComponent<SpecialMoveComponent, Game>();
			}
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		SetUpAutoRunArea(setEnable: false);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()?.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<uint, uint>(5001u, ChangeCharacterNotify);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		m_fingerID = 0;
	}

	protected override void OnBattleUpdate()
	{
		base.OnBattleUpdate();
		if (inputServiceMobile == null && CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld() != null)
		{
			inputServiceMobile = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IInputService>(EServiceType.Input) as InputService_Mobile;
		}
		if (!LevelUtils.CheckInOperLockTime(CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld()))
		{
			ResetJoyStick();
			ResetPos();
			SetUpAutoRunArea(setEnable: false);
		}
		UpdateJoyStickView();
	}

	private void UpdateJoyStickView()
	{
		if (_mobileGameHandle == null)
		{
			return;
		}
		PlayerMobileInput s_MovementInput = _mobileGameHandle.s_MovementInput;
		if (s_MovementInput != null)
		{
			if (!m_bTouchInit || m_fingerID != s_MovementInput.FingerID)
			{
				m_bTouchInit = true;
				ResetJoyStick();
				ResetPos();
				SetUpAutoRunArea(setEnable: false);
				SetPosition(s_MovementInput.InitialPosition);
			}
			m_fingerID = s_MovementInput.FingerID;
			UpdateRollerPosition(s_MovementInput.DeltaPosition, s_MovementInput.CurrentPosition, s_MovementInput);
			UpdateAutoRun(s_MovementInput);
		}
		else if (m_bTouchInit)
		{
			m_bTouchInit = false;
			inputServiceMobile.InitBtn(PlayerInputType.AutoRunButton, GetAutoRunPos(), GetAutoRunSize(), setEnable: false);
			if (!bAutoRunActive)
			{
				SetUpAutoRunArea(setEnable: false);
				ResetJoyStick();
				ResetPos();
			}
			else
			{
				UpdateAutoRun(null);
			}
		}
	}

	private void ResetJoyStick()
	{
		m_deltaPos = Vector3.zero;
	}

	public void UpdateRollerPosition(Vector3 deltaPos, Vector2 currentPosition, PlayerMobileInput playerMobileInput)
	{
		deltaPos /= CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetScaleFactor();
		m_deltaPos += deltaPos;
		float magnitude = m_deltaPos.magnitude;
		Vector3 normalized = m_deltaPos.normalized;
		monoData.imgRoller.gameObject.SetActive(value: true);
		if (magnitude > m_RollerRadius)
		{
			monoData.imgRoller.rectTransform.localPosition = normalized * m_RollerRadius;
		}
		else
		{
			monoData.imgRoller.rectTransform.localPosition = m_deltaPos;
		}
		Vector2 normalized2 = (playerMobileInput.CurrentPosition - playerMobileInput.InitialPosition).normalized;
		float num = Mathf.Atan2(normalized2.y, normalized2.x) * 57.29578f;
		num -= 90f;
		monoData.Range.gameObject.SetActive(value: true);
		monoData.Range.localRotation = Quaternion.Euler(0f, 0f, num);
	}

	public void SetPosition(Vector3 pos)
	{
		monoData.Panel.gameObject.SetActive(value: true);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(monoData.transform as RectTransform, pos, CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
		monoData.Panel.localPosition = localPoint;
	}

	public void ResetPos()
	{
		if (monoData.Panel.localPosition != Vector3.zero)
		{
			monoData.Panel.localPosition = Vector3.zero;
		}
		monoData.Panel.gameObject.SetActive(value: false);
	}

	public void UpdateAutoRun(PlayerMobileInput playerMobileInput)
	{
		bool flag = InGameInputManager.GetInputData().AutoRunEnable && monoData.Panel.gameObject.activeSelf && monoData.imgRoller.rectTransform.localPosition.y > m_AutoRunRadius;
		if (flag)
		{
			if (!m_bEnterAutoRun)
			{
				SetUpAutoRunArea(setEnable: true);
			}
			if (inputServiceMobile.GetInput(EInputParam.kAutoRunButtonPressInput) && !m_bEnterAutoRun)
			{
				m_bEnterAutoRun = true;
				monoData.toggleAutoRunArea.toggle.isOn = true;
			}
			if (inputServiceMobile.GetInput(EInputParam.kAutoRunButtonUpInput))
			{
				if (m_bEnterAutoRun && playerMobileInput == null)
				{
					m_bAutoRunActive = true;
					monoData.imgRoller.rectTransform.localPosition = Vector3.zero;
				}
				else
				{
					monoData.toggleAutoRunArea.toggle.isOn = false;
				}
				m_bEnterAutoRun = false;
			}
		}
		else
		{
			if (!bAutoRunActive)
			{
				SetUpAutoRunArea(setEnable: false);
			}
			monoData.toggleAutoRunArea.toggle.isOn = false;
		}
		if (bAutoRunActive && playerMobileInput == null)
		{
			monoData.Panel.transform.localPosition = Vector3.zero;
			monoData.transArrow.gameObject.SetActive(value: false);
			monoData.toggleAutoRunArea.gameObject.SetActive(value: false);
			monoData.transStopAutoRun.gameObject.SetActive(value: true);
			monoData.imgRoller.gameObject.SetActive(value: false);
			monoData.Arrow.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.transArrow.gameObject.SetActive(flag);
			monoData.transStopAutoRun.gameObject.SetActive(value: false);
		}
	}

	private void SetUpAutoRunArea(bool setEnable)
	{
		if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld() != null && inputServiceMobile != null)
		{
			if (!setEnable)
			{
				m_bEnterAutoRun = (m_bAutoRunActive = false);
				monoData.toggleAutoRunArea.toggle.isOn = false;
			}
			monoData.toggleAutoRunArea.gameObject.SetActive(setEnable);
			inputServiceMobile.InitBtn(PlayerInputType.AutoRunButton, GetAutoRunPos(), GetAutoRunSize(), setEnable);
		}
	}

	public Vector2 GetAutoRunSize()
	{
		if (m_autoRunRectTrans != null)
		{
			return GetScreenSize(m_autoRunRectTrans);
		}
		return Vector2.zero;
	}

	public Vector2 GetAutoRunPos()
	{
		if (m_autoRunRectTrans != null)
		{
			return GetScreenPos(m_autoRunRectTrans);
		}
		return Vector2.zero;
	}

	private new void ChangeCharacterNotify(uint oldEntityID, uint newEntityID)
	{
		Entity entity = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(newEntityID);
		if (entity != null)
		{
			m_specialMoveComponent = entity.GetComponent<SpecialMoveComponent, Game>();
		}
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			ResetJoyStick();
			ResetPos();
			SetUpAutoRunArea(setEnable: false);
			Hide();
		}
		else
		{
			Show();
		}
	}

	protected override void AddMonoData()
	{
		base.AddMonoData();
		if (monoData == null)
		{
			monoData = GetComponent<MonoJoyStickPanelController>();
		}
	}
}
