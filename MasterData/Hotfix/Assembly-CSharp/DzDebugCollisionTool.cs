using DarkSpace;
using UnityEngine;

public class DzDebugCollisionTool : MonoBehaviour
{
	public bool showPlayerCollision;

	public Vector3 showOffset = new Vector3(0f, 0.1f, 0f);

	private bool HOFCLDODGHJ;

	private GameObject MHNMHINILIP;

	private void BMJIPMPKFPO(float KKLLNAOJDIL, int DCLLIBPBALE = 30)
	{
		if (MHNMHINILIP == null)
		{
			MHNMHINILIP = new GameObject();
			MHNMHINILIP.AddComponent<MeshRenderer>();
			MHNMHINILIP.AddComponent<MeshFilter>();
			MHNMHINILIP.transform.SetParent(DarkGameRoot.Ins.DebugGridRoot.transform);
		}
		MeshFilter component = MHNMHINILIP.GetComponent<MeshFilter>();
		Mesh mesh = new Mesh();
		Vector3 zero = Vector3.zero;
		float num = 360f / (float)DCLLIBPBALE;
		Vector3[] array = new Vector3[DCLLIBPBALE + 1];
		int[] array2 = new int[DCLLIBPBALE * 3];
		array[0] = zero;
		for (int i = 0; i < DCLLIBPBALE; i++)
		{
			int num2 = i + 1;
			Vector3 vector = Quaternion.AngleAxis((float)i * num, Vector3.up) * Vector3.right * KKLLNAOJDIL;
			array[num2] = vector;
			int num3 = num2 + 1;
			if (num3 > DCLLIBPBALE)
			{
				num3 = 1;
			}
			array2[3 * i] = 0;
			array2[3 * i + 1] = num2;
			array2[3 * i + 2] = num3;
		}
		mesh.vertices = array;
		mesh.triangles = array2;
		component.mesh = mesh;
	}

	private void LateUpdate()
	{
		BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
		if (bDMBBEEBBJP != null)
		{
			if (HOFCLDODGHJ != showPlayerCollision)
			{
				MHNMHINILIP.SetActive(showPlayerCollision);
				HOFCLDODGHJ = showPlayerCollision;
			}
			if (showPlayerCollision)
			{
				MHNMHINILIP.transform.position = bDMBBEEBBJP.COAJIAIFHLN.NNIKPDKALCI + showOffset;
			}
		}
	}

	private void Start()
	{
		HOFCLDODGHJ = showPlayerCollision;
		BMJIPMPKFPO(0.3f);
	}
}
