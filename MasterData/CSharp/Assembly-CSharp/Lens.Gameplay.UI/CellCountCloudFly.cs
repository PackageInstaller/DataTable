using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellCountCloudFly : UIModule
{
	protected const string FX_SCORE = "fx_score";

	protected const string FX_FLY = "fx_fly";

	protected GameObjectBinderWrapBool m_fxScore;

	protected GameObjectBinderWrapBool m_fxFly;

	protected const string ANIM_FLY = "anim_fly";

	protected Animation m_animFly;

	private const float MOVE_DELAY = 0.264f;

	private const float MAX_FLIGHT_DURATION = 0.528f;

	private const float MIN_FLIGHT_DURATION = 0.264f;

	private const float DISTANCE_FOR_MAX_DURATION = 1200f;

	private const float DEFAULT_FLY_ANIMATION_DURATION = 0.792f;

	private const float DEFAULT_SCORE_DURATION = 0.4f;

	private RectTransform m_rectTransform;

	private Vector2 m_startPosition;

	private Vector2 m_endPosition;

	private Vector2 m_controlPoint1;

	private Vector2 m_controlPoint2;

	private float m_timer;

	private float m_flightDuration;

	private float m_scoreDuration;

	public bool IsPlaying { get; private set; }

	public bool ImpactPlaying { get; private set; }

	public int ScoreDisplayEventId { get; private set; }

	public bool IsAnimationDone { get; set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_animFly = bind.GetComponent<Animation>("anim_fly");
		m_fxScore = new GameObjectBinderWrapBool("fx_score", bind);
		m_fxFly = new GameObjectBinderWrapBool("fx_fly", bind);
	}

	public override void Created()
	{
		m_rectTransform = gameObject.transform as RectTransform;
		StopAndHide();
	}

	public bool Play(Vector2 screenPosition, RectTransform flightRoot, RectTransform scoreTarget, Camera uiCamera, int scoreDisplayEventId)
	{
		if (!m_rectTransform || !flightRoot || !scoreTarget)
		{
			return false;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(flightRoot, screenPosition, uiCamera, out m_startPosition);
		m_endPosition = flightRoot.InverseTransformPoint(scoreTarget.TransformPoint(scoreTarget.rect.center));
		Vector2 vector = m_endPosition - m_startPosition;
		float f = Mathf.Clamp01(vector.magnitude / 1200f);
		m_flightDuration = Mathf.Lerp(0.264f, 0.528f, Mathf.Sqrt(f));
		m_controlPoint1 = new Vector2(m_startPosition.x + vector.x * 0.32f, m_startPosition.y);
		m_controlPoint2 = new Vector2(m_endPosition.x - vector.x * 0.32f, m_endPosition.y);
		m_timer = 0f;
		m_scoreDuration = 0f;
		ImpactPlaying = false;
		IsAnimationDone = false;
		ScoreDisplayEventId = scoreDisplayEventId;
		IsPlaying = true;
		gameObject.SetActive(value: true);
		m_rectTransform.anchoredPosition = m_startPosition;
		m_fxScore.Value = false;
		m_fxFly.Value = true;
		PlayFlyAnimation(0.264f + m_flightDuration);
		return true;
	}

	public void UpdateFly(float deltaTime)
	{
		if (!IsPlaying)
		{
			return;
		}
		m_timer += deltaTime;
		if (ImpactPlaying)
		{
			if (m_timer >= m_scoreDuration)
			{
				StopAndHide();
			}
		}
		else if (!(m_timer < 0.264f))
		{
			float num = Mathf.Clamp01((m_timer - 0.264f) / m_flightDuration);
			float progress = num * num;
			m_rectTransform.anchoredPosition = EvaluateBezier(progress);
			if (num >= 1f)
			{
				PlayImpact();
			}
		}
	}

	private Vector2 EvaluateBezier(float progress)
	{
		float num = 1f - progress;
		float num2 = num * num;
		float num3 = progress * progress;
		return num2 * num * m_startPosition + 3f * num2 * progress * m_controlPoint1 + 3f * num * num3 * m_controlPoint2 + num3 * progress * m_endPosition;
	}

	private void PlayFlyAnimation(float totalDuration)
	{
		if (!m_animFly)
		{
			return;
		}
		AnimationClip clip = m_animFly.clip;
		if ((bool)clip)
		{
			AnimationState animationState = m_animFly.get_Item(clip.name);
			if (animationState != null)
			{
				float num = ((clip.length > 0f) ? clip.length : 0.792f);
				animationState.speed = num / totalDuration;
			}
		}
	}

	private void PlayImpact()
	{
		m_rectTransform.anchoredPosition = m_endPosition;
		m_fxFly.Value = false;
		m_fxScore.Value = true;
		ImpactPlaying = true;
		m_timer = 0f;
		m_scoreDuration = 0.4f;
	}

	private void StopAndHide()
	{
		IsPlaying = false;
		ImpactPlaying = false;
		m_timer = 0f;
		m_fxFly.Value = false;
		m_fxScore.Value = false;
		gameObject.SetActive(value: false);
	}
}
