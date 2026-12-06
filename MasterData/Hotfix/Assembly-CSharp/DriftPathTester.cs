using System.Collections.Generic;
using CommonFrameWork;
using GF.Trail;
using UnityEngine;

public class DriftPathTester : MonoBehaviour
{
	[Header("路径关键点")]
	public Transform[] waypoints;

	[Header("路径参数")]
	public float sampleDistance = 0.5f;

	public float driftStrength = 1.2f;

	public float turnThreshold = 15f;

	public float maxDriftAngle = 20f;

	[Header("Gizmos")]
	public Color waypointColor = Color.yellow;

	public Color gridPointColor = Color.green;

	public Color pathColor = Color.red;

	public Color waypointLineColor = Color.white;

	public Color forwardColor = Color.cyan;

	public float waypointRadius = 0.3f;

	public float arrowLength = 0.8f;

	public int headingStep = 3;

	private EJMAAEEBJLB[] NHFOKHHGEPH;

	private Vector3[] CIGAADEANFE;

	public GameObject Effect;

	public bool Play;

	private int JGHOMMNALCB;

	public Vector3 offset;

	public Vector3 finalDir;

	public int SimulateCount;

	public bool PlayFlag = true;

	public float scale = 1f;

	private void OnDrawGizmos()
	{
		if (waypoints != null && waypoints.Length >= 2)
		{
			KADKKPBMPJO();
			NGLMGGFMBEL();
		}
	}

	private static void NPEBECBODGA(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float CLLMLJJFOEN)
	{
		Gizmos.DrawLine(FEJNILNCPEL, BHPNAHLMIHE);
		Vector3 normalized = (BHPNAHLMIHE - FEJNILNCPEL).normalized;
		Vector3 normalized2 = Vector3.Cross(Vector3.up, normalized).normalized;
		Vector3 normalized3 = Vector3.Cross(normalized, normalized2).normalized;
		Gizmos.DrawLine(BHPNAHLMIHE, BHPNAHLMIHE - normalized * CLLMLJJFOEN + normalized2 * CLLMLJJFOEN * 0.5f);
		Gizmos.DrawLine(BHPNAHLMIHE, BHPNAHLMIHE - normalized * CLLMLJJFOEN - normalized2 * CLLMLJJFOEN * 0.5f);
		Gizmos.DrawLine(BHPNAHLMIHE, BHPNAHLMIHE - normalized * CLLMLJJFOEN + normalized3 * CLLMLJJFOEN * 0.5f);
		Gizmos.DrawLine(BHPNAHLMIHE, BHPNAHLMIHE - normalized * CLLMLJJFOEN - normalized3 * CLLMLJJFOEN * 0.5f);
	}

