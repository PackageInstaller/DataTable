using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI.ShatteredPlatform;

[CSPage("pageMidiShoot")]
public class PageShatteredPlatform : Page, IEscSystem, IUISystem, IUpdateSystem
{
	private enum CrosshairState
	{
		Centering,
		Tracking
	}

	protected const string ACTIVE_ATTACK = "active_attack";

	protected const string ON_CLICK_ATTACK = "onClick_attack";

	protected const string ON_CLICK_EXIT = "onClick_Exit";

	protected GameObjectBinderWrapBool m_activeAttack;

	protected LButtonBinderWrap<UnityAction> m_onClickAttack;

	protected LButtonBinderWrap<UnityAction> m_onClickExit;

	protected const string VX_ANIM_MIDROOT = "vx_anim_midroot";

	protected const string POS_TARGET = "pos_target";

	protected Animator m_vxAnimMidroot;

	protected RectTransform m_posTarget;

	private static readonly int Active = Animator.StringToHash("active");

	private readonly float m_SmoothTime = 0.15f;

	private bool m_UIInit;

	private CrosshairState m_CurrentState;

	private Vector2 m_CurrentVelocity;

	private Transform m_CurrentTarget;

	private int m_CurrentTargetIndex;

	private PageShatteredPlatformOptions m_PageArgs;

	internal override bool bShowMouse => false;

	public override void BindComponent()
	{
		base.BindComponent();
		m_vxAnimMidroot = bind.GetComponent<Animator>("vx_anim_midroot");
		m_posTarget = bind.GetComponent<RectTransform>("pos_target");
		m_activeAttack = new GameObjectBinderWrapBool("active_attack", bind);
		m_onClickAttack = new LButtonBinderWrap<UnityAction>("onClick_attack", bind);
		m_onClickExit = new LButtonBinderWrap<UnityAction>("onClick_Exit", bind);
	}

	public override void OnPreOpen()
	{
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForUI)
		{
			AddInputListeners();
		}
		m_UIInit = false;
		UIManager.GetPage(name).overrideInputMap = EInputMapType.PageMidiShoot;
	}

	public override void Created()
	{
		PageShatteredPlatformOptions pageArgs = (PageShatteredPlatformOptions)options;
		m_PageArgs = pageArgs;
		m_PageArgs.onTargetChange = OnTargetChange;
		OnTargetChange(0);
		BindBtnActions();
		InputManager.SetCameraFollowMouse(isFollow: true);
	}

	public override void OnShow()
	{
		m_posTarget.anchoredPosition = SetAimPointPos(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f));
		m_UIInit = true;
		base.OnShow();
	}

	public void OnEsc()
	{
		m_PageArgs.onQuit?.Invoke();
	}

	public override void OnClose()
	{
		RemoveInputListeners();
		overrideInputMap = EInputMapType.MainInputMap;
		m_PageArgs = null;
		m_UIInit = false;
		base.OnClose();
	}

	private void AddInputListeners()
	{
		InputManager.AddKeyListener(EInputKeyType.EMidiShootLast, OnSelectLastTarget);
		InputManager.AddKeyListener(EInputKeyType.EMidiShootNext, OnSelectNextTarget);
		InputManager.AddKeyListener(EInputKeyType.EMidiShootAttack, OnShoot);
	}

	private void RemoveInputListeners()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EMidiShootLast, OnSelectLastTarget);
		InputManager.RemoveKeyListener(EInputKeyType.EMidiShootNext, OnSelectNextTarget);
		InputManager.RemoveKeyListener(EInputKeyType.EMidiShootAttack, OnShoot);
	}

	private void OnShoot(bool isPress)
	{
		if (isPress)
		{
			OnAttackClick();
		}
	}

	private void OnSelectNextTarget(bool isPress)
	{
		if (m_PageArgs == null || !isPress)
		{
			return;
		}
		int count = m_PageArgs.shootTargets.Count;
		int num = ((m_CurrentTargetIndex >= 0) ? m_CurrentTargetIndex : 0);
		for (int i = 1; i <= count; i++)
		{
			int num2 = (num + i) % count;
			if (IsTargetSelectable(num2))
			{
				m_PageArgs.onShortcutTargetChange?.Invoke(num2);
				break;
			}
		}
	}

	private void OnSelectLastTarget(bool isPress)
	{
		if (m_PageArgs == null || !isPress)
		{
			return;
		}
		int count = m_PageArgs.shootTargets.Count;
		int num = ((m_CurrentTargetIndex >= 0) ? m_CurrentTargetIndex : 0);
		for (int i = 1; i <= count; i++)
		{
			int num2 = (num - i + count) % count;
			if (IsTargetSelectable(num2))
			{
				m_PageArgs.onShortcutTargetChange?.Invoke(num2);
				break;
			}
		}
	}

	private bool IsTargetSelectable(int targetIndex)
	{
		return m_PageArgs.targetSelectable.IsTargetSelectable(targetIndex);
	}

	private void BindBtnActions()
	{
		m_onClickAttack.Add = OnAttackClick;
		m_onClickExit.Add = OnEsc;
	}

	private void OnAttackClick()
	{
		if (m_CurrentTargetIndex >= 0)
		{
			m_PageArgs?.onAttackClick?.Invoke();
		}
	}

	private void OnTargetChange(int targetIndex)
	{
		if (m_PageArgs != null)
		{
			if (targetIndex >= 0 && targetIndex < m_PageArgs.shootTargets.Count)
			{
				m_CurrentTargetIndex = targetIndex;
				m_CurrentTarget = m_PageArgs.shootTargets.get_Item(targetIndex);
				m_CurrentState = CrosshairState.Tracking;
				m_vxAnimMidroot.SetBool(Active, value: true);
			}
			else
			{
				m_CurrentTarget = null;
				m_CurrentTargetIndex = -1;
				m_CurrentState = CrosshairState.Centering;
				m_vxAnimMidroot.SetBool(Active, value: false);
			}
			bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
			m_activeAttack.Value = !isPcPlatformForUI && m_CurrentState == CrosshairState.Tracking;
		}
	}

	public void OnUpdate(float time)
	{
		if (m_PageArgs == null || !m_UIInit)
		{
			return;
		}
		Vector2 vector = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		Vector2 aimPointPos = vector;
		if (m_CurrentState == CrosshairState.Tracking && (bool)m_CurrentTarget)
		{
			Vector3 position = m_CurrentTarget.position;
			Vector3 vector2 = CameraManager.mainCamera.WorldToScreenPoint(position);
			aimPointPos = ((vector2.z > 0f) ? ((Vector2)vector2) : vector);
			Vector2 target = SetAimPointPos(aimPointPos);
			Vector2 anchoredPosition = m_posTarget.anchoredPosition;
			m_posTarget.anchoredPosition = Vector2.SmoothDamp(anchoredPosition, target, ref m_CurrentVelocity, m_SmoothTime);
		}
		else
		{
			if (m_CurrentState == CrosshairState.Tracking && !m_CurrentTarget)
			{
				m_CurrentState = CrosshairState.Centering;
			}
			m_posTarget.anchoredPosition = SetAimPointPos(aimPointPos);
		}
	}

	private Vector2 SetAimPointPos(Vector2 vector2)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(m_posTarget.parent as RectTransform, vector2, CameraManager.uiCamera, out var localPoint);
		return localPoint;
	}
}
