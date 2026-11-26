using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRealTimeCatchControlMobile : UIModule
{
	protected const string ON_CLICK_JUMP = "onClick_jump";

	protected const string PET_CATCH = "petCatch";

	protected LButtonBinderWrap<UnityAction> m_onClickJump;

	protected UIBindingBinderWrap<CellCapturePet> m_petCatch;

	protected const string TRANS_COUNTER = "transCounter";

	protected const string TRANS_DODGE = "transDodge";

	protected const string BTN_PET_CATCH = "btnPetCatch";

	protected const string BTN_JUMP = "btnJump";

	protected RectTransform m_transCounter;

	protected RectTransform m_transDodge;

	protected LButton m_btnPetCatch;

	protected LButton m_btnJump;

	private const int CountermeasuresSkillSystemId = 3002;

	private LButtonBinderWrap<UnityAction> m_catchDown;

	private LButtonBinderWrap<UnityAction> m_catchUp;

	private const string MobileDragGuideCompletedKey = "{0}_RealTimePetCatchMobileDragGuideCompleted";

	private const float MobileDragGuideHoldDuration = 2f;

	private const float MobileDragGuideDistance = 20f;

	private Animator m_animator;

	private RectTransform m_buttonTrans;

	private RectTransform m_thumbTrans;

	private RectTransform m_transJump;

	private RectTransform m_transPetCatch;

	private GameObject m_guideTextGo;

	private int m_activeFingerId = -1;

	private int m_dragGuideTimerId;

	private bool m_isCatchPressing;

	private bool m_dragGuideCompleted;

	private bool m_systemUnlockEventRegistered;

	private SystemUnlockStore m_systemUnlockStore;

	private bool m_hasDragStartPosition;

	private Vector2 m_dragStartScreenPosition;

	private float m_pressStartTime;

	private float m_maxDragDistance;

	private SkillCdTimer cdTimer = new SkillCdTimer();

	public override void BindComponent()
	{
		base.BindComponent();
		m_transCounter = bind.GetComponent<RectTransform>("transCounter");
		m_transDodge = bind.GetComponent<RectTransform>("transDodge");
		m_btnPetCatch = bind.GetComponent<LButton>("btnPetCatch");
		m_btnJump = bind.GetComponent<LButton>("btnJump");
		m_onClickJump = new LButtonBinderWrap<UnityAction>("onClick_jump", bind);
		m_petCatch = new UIBindingBinderWrap<CellCapturePet>("petCatch", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_petCatch.Dispose();
	}

	public override void Created()
	{
		m_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		m_onClickJump.Add = onClick_jump;
		AddModule<ModuleBattleCountermeasuresSkillBtnMobile, GameObject>(this, m_transCounter.gameObject);
		AddModule<ModuleBattleDodgeSkillBtnMobile, GameObject>(this, m_transDodge.gameObject);
		m_petCatch.Value.SetPcShow(pcCanShow: false);
		m_catchDown = new LButtonBinderWrap<UnityAction>("catchDown", bind);
		m_catchUp = new LButtonBinderWrap<UnityAction>("catchUp", bind);
		m_catchDown.Add = OnDown_PetCatchMobile;
		m_catchUp.Add = OnUp_PetCatchMobile;
		m_animator = gameObject.GetComponent<Animator>();
		m_buttonTrans = bind.GetComponent<RectTransform>("PetCatchAim");
		m_thumbTrans = bind.GetComponent<RectTransform>("Handle");
		m_guideTextGo = bind.GetComponent<RectTransform>("guideText")?.gameObject;
		m_transJump = bind.GetComponent<RectTransform>("transJump");
		m_transPetCatch = bind.GetComponent<RectTransform>("PetCatchAim");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterSystemUnlockEvent();
		RefreshCountermeasuresSkillSystem();
		BindTimer();
		cdTimer.StartTimer();
		m_petCatch.Value.RefreshCapPet();
		LoadDragGuideState();
		ScreenTouch.OnUI_DragStart += OnBtnDragStart;
		ScreenTouch.OnUI_Drag += OnBtnDrag;
		ScreenTouch.OnUI_DragEnd += OnBtnDragEnd;
		m_animator?.SetBool("Show", value: true);
		if (m_buttonTrans != null)
		{
			VirtualCameraInputProvider.RegisterCameraRotateArea(m_buttonTrans);
		}
		if (m_transPetCatch != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainKiboCatchShoot", 8, m_transPetCatch, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
		}
		if (m_transJump != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainJump", 5, m_transJump, new Vector3(-15f, -65f, 0f), 1f, LuaCallMode.Self);
		}
		m_btnJump?.BindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		InputManager.AddKeyListener(EInputKeyType.EMainKiboCatchShoot, OnMainKiboCatchShoot);
	}

	public override void OnClose()
	{
		UnregisterSystemUnlockEvent();
		ScreenTouch.OnUI_DragStart -= OnBtnDragStart;
		ScreenTouch.OnUI_Drag -= OnBtnDrag;
		ScreenTouch.OnUI_DragEnd -= OnBtnDragEnd;
		ResetDragGuideGesture();
		m_activeFingerId = -1;
		if (m_thumbTrans != null)
		{
			m_thumbTrans.anchoredPosition = Vector2.zero;
		}
		m_animator?.SetBool("Show", value: false);
		if (m_buttonTrans != null)
		{
			VirtualCameraInputProvider.UnregisterCameraRotateArea(m_buttonTrans);
		}
		base.OnClose();
		cdTimer.StopTimer();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_btnJump?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		InputManager.RemoveKeyListener(EInputKeyType.EMainKiboCatchShoot, OnMainKiboCatchShoot);
	}

	private void RegisterSystemUnlockEvent()
	{
		if (!m_systemUnlockEventRegistered && EventAdapter<ESystemUnlockEvent>.instance != null)
		{
			EventAdapter<ESystemUnlockEvent>.instance.RegisterEvent(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
			m_systemUnlockEventRegistered = true;
		}
	}

	private void UnregisterSystemUnlockEvent()
	{
		if (m_systemUnlockEventRegistered)
		{
			EventAdapter<ESystemUnlockEvent>.instance?.UnregisterEvent(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockUpdate);
			m_systemUnlockEventRegistered = false;
		}
	}

	private void OnSystemUnlockUpdate(ESystemUnlockEvent id, VarList args)
	{
		if (args != null && args.GetInt(0) == 3002)
		{
			RefreshCountermeasuresSkillSystem();
		}
	}

	private void RefreshCountermeasuresSkillSystem()
	{
		if (!(m_transCounter == null))
		{
			if (m_systemUnlockStore == null)
			{
				m_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
			}
			if (m_systemUnlockStore != null && AzurWorld.IntegrateMgr?.SystemUnlockModule != null)
			{
				bool systemIsOpen = m_systemUnlockStore.GetSystemIsOpen(3002);
				AzurWorld.IntegrateMgr.SystemUnlockModule.TryShowOrHide(3002, m_transCounter, systemIsOpen);
			}
		}
	}

	private void onClick_jump()
	{
		LuaShitManager.PlayerManager.DoAction("fireJump");
	}

	private void OnDown_PetCatchMobile()
	{
		StartDragGuideGesture();
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: true);
		m_animator?.SetBool("Drag", value: true);
	}

	private void OnUp_PetCatchMobile()
	{
		TryCompleteDragGuide();
		ResetDragGuideGesture();
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.SetFireButtonHeld(held: false);
		m_animator?.SetBool("Drag", value: false);
		if (m_thumbTrans != null)
		{
			m_thumbTrans.anchoredPosition = Vector2.zero;
		}
		m_activeFingerId = -1;
	}

	private void OnPetCatchClick()
	{
		AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance()?.Shoot();
	}

	private void OnMainKiboCatchShoot(bool isPress)
	{
		if (!isPress || !(m_btnPetCatch != null) || !InputManager.IsEnableGamePad)
		{
			return;
		}
		m_btnPetCatch.SimulateClick();
		if (m_animator != null)
		{
			m_animator?.SetBool("Drag", value: true);
			TimerMgr.instance.Once((float _) =>
			{
				m_animator?.SetBool("Drag", value: false);
			}, 0.1f);
		}
	}

	private void BindTimer()
	{
		foreach (UIEntity value in modules.Values)
		{
			if (value is ISkillCdTimerListener skillCdTimerListener)
			{
				skillCdTimerListener.BindTimer(cdTimer);
			}
		}
	}

	private void OnBtnDragStart(Gesture gesture)
	{
		if (m_activeFingerId == -1 && !(m_buttonTrans == null) && !(gesture.go == null) && (gesture.go == m_buttonTrans.gameObject || gesture.go.transform.IsChildOf(m_buttonTrans)))
		{
			m_activeFingerId = gesture.fingerId;
			m_dragStartScreenPosition = gesture.startPosition;
			m_hasDragStartPosition = true;
			UpdateDragGuideDistance(gesture.position);
			m_animator?.SetBool("Drag", value: true);
			UpdateThumbPosition(gesture);
		}
	}

	private void OnBtnDrag(Gesture gesture)
	{
		if (m_activeFingerId != -1 && gesture.fingerId == m_activeFingerId)
		{
			UpdateDragGuideDistance(gesture.position);
			TryCompleteDragGuide();
			UpdateThumbPosition(gesture);
		}
	}

	private void OnBtnDragEnd(Gesture gesture)
	{
		if (m_activeFingerId != -1 && gesture.fingerId == m_activeFingerId)
		{
			m_animator?.SetBool("Drag", value: false);
			if (m_thumbTrans != null)
			{
				m_thumbTrans.anchoredPosition = Vector2.zero;
			}
			m_activeFingerId = -1;
		}
	}

	private void LoadDragGuideState()
	{
		m_dragGuideCompleted = PlayerPrefsUtility.GetInt(GetDragGuidePrefsKey(), 0, forceNoEncrypt: true) != 0;
		if (m_guideTextGo != null)
		{
			if (InputManager.IsEnableGamePad)
			{
				m_guideTextGo.SetActive(value: false);
			}
			else
			{
				m_guideTextGo.SetActive(!m_dragGuideCompleted);
			}
		}
	}

	private string GetDragGuidePrefsKey()
	{
		long num = AzurWorld.playerMgr?.myPlayerId ?? 0;
		return $"{num}_RealTimePetCatchMobileDragGuideCompleted";
	}

	private void StartDragGuideGesture()
	{
		ResetDragGuideGesture();
		if (!m_dragGuideCompleted)
		{
			m_isCatchPressing = true;
			m_pressStartTime = Time.unscaledTime;
			m_dragGuideTimerId = TimerMgr.instance.Once((float _) =>
			{
				m_dragGuideTimerId = 0;
				TryCompleteDragGuide();
			}, 2f);
		}
	}

	private void UpdateDragGuideDistance(Vector2 screenPosition)
	{
		if (!m_dragGuideCompleted && m_isCatchPressing && m_hasDragStartPosition)
		{
			m_maxDragDistance = Mathf.Max(m_maxDragDistance, Vector2.Distance(m_dragStartScreenPosition, screenPosition));
		}
	}

	private void TryCompleteDragGuide()
	{
		if (!m_dragGuideCompleted && m_isCatchPressing && !(Time.unscaledTime - m_pressStartTime < 2f) && !(m_maxDragDistance < 20f))
		{
			m_dragGuideCompleted = true;
			PlayerPrefsUtility.SetInt(GetDragGuidePrefsKey(), 1, forceNoEncrypt: true);
			PlayerPrefsUtility.Save();
			if (m_guideTextGo != null)
			{
				m_guideTextGo.SetActive(value: false);
			}
			StopDragGuideTimer();
		}
	}

	private void ResetDragGuideGesture()
	{
		StopDragGuideTimer();
		m_isCatchPressing = false;
		m_hasDragStartPosition = false;
		m_pressStartTime = 0f;
		m_maxDragDistance = 0f;
	}

	private void StopDragGuideTimer()
	{
		if (m_dragGuideTimerId != 0)
		{
			TimerMgr.instance.Stop(m_dragGuideTimerId);
			m_dragGuideTimerId = 0;
		}
	}

	private void UpdateThumbPosition(Gesture gesture)
	{
		if (!(m_buttonTrans == null) && !(m_thumbTrans == null) && RectTransformUtility.ScreenPointToLocalPointInRectangle(m_buttonTrans, gesture.position, CameraManager.uiCamera, out var localPoint))
		{
			float maxLength = m_buttonTrans.rect.width * 0.5f;
			Vector2 anchoredPosition = Vector2.ClampMagnitude(localPoint, maxLength);
			m_thumbTrans.anchoredPosition = anchoredPosition;
		}
	}
}
