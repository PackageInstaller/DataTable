using UnityEngine;

namespace GF.DarKov;

public class DarKovCameraFollow : FollowConstraint
{
	private void LateUpdate()
	{
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO, in KMIHHIADAAG PNFKPNPCHGA)
	{
		if (source == null)
		{
			Debug.LogError("DarKovCameraFollow source is null");
			return;
		}
		if (transform == null)
		{
			Debug.LogError("DarKovCameraFollow transform is null");
			return;
		}
		Vector3 position = source.position;
		if (LAAJGIMJFAC.KHJMECKLPGG(position))
		{
			Vector3 vector = position + PNFKPNPCHGA.NLNIOFKGBOH * PNFKPNPCHGA.MHLADJFFPPP;
			if (!LAAJGIMJFAC.KHJMECKLPGG(vector))
			{
				vector = position;
			}
			Vector3 vector2 = transform.position;
			if (!LAAJGIMJFAC.KHJMECKLPGG(vector2))
			{
				vector2 = position;
			}
			float value = ((PHLIBECGKMO > 0f) ? (1f - Mathf.Exp((0f - dampingIntensity) * PHLIBECGKMO)) : 0f);
			value = Mathf.Clamp01(value);
			Vector3 vector3 = Vector3.Lerp(vector2, vector, value);
			transform.position = (LAAJGIMJFAC.KHJMECKLPGG(vector3) ? vector3 : vector2);
			if (target != null)
			{
				transform.LookAt(target);
			}
		}
	}
}
