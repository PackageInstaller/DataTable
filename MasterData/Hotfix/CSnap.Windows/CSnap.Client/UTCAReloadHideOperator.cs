using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class UTCAReloadHideOperator : IUTCAMonoOperator<UTCAReloadHideUIParam>, IUTCAMonoOperatorBase, IResetable, IUTCATickable
{
	public CanvasGroup ReloadAnimCanvasGroup;

	public Animation reloadAnim;

	public RectTransform[] hideimgs;

	public float LowAmmoAlphaTime = 1f;

	private bool isLowAmmoAnim;

	private bool alphaUping;

	public void Init()
	{
		if ((bool)ReloadAnimCanvasGroup)
		{
			ReloadAnimCanvasGroup.alpha = 0f;
		}
	}

	public void OperateMono(UTCAReloadHideUIParam param)
	{
		RectTransform[] array = hideimgs;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.SetActive(param.isShow);
		}
		isLowAmmoAnim = !param.isShow;
		SetAnim();
		if (!isLowAmmoAnim)
		{
			if ((bool)ReloadAnimCanvasGroup)
			{
				ReloadAnimCanvasGroup.alpha = 0f;
			}
		}
		else if ((bool)ReloadAnimCanvasGroup)
		{
			ReloadAnimCanvasGroup.alpha = 1f;
		}
	}

	private void SetAnim()
	{
		if (isLowAmmoAnim)
		{
			reloadAnim?.Play();
		}
		else
		{
			reloadAnim?.Stop();
		}
	}

	public void TickProgress()
	{
		_ = isLowAmmoAnim;
	}

	private void TickAlpha()
	{
		if (!ReloadAnimCanvasGroup)
		{
			return;
		}
		if (alphaUping)
		{
			ReloadAnimCanvasGroup.alpha += Time.deltaTime / LowAmmoAlphaTime;
			if (ReloadAnimCanvasGroup.alpha >= 1f)
			{
				alphaUping = false;
			}
		}
		else
		{
			ReloadAnimCanvasGroup.alpha -= Time.deltaTime / LowAmmoAlphaTime;
			if (ReloadAnimCanvasGroup.alpha <= 0f)
			{
				alphaUping = true;
			}
		}
	}

	public void Dispose()
	{
		RectTransform[] array = hideimgs;
		foreach (RectTransform rectTransform in array)
		{
			if (!rectTransform.gameObject.activeSelf)
			{
				rectTransform.gameObject.SetActive(value: true);
			}
		}
		reloadAnim?.Stop();
		hideimgs = null;
	}

	public void Reset()
	{
	}
}
