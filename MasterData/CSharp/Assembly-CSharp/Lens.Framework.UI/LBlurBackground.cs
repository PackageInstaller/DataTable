using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LBlurBackground", 12)]
public class LBlurBackground : MonoBehaviour
{
	public bool overrideRadius;

	public float radius;

	public bool overrideFadeInTime;

	public float fadeInTime;

	public bool overrideFadeOutTime;

	public float fadeOutTime;

	public bool pinOnTop;

	public bool resetLayerWhenDisable;

	[Tooltip("出于性能考虑，只有少量明确需要动态的界面才能开动态模糊")]
	public bool useStaticBackground = true;

	public bool onlyCapture3D;

	[SerializeField]
	public List<Canvas> ignoreCanvases;

	[SerializeField]
	private bool m_IgnoreTimeScale;

	public bool ignoreTimeScale
	{
		get
		{
			return m_IgnoreTimeScale;
		}
		set
		{
			m_IgnoreTimeScale = value;
		}
	}

	private void OnEnable()
	{
		BlurBackgroundFeatureStack.SetTop(this);
		if (!overrideRadius)
		{
			BlurBackgroundFeatureStack.UseDefaultRadius();
		}
		UIManager.RefreshLSortingOrder();
	}

	private void OnDisable()
	{
		BlurBackgroundFeatureStack.Remove(this, resetLayerWhenDisable);
		UIManager.RefreshLSortingOrder();
	}

	public void RuntimeUpdateStaticBackgroundState(bool newUseStaticBackground)
	{
		if (useStaticBackground != newUseStaticBackground)
		{
			useStaticBackground = newUseStaticBackground;
			if (isActiveAndEnabled)
			{
				BlurBackgroundFeatureStack.CheckRefreshStaticBlurState(this);
			}
		}
	}

	public void AddIgnoreCanvas(Canvas canvas)
	{
		if (ignoreCanvases == null)
		{
			ignoreCanvases = new List<Canvas>();
		}
		if (!ignoreCanvases.Contains(canvas))
		{
			ignoreCanvases.Add(canvas);
		}
	}

	public void RemoveIgnoreCanvas(Canvas canvas)
	{
		if (ignoreCanvases != null && ignoreCanvases.Contains(canvas))
		{
			ignoreCanvases.Remove(canvas);
		}
	}

	public void OnDestroy()
	{
		BlurBackgroundFeatureStack.ClearRenderTexturByInstanceId(gameObject.GetInstanceID());
	}
}
