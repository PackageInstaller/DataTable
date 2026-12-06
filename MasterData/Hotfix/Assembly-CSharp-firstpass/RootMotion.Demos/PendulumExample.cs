using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Demos;

public class PendulumExample : MonoBehaviour
{
	[Tooltip("The master weight of this script.")]
	[Range(0f, 1f)]
	public float weight = 1f;

	[Tooltip("Multiplier for the distance of the root to the target.")]
	public float hangingDistanceMlp = 1.3f;

	[Tooltip("Where does the root of the character land when weight is blended out?")]
	[HideInInspector]
	public Vector3 rootTargetPosition;

	[HideInInspector]
	[Tooltip("How is the root of the character rotated when weight is blended out?")]
	public Quaternion rootTargetRotation;

	public Transform target;

	public Transform leftHandTarget;

	public Transform rightHandTarget;

	public Transform leftFootTarget;

	public Transform rightFootTarget;

	public Transform pelvisTarget;

	public Transform bodyTarget;

	public Transform headTarget;

	public Vector3 pelvisDownAxis = Vector3.right;

	private FullBodyBipedIK PLCPKFDFEGJ;

	private Quaternion NAMADNGPKIG;

	private Vector3 FEGCKMEGJMI;

	private float KOAMJLKEAPE;

	private void Start()
	{
		PLCPKFDFEGJ = GetComponent<FullBodyBipedIK>();
		Quaternion rotation = target.rotation;
		target.rotation = leftHandTarget.rotation;
		target.gameObject.AddComponent<FixedJoint>().connectedBody = leftHandTarget.GetComponent<Rigidbody>();
		target.GetComponent<Rigidbody>().MoveRotation(rotation);
		NAMADNGPKIG = Quaternion.Inverse(pelvisTarget.rotation) * transform.rotation;
		FEGCKMEGJMI = Quaternion.Inverse(PLCPKFDFEGJ.references.pelvis.rotation) * (transform.position - PLCPKFDFEGJ.references.pelvis.position);
		rootTargetPosition = transform.position;
		rootTargetRotation = transform.rotation;
		KOAMJLKEAPE = weight;
	}

	private void LateUpdate()
	{
		if (weight > 0f)
		{
			PLCPKFDFEGJ.solver.leftHandEffector.positionWeight = weight;
			PLCPKFDFEGJ.solver.leftHandEffector.rotationWeight = weight;
		}
		else
		{
			rootTargetPosition = transform.position;
			rootTargetRotation = transform.rotation;
			if (KOAMJLKEAPE > 0f)
			{
				PLCPKFDFEGJ.solver.leftHandEffector.positionWeight = 0f;
				PLCPKFDFEGJ.solver.leftHandEffector.rotationWeight = 0f;
			}
		}
		KOAMJLKEAPE = weight;
		if (!(weight <= 0f))
		{
			transform.position = Vector3.Lerp(rootTargetPosition, pelvisTarget.position + pelvisTarget.rotation * FEGCKMEGJMI * hangingDistanceMlp, weight);
			transform.rotation = Quaternion.Lerp(rootTargetRotation, pelvisTarget.rotation * NAMADNGPKIG, weight);
			PLCPKFDFEGJ.solver.leftHandEffector.position = leftHandTarget.position;
			PLCPKFDFEGJ.solver.leftHandEffector.rotation = leftHandTarget.rotation;
			Vector3 fromDirection = PLCPKFDFEGJ.references.pelvis.rotation * pelvisDownAxis;
			Quaternion b = Quaternion.FromToRotation(fromDirection, rightHandTarget.position - headTarget.position);
			PLCPKFDFEGJ.references.rightUpperArm.rotation = Quaternion.Lerp(Quaternion.identity, b, weight) * PLCPKFDFEGJ.references.rightUpperArm.rotation;
			Quaternion b2 = Quaternion.FromToRotation(fromDirection, leftFootTarget.position - bodyTarget.position);
			PLCPKFDFEGJ.references.leftThigh.rotation = Quaternion.Lerp(Quaternion.identity, b2, weight) * PLCPKFDFEGJ.references.leftThigh.rotation;
			Quaternion b3 = Quaternion.FromToRotation(fromDirection, rightFootTarget.position - bodyTarget.position);
			PLCPKFDFEGJ.references.rightThigh.rotation = Quaternion.Lerp(Quaternion.identity, b3, weight) * PLCPKFDFEGJ.references.rightThigh.rotation;
		}
	}
}
