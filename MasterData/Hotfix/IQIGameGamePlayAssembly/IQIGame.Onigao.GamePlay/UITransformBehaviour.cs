using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class UITransformBehaviour : PlayableBehaviour
{
	public Vector2 startPosition;

	public Vector2 endPosition;

	public AnimationCurve[] positionCurves;

	public AnimationCurve[] scaleCurves;

	public float startRotation;

	public float endRotation;

	public AnimationCurve rotationCurve;

	public bool resetOnPause;

	private RectTransform _rectTransform;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		RectTransform rectTransform = playerData as RectTransform;
		if ((bool)rectTransform)
		{
			_rectTransform = rectTransform;
			float progress = GetProgress(playable);
			rectTransform.anchoredPosition = new Vector2(Mathf.LerpUnclamped(startPosition.x, endPosition.x, EvaluateCurve(positionCurves, 0, progress)), Mathf.LerpUnclamped(startPosition.y, endPosition.y, EvaluateCurve(positionCurves, 1, progress)));
			rectTransform.localScale = new Vector3(EvaluateScaleCurve(0, progress), EvaluateScaleCurve(1, progress), EvaluateScaleCurve(2, progress));
			if (HasRotation())
			{
				SetLocalZRotation(rectTransform, Mathf.LerpUnclamped(startRotation, endRotation, EvaluateRotationCurve(progress)));
			}
		}
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		if (resetOnPause && (bool)_rectTransform)
		{
			_rectTransform.anchoredPosition = startPosition;
			_rectTransform.localScale = new Vector3(EvaluateScaleCurve(0, 0f), EvaluateScaleCurve(1, 0f), EvaluateScaleCurve(2, 0f));
			if (HasRotation())
			{
				SetLocalZRotation(_rectTransform, startRotation);
			}
		}
	}

	private float GetProgress(Playable playable)
	{
		double duration = playable.GetDuration();
		if (duration <= 0.0)
		{
			return 1f;
		}
		return Mathf.Clamp01((float)(playable.GetTime() / duration));
	}

	private float EvaluateCurve(AnimationCurve[] curves, int index, float progress)
	{
		if (curves == null || index >= curves.Length || curves[index] == null)
		{
			return progress;
		}
		return curves[index].Evaluate(progress);
	}

	private float EvaluateScaleCurve(int index, float progress)
	{
		if (scaleCurves == null || index >= scaleCurves.Length || scaleCurves[index] == null)
		{
			return 1f;
		}
		return scaleCurves[index].Evaluate(progress);
	}

	private float EvaluateRotationCurve(float progress)
	{
		if (rotationCurve == null)
		{
			return progress;
		}
		return rotationCurve.Evaluate(progress);
	}

	private bool HasRotation()
	{
		return !Mathf.Approximately(startRotation, endRotation);
	}

	private void SetLocalZRotation(RectTransform rectTransform, float zRotation)
	{
		Vector3 localEulerAngles = rectTransform.localEulerAngles;
		localEulerAngles.z = zRotation;
		rectTransform.localEulerAngles = localEulerAngles;
	}
}
