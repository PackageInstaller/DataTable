using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class VRIKPlatform : MonoBehaviour
{
	public VRIK ik;

	private Vector3 HOIOOMJHBJL;

	private Quaternion FIJGKDJFAMF = Quaternion.identity;

	private void OnEnable()
	{
		HOIOOMJHBJL = transform.position;
		FIJGKDJFAMF = transform.rotation;
	}

	private void LateUpdate()
	{
		ik.solver.JOKGPCIJMEE(transform.position - HOIOOMJHBJL, transform.rotation * Quaternion.Inverse(FIJGKDJFAMF), transform.position);
		FIJGKDJFAMF = transform.rotation;
		HOIOOMJHBJL = transform.position;
	}
}
