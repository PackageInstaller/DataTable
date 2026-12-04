using System;
using UnityEngine;

namespace Koenigz.PerfectCulling;

public class PerfectCullingAlwaysIncludeVolume : MonoBehaviour, CustomHandle.IResizableByHandle
{
	private static readonly Bounds UniformBounds = new Bounds(Vector3.zero, Vector3.one);

	[SerializeField]
	public Vector3 volumeSize = Vector3.one;

	[SerializeField]
	public PerfectCullingBakingBehaviour[] restrictToBehaviours = Array.Empty<PerfectCullingBakingBehaviour>();

	public Bounds volumeIncludeBounds
	{
		get
		{
			return new Bounds(transform.position, volumeSize);
		}
		set
		{
			transform.position = value.center;
			volumeSize = new Vector3(Mathf.Max(1f, value.size.x), Mathf.Max(1f, value.size.y), Mathf.Max(1f, value.size.z));
		}
	}

	public Vector3 HandleSized
	{
		get
		{
			return volumeIncludeBounds.size;
		}
		set
		{
			volumeIncludeBounds = new Bounds(transform.position, value);
		}
	}

	public bool IsPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
	{
		if (restrictToBehaviours.Length != 0 && Array.IndexOf(restrictToBehaviours, bakingBehaviour) < 0)
		{
			return false;
		}
		Transform transform = base.transform;
		Vector3 vector = Quaternion.Inverse(transform.rotation) * (transform.position - pos);
		Vector3 extents = volumeIncludeBounds.extents;
		vector.x *= 1f / extents.x;
		vector.y *= 1f / extents.y;
		vector.z *= 1f / extents.z;
		if (vector.x <= 1f && vector.x >= -1f && vector.y <= 1f && vector.y >= -1f && vector.z <= 1f)
		{
			return vector.z >= -1f;
		}
		return false;
	}
}
