using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

internal sealed class AstraxiomCellAnimationPose
{
	private const string UNLOCK_CLIP = "anim_cellAstraxiomAstraxiomItem_in";

	private readonly Animation m_animation;

	private readonly GameObject m_effectRoot;

	private readonly GameObject m_activeEffect;

	private readonly GameObject m_leftFlashEffect;

	private readonly Image m_background;

	private readonly Image m_highlightBackground;

	private readonly Image m_highlightArrow;

	private readonly Sprite m_normalBackgroundSprite;

	private readonly Sprite m_currentBackgroundSprite;

	private readonly RectTransform m_leftContent;

	private readonly RectTransform m_rewardViewport;

	private readonly CanvasGroup m_leftGroup;

	private readonly CanvasGroup m_rewardGroup;

	private readonly Vector2 m_leftPosition;

	private readonly Vector2 m_rewardPosition;

	public bool IsUnlockPlaying
	{
		get
		{
			if (m_animation == null || !m_animation.IsPlaying("anim_cellAstraxiomAstraxiomItem_in"))
			{
				return false;
			}
			AnimationState animationState = m_animation.get_Item("anim_cellAstraxiomAstraxiomItem_in");
			if (animationState != null)
			{
				return animationState.normalizedTime < 1f;
			}
			return false;
		}
	}

	public AstraxiomCellAnimationPose(GameObject root)
	{
		m_animation = ((root == null) ? null : root.GetComponent<Animation>());
		m_effectRoot = FindChild(root, "VX");
		m_activeEffect = FindChild(root, "VX/actfx");
		m_leftFlashEffect = FindChild(root, "VX/pre_uifx_leftflash");
		m_background = FindComponent<Image>(root, "img_bg");
		m_highlightBackground = FindComponent<Image>(root, "VX/img_bg_get");
		m_highlightArrow = FindComponent<Image>(root, "imgArrow_1");
		m_normalBackgroundSprite = ((m_background == null) ? null : m_background.sprite);
		m_currentBackgroundSprite = ((m_highlightBackground == null) ? null : m_highlightBackground.sprite);
		m_leftContent = FindComponent<RectTransform>(root, "cellLeft");
		m_rewardViewport = FindComponent<RectTransform>(root, "cell/rewardHorList/Viewport");
		m_leftGroup = FindComponent<CanvasGroup>(root, "cellLeft");
		m_rewardGroup = FindComponent<CanvasGroup>(root, "cell/rewardHorList/Viewport");
		m_leftPosition = ((m_leftContent == null) ? Vector2.zero : m_leftContent.anchoredPosition);
		m_rewardPosition = ((m_rewardViewport == null) ? Vector2.zero : m_rewardViewport.anchoredPosition);
		if (m_animation != null)
		{
			m_animation.playAutomatically = false;
		}
		Stop();
	}

	public void Stop()
	{
		if (m_animation != null)
		{
			m_animation.Stop();
		}
		SetActive(m_activeEffect, active: false);
		SetActive(m_leftFlashEffect, active: false);
		SetActive(m_effectRoot, active: false);
		if (m_highlightBackground != null)
		{
			SetActive(m_highlightBackground.gameObject, active: false);
		}
		if (m_highlightArrow != null)
		{
			m_highlightArrow.fillAmount = 0f;
			SetActive(m_highlightArrow.gameObject, active: false);
		}
		if (m_background != null)
		{
			SetActive(m_background.gameObject, active: true);
			m_background.sprite = m_normalBackgroundSprite;
		}
		if (m_leftContent != null)
		{
			m_leftContent.anchoredPosition = m_leftPosition;
		}
		if (m_rewardViewport != null)
		{
			m_rewardViewport.anchoredPosition = m_rewardPosition;
		}
		if (m_leftGroup != null)
		{
			m_leftGroup.alpha = 1f;
		}
		if (m_rewardGroup != null)
		{
			m_rewardGroup.alpha = 1f;
		}
	}

	public void ApplyStablePose(EAstraxiomState state)
	{
		Stop();
		bool flag = state == EAstraxiomState.InProgress;
		if (((m_background != null) & flag) && m_currentBackgroundSprite != null)
		{
			m_background.sprite = m_currentBackgroundSprite;
		}
		if (m_highlightArrow != null)
		{
			bool flag2 = flag || state == EAstraxiomState.Completed;
			m_highlightArrow.fillAmount = (flag2 ? 1f : 0f);
			SetActive(m_highlightArrow.gameObject, flag2);
		}
	}

	public bool PlayUnlock(float speedMultiplier)
	{
		Stop();
		AnimationClip clip = GetClip();
		AnimationState animationState = ((m_animation == null) ? null : m_animation.get_Item("anim_cellAstraxiomAstraxiomItem_in"));
		if (clip == null || clip.length <= 0f || animationState == null)
		{
			return false;
		}
		SetActive(m_effectRoot, active: true);
		SetActive(m_activeEffect, active: true);
		animationState.speed = Mathf.Max(0.1f, speedMultiplier);
		animationState.normalizedTime = 0f;
		animationState.wrapMode = WrapMode.ClampForever;
		if (!m_animation.Play("anim_cellAstraxiomAstraxiomItem_in"))
		{
			return false;
		}
		m_animation.Sample();
		return true;
	}

	public float GetUnlockClipLength()
	{
		AnimationClip clip = GetClip();
		if (!(clip == null))
		{
			return clip.length;
		}
		return 0f;
	}

	private AnimationClip GetClip()
	{
		if (!(m_animation == null))
		{
			return m_animation.GetClip("anim_cellAstraxiomAstraxiomItem_in");
		}
		return null;
	}

	private static void SetActive(GameObject target, bool active)
	{
		if (target != null && target.activeSelf != active)
		{
			target.SetActive(active);
		}
	}

	private static T FindComponent<T>(GameObject root, string path) where T : Component
	{
		GameObject gameObject = FindChild(root, path);
		if (!(gameObject == null))
		{
			return gameObject.GetComponent<T>();
		}
		return null;
	}

	private static GameObject FindChild(GameObject root, string path)
	{
		if (root == null)
		{
			return null;
		}
		Transform transform = root.transform.Find(path);
		if (!(transform == null))
		{
			return transform.gameObject;
		}
		return null;
	}
}
