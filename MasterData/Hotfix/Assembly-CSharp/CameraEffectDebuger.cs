using UnityEngine;

[RequireComponent(typeof(CameraEffectExecutor))]
public class CameraEffectDebuger : MonoBehaviour
{
	public float lerpDuration;

	public float holdDuration;

	public Vector3 offset;

	public DLKCFCPAFPC zoomEasingType;

	private CameraEffectExecutor PPIJOPFFMDI;

	public AnimationCurve animationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	public float singleDuration;

	public Vector3 singleOffset;

	public Vector3 singleOffsetRange;

	public Vector3 singleRotation;

	public Vector3 singleRotationRange;

	public Vector3 frequency;

	public AnimationCurve frequencyAttenuation = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public Vector3 amplitude = Vector3.one;

	public Vector3 amplitudeRandom;

	public AnimationCurve amplitudeAttenuation = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve amplitudeXCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve amplitudeYCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve amplitudeZCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public Vector3 rotation;

	public Vector3 rotationRandom;

	public AnimationCurve rotationAttenuation = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve rotationXCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve rotationYCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public AnimationCurve rotationZCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	public float duration;

	private void CLEMEFJDEDL()
	{
		PPIJOPFFMDI.CLEMEFJDEDL(singleDuration, animationCurve, singleOffset, singleOffsetRange, singleRotation, singleRotationRange);
	}

	private void ECLFEHLHCCF()
	{
		PPIJOPFFMDI.ECLFEHLHCCF(lerpDuration, holdDuration, offset, zoomEasingType);
	}

	public static void EGHPPCJIHKA(GameObject BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ.GetComponent<CameraEffectDebuger>() == null)
		{
			BPNAMLNEDMJ.AddComponent<CameraEffectDebuger>();
		}
	}

	private void Awake()
	{
		PPIJOPFFMDI = gameObject.GetComponent<CameraEffectExecutor>();
	}

	private void AJEGPCLJHNB()
	{
		RandomShakeData hOENJLJCCAE = default;
		hOENJLJCCAE.frequency = frequency;
		hOENJLJCCAE.frequencyAttenuation = frequencyAttenuation;
		hOENJLJCCAE.amplitude = amplitude;
		hOENJLJCCAE.amplitudeRandom = amplitudeRandom;
		hOENJLJCCAE.amplitudeAttenuation = amplitudeAttenuation;
		hOENJLJCCAE.amplitudeXCurve = amplitudeXCurve;
		hOENJLJCCAE.amplitudeYCurve = amplitudeYCurve;
		hOENJLJCCAE.amplitudeZCurve = amplitudeZCurve;
		hOENJLJCCAE.rotation = rotation;
		hOENJLJCCAE.rotationRandom = rotationRandom;
		hOENJLJCCAE.rotationAttenuation = rotationAttenuation;
		hOENJLJCCAE.rotationXCurve = rotationXCurve;
		hOENJLJCCAE.rotationYCurve = rotationYCurve;
		hOENJLJCCAE.rotationZCurve = rotationZCurve;
		hOENJLJCCAE.duration = duration;
		PPIJOPFFMDI.AJEGPCLJHNB(hOENJLJCCAE);
	}
}
