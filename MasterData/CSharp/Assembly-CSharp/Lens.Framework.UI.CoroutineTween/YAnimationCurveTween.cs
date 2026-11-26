using UnityEngine;
using UnityEngine.Events;

namespace Lens.Framework.UI.CoroutineTween;

public struct YAnimationCurveTween : IYTweenValue
{
	public class FloatTweenCallback : UnityEvent<float>
	{
	}

	private FloatTweenCallback m_Target;

	private float m_Duration;

	private bool m_IgnoreTimeScale;

	private float m_scaleTime;

	private AnimationCurve m_AnimationCurve;

	public AnimationCurve animationCurve
	{
		get
		{
			return m_AnimationCurve;
		}
		set
		{
			m_AnimationCurve = value;
			m_Duration = m_AnimationCurve.get_Item(m_AnimationCurve.length - 1).time;
			m_scaleTime = 1f;
		}
	}

	public float duration
	{
		get
		{
			return m_Duration;
		}
		set
		{
			if (!(value <= 0f))
			{
				m_Duration = value;
				m_scaleTime = m_AnimationCurve.get_Item(m_AnimationCurve.length - 1).time / value;
			}
		}
	}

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

	public void TweenValue(float floatPercentage, bool finish)
	{
		if (ValidTarget())
		{
			float arg = m_AnimationCurve.Evaluate(duration * m_scaleTime * floatPercentage);
			m_Target.Invoke(arg);
		}
	}

	private bool CurveVaild(AnimationCurve curve)
	{
		if (curve != null)
		{
			return curve.length > 0;
		}
		return false;
	}

	public void AddOnChangedCallback(UnityAction<float> callback)
	{
		if (m_Target == null)
		{
			m_Target = new FloatTweenCallback();
		}
		m_Target.AddListener(callback);
	}

	public bool GetIgnoreTimescale()
	{
		return m_IgnoreTimeScale;
	}

	public float GetDuration()
	{
		return m_Duration;
	}

	public bool ValidTarget()
	{
		if (m_Target != null)
		{
			return CurveVaild(m_AnimationCurve);
		}
		return false;
	}
}
