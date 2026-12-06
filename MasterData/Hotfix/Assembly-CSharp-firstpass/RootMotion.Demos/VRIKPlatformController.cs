using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class VRIKPlatformController : MonoBehaviour
{
	public VRIK ik;

	public Transform trackingSpace;

	public Transform platform;

	public bool moveToPlatform = true;

	private Transform CDIJOOJHEGN;

	private Vector3 HOIOOMJHBJL;

	private Quaternion FIJGKDJFAMF = Quaternion.identity;

	private void LateUpdate()
	{
		if (platform != CDIJOOJHEGN)
		{
			if (platform != null)
			{
				if (moveToPlatform)
				{
					HOIOOMJHBJL = ik.transform.position;
					FIJGKDJFAMF = ik.transform.rotation;
					ik.transform.position = platform.position;
					ik.transform.rotation = platform.rotation;
					trackingSpace.position = platform.position;
					trackingSpace.rotation = platform.rotation;
					ik.solver.JOKGPCIJMEE(platform.position - HOIOOMJHBJL, platform.rotation * Quaternion.Inverse(FIJGKDJFAMF), platform.position);
				}
				HOIOOMJHBJL = platform.position;
				FIJGKDJFAMF = platform.rotation;
			}
			ik.transform.parent = platform;
			trackingSpace.parent = platform;
			CDIJOOJHEGN = platform;
		}
		if (platform != null)
		{
			ik.solver.JOKGPCIJMEE(platform.position - HOIOOMJHBJL, platform.rotation * Quaternion.Inverse(FIJGKDJFAMF), platform.position);
			FIJGKDJFAMF = platform.rotation;
			HOIOOMJHBJL = platform.position;
		}
	}
}
