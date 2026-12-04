using System;
using UnityEngine;

namespace Koenigz.PerfectCulling;

public class BakeOcclusionArea : MonoBehaviour, CustomHandle.IResizableByHandle
{
	[SerializeField]
	public Vector3 volumeSize = Vector3.one;

	[SerializeField]
	public PerfectCullingBakingBehaviour[] restrictToBehaviours = Array.Empty<PerfectCullingBakingBehaviour>();

	public Bounds volumeExcludeBounds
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
			return volumeExcludeBounds.size;
		}
		set
		{
			volumeExcludeBounds = new Bounds(transform.position, value);
		}
	}

	public bool IntersectsWithBox(Vector3 boxCenter, Vector3 boxSize)
	{
		Vector3 vector = transform.InverseTransformPoint(boxCenter);
		Vector3 vector2 = volumeSize * 0.5f;
		Vector3 vector3 = boxSize * 0.5f;
		Vector3[] array = new Vector3[8]
		{
			new Vector3(vector.x - vector3.x, vector.y - vector3.y, vector.z - vector3.z),
			new Vector3(vector.x + vector3.x, vector.y - vector3.y, vector.z - vector3.z),
			new Vector3(vector.x - vector3.x, vector.y + vector3.y, vector.z - vector3.z),
			new Vector3(vector.x + vector3.x, vector.y + vector3.y, vector.z - vector3.z),
			new Vector3(vector.x - vector3.x, vector.y - vector3.y, vector.z + vector3.z),
			new Vector3(vector.x + vector3.x, vector.y - vector3.y, vector.z + vector3.z),
			new Vector3(vector.x - vector3.x, vector.y + vector3.y, vector.z + vector3.z),
			new Vector3(vector.x + vector3.x, vector.y + vector3.y, vector.z + vector3.z)
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 vector4 = array[i];
			if (Mathf.Abs(vector4.x) <= vector2.x && Mathf.Abs(vector4.y) <= vector2.y && Mathf.Abs(vector4.z) <= vector2.z)
			{
				return true;
			}
		}
		return false;
	}

	private bool LineIntersectsBox(Vector3 lineStart, Vector3 lineEnd, Vector3 boxCenter, Vector3 boxHalfSize)
	{
		Vector3 vector = lineEnd - lineStart;
		Vector3 vector2 = -boxHalfSize;
		Vector3 vector3 = boxHalfSize;
		float num = float.NegativeInfinity;
		float num2 = float.PositiveInfinity;
		for (int i = 0; i < 3; i++)
		{
			if (Mathf.Approximately(vector.get_Item(i), 0f))
			{
				if (lineStart.get_Item(i) < vector2.get_Item(i) || lineStart.get_Item(i) > vector3.get_Item(i))
				{
					return false;
				}
				continue;
			}
			float num3 = 1f / vector.get_Item(i);
			float num4 = (vector2.get_Item(i) - lineStart.get_Item(i)) * num3;
			float num5 = (vector3.get_Item(i) - lineStart.get_Item(i)) * num3;
			if (num4 > num5)
			{
				float num6 = num5;
				float num7 = num4;
				num4 = num6;
				num5 = num7;
			}
			num = Mathf.Max(num, num4);
			num2 = Mathf.Min(num2, num5);
			if (num > num2)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
	{
		if (restrictToBehaviours.Length != 0 && Array.IndexOf(restrictToBehaviours, bakingBehaviour) < 0)
		{
			return false;
		}
		Transform transform = base.transform;
		Vector3 vector = Quaternion.Inverse(transform.rotation) * (transform.position - pos);
		Vector3 extents = volumeExcludeBounds.extents;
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
