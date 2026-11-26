using System;
using Azur.Gameplay.Core.Play;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using Lens.Gameplay.QTE;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.DormProcess;

public class DormProcessQteBtnView : QTEPresentationViewBase
{
	private sealed class ProgressHeadBinding
	{
		public Transform head;

		public LImage fillImage;
	}

	[SerializeField]
	private GameObject blueStateRoot;

	[SerializeField]
	private GameObject redStateRoot;

	[SerializeField]
	private LImage progressBarBlue;

	[SerializeField]
	private LImage progressBarRed;

	[SerializeField]
	private LButton buttonBlue;

	[SerializeField]
	private LButton buttonRed;

	[SerializeField]
	private LTextMeshProUGUI pcKeyText;

	[SerializeField]
	private LImage pcKeyIcon;

	[SerializeField]
	private GameObject completeClickEffect;

	[SerializeField]
	private GameObject pcGameObject;

	private Animator animator;

	private EInputKeyType m_ConfiguredKeyType;

	private string m_DisplayedActionName;

	[field: SerializeField]
	public bool isRed { get; private set; }

	public override void RegisterClick(UnityAction handler)
	{
		if (buttonBlue != null)
		{
			buttonBlue.onClick.AddListener(handler);
		}
		if (buttonRed != null && buttonRed != buttonBlue)
		{
			buttonRed.onClick.AddListener(handler);
		}
	}

	public override void UnregisterClick(UnityAction handler)
	{
		if (buttonBlue != null)
		{
			buttonBlue.onClick.RemoveListener(handler);
		}
		if (buttonRed != null && buttonRed != buttonBlue)
		{
			buttonRed.onClick.RemoveListener(handler);
		}
	}

	protected override void OnBeginSuccessPresentation()
	{
	}

	public override void Init(float initialProgressNormalized, string pcKeyDisplayStr, EInputKeyType keyType)
	{
		SetIsRed(isRed);
		if ((object)animator == null)
		{
			animator = GetComponent<Animator>();
		}
		if (blueStateRoot != null)
		{
			blueStateRoot.SetActive(value: true);
		}
		if (redStateRoot != null)
		{
			redStateRoot.SetActive(value: false);
		}
		if (pcKeyText != null && Application.isPlaying)
		{
			pcKeyText.text = pcKeyDisplayStr ?? string.Empty;
		}
		ClearShortcutFlags();
		m_ConfiguredKeyType = keyType;
		if (Application.isPlaying)
		{
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
		RefreshKeyDisplay();
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		if (!(this == null) && isActiveAndEnabled)
		{
			RefreshKeyDisplay();
		}
	}

	private void RefreshKeyDisplay()
	{
		if (!Application.isPlaying || pcGameObject == null)
		{
			return;
		}
		EInputKeyType key = ((m_ConfiguredKeyType != EInputKeyType.None) ? (InputManager.IsEnableGamePad ? EInputKeyType.ESubmit : m_ConfiguredKeyType) : EInputKeyType.None);
		if (!GuideConst.InputKey2ActionMap.TryGetValue(key, out var value))
		{
			pcGameObject.TrySetActive(isActive: false);
			return;
		}
		pcGameObject.TrySetActive(AppConfigManager.IsPcPlatformForUI || InputManager.IsEnableGamePad);
		if (pcKeyText != null)
		{
			pcKeyText.SetActive(_active: false);
		}
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)pcGameObject, value, 5, pcGameObject.transform as RectTransform, Vector3.zero, 1f, m_DisplayedActionName, LuaCallMode.Self);
		m_DisplayedActionName = value;
	}

	public void SetIsRed(bool value)
	{
		if (isRed != value)
		{
			isRed = value;
			if (blueStateRoot != null)
			{
				blueStateRoot.SetActive(!isRed);
			}
			if (redStateRoot != null)
			{
				redStateRoot.SetActive(isRed);
			}
		}
	}

	public override void SetKeyDisplayText(string text)
	{
		if (Application.isPlaying && pcKeyText != null)
		{
			pcKeyText.text = text ?? string.Empty;
		}
	}

	public override void Tick(float timeRemainingNormalized, float inputProgressNormalized)
	{
		PlayCircleAnim(inputProgressNormalized);
	}

	protected override void OnPresentationCleanup()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		m_ConfiguredKeyType = EInputKeyType.None;
		ClearShortcutFlags();
		SetProgressFillVisible(visible: true);
		if (blueStateRoot != null)
		{
			blueStateRoot.SetActive(value: true);
		}
		if (redStateRoot != null)
		{
			redStateRoot.SetActive(value: false);
		}
	}

	private void ClearShortcutFlags()
	{
		m_DisplayedActionName = null;
		if (Application.isPlaying && !(pcGameObject == null))
		{
			LuaTable shortCutManager = LuaShitManager.ShortCutManager;
			if (shortCutManager != null)
			{
				shortCutManager.DoAction("clearShortKeyFlag", (object)pcGameObject, LuaCallMode.Self);
			}
		}
	}

	private void OnDestroy()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		ClearShortcutFlags();
	}

	private void PlayCircleAnim(float progress)
	{
		animator.Play("anim_homedormqteclick_progress", 0, progress);
		animator.Update(0f);
	}

	public void PlaySuccessAnimThen(Action callback)
	{
		animator.Play("anim_homedormqteclick_success", 0, 0f);
		animator.Update(0f);
		TimerMgr.instance.Once((float _) =>
		{
			callback?.Invoke();
		}, animator.GetCurrentAnimatorStateInfo(0).length);
	}

	public void PlayFailAnimThen(Action callback)
	{
		animator.Play("anim_homedormqteclick_failed", 0, 0f);
		animator.Update(0f);
		TimerMgr.instance.Once((float _) =>
		{
			callback?.Invoke();
		}, animator.GetCurrentAnimatorStateInfo(0).length);
	}

	public bool IsPlayingSingleResultAnim()
	{
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("anim_homedormqteclick_success"))
		{
			return true;
		}
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("anim_homedormqteclick_failed"))
		{
			return true;
		}
		return false;
	}
}
