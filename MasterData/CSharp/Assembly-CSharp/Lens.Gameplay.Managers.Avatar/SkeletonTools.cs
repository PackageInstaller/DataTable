using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public static class SkeletonTools
{
	public enum ValidateResult
	{
		Ok,
		InvalidScale,
		SkeletonProblem
	}

	private static void CompareRootBone(Transform raceRoot, Transform slotRoot, ref int failure)
	{
		Transform transform = slotRoot;
		while (transform.parent != null)
		{
			transform = transform.parent;
		}
		if (RecursiveFindBone(transform, raceRoot) == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Race root: " + raceRoot.name + " not found in the slot hierarchy");
			}
			failure++;
		}
	}

	private static Transform RecursiveFindBone(Transform bone, Transform raceRoot)
	{
		if (bone.name == raceRoot.name)
		{
			return bone;
		}
		for (int i = 0; i < bone.childCount; i++)
		{
			Transform transform = RecursiveFindBone(bone.GetChild(i), raceRoot);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static Transform RecursiveFindBone(Transform bone, string Name)
	{
		if (bone.name == Name)
		{
			return bone;
		}
		for (int i = 0; i < bone.childCount; i++)
		{
			Transform transform = RecursiveFindBone(bone.GetChild(i), Name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private static void CompareSkeletonRecursive(Transform race, Transform slot, ref int failure)
	{
		if ((race.localScale - slot.localScale).sqrMagnitude > 0.0001f)
		{
			failure++;
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Scale on " + race.name + " differs by " + (race.localScale - slot.localScale).ToString(), slot);
			}
		}
		if ((race.localPosition - slot.localPosition).sqrMagnitude > 0.0001f)
		{
			failure++;
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Position on " + race.name + " differs by " + (race.localPosition - slot.localPosition).ToString(), slot);
			}
		}
		if (race.localRotation != slot.localRotation)
		{
			failure++;
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Rotation on " + race.name + " differs by " + Quaternion.Angle(race.localRotation, slot.localRotation) + " degrees", slot);
			}
		}
		for (int i = 0; i < race.childCount; i++)
		{
			Transform child = race.GetChild(i);
			Transform transform = slot.Find(child.name);
			if (transform != null)
			{
				CompareSkeletonRecursive(child, transform, ref failure);
			}
			else
			{
				failure++;
				if (Debug.isDebugBuild)
				{
					Debug.LogError("Bone is missing: " + child.name + " on bone: " + slot.name, slot);
				}
			}
			if (failure >= 50)
			{
				break;
			}
		}
	}

	public static Transform LocateRoot(Transform parent)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (child.childCount != 0)
			{
				return child;
			}
		}
		return null;
	}

	public static ValidateResult ValidateSlot(SkinnedMeshRenderer RaceSMR, SkinnedMeshRenderer SlotSMR, out string description)
	{
		Mesh mesh = AssetManager.Instance.NewMesh("SkinnedMeshRenderer");
		SlotSMR.BakeMesh(mesh);
		if (mesh.bounds.max.y < 0.05f)
		{
			description = "Scale Factor on the Model Import Settings seems to be wrong!";
			return ValidateResult.InvalidScale;
		}
		int failure = 0;
		CompareSkeletonRecursive(LocateRoot(RaceSMR.transform.parent), LocateRoot(SlotSMR.transform.parent), ref failure);
		CompareRootBone(RaceSMR.rootBone, SlotSMR.rootBone, ref failure);
		if (failure > 0)
		{
			description = "The Skeleton Hierarchy seems off, check the log for more info.";
			return ValidateResult.SkeletonProblem;
		}
		AssetManager.Instance.DestroyNewAsset(mesh);
		description = "Everything seems fine.";
		return ValidateResult.Ok;
	}

	public static void ForceSkeleton(SkinnedMeshRenderer SourceSMR, SkinnedMeshRenderer DestSMR)
	{
		ForceSkeletonRecursive(LocateRoot(SourceSMR.transform.parent), LocateRoot(DestSMR.transform.parent));
	}

	private static void ForceSkeletonRecursive(Transform source, Transform dest)
	{
		dest.localScale = source.localScale;
		dest.localPosition = source.localPosition;
		dest.localRotation = source.localRotation;
		for (int i = 0; i < source.childCount; i++)
		{
			Transform child = source.GetChild(i);
			Transform transform = dest.Find(child.name);
			if (transform != null)
			{
				ForceSkeletonRecursive(child, transform);
			}
		}
	}
}
