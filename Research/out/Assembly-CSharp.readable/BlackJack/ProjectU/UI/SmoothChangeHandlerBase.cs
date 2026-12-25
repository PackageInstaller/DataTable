using UnityEngine;

namespace BlackJack.ProjectU.UI;

public abstract class SmoothChangeHandlerBase : MonoBehaviour
{
	public AnimationCurve m_changeCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	[Range(0f, 1f)]
	public float m_progress;

	public void SetProgress(float p1)
	{
		m_progress = p1;
		OnChangeProgress(m_changeCurve.Evaluate(Mathf.Clamp01(m_progress)));
	}

	protected abstract void OnChangeProgress(float p1);
}
