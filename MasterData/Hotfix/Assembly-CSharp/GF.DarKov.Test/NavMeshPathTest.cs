using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace GF.DarKov.Test;

public class NavMeshPathTest : MonoBehaviour
{
	private const int HCKPGECEOFK = 9;

	public Transform point;

	public Transform lineStart;

	public Transform lineEnd;

	public bool navMeshTest;

	private NavMeshPath JDAFILGMNGL;

	private Vector3[] FCALHPLEJPK;

	public bool bulletTest;

	private IGJOJNHDBNA PJJNOGMNMOP = new IGJOJNHDBNA();

	public bool sampleTest;

	public float sampleDistance = 5f;

	public bool parabolaTest;

	public float parabolaTime = 1f;

	public float totalTime = 2f;

	public int frameRate = 30;

	public float g = 9.8f;

	private List<Vector3> IFJJCFMFHBH = new List<Vector3>();

	private void Update()
	{
		if (lineStart == null || lineEnd == null || point == null)
		{
			return;
		}
		Debug.DrawLine(lineStart.position, lineEnd.position, Color.green);
		if (JDAFILGMNGL != null && navMeshTest)
		{
			if (NavMesh.CalculatePath(lineStart.position, lineEnd.position, 9, JDAFILGMNGL))
			{
				point.gameObject.SetActive(value: true);
				point.position = JDAFILGMNGL.corners[JDAFILGMNGL.corners.Length - 1];
			}
			else
			{
				point.gameObject.SetActive(value: false);
			}
			FCALHPLEJPK = JDAFILGMNGL.corners;
		}
		if (bulletTest && PJJNOGMNMOP != null)
		{
			PJJNOGMNMOP.HOHIBKHAAMO(lineStart.position, lineEnd.position, out var CBIJFIPLIBN);
			point.gameObject.SetActive(value: true);
			point.position = CBIJFIPLIBN;
		}
		if (!navMeshTest && !bulletTest && sampleTest)
		{
			if (NavMesh.SamplePosition(lineEnd.position, out var hit, sampleDistance, 9))
			{
				point.gameObject.SetActive(value: true);
				point.position = hit.position;
			}
			else
			{
				point.gameObject.SetActive(value: false);
			}
		}
		if (parabolaTest)
		{
			ENCAHCDECGJ.LAFIMCLNGND(lineStart.position, lineEnd.position, parabolaTime, totalTime, ref IFJJCFMFHBH, 0.5f, g, PFMIKDBGKNN: true, (uint)frameRate);
			FCALHPLEJPK = IFJJCFMFHBH.ToArray();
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

	private void OnEnable()
	{
		if (JDAFILGMNGL == null)
		{
			JDAFILGMNGL = new NavMeshPath();
		}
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
		if (PJJNOGMNMOP == null)
		{
			PJJNOGMNMOP = new IGJOJNHDBNA();
		}
	}

	private void OnDrawGizmos()
	{
		if (FCALHPLEJPK != null && FCALHPLEJPK.Length > 1)
		{
			Color color = Gizmos.color;
			Gizmos.color = Color.yellow;
			for (int i = 0; i < FCALHPLEJPK.Length - 1; i++)
			{
				Debug.DrawLine(FCALHPLEJPK[i], FCALHPLEJPK[i + 1], Gizmos.color);
			}
			Vector3[] fCALHPLEJPK = FCALHPLEJPK;
			for (int j = 0; j < fCALHPLEJPK.Length; j++)
			{
				Gizmos.DrawSphere(fCALHPLEJPK[j], 0.02f);
			}
			Gizmos.color = color;
		}
	}
}
