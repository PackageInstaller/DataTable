using UnityEngine;

namespace RootMotion.Dynamics;

public class RigidbodyController : MonoBehaviour
{
	public Transform target;

	[Range(0f, 1f)]
	public float forceWeight = 1f;

	[Range(0f, 1f)]
	public float torqueWeight = 1f;

	public bool useTargetVelocity = true;

	private Rigidbody JEOBKKJDPFE;

	private Vector3 LMIOINEHBON;

	private Quaternion HGFKOIBBBKE = Quaternion.identity;

	private void Start()
	{
		JEOBKKJDPFE = GetComponent<Rigidbody>();
		FGDDKJBHJGK();
	}

	public void FGDDKJBHJGK()
	{
		LMIOINEHBON = target.position;
		HGFKOIBBBKE = target.rotation;
	}

	private void FixedUpdate()
	{
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		if (useTargetVelocity)
		{
			vector = (target.position - LMIOINEHBON) / Time.deltaTime;
			vector2 = LJHCMLAOBEO.PBBDBCDGDIN(HGFKOIBBBKE, target.rotation, Time.deltaTime);
		}
		LMIOINEHBON = target.position;
		HGFKOIBBBKE = target.rotation;
		Vector3 force = LJHCMLAOBEO.COIFNAJFIID(JEOBKKJDPFE.position, target.position);
		force += vector;
		force -= JEOBKKJDPFE.velocity;
		if (JEOBKKJDPFE.useGravity)
		{
			force -= Physics.gravity * Time.deltaTime;
		}
		force *= forceWeight;
		JEOBKKJDPFE.AddForce(force, ForceMode.VelocityChange);
		Vector3 torque = LJHCMLAOBEO.KEHBMHANFIM(JEOBKKJDPFE.rotation, target.rotation);
		torque += vector2;
		torque -= JEOBKKJDPFE.angularVelocity;
		torque *= torqueWeight;
		JEOBKKJDPFE.AddTorque(torque, ForceMode.VelocityChange);
	}
}
