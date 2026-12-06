using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class KW_Buoyancy : MonoBehaviour
{
	public enum NJFCALEDCHC
	{
		Collider,
		Mesh
	}

	public NJFCALEDCHC VolumeSource = NJFCALEDCHC.Mesh;

	public Transform OvverideCenterOfMass;

	[Range(100f, 1000f)]
	public float Density = 450f;

	[Range(1f, 6f)]
	public int SlicesPerAxisX = 2;

	[Range(1f, 6f)]
	public int SlicesPerAxisY = 2;

	[Range(1f, 6f)]
	public int SlicesPerAxisZ = 2;

	public bool isConcave;

	[Range(2f, 32f)]
	public int VoxelsLimit = 16;

	public float AngularDrag = 0.25f;

	public float Drag = 0.25f;

	[Range(0f, 1f)]
	public float NormalForce = 0.2f;

	public bool DebugForces;

	private const float NDIJCDKJJHE = 0.1f;

	private const float NDEDKGDJGGJ = 1000f;

	private Vector3 JCKPEGFAJNK;

	private List<Vector3> KGNLDDNOGIA;

	private Vector3[] DLCFOOKJPPK;

	private bool BJNDONIIBPO;

	private List<Vector3[]> FEALJCHHPCC;

	private Rigidbody HCMFBIAELAO;

	private Collider AOBLGNMGPHH;

	private float JPNNDIIPMOM;

	private static bool GDLCDPIDGEG(Collider EPCMFJADIGC, Vector3 PDHMIFOADMN)
	{
		Vector3[] array = new Vector3[6]
		{
			Vector3.up,
			Vector3.down,
			Vector3.left,
			Vector3.right,
			Vector3.forward,
			Vector3.back
		};
		foreach (Vector3 vector in array)
		{
			if (!EPCMFJADIGC.Raycast(new Ray(PDHMIFOADMN - vector * 1000f, vector), out var _, 1000f))
			{
				return false;
			}
		}
		return true;
	}

	private Bounds HBLIBIGPBBK()
	{
		Bounds result = default;
		if (VolumeSource == NJFCALEDCHC.Mesh)
		{
			return GetComponent<Renderer>().bounds;
		}
		if (VolumeSource == NJFCALEDCHC.Collider)
		{
			MeshCollider component = GetComponent<MeshCollider>();
			if (component != null)
			{
				return component.sharedMesh.bounds;
			}
			return GetComponent<Collider>().bounds;
		}
		return result;
	}

	private static void MOPHPCCAPEC(IList<Vector3> JPFCMHEDDEJ, out int FNAOEBKCKEC, out int MFOMCCDGJJE)
	{
		float num = float.MaxValue;
		float num2 = float.MinValue;
		FNAOEBKCKEC = 0;
		MFOMCCDGJJE = 1;
		for (int i = 0; i < JPFCMHEDDEJ.Count - 1; i++)
		{
			for (int j = i + 1; j < JPFCMHEDDEJ.Count; j++)
			{
				float num3 = Vector3.Distance(JPFCMHEDDEJ.get_Item(i), JPFCMHEDDEJ.get_Item(j));
				if (num3 < num)
				{
					num = num3;
					FNAOEBKCKEC = i;
					MFOMCCDGJJE = j;
				}
				if (num3 > num2)
				{
					num2 = num3;
				}
			}
		}
	}

	private void OnEnable()
	{
		LGAKJCFHAAN.KKBHOLKPOBE(this);
		FEALJCHHPCC = new List<Vector3[]>();
		HCMFBIAELAO = GetComponent<Rigidbody>();
		AOBLGNMGPHH = GetComponent<Collider>();
		Quaternion rotation = transform.rotation;
		Vector3 position = transform.position;
		transform.rotation = Quaternion.identity;
		transform.position = Vector3.zero;
		Bounds bounds = AOBLGNMGPHH.bounds;
		JPNNDIIPMOM = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
		BJNDONIIBPO = GetComponent<MeshCollider>() != null;
		if ((bool)OvverideCenterOfMass)
		{
			HCMFBIAELAO.centerOfMass = transform.InverseTransformPoint(OvverideCenterOfMass.transform.position);
		}
		HCMFBIAELAO.angularDrag = AngularDrag;
		HCMFBIAELAO.drag = Drag;
		KGNLDDNOGIA = MKAHCCPDGAC(BJNDONIIBPO && isConcave);
		DLCFOOKJPPK = new Vector3[KGNLDDNOGIA.Count];
		transform.rotation = rotation;
		transform.position = position;
		float num = HCMFBIAELAO.mass / Density;
		CJMGAEJNBNC(KGNLDDNOGIA, VoxelsLimit);
		float y = 1000f * Mathf.Abs(Physics.gravity.y) * num;
		JCKPEGFAJNK = new Vector3(0f, y, 0f) / KGNLDDNOGIA.Count;
	}

	private List<Vector3> MKAHCCPDGAC(bool BFGODCGFPGJ)
	{
		List<Vector3> list = new List<Vector3>(SlicesPerAxisX * SlicesPerAxisY * SlicesPerAxisZ);
		Bounds bounds = HBLIBIGPBBK();
		if (BFGODCGFPGJ)
		{
			MeshCollider component = GetComponent<MeshCollider>();
			bool convex = component.convex;
			component.convex = false;
			for (int i = 0; i < SlicesPerAxisX; i++)
			{
				for (int j = 0; j < SlicesPerAxisY; j++)
				{
					for (int k = 0; k < SlicesPerAxisZ; k++)
					{
						float x = bounds.min.x + bounds.size.x / (float)SlicesPerAxisX * (0.5f + (float)i);
						float y = bounds.min.y + bounds.size.y / (float)SlicesPerAxisY * (0.5f + (float)j);
						float z = bounds.min.z + bounds.size.z / (float)SlicesPerAxisZ * (0.5f + (float)k);
						Vector3 vector = transform.InverseTransformPoint(new Vector3(x, y, z));
						if (GDLCDPIDGEG(component, vector))
						{
							list.Add(vector);
						}
					}
				}
			}
			if (list.Count == 0)
			{
				list.Add(bounds.center);
			}
			component.convex = convex;
		}
		else
		{
			for (int l = 0; l < SlicesPerAxisX; l++)
			{
				for (int m = 0; m < SlicesPerAxisY; m++)
				{
					for (int n = 0; n < SlicesPerAxisZ; n++)
					{
						float x2 = bounds.min.x + bounds.size.x / (float)SlicesPerAxisX * (0.5f + (float)l);
						float y2 = bounds.min.y + bounds.size.y / (float)SlicesPerAxisY * (0.5f + (float)m);
						float z2 = bounds.min.z + bounds.size.z / (float)SlicesPerAxisZ * (0.5f + (float)n);
						Vector3 item = transform.InverseTransformPoint(new Vector3(x2, y2, z2));
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	private void FixedUpdate()
	{
		WaterSystem waterSystem = LGAKJCFHAAN.DBDKDPLJKEF();
		if (waterSystem == null)
		{
			return;
		}
		if (DebugForces)
		{
			FEALJCHHPCC.Clear();
		}
		for (int i = 0; i < KGNLDDNOGIA.Count; i++)
		{
			Vector3 vector = transform.TransformPoint(KGNLDDNOGIA.get_Item(i));
			Vector3? vector2 = waterSystem.JJMOIFLMCJE(vector);
			Vector3 zero = Vector3.zero;
			if (vector2.HasValue)
			{
				Vector3 value = vector2.Value;
				Vector3 vector3 = -HCMFBIAELAO.GetPointVelocity(vector) * 0.1f * HCMFBIAELAO.mass;
				float num = value.y - vector.y;
				if (num > 1f)
				{
					num = 1f;
				}
				else if (num < 0f)
				{
					num = 0f;
					vector3 *= 0.2f;
				}
				zero = vector3 + Mathf.Sqrt(num) * JCKPEGFAJNK;
				Vector3 value2 = waterSystem.JJMOIFLMCJE(value + new Vector3(0.25f, 0f, 0f)).Value;
				Vector3 normalized = Vector3.Cross(waterSystem.JJMOIFLMCJE(value + new Vector3(0f, 0f, 0.25f)).Value - value, value2 - value).normalized;
				zero.x += normalized.x * NormalForce * HCMFBIAELAO.mass;
				zero.z += normalized.z * NormalForce * HCMFBIAELAO.mass;
				DLCFOOKJPPK[i] = zero;
			}
			else
			{
				zero = DLCFOOKJPPK[i];
			}
			HCMFBIAELAO.AddForceAtPosition(zero, vector);
			if (DebugForces)
			{
				FEALJCHHPCC.Add(new Vector3[2] { vector, zero });
			}
		}
	}

	private static void CJMGAEJNBNC(IList<Vector3> JPFCMHEDDEJ, int GEHEJEKGCGI)
	{
		if (JPFCMHEDDEJ.Count > 2 && GEHEJEKGCGI >= 2)
		{
			while (JPFCMHEDDEJ.Count > GEHEJEKGCGI)
			{
				MOPHPCCAPEC(JPFCMHEDDEJ, out var FNAOEBKCKEC, out var MFOMCCDGJJE);
				Vector3 item = (JPFCMHEDDEJ.get_Item(FNAOEBKCKEC) + JPFCMHEDDEJ.get_Item(MFOMCCDGJJE)) * 0.5f;
				JPFCMHEDDEJ.RemoveAt(MFOMCCDGJJE);
				JPFCMHEDDEJ.RemoveAt(FNAOEBKCKEC);
				JPFCMHEDDEJ.Add(item);
			}
		}
	}

	private void OnDisable()
	{
		LGAKJCFHAAN.JLANPAJKNEK(this);
	}

	private void OnDrawGizmos()
	{
		if (!DebugForces || KGNLDDNOGIA == null || FEALJCHHPCC == null)
		{
			return;
		}
		float num = 0.02f * JPNNDIIPMOM;
		Gizmos.color = Color.yellow;
		foreach (Vector3 kGNLDDNOGIum in KGNLDDNOGIA)
		{
			Gizmos.DrawCube(transform.TransformPoint(kGNLDDNOGIum), new Vector3(num, num, num));
		}
		Gizmos.color = Color.cyan;
		foreach (Vector3[] item in FEALJCHHPCC)
		{
			Gizmos.DrawCube(item[0], new Vector3(num, num, num));
			Gizmos.DrawRay(item[0], item[1] / HCMFBIAELAO.mass * JPNNDIIPMOM * 0.25f);
		}
	}
}
