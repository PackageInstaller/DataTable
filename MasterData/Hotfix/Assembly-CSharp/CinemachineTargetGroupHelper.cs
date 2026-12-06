using System;
using Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineTargetGroup))]
public class CinemachineTargetGroupHelper : MonoBehaviour
{
	private CinemachineTargetGroup APBMLACHJDO;

	private float HJPGOMGEMAB;

	public Transform[] targets;

	private Transform[] JGOHFGILPLF;

	private bool ANBMILEIKPL;

	private bool IDEGJEPPAND;

	private EIHDBNODNHE CPHOPLOAADO;

	private EIHDBNODNHE EDIFBEJMKDO;

	private static Vector3[] CJJCHBGNMJP = new Vector3[4];

	public void DFLHKKIPPOA()
	{
		_ = gameObject.activeInHierarchy;
		if (ANBMILEIKPL)
		{
			ANBMILEIKPL = false;
			if (CPHOPLOAADO == null)
			{
				CPHOPLOAADO = new EIHDBNODNHE(4f, 0f, 0.5f);
			}
			else
			{
				CPHOPLOAADO.HBGHGKJEBNF(4f, 0f, 0.5f);
			}
		}
	}

	private void Update()
	{
		if (CPHOPLOAADO != null && !CPHOPLOAADO.OGLKPEKPCIA)
		{
			CPHOPLOAADO.Update(Time.deltaTime);
			float weight = CPHOPLOAADO.IMBDBDFDNLH;
			for (int i = 4; i < 8; i++)
			{
				APBMLACHJDO.m_Targets[i].weight = weight;
			}
		}
		if (EDIFBEJMKDO != null && !EDIFBEJMKDO.OGLKPEKPCIA)
		{
			EDIFBEJMKDO.Update(Time.deltaTime);
			float weight2 = EDIFBEJMKDO.IMBDBDFDNLH;
			APBMLACHJDO.m_Targets[8].weight = weight2;
			APBMLACHJDO.m_Targets[9].weight = weight2;
		}
		if (targets == null || targets.Length == 0)
		{
			return;
		}
		CJJCHBGNMJP[0] = DCLAJKEOCMC(targets[0].position, HJPGOMGEMAB);
		CJJCHBGNMJP[0].y = 0f;
		CJJCHBGNMJP[2] = CJJCHBGNMJP[0];
		CJJCHBGNMJP[2].y = 0f;
		for (int j = 1; j < targets.Length; j++)
		{
			Vector3 vector = DCLAJKEOCMC(targets[j].position, HJPGOMGEMAB);
			if (vector.x < CJJCHBGNMJP[0].x)
			{
				CJJCHBGNMJP[0].x = vector.x;
			}
			if (vector.x > CJJCHBGNMJP[2].x)
			{
				CJJCHBGNMJP[2].x = vector.x;
			}
			if (vector.z < CJJCHBGNMJP[0].z)
			{
				CJJCHBGNMJP[0].z = vector.z;
			}
			if (vector.z > CJJCHBGNMJP[2].z)
			{
				CJJCHBGNMJP[2].z = vector.z;
			}
		}
		CJJCHBGNMJP[1] = new Vector3(CJJCHBGNMJP[0].x, 0f, CJJCHBGNMJP[2].z);
		CJJCHBGNMJP[3] = new Vector3(CJJCHBGNMJP[2].x, 0f, CJJCHBGNMJP[0].z);
		for (int k = 0; k < 4; k++)
		{
			JGOHFGILPLF[k].position = DCLAJKEOCMC(CJJCHBGNMJP[k], 0f - HJPGOMGEMAB);
		}
	}

	public CinemachineTargetGroupHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void LJDDEGNEPLC()
	{
		_ = gameObject.activeInHierarchy;
		if (!ANBMILEIKPL && IDEGJEPPAND)
		{
			IDEGJEPPAND = false;
			if (EDIFBEJMKDO == null)
			{
				EDIFBEJMKDO = new EIHDBNODNHE(4f, 0f, 0.5f);
			}
			else
			{
				EDIFBEJMKDO.HBGHGKJEBNF(4f, 0f, 0.5f);
			}
		}
	}

