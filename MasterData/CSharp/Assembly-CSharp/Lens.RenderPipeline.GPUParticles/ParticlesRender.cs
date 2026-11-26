using Gameplay.World.MonoUpdateHostManager;
using UnityEngine;

namespace Lens.RenderPipeline.GPUParticles;

public abstract class ParticlesRender : MonoManualUpdate
{
	private Camera cam;

	private Plane[] planes;

	public virtual void OnInit()
	{
		planes = new Plane[6];
	}

	public virtual void OnRelease()
	{
	}

	private void Awake()
	{
		OnInit();
	}

	private void OnDestroy()
	{
		OnRelease();
		planes = null;
		cam = null;
	}

	public void Draw(Mesh mesh, Material mat, Bounds bound, int count, int subMesh = 0)
	{
		if (count > 0)
		{
			Graphics.DrawMeshInstancedProcedural(mesh, subMesh, mat, bound, count);
		}
	}

	public bool CheckCulling(Bounds bounds)
	{
		if (cam == null)
		{
			cam = Camera.main;
			return false;
		}
		if (planes == null)
		{
			return false;
		}
		GeometryUtility.CalculateFrustumPlanes(cam, planes);
		return !GeometryUtility.TestPlanesAABB(planes, bounds);
	}

	public float WorldToScreenSize2(Bounds bounds)
	{
		if (cam == null)
		{
			cam = Camera.main;
			return 1f;
		}
		Vector3 vector = cam.WorldToScreenPoint(bounds.min);
		Vector3 vector2 = cam.WorldToScreenPoint(bounds.max);
		vector.x -= cam.pixelRect.x;
		vector.y -= cam.pixelRect.y;
		vector2.x -= cam.pixelRect.x;
		vector2.y -= cam.pixelRect.y;
		return Mathf.Abs((vector2.y - vector.y) / (float)cam.pixelHeight);
	}

	public float WorldToScreenSize(Bounds bounds)
	{
		if (cam == null)
		{
			cam = Camera.main;
			return 1f;
		}
		Vector3 center = bounds.center;
		Vector3 extents = bounds.extents;
		Vector2 lhs = cam.WorldToScreenPoint(new Vector3(center.x - extents.x, center.y - extents.y, center.z - extents.z));
		Vector2 rhs = cam.WorldToScreenPoint(new Vector3(center.x + extents.x, center.y - extents.y, center.z - extents.z));
		Vector2 rhs2 = cam.WorldToScreenPoint(new Vector3(center.x - extents.x, center.y - extents.y, center.z + extents.z));
		Vector2 rhs3 = cam.WorldToScreenPoint(new Vector3(center.x + extents.x, center.y - extents.y, center.z + extents.z));
		Vector2 rhs4 = cam.WorldToScreenPoint(new Vector3(center.x - extents.x, center.y + extents.y, center.z - extents.z));
		Vector2 rhs5 = cam.WorldToScreenPoint(new Vector3(center.x + extents.x, center.y + extents.y, center.z - extents.z));
		Vector2 rhs6 = cam.WorldToScreenPoint(new Vector3(center.x - extents.x, center.y + extents.y, center.z + extents.z));
		_ = (Vector2)cam.WorldToScreenPoint(new Vector3(center.x + extents.x, center.y + extents.y, center.z + extents.z));
		Vector2 vector = Vector2.Min(lhs, rhs);
		Vector2 vector2 = Vector2.Max(lhs, rhs);
		Vector2 lhs2 = vector;
		Vector2 lhs3 = vector2;
		vector = Vector2.Min(lhs2, rhs2);
		Vector2 vector3 = Vector2.Max(lhs3, rhs2);
		lhs2 = vector;
		lhs3 = vector3;
		vector = Vector2.Min(lhs2, rhs3);
		Vector2 vector4 = Vector2.Max(lhs3, rhs3);
		lhs2 = vector;
		lhs3 = vector4;
		vector = Vector2.Min(lhs2, rhs4);
		Vector2 vector5 = Vector2.Max(lhs3, rhs4);
		lhs2 = vector;
		lhs3 = vector5;
		vector = Vector2.Min(lhs2, rhs5);
		Vector2 vector6 = Vector2.Max(lhs3, rhs5);
		lhs2 = vector;
		lhs3 = vector6;
		vector = Vector2.Min(lhs2, rhs6);
		Vector2 vector7 = Vector2.Max(lhs3, rhs6);
		lhs2 = vector;
		lhs3 = vector7;
		Rect rect = new Rect(lhs2.x, lhs2.y, lhs3.x - lhs2.x, lhs3.y - lhs2.y);
		float a = rect.size.x / (float)cam.pixelWidth;
		float b = rect.size.y / (float)cam.pixelHeight;
		return Mathf.Max(a, b);
	}
}
