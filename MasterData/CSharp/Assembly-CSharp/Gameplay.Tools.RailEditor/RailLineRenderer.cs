using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.RenderPipeline.Splines;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

public class RailLineRenderer : MonoBehaviour
{
	public bool editorMode;

	public List<Vector3> controlPoints;

	public List<Quaternion> rotationList;

	public bool isClosed;

	private Spline data = new Spline();

	public LineRenderer lineRenderer;

	[Header("Debug")]
	public bool visible;

	[Min(0f)]
	public float normalLength;

	[Min(0f)]
	public float scaleLength;

	public Spline SplineData => data;

	private bool IsScaled => transform.lossyScale != Vector3.one;

	public Matrix4x4 LocalToWorld => transform.localToWorldMatrix;

	public float PathLength => data.PathLength();

	public void AddLineRenderer()
	{
		this.lineRenderer = gameObject.GetOrAddComponent<LineRenderer>();
		this.lineRenderer.useWorldSpace = false;
		this.lineRenderer.numCapVertices = 4;
		LineRenderer lineRenderer = this.lineRenderer;
		if ((object)lineRenderer.sharedMaterial == null)
		{
			Material material = (lineRenderer.sharedMaterial = new Material(Shader.Find("Lens Render Pipeline/Standard/Particles/Lit")));
		}
		this.lineRenderer.startWidth = 1f;
		this.lineRenderer.endWidth = 1f;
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

	public void UpdateLine()
	{
		List<Vector3> list = new List<Vector3>();
		if (data == null || controlPoints.Count == 0)
		{
			return;
		}
		if (lineRenderer == null)
		{
			AddLineRenderer();
		}
		data.controlPoints.Clear();
		for (int i = 0; i < controlPoints.Count; i++)
		{
			data.controlPoints.Add(new Node
			{
				point = controlPoints.get_Item(i),
				Rot = rotationList.get_Item(i),
				scale = 1f
			});
		}
		data.type = SplineType.CentripetalCatmullRom;
		data.close = isClosed;
		data.Rebake();
		lineRenderer.positionCount = data.bakePoints.Count;
		foreach (BakeNode bakePoint in data.bakePoints)
		{
			list.Add(bakePoint.point);
		}
		lineRenderer.SetPositions(list.ToArray());
	}
}
