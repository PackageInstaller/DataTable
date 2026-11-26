using AK.Wwise;
using UnityEngine;
using UnityEngine.ProBuilder;

namespace Lens.Gameplay.RefLibs.Criware;

public class SoundArea : MonoBehaviour
{
	public enum AreaType
	{
		Point,
		Box,
		Line,
		Plane,
		PolyShape
	}

	public WwiseSource[] sources = new WwiseSource[0];

	[HideInInspector]
	public AreaType areaType;

	[HideInInspector]
	public Vector3 point1V3;

	[HideInInspector]
	public Vector3 point2V3;

	[HideInInspector]
	public Vector3 sizeV3;

	[HideInInspector]
	public Vector3[] pointV3s;

	[HideInInspector]
	public float height;

	[HideInInspector]
	public Mesh areaMesh;

	[HideInInspector]
	public Color randomColor;

	private void Start()
	{
		RefreshChildSource();
	}

	public void RefreshChildSource()
	{
		if (areaType == AreaType.PolyShape)
		{
			PolyShape component = GetComponent<PolyShape>();
			pointV3s = new Vector3[component.controlPoints.Count];
			for (int i = 0; i < component.controlPoints.Count; i++)
			{
				pointV3s[i] = component.controlPoints.get_Item(i);
			}
			height = component.extrude;
		}
		sources = GetComponentsInChildren<WwiseSource>();
	}

	public void RandomColor()
	{
		randomColor = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f), 0.7f);
	}

	public Vector3 GetAreaClosestPoint(Vector3 position, Quaternion rotation, Vector3 listenerPos)
	{
		if (areaType == AreaType.Point)
		{
			return position;
		}
		Vector3 vector = Vector3.zero;
		Vector3 pointTarget = Quaternion.Inverse(rotation) * (listenerPos - position);
		switch (areaType)
		{
		case AreaType.Line:
			vector = SoundAreaUtility.GetClosestPointOfLine(point1V3, point2V3, pointTarget);
			break;
		case AreaType.Box:
			vector = SoundAreaUtility.GetClosestPointOfBox(sizeV3, pointTarget);
			break;
		case AreaType.Plane:
			vector = SoundAreaUtility.GetClosestPointOfPlane(sizeV3, pointTarget);
			break;
		case AreaType.PolyShape:
			vector = SoundAreaUtility.GetClosestPointOfPolygon(pointV3s, height, pointTarget);
			break;
		}
		return position + rotation * vector;
	}

	public void SetType(AreaType soundType)
	{
		areaType = soundType;
		areaMesh = null;
		RandomColor();
		switch (soundType)
		{
		case AreaType.Line:
			point1V3 = Vector3.zero;
			point2V3 = Vector3.zero;
			break;
		case AreaType.Box:
			sizeV3 = Vector3.one;
			SetGizmoMesh(PrimitiveType.Cube);
			break;
		case AreaType.Point:
			SetGizmoMesh(PrimitiveType.Sphere);
			break;
		case AreaType.Plane:
			sizeV3 = new Vector3(1f, 1f, 0f);
			SetGizmoMesh(PrimitiveType.Plane);
			break;
		case AreaType.PolyShape:
			break;
		}
	}

	public void OnGizmosGUI(Vector3 position, Quaternion rotation)
	{
		Color color = Gizmos.color;
		Gizmos.color = randomColor;
		switch (areaType)
		{
		case AreaType.Line:
			Gizmos.DrawLine(rotation * point1V3 + position, rotation * point2V3 + position);
			break;
		case AreaType.Box:
			if (areaMesh == null)
			{
				SetGizmoMesh(PrimitiveType.Cube);
			}
			Gizmos.DrawMesh(areaMesh, position, rotation, sizeV3);
			break;
		case AreaType.Plane:
			if (areaMesh == null)
			{
				SetGizmoMesh(PrimitiveType.Plane);
			}
			Gizmos.DrawMesh(areaMesh, position, rotation, new Vector3(sizeV3.x, 0f, sizeV3.y) / 10f);
			break;
		case AreaType.PolyShape:
			if (areaMesh == null)
			{
				SetGizmoMesh(PrimitiveType.Sphere);
			}
			Gizmos.DrawMesh(areaMesh, position, rotation, Vector3.one);
			break;
		}
		Gizmos.color = color;
	}

	private void SetGizmoMesh(PrimitiveType meshType)
	{
		GameObject gameObject = GameObject.CreatePrimitive(meshType);
		areaMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
		Object.DestroyImmediate(gameObject);
	}

	public void SetPolyShapeMesh(Mesh mesh)
	{
		areaMesh = mesh;
	}

	private void OnDrawGizmosSelected()
	{
	}

	public void Update()
	{
		WwiseSource[] array = sources;
		foreach (WwiseSource wwiseSource in array)
		{
			if (wwiseSource != null)
			{
				AkAudioListener defaultListener = AudioManager.GetDefaultListener();
				Vector3 listenerPos = ((defaultListener != null) ? defaultListener.transform.position : transform.position);
				Vector3 areaClosestPoint = GetAreaClosestPoint(transform.position, transform.rotation, listenerPos);
				wwiseSource.transform.position = areaClosestPoint;
			}
		}
	}
}
