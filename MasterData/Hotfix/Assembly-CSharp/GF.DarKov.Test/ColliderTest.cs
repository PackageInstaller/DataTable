using System.Collections.Generic;
using UnityEngine;
using VirtualPhysic.DebugTools;

namespace GF.DarKov.Test;

public class ColliderTest : MonoBehaviour
{
	private class NDOPCDDMPJK
	{
		public int GPNEDNDNELJ;

		public Vector2[] OIIJCLGOLKF = new Vector2[3];

		public Vector3[] IKKDMMPBHEL = new Vector3[3];
	}

	public Transform point;

	public BoxCollider boxCollider1;

	public BoxCollider boxCollider2;

	public Transform lineStart;

	public Transform lineEnd;

	public ColliderDebug colliderDebug1;

	public ColliderDebug colliderDebug2;

	public JJHIGFGHGMP shape;

	public Vector3 colliderSize;

	public MeshFilter meshFilter;

	private NAMKBDCJGIM JFIFKFPKEHF;

	private Vector3[] KEDNEINCKEB = new Vector3[2];

	private Vector2[] PMMKALIJFFB = new Vector2[3];

	private HashSet<NDOPCDDMPJK> AMOCFBDIGIE = new HashSet<NDOPCDDMPJK>();

	private bool MEDGFHHKFGJ;

	private bool JLNJLBHCKGL;

	private Mesh GFODHDLNLKL;

	private Vector3 HAGPCJOOKBH;

	private void OnDrawGizmos()
	{
		if (lineStart != null && lineEnd != null)
		{
			Debug.DrawLine(lineStart.position, lineEnd.position);
		}
		if (colliderSize != Vector3.zero)
		{
			if (HAGPCJOOKBH != colliderSize)
			{
				HAGPCJOOKBH = colliderSize;
				LAPNMCKOFOK.LOHCPJMDIFG(shape, Vector3.zero, HAGPCJOOKBH, ref GFODHDLNLKL, 12);
			}
			Gizmos.DrawWireMesh(GFODHDLNLKL, transform.position, transform.rotation);
		}
	}

	private bool OLKBNJGGEAD(Vector2[] ACCGGGPIHAM, Vector2[] FMDHHEJLPML)
	{
		for (int i = 0; i < 3; i++)
		{
			if (ACCGGGPIHAM[i].x > FMDHHEJLPML[i].y || ACCGGGPIHAM[i].y < FMDHHEJLPML[i].x)
			{
				return false;
			}
		}
		return true;
	}

	private void OnEnable()
	{
		if (point == null)
		{
			point = DOCFOIHOPJA("point", Color.red);
		}
		if (lineStart == null)
		{
			lineStart = DOCFOIHOPJA("line0", Color.green);
		}
		if (lineEnd == null)
		{
			lineEnd = DOCFOIHOPJA("line1", Color.cyan);
		}
	}

	private void HLCCIKPCJNC()
	{
		if (JFIFKFPKEHF != null && !(colliderDebug1 == null) && !(colliderDebug2 == null))
		{
			bool flag = false;
			if (!colliderDebug1.is2D && !colliderDebug2.is2D)
			{
				flag = JFIFKFPKEHF.DNNAFAGLMKF(colliderDebug1.transform.localToWorldMatrix, colliderDebug1.transform.worldToLocalMatrix, colliderDebug1.shape3D, colliderDebug1.center, colliderDebug1.size, colliderDebug2.transform.localToWorldMatrix, colliderDebug2.transform.worldToLocalMatrix, colliderDebug2.shape3D, colliderDebug2.center, colliderDebug2.size);
			}
			if (!JLNJLBHCKGL || MEDGFHHKFGJ != flag)
			{
				Color color = (flag ? Color.red : Color.white);
				colliderDebug1.color = color;
				colliderDebug2.color = color;
				MEDGFHHKFGJ = flag;
				JLNJLBHCKGL = true;
			}
		}
	}

	private void Awake()
	{
		JFIFKFPKEHF = new NAMKBDCJGIM();
		if (meshFilter != null && meshFilter.sharedMesh != null)
		{
			int num = meshFilter.sharedMesh.triangles.Length / 3;
			for (int i = 0; i < num; i++)
			{
				NDOPCDDMPJK nDOPCDDMPJK = new NDOPCDDMPJK();
				nDOPCDDMPJK.GPNEDNDNELJ = i;
				nDOPCDDMPJK.IKKDMMPBHEL[0] = meshFilter.sharedMesh.vertices[meshFilter.sharedMesh.triangles[i * 3]];
				nDOPCDDMPJK.IKKDMMPBHEL[1] = meshFilter.sharedMesh.vertices[meshFilter.sharedMesh.triangles[i * 3 + 1]];
				nDOPCDDMPJK.IKKDMMPBHEL[2] = meshFilter.sharedMesh.vertices[meshFilter.sharedMesh.triangles[i * 3 + 2]];
				LAPNMCKOFOK.FBEPBOAODPF(ref nDOPCDDMPJK.OIIJCLGOLKF, nDOPCDDMPJK.IKKDMMPBHEL);
				AMOCFBDIGIE.Add(nDOPCDDMPJK);
			}
		}
	}

