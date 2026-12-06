using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshLink))]
public class NavMeshLinkOdinSnap : MonoBehaviour
{
	public float searchDistance = 2f;

	private NavMeshLink HDJGHIGNODI;

	private void CNJEKFIJKNH()
	{
		if (HDJGHIGNODI == null)
		{
			HDJGHIGNODI = GetComponent<NavMeshLink>();
		}
		HJOOGJDGMBH(LKDOPCMKDKB: true);
		HJOOGJDGMBH(LKDOPCMKDKB: false);
		HDJGHIGNODI.KPONFOPDDAL();
	}

	private void Reset()
	{
		HDJGHIGNODI = GetComponent<NavMeshLink>();
	}

	private void HJOOGJDGMBH(bool LKDOPCMKDKB)
	{
		Vector3 position = (LKDOPCMKDKB ? HDJGHIGNODI.JNLDMJGCKEP : HDJGHIGNODI.EGOOMCHELHO);
		if (NavMesh.SamplePosition(transform.TransformPoint(position), out var hit, searchDistance, -1))
		{
			Vector3 iMBDBDFDNLH = transform.InverseTransformPoint(hit.position);
			if (LKDOPCMKDKB)
			{
				HDJGHIGNODI.JNLDMJGCKEP = iMBDBDFDNLH;
			}
			else
			{
				HDJGHIGNODI.EGOOMCHELHO = iMBDBDFDNLH;
			}
		}
	}
}
