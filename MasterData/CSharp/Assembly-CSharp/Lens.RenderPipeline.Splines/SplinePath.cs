using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.Splines;

[AddComponentMenu("Spline/Spline Path", -100)]
[DisallowMultipleComponent]
public class SplinePath : MonoBehaviour
{
	public bool editorMode;

	public Spline data = new Spline();

	[SerializeField]
	private List<ISplineChange> drives;

	[Header("Debug")]
	public bool visable;

	[Min(0f)]
	public float normalLength;

	[Min(0f)]
	public float scaleLength;

	private bool IsScaled => transform.lossyScale != Vector3.one;

	public Matrix4x4 LocalToWorld => transform.localToWorldMatrix;

	public float PathLength => data.PathLength();

	public float GetScale(float t)
	{
		return data.GetBakeScale(t);
	}

	public Vector3 GetPosition(float t, bool wordSpace = true)
	{
		Vector3 vector = data.GetBakePoint(t);
		if (wordSpace)
		{
			vector = transform.TransformPoint(vector);
		}
		return vector;
	}

	public Vector3 GetEulerAngle(float t)
	{
		return data.GetBakeRot(t);
	}

	public Quaternion GetRotation(float t, bool wordSpace = true)
	{
		Vector3 forward = GetForward(t);
		Quaternion quaternion = Quaternion.Euler(data.GetBakeRot(t));
		quaternion = Quaternion.LookRotation(forward, quaternion * Vector3.up);
		if (wordSpace)
		{
			quaternion = transform.localToWorldMatrix.rotation * quaternion;
		}
		return quaternion;
	}

	public Vector3 GetForward(float t)
	{
		return data.GetBakeForward(t);
	}

	public float GetFadeByDis(float dis, int resolution = 0)
	{
		if (resolution <= 0)
		{
			resolution = data.bakePoints.Count;
		}
		float num = 1f / (float)resolution * 0.5f;
		float num2 = 0f;
		for (float num3 = 0f; num3 < 1f; num3 += num)
		{
			float bakeDis = data.GetBakeDis(num3);
			if (num2 <= dis && dis <= bakeDis)
			{
				return num3;
			}
			num2 = bakeDis;
		}
		return 1f;
	}

	public void RebakeOptimize()
	{
		if (data.optimize)
		{
			int count = data.bakePoints.Count;
			int count2 = data.bakePoints.Count;
			float disFromStart = data.bakePoints.get_Item(count2 - 1).disFromStart;
			float num = disFromStart / (float)count;
			List<BakeNode> list = new List<BakeNode>();
			float num2 = 0f;
			for (float num3 = 0f; num3 <= disFromStart; num3 += num)
			{
				float fadeByDis = GetFadeByDis(num3, count);
				BakeNode item = new BakeNode
				{
					point = GetPosition(fadeByDis, wordSpace: false),
					rotate = GetEulerAngle(fadeByDis),
					disFromStart = num2
				};
				num2 += num;
				list.Add(item);
			}
			data.bakePoints = list;
		}
	}

	public void AddDrives(ISplineChange drive)
	{
		if (drives == null)
		{
			drives = new List<ISplineChange>(4);
		}
		if (drive != null && !drives.Contains(drive))
		{
			drives.Add(drive);
		}
	}

	public void Remove(ISplineChange drive)
	{
		if (drives != null && drives.Contains(drive))
		{
			drives.Remove(drive);
		}
	}

	public void UpdateDrives()
	{
		if (drives == null)
		{
			return;
		}
		foreach (ISplineChange drife in drives)
		{
			drife?.OnSplineChange();
		}
	}
}
