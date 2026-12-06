using UnityEngine;

namespace Ara;

[RequireComponent(typeof(AraTrail))]
public class TireTrack : MonoBehaviour
{
	private AraTrail CAMPELKPAMJ;

	public float offset = 0.05f;

	public float maxDist = 0.1f;

	private void OnDisable()
	{
		CAMPELKPAMJ.CICGJCBICOL -= AEBGNJKBAKA;
	}

	private void OnEnable()
	{
		CAMPELKPAMJ = GetComponent<AraTrail>();
		CAMPELKPAMJ.CICGJCBICOL += AEBGNJKBAKA;
	}

	private void AEBGNJKBAKA()
	{
		if (Physics.Raycast(new Ray(transform.position, -Vector3.up), out var hitInfo, maxDist))
		{
			if (CAMPELKPAMJ.emit && CAMPELKPAMJ.points.PLOJGEPEHHL > 0)
			{
				AraTrail.EIJLHFDGNEF iMBDBDFDNLH = CAMPELKPAMJ.points.get_Item(CAMPELKPAMJ.points.PLOJGEPEHHL - 1);
				if (!iMBDBDFDNLH.BPFBOOBDPMI)
				{
					iMBDBDFDNLH.EDMLKCMJGCP = hitInfo.normal;
					iMBDBDFDNLH.OPADFCOKLIM = hitInfo.point + hitInfo.normal * offset;
					CAMPELKPAMJ.points.set_Item(CAMPELKPAMJ.points.PLOJGEPEHHL - 1, iMBDBDFDNLH);
				}
			}
			CAMPELKPAMJ.emit = true;
		}
		else if (CAMPELKPAMJ.emit)
		{
			CAMPELKPAMJ.emit = false;
			if (CAMPELKPAMJ.points.PLOJGEPEHHL > 0)
			{
				CAMPELKPAMJ.points.RemoveAt(CAMPELKPAMJ.points.PLOJGEPEHHL - 1);
			}
		}
	}
}
