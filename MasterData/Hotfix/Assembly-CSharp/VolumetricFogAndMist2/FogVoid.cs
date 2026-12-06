using UnityEngine;

namespace VolumetricFogAndMist2;

[ExecuteInEditMode]
public class FogVoid : MonoBehaviour
{
	public float radius = 10f;

	[Range(0f, 1f)]
	public float falloff;

	private void OnEnable()
	{
		VolumetricFogManager.MCIEHMMMABF.OOBMAFNFHCM();
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(1f, 1f, 0f, 0.75f);
		Gizmos.DrawWireSphere(transform.position, radius);
	}
}
