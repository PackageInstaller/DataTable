using Azur.Gameplay.WorldPlayable;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pagePlayablePause")]
public class PagePlayablePause : Page, IEscSystem, IUISystem
{
	private const string BTN_RESUME = "btn_Resume";

	private LButtonBinderWrap<UnityAction> m_btnResume;

	private const EInputKeyType RESUME_KEY = EInputKeyType.ETriggerPlayableInteraction;

	private const string RESUME_SHORT_KEY_ACTION = "PageBag_UseItem";

	private const string SHORT_KEY_PARENT_PATH = "root/content";

	private const int SHORT_KEY_ANCHOR_MIDDLE = 5;

	private bool m_isPaused;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnResume = new LButtonBinderWrap<UnityAction>("btn_Resume", bind);
	}

	public override void Created()
	{
		m_btnResume.Add = OnClickResume;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		PauseWorld();
		InputManager.AddKeyListener(EInputKeyType.ETriggerPlayableInteraction, OnResumeKeyPressed);
		AddResumeShortKey();
	}

	public override void OnClose()
	{
		base.OnClose();
		InputManager.RemoveKeyListener(EInputKeyType.ETriggerPlayableInteraction, OnResumeKeyPressed);
		ClearResumeShortKey();
		ResumeWorld();
		AzurWorld.PlayableUnitMgr.DispatchEvent(EPlayableEvent.OnPlayablePauseResume);
	}

	private void OnClickResume()
	{
		UIManager.Close("pagePlayablePause");
	}

	private void OnResumeKeyPressed(bool isPress)
	{
		if (isPress && Keyboard.current != null && Keyboard.current.fKey.isPressed)
		{
			OnClickResume();
		}
	}

	public void OnEsc()
	{
	}

	private void AddResumeShortKey()
	{
		RectTransform rectTransform = gameObject.transform.Find("root/content") as RectTransform;
		if (!(rectTransform == null))
		{
			LuaTable shortCutManager = LuaShitManager.ShortCutManager;
			if (shortCutManager != null)
			{
				shortCutManager.DoAction("addShortKeyFlag", (object)this, "PageBag_UseItem", 5, rectTransform, Vector3.zero, 1f, LuaCallMode.Self);
			}
		}
	}

	private void ClearResumeShortKey()
	{
		LuaTable shortCutManager = LuaShitManager.ShortCutManager;
		if (shortCutManager != null)
		{
			shortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		}
	}

	private void PauseWorld()
	{
		if (!m_isPaused && AzurWorld.Instance != null)
		{
			AzurWorld.Instance.PauseWorld();
			m_isPaused = true;
		}
	}

	private void ResumeWorld()
	{
		if (m_isPaused && AzurWorld.Instance != null)
		{
			AzurWorld.Instance.ResumeWorld();
			m_isPaused = false;
		}
	}
}
