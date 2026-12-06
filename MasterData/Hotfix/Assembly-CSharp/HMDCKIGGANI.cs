using UnityEngine;
using UnityEngine.Playables;

public class HMDCKIGGANI : PlayableBehaviour
{
	private bool JFKHCCAJPPA;

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		Transform transform = IOMJJOIODFH as Transform;
		if (transform == null)
		{
			return;
		}
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		Vector3 localScale = transform.localScale;
		int inputCount = GJIMKFDJNAL.GetInputCount();
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		Vector3 zero = Vector3.zero;
		Quaternion quaternion = new Quaternion(0f, 0f, 0f, 0f);
		Vector3 zero2 = Vector3.zero;
		for (int i = 0; i < inputCount; i++)
		{
			ScriptPlayable<TransformTweenBehaviour> playable = (ScriptPlayable<TransformTweenBehaviour>)GJIMKFDJNAL.GetInput(i);
			TransformTweenBehaviour behaviour = playable.GetBehaviour();
			if (behaviour.endLocation == null)
			{
				continue;
			}
			float inputWeight = GJIMKFDJNAL.GetInputWeight(i);
			if (!JFKHCCAJPPA && !behaviour.startLocation)
			{
				behaviour.startingPosition = position;
				behaviour.startingRotation = rotation;
				behaviour.startingLocalScale = localScale;
			}
			float lMPKNNDBFFF = (float)(playable.GetTime() / playable.GetDuration());
			float t = behaviour.HOOLKGDLACM(lMPKNNDBFFF);
			if (behaviour.tweenPosition)
			{
				num += inputWeight;
				zero += Vector3.Lerp(behaviour.startingPosition, behaviour.endLocation.position, t) * inputWeight;
			}
			if (behaviour.tweenRotation)
			{
				num2 += inputWeight;
				Quaternion lLKOLAIIBDB = Quaternion.Lerp(behaviour.startingRotation, behaviour.endLocation.rotation, t);
				lLKOLAIIBDB = EKMILECGGGC(lLKOLAIIBDB);
				if (Quaternion.Dot(quaternion, lLKOLAIIBDB) < 0f)
				{
					lLKOLAIIBDB = CECMFKHHFCB(lLKOLAIIBDB, -1f);
				}
				lLKOLAIIBDB = CECMFKHHFCB(lLKOLAIIBDB, inputWeight);
				quaternion = DNIPKFAMOEF(quaternion, lLKOLAIIBDB);
			}
			if (behaviour.tweenLocalScale)
			{
				num3 += inputWeight;
				zero2 += Vector3.Lerp(behaviour.startingLocalScale, behaviour.endLocation.localScale, t) * inputWeight;
			}
		}
		zero += position * (1f - num);
		Quaternion hDONKAAPFGN = CECMFKHHFCB(rotation, 1f - num2);
		quaternion = DNIPKFAMOEF(quaternion, hDONKAAPFGN);
		zero2 += localScale * (1f - num3);
		transform.position = zero;
		transform.rotation = quaternion;
		transform.localScale = zero2;
		JFKHCCAJPPA = true;
	}

	private static float FIOHAEGMDDE(Quaternion LLKOLAIIBDB)
	{
		return Mathf.Sqrt(Quaternion.Dot(LLKOLAIIBDB, LLKOLAIIBDB));
	}

	private static Quaternion EKMILECGGGC(Quaternion LLKOLAIIBDB)
	{
		float num = FIOHAEGMDDE(LLKOLAIIBDB);
		if (num > 0f)
		{
			return CECMFKHHFCB(LLKOLAIIBDB, 1f / num);
		}
		Debug.LogWarning("Cannot normalize a quaternion with zero magnitude.");
		return Quaternion.identity;
	}

	private static Quaternion DNIPKFAMOEF(Quaternion LAPECPONGPF, Quaternion HDONKAAPFGN)
	{
		LAPECPONGPF.w += HDONKAAPFGN.w;
		LAPECPONGPF.x += HDONKAAPFGN.x;
		LAPECPONGPF.y += HDONKAAPFGN.y;
		LAPECPONGPF.z += HDONKAAPFGN.z;
		return LAPECPONGPF;
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		JFKHCCAJPPA = false;
	}

	private static Quaternion CECMFKHHFCB(Quaternion LLKOLAIIBDB, float FEILNGAJKHE)
	{
		LLKOLAIIBDB.w *= FEILNGAJKHE;
		LLKOLAIIBDB.x *= FEILNGAJKHE;
		LLKOLAIIBDB.y *= FEILNGAJKHE;
		LLKOLAIIBDB.z *= FEILNGAJKHE;
		return LLKOLAIIBDB;
	}
}
