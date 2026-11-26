using System;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessDynaItemApplyData
{
	public GameObject ItemPrefab;

	public AnimationClip AnimClip;

	public bool BindTargetChild;

	public string BindNodePath;

	public Vector3 PositionOffset = Vector3.zero;

	public Vector3 RotationOffset = Vector3.zero;

	public bool IsValid()
	{
		return ItemPrefab != null;
	}
}
