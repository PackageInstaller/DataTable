using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemTranslatePathPoint
{
	public bool useReferenceTransform;

	public Transform referenceTransform;

	public Vector3 localPosition;

	private void CreateReferenceTransform()
	{
	}

	public Vector3 GetTargetPosition(Transform rootTransform = null)
	{
		if (useReferenceTransform && referenceTransform != null)
		{
			if (rootTransform != null)
			{
				return rootTransform.InverseTransformPoint(referenceTransform.position);
			}
			return referenceTransform.localPosition;
		}
		return localPosition;
	}

	private bool ShouldShowCreateReferenceTransformButton()
	{
		if (useReferenceTransform)
		{
			return referenceTransform == null;
		}
		return false;
	}

	private void RecordCurrentLocalPosition()
	{
	}
}
