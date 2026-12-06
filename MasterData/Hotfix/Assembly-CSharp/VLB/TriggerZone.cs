using UnityEngine;

namespace VLB;

[RequireComponent(typeof(VolumetricLightBeam))]
[DisallowMultipleComponent]
[HelpURL("http://saladgamer.com/vlb-doc/comp-triggerzone/")]
public class TriggerZone : MonoBehaviour
{
	public bool setIsTrigger = true;

	public float rangeMultiplier = 1f;

	private const int NCLKKGOIOEP = 8;

	private Mesh NGBJOKLFCDG;

	private void Update()
	{
		VolumetricLightBeam component = GetComponent<VolumetricLightBeam>();
		if ((bool)component)
		{
			MeshCollider meshCollider = gameObject.GGIKAPJFCNL<MeshCollider>();
			float eMGOKCODKEE = component.fallOffEnd * rangeMultiplier;
			float cNPFDIJNJIL = Mathf.LerpUnclamped(component.coneRadiusStart, component.JBKNPKEMAOM, rangeMultiplier);
			NGBJOKLFCDG = KBKMBFLLLPN.CECCCPIENGI(eMGOKCODKEE, component.coneRadiusStart, cNPFDIJNJIL, 8, 0, LADEAMDNBOM: false, MHOHCEKHOOC: false);
			NGBJOKLFCDG.hideFlags = CMMJLJNNANI.BKNPEPNPAHK;
			meshCollider.sharedMesh = NGBJOKLFCDG;
			if (setIsTrigger)
			{
				meshCollider.convex = true;
				meshCollider.isTrigger = true;
			}
			Object.Destroy(this);
		}
	}
}
