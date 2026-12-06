using UnityEngine;

namespace RootMotion.Dynamics;

public class Actuator : MonoBehaviour
{
	public Transform target;

	public float spring = 1000f;

	public float damper = 100f;

	private Rigidbody JEOBKKJDPFE;

	private ConfigurableJoint KKACALCKBHA;

	private Quaternion EEBLKLJIJNG = Quaternion.identity;

	private Quaternion OKBPPKMAHMI = Quaternion.identity;

	private JointDrive MLEPKNBEGIE;

	private float MCLBGAJDMLO;

	private float GLPALNKGDIN;

	private void FixedUpdate()
	{
		if (!JEOBKKJDPFE.isKinematic)
		{
			if (spring > 0f)
			{
				KKACALCKBHA.targetRotation = DGPFONOELBE(target.localRotation);
			}
			if (spring != MCLBGAJDMLO || damper != GLPALNKGDIN)
			{
				MCLBGAJDMLO = spring;
				GLPALNKGDIN = damper;
				MLEPKNBEGIE.positionSpring = spring;
				MLEPKNBEGIE.positionDamper = damper;
				MLEPKNBEGIE.maximumForce = Mathf.Max(spring, damper);
				KKACALCKBHA.slerpDrive = MLEPKNBEGIE;
			}
		}
	}

	private Quaternion DGPFONOELBE(Quaternion GOKLEPHMCJB)
	{
		return EEBLKLJIJNG * Quaternion.Inverse(GOKLEPHMCJB) * OKBPPKMAHMI;
	}

	private void Start()
	{
		JEOBKKJDPFE = GetComponent<Rigidbody>();
		KKACALCKBHA = GetComponent<ConfigurableJoint>();
		if (KKACALCKBHA == null)
		{
			Debug.LogError("Actuator requires a ConfigurableJoint!");
			enabled = false;
			return;
		}
		Vector3 normalized = Vector3.Cross(KKACALCKBHA.axis, KKACALCKBHA.secondaryAxis).normalized;
		Vector3 normalized2 = Vector3.Cross(normalized, KKACALCKBHA.axis).normalized;
		Quaternion localRotation = transform.localRotation;
		Quaternion quaternion = Quaternion.LookRotation(normalized, normalized2);
		EEBLKLJIJNG = Quaternion.Inverse(quaternion);
		OKBPPKMAHMI = localRotation * quaternion;
		KKACALCKBHA.rotationDriveMode = RotationDriveMode.Slerp;
		KKACALCKBHA.configuredInWorldSpace = false;
	}
}