	private unsafe Transform DOCFOIHOPJA(string LOFOELMBDBM, Color DEMILDDLMBN)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xF8*/;
		}
		if (/*Error near IL_004b: Stack underflow*/ >= /*Error near IL_004b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_004c: Stack underflow*/;
		/*Error near IL_004c: stloc 2 (out-of-bounds)*/;
		if (/*Error near IL_004f: Stack underflow*/ < /*Error near IL_004f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0050: Stack underflow*// /*Error near IL_0050: Stack underflow*/;
		/*Error near IL_0050: Unknown opcode: 0xF4*/;
	}

	private void Update()
	{
		HLCCIKPCJNC();
		if (lineStart == null || lineEnd == null || point == null)
		{
			return;
		}
		Debug.DrawLine(lineStart.position, lineEnd.position, Color.green);
		if (boxCollider1 != null && boxCollider2 != null)
		{
			Vector3 CDDENBGIPKG = Vector3.zero;
			if (JFIFKFPKEHF.DIGFCGFIGAD(boxCollider1.transform.localToWorldMatrix, boxCollider1.transform.worldToLocalMatrix, boxCollider1.center, boxCollider1.size, boxCollider2.transform.localToWorldMatrix, boxCollider2.transform.worldToLocalMatrix, boxCollider2.center, boxCollider2.size, ref CDDENBGIPKG))
			{
				point.gameObject.SetActive(value: true);
				point.position = CDDENBGIPKG;
			}
			else
			{
				point.gameObject.SetActive(value: false);
			}
		}
		if (!(lineStart != null) || !(lineEnd != null))
		{
			return;
		}
		KEDNEINCKEB[0] = lineStart.position;
		KEDNEINCKEB[1] = lineEnd.position;
		if (colliderSize != Vector3.zero)
		{
			Vector3 CDDENBGIPKG2 = Vector3.zero;
			if (shape == JJHIGFGHGMP.Cylinder)
			{
				if (JFIFKFPKEHF.FPIPGNFJIBE(KEDNEINCKEB, transform.localToWorldMatrix, transform.worldToLocalMatrix, Vector3.zero, colliderSize, ref CDDENBGIPKG2, DFKJDLMOJEB: true))
				{
					point.gameObject.SetActive(value: true);
					point.position = CDDENBGIPKG2;
				}
				else
				{
					point.gameObject.SetActive(value: false);
				}
			}
			else if (shape == JJHIGFGHGMP.Cube)
			{
				if (JFIFKFPKEHF.AOMHBJMBCFA(KEDNEINCKEB, transform.localToWorldMatrix, transform.worldToLocalMatrix, Vector3.zero, colliderSize, ref CDDENBGIPKG2))
				{
					point.gameObject.SetActive(value: true);
					point.position = CDDENBGIPKG2;
				}
				else
				{
					point.gameObject.SetActive(value: false);
				}
			}
		}
		if (!(meshFilter != null))
		{
			return;
		}
		Vector3 CDDENBGIPKG3 = Vector3.zero;
		if (JFIFKFPKEHF.IIIDKLDAFGI(KEDNEINCKEB, meshFilter.sharedMesh.vertices, meshFilter.sharedMesh.triangles, ref CDDENBGIPKG3))
		{
			point.gameObject.SetActive(value: true);
			point.position = CDDENBGIPKG3;
		}
		else
		{
			point.gameObject.SetActive(value: false);
		}
		if (AMOCFBDIGIE == null)
		{
			return;
		}
		LAPNMCKOFOK.FBEPBOAODPF(ref PMMKALIJFFB, KEDNEINCKEB);
		foreach (NDOPCDDMPJK item in AMOCFBDIGIE)
		{
			if (OLKBNJGGEAD(PMMKALIJFFB, item.OIIJCLGOLKF))
			{
				JFIFKFPKEHF.OGPLFGFCIEN(KEDNEINCKEB, item.IKKDMMPBHEL, ref CDDENBGIPKG3);
			}
		}
	}
}
