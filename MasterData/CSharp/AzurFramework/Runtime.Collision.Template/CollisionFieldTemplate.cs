using System;
using System.Collections.Generic;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Unity.Mathematics;
using UnityEngine;

namespace Runtime.Collision.Template;

[ExecuteAlways]
public class CollisionFieldTemplate : MonoBehaviour, ICollisionFieldTrigger, ICollisionTrigger, ICollisionField, ICollisionComponent, IHandles
{
	public enum EShapeType
	{
		Box,
		Sphere,
		SphereXZ,
		PolygonXZ,
		Cylinder
	}

	private struct G2CircleXZ(G2Circle _circle) : ISDF, ISDF<float3>, IHandles
	{
		public G2Circle circle = _circle;

		public float SDF(float3 _position)
		{
			return circle.SDF(new float2(_position.x, _position.z));
		}

		public void DrawHandles()
		{
			circle.DrawHandles();
		}
	}

	private struct G2PolygonXZ(G2Polygon _polygon) : ISDF, ISDF<float3>, IHandles
	{
		public G2Polygon polygon = _polygon;

		public float SDF(float3 _position)
		{
			return polygon.SDF(new float2(_position.x, _position.z));
		}

		public void DrawHandles()
		{
			polygon.DrawHandles();
		}
	}

	public EShapeType m_ShapeType;

	[Foldout("m_ShapeType", new object[] { EShapeType.Box })]
	public GBox m_BoundsOS = GBox.kDefault;

	[Foldout("m_ShapeType", new object[] { EShapeType.Sphere })]
	public GSphere m_SphereOS = GSphere.kDefault;

	[Foldout("m_ShapeType", new object[] { EShapeType.SphereXZ })]
	public G2Circle m_CircleOS = G2Circle.kDefault;

	[Foldout("m_ShapeType", new object[] { EShapeType.PolygonXZ })]
	public G2Polygon m_PolygonOS = G2Polygon.kDefault;

	[Foldout("m_ShapeType", new object[] { EShapeType.Cylinder })]
	public GCylinder m_CylinderOS = GCylinder.kDefault;

	private ValueChecker<float3> m_PositionData = new ValueChecker<float3>(float.MinValue);

	public ECollisionMask kMask => ECollisionMask.Default;

	public ISDF m_ShapeWS { get; set; }

	public GBox m_BoundsWS { get; set; }

	public GSphere m_SphereWS { get; set; }

	[field: SerializeField]
	[field: Rename("m_Triggered")]
	[field: Readonly]
	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public HashSet<ICollisionProbe> m_TriggeredProbes { get; set; }

	private void OnEnable()
	{
		this.Register();
	}

	private void OnDisable()
	{
		this.UnRegister();
	}

	public void OnCollisionProbeEnter(ICollisionProbe _probe)
	{
		Debug.Log(string.Format("[{0}] {1} Probe Entered: {2}", "CollisionFieldTemplate", name, _probe), gameObject);
	}

	public void OnCollisionProbeExit(ICollisionProbe _probe)
	{
		Debug.Log(string.Format("[{0}] {1} Probe Exit: {2}", "CollisionFieldTemplate", name, _probe), gameObject);
	}

	private void OnValidate()
	{
		m_PositionData.Set(float.MinValue);
	}

	public void FieldTick(float _deltaTime)
	{
		if (m_PositionData.Check(transform.position))
		{
			switch (m_ShapeType)
			{
			case EShapeType.Box:
				this.UpdateField(m_BoundsOS + transform.position);
				break;
			case EShapeType.Sphere:
				this.UpdateField(m_SphereOS + transform.position);
				break;
			case EShapeType.SphereXZ:
			{
				G2CircleXZ sdfWS3 = new G2CircleXZ(m_CircleOS + ((float3)transform.position).xz);
				this.UpdateField(sdfWS3, sdfWS3.circle.GetBoundingBox().To3XZ(30f));
				break;
			}
			case EShapeType.PolygonXZ:
			{
				G2PolygonXZ sdfWS2 = new G2PolygonXZ(m_PolygonOS + ((float3)transform.position).xz);
				this.UpdateField(sdfWS2, sdfWS2.polygon.GetBoundingBox().To3XZ(30f));
				break;
			}
			case EShapeType.Cylinder:
			{
				GCylinder sdfWS = m_CylinderOS + transform.position;
				this.UpdateField(sdfWS);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}
}
