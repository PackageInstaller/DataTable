using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.Item;

public class BattleBossBuffBar : UIModule
{
	private const string PROGRESS2 = "progress2";

	private const string PROGRESS1 = "progress1";

	private const string PROGRESS_POSITION = "progressPosition";

	private const string ANIMATION = "animation";

	private LImageBinderWrapFloat m_progress2;

	private LImageBinderWrapFloat m_progress1;

	private RectTransformBinderWrapVector2 m_progressPosition;

	private Animation m_animation;

	private const float POSITION_X_MIN = -249f;

	private const float POSITION_X_MAX = 266f;

	private const float POSITION_Y = 0.2f;

	private const float ANIM_DURATION = 0.333f;

	private const string ANIM_IN = "anim_Battlecomponent_Buffbar_golden_normal_in";

	private const string ANIM_FULL = "anim_Battlecomponent_Buffbar_golden_full_out";

	private const string ANIM_OUT = "anim_Battlecomponent_Buffbar_golden_normal_out";

	public Action onDismissed;

	private float m_currentFill;

	private float m_targetFill;

	private float m_startFill;

	private float m_animTime = -1f;

	private bool m_outAnimPlaying;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animation = bind.GetComponent<Animation>("animation");
		m_progress2 = new LImageBinderWrapFloat("progress2", bind);
		m_progress1 = new LImageBinderWrapFloat("progress1", bind);
		m_progressPosition = new RectTransformBinderWrapVector2("progressPosition", bind);
	}

	public override void Created()
	{
	}

	public void PlayIn()
	{
		m_animation?.Rewind("anim_Battlecomponent_Buffbar_golden_normal_in");
		m_animation?.Play("anim_Battlecomponent_Buffbar_golden_normal_in");
	}

	public void SetFillAmount(float fillAmount)
	{
		m_targetFill = Mathf.Clamp01(fillAmount);
		m_startFill = m_currentFill;
		m_animTime = 0f;
	}

	public void RequestDismiss()
	{
		m_animTime = -1f;
		m_outAnimPlaying = true;
		string text = (Mathf.Approximately(m_targetFill, 1f) ? "anim_Battlecomponent_Buffbar_golden_full_out" : "anim_Battlecomponent_Buffbar_golden_normal_out");
		m_animation?.Rewind(text);
		m_animation?.Play(text);
	}

	public void Tick(float deltaTime)
	{
		if (m_animTime >= 0f)
		{
			m_animTime += deltaTime;
			float num = Mathf.Clamp01(m_animTime / 0.333f);
			float t = 1f - (1f - num) * (1f - num) * (1f - num);
			ApplyFill(Mathf.LerpUnclamped(m_startFill, m_targetFill, t));
			if (m_animTime >= 0.333f)
			{
				ApplyFill(m_targetFill);
				m_animTime = -1f;
			}
		}
		if (m_outAnimPlaying && !m_animation.isPlaying)
		{
			m_outAnimPlaying = false;
			onDismissed?.Invoke();
		}
	}

	public override void OnClose()
	{
		m_animation?.Stop();
		m_animTime = -1f;
		m_outAnimPlaying = false;
		m_currentFill = 0f;
		m_targetFill = 0f;
		m_startFill = 0f;
		onDismissed = null;
	}

	private void ApplyFill(float fill)
	{
		m_currentFill = fill;
		m_progress1.Value = fill;
		m_progress2.Value = fill;
		m_progressPosition.Value = new Vector2(Mathf.Lerp(-249f, 266f, fill), 0.2f);
	}
}
