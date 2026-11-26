using System.Collections.Generic;
using Azur.Gameplay.Core.Extension;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class FollowTargetList : MonoBehaviour, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, IStreamRefHolder
{
	public GameObject characterRoot;

	public bool positionFollow = true;

	public bool xFollow = true;

	public bool yFollow = true;

	public bool zFollow = true;

	public Vector3 positionOffset;

	public bool rotationFollow = true;

	public Vector3 rotationOffset;

	[Space(10f)]
	public int index;

	public Transform[] targets;

	public string[] targetsPathToRoot;

	public string[] targetsRootIdentify;

	public bool IsTimelineMainCharacter
	{
		get
		{
			if (characterRoot != null)
			{
				return characterRoot.name.Equals("pre_1_15_199002");
			}
			return false;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.FollowTargetList;

	public void ReTarget(GameObject newTarget)
	{
		characterRoot = newTarget;
		int num = targets.Length;
		for (int i = 0; i < num; i++)
		{
			string childName = targets[i].name;
			Transform transform = characterRoot.transform.FindChildRecursive(childName);
			targets[i] = transform;
		}
	}

	public GameObject GetCharacterRoot()
	{
		return characterRoot;
	}

	private void OnEnable()
	{
		UpdatePosition();
	}

	private void LateUpdate()
	{
		UpdatePosition();
	}

	private void UpdatePosition()
	{
		if (targets == null || targets.Length == 0 || index < 0 || index >= targets.Length || !targets[index])
		{
			return;
		}
		if (positionFollow)
		{
			Vector3 position = transform.position;
			Vector3 vector = targets[index].position + transform.rotation * positionOffset;
			if (xFollow)
			{
				position.x = vector.x;
			}
			if (yFollow)
			{
				position.y = vector.y;
			}
			if (zFollow)
			{
				position.z = vector.z;
			}
			transform.position = position;
		}
		if (rotationFollow)
		{
			transform.rotation = targets[index].rotation * Quaternion.Euler(rotationOffset);
		}
	}

	private void OnTargetsSetViaInspector()
	{
		int num = targets.Length;
		targetsPathToRoot = new string[num];
		targetsRootIdentify = new string[num];
		for (int i = 0; i < num; i++)
		{
			Transform transform = targets[i];
			BiologyAvatar componentInParent = transform.GetComponentInParent<BiologyAvatar>();
			if (componentInParent != null)
			{
				targetsPathToRoot[i] = componentInParent.transform.CalculateTransformPath(transform);
				targetsRootIdentify[i] = componentInParent.gameObject.name;
			}
			else
			{
				targetsPathToRoot[i] = "NULL";
				targetsRootIdentify[i] = "NULL";
			}
		}
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (targets == null)
		{
			return;
		}
		for (int i = 0; i < targets.Length; i++)
		{
			if ((bool)targets[i])
			{
				outSlots.Add(new StreamRefSlot
				{
					slot = i,
					target = targets[i]
				});
			}
		}
	}

	public void RestoreStreamRef(int slot, Transform newTarget)
	{
		if (targets != null && slot >= 0 && slot < targets.Length)
		{
			targets[slot] = newTarget;
		}
	}
}