	private void Update()
	{
		if (Play)
		{
			Play = false;
			JGHOMMNALCB = 0;
		}
		ParticleSystem[] componentsInChildren = Effect.GetComponentsInChildren<ParticleSystem>();
		Effect.GetComponentsInChildren<WeaponTrail>();
		if (NHFOKHHGEPH == null || !(Effect != null) || JGHOMMNALCB >= NHFOKHHGEPH.Length)
		{
			return;
		}
		Effect.transform.position = NHFOKHHGEPH[JGHOMMNALCB].OPADFCOKLIM + offset;
		JGHOMMNALCB++;
		for (int i = 0; i < SimulateCount; i++)
		{
			Effect.transform.position = NHFOKHHGEPH[JGHOMMNALCB].OPADFCOKLIM + offset;
			ParticleSystem[] array = componentsInChildren;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].Simulate(Time.fixedDeltaTime * scale, withChildren: false, restart: false);
			}
			JGHOMMNALCB++;
		}
		if (SimulateCount > 0 && PlayFlag)
		{
			ParticleSystem[] array = componentsInChildren;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].Play(withChildren: false);
			}
		}
	}

	private void NGLMGGFMBEL()
	{
		if (waypoints != null)
		{
			Gizmos.color = waypointLineColor;
			for (int i = 0; i < waypoints.Length - 1; i++)
			{
				if (waypoints[i] != null && waypoints[i + 1] != null)
				{
					Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
				}
			}
			Gizmos.color = waypointColor;
			Transform[] array = waypoints;
			foreach (Transform transform in array)
			{
				if (transform != null)
				{
					Gizmos.DrawSphere(transform.position, waypointRadius);
				}
			}
		}
		if (CIGAADEANFE != null)
		{
			Gizmos.color = gridPointColor;
			Vector3[] cIGAADEANFE = CIGAADEANFE;
			for (int j = 0; j < cIGAADEANFE.Length; j++)
			{
				Gizmos.DrawWireSphere(cIGAADEANFE[j], waypointRadius * 1.1f);
			}
		}
		if (NHFOKHHGEPH != null && NHFOKHHGEPH.Length >= 2)
		{
			Gizmos.color = pathColor;
			for (int k = 0; k < NHFOKHHGEPH.Length - 1; k++)
			{
				Gizmos.DrawLine(NHFOKHHGEPH[k].OPADFCOKLIM, NHFOKHHGEPH[k + 1].OPADFCOKLIM);
			}
			float radius = Mathf.Min(waypointRadius * 0.25f, 0.08f);
			for (int l = 0; l < NHFOKHHGEPH.Length; l++)
			{
				Gizmos.DrawSphere(NHFOKHHGEPH[l].OPADFCOKLIM, radius);
			}
			Gizmos.color = forwardColor;
			for (int m = 0; m < NHFOKHHGEPH.Length; m += headingStep)
			{
				EJMAAEEBJLB eJMAAEEBJLB = NHFOKHHGEPH[m];
				Vector3 bHPNAHLMIHE = eJMAAEEBJLB.OPADFCOKLIM + eJMAAEEBJLB.KJHBGFCCFCE * arrowLength;
				NPEBECBODGA(eJMAAEEBJLB.OPADFCOKLIM, bHPNAHLMIHE, arrowLength * 0.3f);
			}
		}
	}

	private void FMIKJKHNNKG()
	{
		if (NHFOKHHGEPH == null || !(Effect != null))
		{
			return;
		}
		ParticleSystem[] componentsInChildren = Effect.GetComponentsInChildren<ParticleSystem>();
		Effect.GetComponentsInChildren<WeaponTrail>();
		ParticleSystem[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Simulate(0f, withChildren: false, restart: true);
		}
		for (int j = 0; j < NHFOKHHGEPH.Length; j++)
		{
			Effect.transform.position = NHFOKHHGEPH[j].OPADFCOKLIM + offset;
			array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Simulate(Time.fixedDeltaTime * scale, withChildren: false, restart: false);
			}
		}
		array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Play(withChildren: false);
		}
	}

	private void KADKKPBMPJO()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance?.IMGJCKONECM;
		if (mLGCBFDMNPA?.JINMJKMEGOE == null)
		{
			return;
		}
		MOCCCNLKKBG mOCCCNLKKBG = mLGCBFDMNPA.JINMJKMEGOE;
		int num = waypoints.Length;
		NCNLJOAEJGK[] array = new NCNLJOAEJGK[num];
		bool flag = true;
		for (int i = 0; i < num; i++)
		{
			if (waypoints[i] != null)
			{
				array[i] = mOCCCNLKKBG.HENIFNGPLIL(waypoints[i].position);
				if (array[i] == null)
				{
					flag = false;
				}
			}
		}
		if (!flag)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>(array.Length);
		NCNLJOAEJGK[] array2 = array;
		foreach (NCNLJOAEJGK nCNLJOAEJGK in array2)
		{
			list.Add(nCNLJOAEJGK.DNDDFBCEICN);
		}
		NHFOKHHGEPH = LAPHFPGPNCG.FMGIACCOBAN(list, sampleDistance, driftStrength, turnThreshold, maxDriftAngle, 0.01f, finalDir);
		CIGAADEANFE = new Vector3[num];
		for (int k = 0; k < num; k++)
		{
			if (array[k] != null)
			{
				CIGAADEANFE[k] = array[k].DNDDFBCEICN;
			}
		}
	}
}
