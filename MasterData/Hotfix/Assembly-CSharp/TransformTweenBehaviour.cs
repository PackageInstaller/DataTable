using System;
using UnityEngine;
using UnityEngine.Playables;

[Serializable]
public class TransformTweenBehaviour : PlayableBehaviour
{
	public enum GMHJOIIHCFC
	{
		Linear,
		Deceleration,
		Harmonic,
		Custom
	}

	public Transform startLocation;

	public Transform endLocation;

	public bool tweenPosition = true;

	public bool tweenRotation = true;

	public bool tweenLocalScale;

	public GMHJOIIHCFC tweenType;

	public AnimationCurve customCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public Vector3 startingPosition;

	public Quaternion startingRotation = Quaternion.identity;

	public Vector3 startingLocalScale;

	private AnimationCurve m_LinearCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	private AnimationCurve m_DecelerationCurve = new AnimationCurve(new Keyframe(0f, 0f, -(float)Math.PI / 2f, (float)Math.PI / 2f), new Keyframe(1f, 1f, 0f, 0f));

	private AnimationCurve m_HarmonicCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	private const float k_RightAngleInRads = (float)Math.PI / 2f;

	public override void PrepareFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if ((bool)startLocation)
		{
			startingPosition = startLocation.position;
			startingRotation = startLocation.rotation;
			startingLocalScale = startLocation.localScale;
		}
	}

	public float HOOLKGDLACM(float LMPKNNDBFFF)
	{
		if (tweenType == GMHJOIIHCFC.Custom && !ACOCOCMHMDN())
		{
			Debug.LogError("Custom Curve is not normalised.  Curve must start at 0,0 and end at 1,1.");
			return 0f;
		}
		return tweenType switch
		{
			GMHJOIIHCFC.Linear => m_LinearCurve.Evaluate(LMPKNNDBFFF), 
			GMHJOIIHCFC.Deceleration => m_DecelerationCurve.Evaluate(LMPKNNDBFFF), 
			GMHJOIIHCFC.Harmonic => m_HarmonicCurve.Evaluate(LMPKNNDBFFF), 
			_ => customCurve.Evaluate(LMPKNNDBFFF), 
		};
	}

	private bool ACOCOCMHMDN()
	{
		if (!Mathf.Approximately(customCurve.get_Item(0).time, 0f))
		{
			return false;
		}
		if (!Mathf.Approximately(customCurve.get_Item(0).value, 0f))
		{
			return false;
		}
		if (!Mathf.Approximately(customCurve.get_Item(customCurve.length - 1).time, 1f))
		{
			return false;
		}
		return Mathf.Approximately(customCurve.get_Item(customCurve.length - 1).value, 1f);
	}
}