	private Vector3 DCLAJKEOCMC(Vector3 IMJEPJKHLDA, float HJPGOMGEMAB)
	{
		float num = Mathf.Cos(HJPGOMGEMAB);
		float num2 = Mathf.Sin(HJPGOMGEMAB);
		float x = IMJEPJKHLDA.x * num - IMJEPJKHLDA.z * num2;
		float z = IMJEPJKHLDA.x * num2 + IMJEPJKHLDA.z * num;
		IMJEPJKHLDA.x = x;
		IMJEPJKHLDA.z = z;
		return IMJEPJKHLDA;
	}

	public static CinemachineTargetGroupHelper GMBACJEEACH(CinemachineTargetGroup NLNIODAMACF)
	{
		CinemachineTargetGroupHelper cinemachineTargetGroupHelper = NLNIODAMACF.gameObject.GetComponent<CinemachineTargetGroupHelper>();
		if (cinemachineTargetGroupHelper == null)
		{
			cinemachineTargetGroupHelper = NLNIODAMACF.gameObject.AddComponent<CinemachineTargetGroupHelper>();
			cinemachineTargetGroupHelper.APBMLACHJDO = NLNIODAMACF;
			Transform[] array = new Transform[8];
			for (int i = 0; i < 8; i++)
			{
				GameObject gameObject = new GameObject($"Anchor_{i}");
				gameObject.transform.SetParent(NLNIODAMACF.transform.parent);
				array[i] = gameObject.transform;
			}
			cinemachineTargetGroupHelper.JGOHFGILPLF = array;
			CinemachineTargetGroup.Target[] array2 = new CinemachineTargetGroup.Target[10];
			for (int j = 0; j < 8; j++)
			{
				array2[j] = default;
				array2[j].target = array[j];
				array2[j].weight = ((j < 4) ? 1 : 0);
				array2[j].radius = 0.5f;
			}
			array2[8] = default;
			array2[8].target = null;
			array2[8].weight = 0f;
			array2[8].radius = 0.5f;
			array2[9] = default;
			array2[9].target = null;
			array2[9].weight = 0f;
			array2[9].radius = 0.5f;
			NLNIODAMACF.m_Targets = array2;
		}
		return cinemachineTargetGroupHelper;
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawLine(JGOHFGILPLF[0].position, JGOHFGILPLF[3].position);
		for (int i = 0; i < 3; i++)
		{
			Gizmos.DrawLine(JGOHFGILPLF[i].position, JGOHFGILPLF[i + 1].position);
		}
		Transform[] array = targets;
		for (int j = 0; j < array.Length; j++)
		{
			Gizmos.DrawSphere(array[j].position, 0.5f);
		}
	}

	public void GCINOJALDHK(Transform NDAJIJLLPDN, Transform IEELGIJIDAL, HOOKCBGHHLC LKALAAJENMF)
	{
		_ = gameObject.activeInHierarchy;
		APBMLACHJDO.m_Targets[8].target = NDAJIJLLPDN;
		APBMLACHJDO.m_Targets[8].weight = 4f;
		APBMLACHJDO.m_Targets[9].target = IEELGIJIDAL;
		APBMLACHJDO.m_Targets[9].weight = 4f;
		CJJCHBGNMJP = SkillVirtualCameraAgent.LNFHBPPGKGH(LKALAAJENMF, NDAJIJLLPDN.position, IEELGIJIDAL.position, CJJCHBGNMJP);
		for (int i = 0; i < 4; i++)
		{
			JGOHFGILPLF[i + 4].position = CJJCHBGNMJP[i];
			APBMLACHJDO.m_Targets[i + 4].weight = 4f;
		}
		CPHOPLOAADO?.OFCHJEBIIKP();
		EDIFBEJMKDO?.OFCHJEBIIKP();
		APBMLACHJDO.AGDMHCHGDGN();
		ANBMILEIKPL = true;
		IDEGJEPPAND = true;
	}

	public void OHFGKNJEBCH(Transform[] FCCLKAPJDNH, float BCJBNJOPFAF)
	{
		targets = FCCLKAPJDNH;
		HJPGOMGEMAB = BCJBNJOPFAF * ((float)Math.PI / 180f);
		for (int i = 0; i < 6; i++)
		{
			APBMLACHJDO.m_Targets[i + 4].weight = 0f;
		}
		CPHOPLOAADO?.OFCHJEBIIKP();
		EDIFBEJMKDO?.OFCHJEBIIKP();
		ANBMILEIKPL = false;
		IDEGJEPPAND = false;
		Update();
		APBMLACHJDO.AGDMHCHGDGN();
	}
}
