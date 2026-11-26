using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public static class PoseMatchingDebugDraw
{
	public static bool valid;

	public static Vector3[] currentBoneWorld;

	public static Vector3[] matchedBoneWorld;

	public static int[] parentIndices;

	public static Vector3[] currentBoneWorldVelocities;

	public static Vector3[] matchedBoneWorldVelocities;

	public static Vector3 currentRootWorldPos;

	public static Vector3 currentRootWorldVel;

	public static float currentRootAngVel;

	public static Vector3 matchedRootWorldPos;

	public static Vector3 matchedRootWorldVel;

	public static float matchedRootAngVel;

	public static void SetData(Vector3[] currentBoneWorldPositions, Vector3[] matchedBoneWorldPositions, int[] parentIndicesPerBone, Vector3[] currentBoneWorldVelocitiesArg = null, Vector3[] matchedBoneWorldVelocitiesArg = null, Vector3? currentRootWorldPosArg = null, Vector3? currentRootWorldVelArg = null, float currentRootAngVelArg = 0f, Vector3? matchedRootWorldPosArg = null, Vector3? matchedRootWorldVelArg = null, float matchedRootAngVelArg = 0f)
	{
		valid = currentBoneWorldPositions != null && matchedBoneWorldPositions != null && currentBoneWorldPositions.Length == matchedBoneWorldPositions.Length && (parentIndicesPerBone == null || parentIndicesPerBone.Length == currentBoneWorldPositions.Length);
		if (valid)
		{
			int num = currentBoneWorldPositions.Length;
			currentBoneWorld = new Vector3[num];
			matchedBoneWorld = new Vector3[num];
			for (int i = 0; i < num; i++)
			{
				currentBoneWorld[i] = currentBoneWorldPositions[i];
				matchedBoneWorld[i] = matchedBoneWorldPositions[i];
			}
			parentIndices = ((parentIndicesPerBone != null) ? ((int[])parentIndicesPerBone.Clone()) : new int[num]);
			if (currentBoneWorldVelocitiesArg != null && currentBoneWorldVelocitiesArg.Length == num)
			{
				currentBoneWorldVelocities = (Vector3[])currentBoneWorldVelocitiesArg.Clone();
			}
			else
			{
				currentBoneWorldVelocities = null;
			}
			if (matchedBoneWorldVelocitiesArg != null && matchedBoneWorldVelocitiesArg.Length == num)
			{
				matchedBoneWorldVelocities = (Vector3[])matchedBoneWorldVelocitiesArg.Clone();
			}
			else
			{
				matchedBoneWorldVelocities = null;
			}
			currentRootWorldPos = currentRootWorldPosArg ?? Vector3.zero;
			currentRootWorldVel = currentRootWorldVelArg ?? Vector3.zero;
			currentRootAngVel = currentRootAngVelArg;
			matchedRootWorldPos = matchedRootWorldPosArg ?? Vector3.zero;
			matchedRootWorldVel = matchedRootWorldVelArg ?? Vector3.zero;
			matchedRootAngVel = matchedRootAngVelArg;
		}
	}

	public static void Clear()
	{
		valid = false;
		currentBoneWorld = null;
		matchedBoneWorld = null;
		parentIndices = null;
		currentBoneWorldVelocities = null;
		matchedBoneWorldVelocities = null;
		currentRootWorldPos = Vector3.zero;
		currentRootWorldVel = Vector3.zero;
		currentRootAngVel = 0f;
		matchedRootWorldPos = Vector3.zero;
		matchedRootWorldVel = Vector3.zero;
		matchedRootAngVel = 0f;
	}
}
