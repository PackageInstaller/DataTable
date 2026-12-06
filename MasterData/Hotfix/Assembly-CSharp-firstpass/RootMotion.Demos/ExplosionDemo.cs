using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class ExplosionDemo : MonoBehaviour
{
	public SimpleLocomotion character;

	public float forceMlp = 1f;

	public float upForce = 1f;

	public float weightFalloffSpeed = 1f;

	public AnimationCurve weightFalloff;

	public AnimationCurve explosionForceByDistance;

	public AnimationCurve scale;

	private float HKBKMKOIBMD;

	private Vector3 JECOLCHJNJK = Vector3.one;

	private Rigidbody JEOBKKJDPFE;

	private FullBodyBipedIK PLCPKFDFEGJ;

	private void Update()
	{
		HKBKMKOIBMD = Mathf.Clamp(HKBKMKOIBMD - Time.deltaTime * weightFalloffSpeed, 0f, 1f);
		if (Input.GetKeyDown(KeyCode.E) && character.PKBIBPOKJEJ)
		{
			PLCPKFDFEGJ.solver.IKPositionWeight = 1f;
			PLCPKFDFEGJ.solver.leftHandEffector.position = PLCPKFDFEGJ.solver.leftHandEffector.bone.position;
			PLCPKFDFEGJ.solver.rightHandEffector.position = PLCPKFDFEGJ.solver.rightHandEffector.bone.position;
			PLCPKFDFEGJ.solver.leftFootEffector.position = PLCPKFDFEGJ.solver.leftFootEffector.bone.position;
			PLCPKFDFEGJ.solver.rightFootEffector.position = PLCPKFDFEGJ.solver.rightFootEffector.bone.position;
			HKBKMKOIBMD = 1f;
			Vector3 vector = JEOBKKJDPFE.position - transform.position;
			vector.y = 0f;
			float num = explosionForceByDistance.Evaluate(vector.magnitude);
			JEOBKKJDPFE.velocity = (vector.normalized + Vector3.up * upForce) * num * forceMlp;
		}
		if (HKBKMKOIBMD < 0.5f && character.PKBIBPOKJEJ)
		{
			HKBKMKOIBMD = Mathf.Clamp(HKBKMKOIBMD - Time.deltaTime * 3f, 0f, 1f);
		}
		OGBFNIHOIMC(weightFalloff.Evaluate(HKBKMKOIBMD));
		transform.localScale = scale.Evaluate(HKBKMKOIBMD) * JECOLCHJNJK;
	}

	private void Start()
	{
		JECOLCHJNJK = transform.localScale;
		JEOBKKJDPFE = character.GetComponent<Rigidbody>();
		PLCPKFDFEGJ = character.GetComponent<FullBodyBipedIK>();
	}

	private void OGBFNIHOIMC(float IEPEBCKJHKF)
	{
		PLCPKFDFEGJ.solver.leftHandEffector.positionWeight = IEPEBCKJHKF;
		PLCPKFDFEGJ.solver.rightHandEffector.positionWeight = IEPEBCKJHKF;
		PLCPKFDFEGJ.solver.leftFootEffector.positionWeight = IEPEBCKJHKF;
		PLCPKFDFEGJ.solver.rightFootEffector.positionWeight = IEPEBCKJHKF;
	}
}
