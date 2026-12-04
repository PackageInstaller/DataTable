using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIGirlMemoryLock : MonoBehaviour
{
	public GameObject lockPanel;

	public GameObject unlockingPanel;

	public float duration;

	public ExButton unlockButton;

	public ExText unlockTxt;

	public DynamicRedDotComponent redDot;

	private Renderer[] renderers;

	private CanvasGroup _canvasGroup;

	private bool _hasExplicitState;

	private Action _onUnlock;

	private void Awake()
	{
		if (unlockButton != null)
		{
			unlockButton.onClick.AddListener(OnBtnClicked);
		}
		if (!_hasExplicitState)
		{
			SetUnlockedState(unlocked: false);
		}
	}

	private void OnBtnClicked()
	{
		_onUnlock?.Invoke();
	}

	public void SetSortingOrder(string layerName, int sortingOrder)
	{
		if (renderers == null)
		{
			renderers = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
		}
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if (renderer != null)
			{
				renderer.sortingLayerName = layerName;
				renderer.sortingOrder = sortingOrder;
			}
		}
	}

	public void RegisterUnlock(Action onUnlock)
	{
		_onUnlock = onUnlock;
	}

	public void SetUnlockedState(bool unlocked)
	{
		_hasExplicitState = true;
		if (lockPanel != null)
		{
			lockPanel.SetActive(!unlocked);
		}
		if (unlockingPanel != null)
		{
			unlockingPanel.SetActive(unlocked);
		}
	}

	public void SetUnlockVisible(bool visible)
	{
		if (unlockButton != null)
		{
			unlockButton.gameObject.SetActive(visible);
		}
		if (unlockTxt != null)
		{
			unlockTxt.gameObject.SetActive(visible);
		}
		if (redDot != null)
		{
			redDot.gameObject.SetActive(visible);
		}
	}

	public void SetUnlockText(string unlockTxt)
	{
		if (this.unlockTxt != null)
		{
			this.unlockTxt.text = unlockTxt;
		}
	}

	public async UniTask PlayFadeOut()
	{
		if (gameObject.activeInHierarchy)
		{
			SetFadeAlpha(1f);
			float nTime = 0f;
			while (this != null && gameObject.activeInHierarchy && nTime < 0.5f)
			{
				nTime += Time.unscaledDeltaTime;
				SetFadeAlpha(1f - Mathf.Clamp01(nTime / 0.5f));
				await UniTask.Yield();
			}
			if (this != null)
			{
				SetFadeAlpha(0f);
			}
		}
	}

	public void SetFadeAlpha(float alpha)
	{
		if (_canvasGroup == null)
		{
			_canvasGroup = GetComponent<CanvasGroup>();
			if (_canvasGroup == null)
			{
				_canvasGroup = gameObject.AddComponent<CanvasGroup>();
			}
		}
		_canvasGroup.alpha = alpha;
	}
}
