using DG.Tweening;
using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LSliderBarAnim : MonoBehaviour
{
	private enum AnimationType
	{
		None,
		IncreaseHealth,
		DecreaseHealth
	}

	public bool useMaterialMode = true;

	public LSlider layerFront;

	public LSlider layerBehind;

	public Image imageFront;

	public Image imageBehind;

	public float animLength = 0.33f;

	public bool overrideColor;

	public Color IncreaseColor = new Color(0.3537f, 1f, 0.6885f, 1f);

	public Color DecreaseColor = new Color(1f, 0.4418f, 0.3529f, 1f);

	public Animation HurtAnim;

	public string HurtAnimResetName;

	public RectTransform fxTF;

	private float currentHealth = -1f;

	private Tween currentTween;

	private AnimationType animationType;

	private Vector2 anchor = new Vector2(0.5f, 0.5f);

	public void InitHp(float hp)
	{
		if (currentTween != null && currentTween.active)
		{
			currentTween.Kill();
			currentTween = null;
		}
		currentHealth = hp;
		animationType = AnimationType.None;
		UpdateHealthBar();
	}

	private void Start()
	{
		if (currentHealth == -1f)
		{
			InitHp(1f);
		}
		IncreaseColor = IncreaseColor.linear;
		DecreaseColor = DecreaseColor.linear;
	}

	private void OnDestroy()
	{
		currentTween?.Kill();
		currentTween = null;
	}

	public void SetHp(float targetValue)
	{
		if (!Mathf.Approximately(targetValue, currentHealth))
		{
			if (currentTween != null && currentTween.active)
			{
				currentTween.Kill();
				currentTween = null;
			}
			if (targetValue > currentHealth)
			{
				animationType = AnimationType.IncreaseHealth;
			}
			else if (targetValue < currentHealth)
			{
				animationType = AnimationType.DecreaseHealth;
			}
			currentHealth = Mathf.Clamp01(targetValue);
			UpdateHealthBar(animationType);
		}
	}

	private void UpdateHealthBar(AnimationType animType = AnimationType.None)
	{
		if (fxTF != null && animType != AnimationType.None)
		{
			anchor.x = currentHealth;
			fxTF.anchorMax = anchor;
			fxTF.anchorMin = anchor;
			fxTF.anchoredPosition = Vector3.zero;
		}
		switch (animType)
		{
		case AnimationType.None:
			layerFront.value = currentHealth;
			layerBehind.value = currentHealth;
			HurtAnimReset();
			if (overrideColor)
			{
				imageBehind.color = IncreaseColor;
			}
			break;
		case AnimationType.IncreaseHealth:
			layerBehind.value = currentHealth;
			HurtAnimReset();
			if (overrideColor)
			{
				imageBehind.color = IncreaseColor;
			}
			currentTween?.Kill();
			if (gameObject != null && !gameObject.IsNull())
			{
				currentTween = DOTween.To(() => layerFront.value, (float x) =>
				{
					layerFront.value = x;
				}, currentHealth, animLength).SetEase(Ease.InOutCubic);
			}
			break;
		case AnimationType.DecreaseHealth:
			layerFront.value = currentHealth;
			if (overrideColor)
			{
				imageBehind.color = DecreaseColor;
			}
			HurtAnimPlay();
			currentTween?.Kill();
			if (gameObject != null && !gameObject.IsNull())
			{
				currentTween = DOTween.To(() => layerBehind.value, (float x) =>
				{
					layerBehind.value = x;
				}, currentHealth, animLength).SetEase(Ease.InOutCubic);
			}
			break;
		}
	}

	private void HurtAnimReset()
	{
		if (HurtAnim != null)
		{
			HurtAnim.Stop();
			if (!string.IsNullOrEmpty(HurtAnimResetName))
			{
				HurtAnim.Play(HurtAnimResetName);
			}
		}
	}

	private void HurtAnimPlay()
	{
		if (HurtAnim != null)
		{
			HurtAnim.Stop();
			HurtAnim.Play();
		}
	}
}
