using UnityEngine;

namespace DarkSpace;

[DisallowMultipleComponent]
public sealed class DarKovUpwardFadeRaycaster : MonoBehaviour
{
	[Header("Raycast")]
	[SerializeField]
	private LayerMask targetLayers = 0;

	[SerializeField]
	private float rayDistance = 10f;

	[SerializeField]
	private Vector3 originOffset = Vector3.zero;

	[SerializeField]
	private QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore;

	[Header("Debug")]
	[SerializeField]
	private bool drawGizmos = true;

	[SerializeField]
	private Color idleRayColor = Color.green;

	[SerializeField]
	private Color hitRayColor = Color.red;

	[SerializeField]
	private float hitSphereRadius = 0.15f;

	private DarKovOverallDitherFade IAOGLLPHLGP;

	private bool DDEPKOMAFBJ;

	private Vector3 OBNKKCFKJLN;

	private Vector3 GGAHMKNNIHD;

	private Vector3 ONGJKLPFMPO;

	private void OnDrawGizmos()
	{
		if (drawGizmos)
		{
			Vector3 vector;
			Vector3 vector2;
			bool flag;
			Vector3 center;
			if (Application.isPlaying)
			{
				vector = OBNKKCFKJLN;
				vector2 = GGAHMKNNIHD;
				flag = DDEPKOMAFBJ;
				center = ONGJKLPFMPO;
			}
			else
			{
				vector = transform.position + originOffset;
				vector2 = vector + Vector3.up * rayDistance;
				flag = false;
				center = vector2;
			}
			Gizmos.color = (flag ? hitRayColor : idleRayColor);
			Gizmos.DrawLine(vector, vector2);
			if (flag)
			{
				Gizmos.DrawSphere(center, hitSphereRadius);
			}
		}
	}

	private void Update()
	{
		BMPPMCJCGEL();
	}

	private void IDAPDEPLJLF(DarKovOverallDitherFade MJDOEKEBPFF)
	{
		if (!(IAOGLLPHLGP == MJDOEKEBPFF))
		{
			if (IAOGLLPHLGP != null)
			{
				IAOGLLPHLGP.DHDDIAKBKOB(LECKKOBJBPK: false);
			}
			IAOGLLPHLGP = MJDOEKEBPFF;
			if (IAOGLLPHLGP != null)
			{
				IAOGLLPHLGP.DHDDIAKBKOB(LECKKOBJBPK: true);
			}
		}
	}

	private void BMPPMCJCGEL()
	{
		Vector3 vector = transform.position + originOffset;
		Vector3 up = Vector3.up;
		OBNKKCFKJLN = vector;
		GGAHMKNNIHD = vector + up * rayDistance;
		DDEPKOMAFBJ = false;
		ONGJKLPFMPO = GGAHMKNNIHD;
		if (Physics.Raycast(vector, up, out var hitInfo, rayDistance, targetLayers, queryTriggerInteraction))
		{
			DDEPKOMAFBJ = true;
			ONGJKLPFMPO = hitInfo.point;
			GGAHMKNNIHD = hitInfo.point;
			DarKovOverallDitherFade darKovOverallDitherFade = hitInfo.collider.GetComponent<DarKovOverallDitherFade>();
			if (darKovOverallDitherFade == null)
			{
				darKovOverallDitherFade = hitInfo.collider.GetComponentInParent<DarKovOverallDitherFade>();
			}
			IDAPDEPLJLF(darKovOverallDitherFade);
		}
		else
		{
			IDAPDEPLJLF(null);
		}
	}

	private void OnDisable()
	{
		IDAPDEPLJLF(null);
	}

	private void Awake()
	{
		targetLayers = LayerMask.GetMask("TransparentEnvironment");
	}
}
