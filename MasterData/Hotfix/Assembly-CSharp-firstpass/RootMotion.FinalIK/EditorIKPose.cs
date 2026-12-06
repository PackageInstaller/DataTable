using UnityEngine;

namespace RootMotion.FinalIK;

[CreateAssetMenu(fileName = "Editor IK Pose", menuName = "Final IK/Editor IK Pose", order = 1)]
public class EditorIKPose : ScriptableObject
{
	public Vector3[] localPositions = new Vector3[0];

	public Quaternion[] localRotations = new Quaternion[0];

	public bool poseStored => localPositions.Length != 0;

	public bool KCCFLHAEGFG(Transform[] FGHOGOPGPKH)
	{
		if (localPositions.Length != FGHOGOPGPKH.Length)
		{
			Debug.LogError("Can not restore pose (unmatched bone count). Please stop the solver and click on 'Store Default Pose' if you have made changes to character hierarchy.");
			return false;
		}
		for (int i = 1; i < FGHOGOPGPKH.Length; i++)
		{
			FGHOGOPGPKH[i].localPosition = localPositions[i];
			FGHOGOPGPKH[i].localRotation = localRotations[i];
		}
		return true;
	}

	public void AOMCNIGLHCH(Transform[] FGHOGOPGPKH)
	{
		localPositions = new Vector3[FGHOGOPGPKH.Length];
		localRotations = new Quaternion[FGHOGOPGPKH.Length];
		for (int i = 1; i < FGHOGOPGPKH.Length; i++)
		{
			localPositions[i] = FGHOGOPGPKH[i].localPosition;
			localRotations[i] = FGHOGOPGPKH[i].localRotation;
		}
	}
}
