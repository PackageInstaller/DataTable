using System;
using UnityEngine;
using UnityEngine.UI;

public static class EffectUtils
{
	private static Vector2 anchor = new Vector2(0.5f, 0.5f);

	public static void GetBlurTexture(CallBackobject loadFinsihed)
	{
		GrabBlurTexture grabBlurTexture = UIRootCtrl.inst.defaultCamera.gameObject.RequireHotComponent<GrabBlurTexture>();
		grabBlurTexture.downsample = 2;
		grabBlurTexture.blurSize = 1f;
		if (grabBlurTexture.isSupport)
		{
			Action<RenderTexture> callback = (RenderTexture rt) =>
			{
				loadFinsihed(rt);
			};
			grabBlurTexture.GrabEndOfFrame(callback);
		}
	}

	public static void ShowBlurEffect(GameObject uiObject, RawImage bg, CallBackVoid loadFinished = null)
	{
		GrabBlurTexture grabBlurTexture = UIRootCtrl.inst.defaultCamera.gameObject.RequireHotComponent<GrabBlurTexture>();
		grabBlurTexture.downsample = 2;
		grabBlurTexture.blurSize = 1f;
		bg.gameObject.SetActive(value: true);
		uiObject.SetActive(value: true);
		Color colorOld = bg.color;
		if (grabBlurTexture.isSupport)
		{
			bg.color = new Color(0f, 0f, 0f, 0f);
			if (uiObject != null)
			{
				SetUIObjectAlha(uiObject, 0f);
			}
			Action<RenderTexture> callback = (RenderTexture rt) =>
			{
				bg.texture = rt;
				WMRenderTextureDepositor.Deposit(bg, rt);
				bg.color = colorOld;
				if (uiObject != null)
				{
					SetUIObjectAlha(uiObject, 1f);
				}
				RectTransform defaultCanvasRectTs = UIRootCtrl.inst.defaultCanvasRectTs;
				RectTransform rectTransform = bg.rectTransform;
				rectTransform.anchorMin = anchor;
				rectTransform.anchorMax = anchor;
				rectTransform.sizeDelta = defaultCanvasRectTs.sizeDelta;
				rectTransform.position = defaultCanvasRectTs.position;
				if (loadFinished != null)
				{
					loadFinished();
				}
			};
			grabBlurTexture.GrabEndOfFrame(callback);
		}
		else
		{
			bg.color = colorOld;
			if (uiObject != null)
			{
				SetUIObjectAlha(uiObject, 1f);
			}
			bg.color = new Color32(0, 0, 0, 200);
			Debug.Log("not support blur effect, use transparent RarityImg");
		}
	}

	public static void SetUIObjectAlha(GameObject uiObject, float alpha)
	{
		if (!(uiObject == null))
		{
			CanvasGroup canvasGroup = uiObject.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = uiObject.AddComponent<CanvasGroup>();
			}
			canvasGroup.alpha = alpha;
		}
	}
}
