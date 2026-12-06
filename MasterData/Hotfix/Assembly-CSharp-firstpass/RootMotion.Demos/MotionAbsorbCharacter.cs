using UnityEngine;

namespace RootMotion.Demos;

public class MotionAbsorbCharacter : MonoBehaviour
{
	public Animator animator;

	public MotionAbsorb motionAbsorb;

	public Transform cube;

	public float cubeRandomPosition = 0.1f;

	public AnimationCurve motionAbsorbWeight;

	private Vector3 DINKKJDJGGI;

	private AnimatorStateInfo CBJNHMPKKCN;

	private Rigidbody KJNMPCFNBMD;

	private void Update()
	{
		CBJNHMPKKCN = animator.GetCurrentAnimatorStateInfo(0);
		motionAbsorb.weight = motionAbsorbWeight.Evaluate(CBJNHMPKKCN.normalizedTime - (float)(int)CBJNHMPKKCN.normalizedTime);
	}

	private void Start()
	{
		DINKKJDJGGI = cube.position;
		KJNMPCFNBMD = cube.GetComponent<Rigidbody>();
	}

	private void ECFGNICHIBG()
	{
		KJNMPCFNBMD.MovePosition(DINKKJDJGGI + Random.insideUnitSphere * cubeRandomPosition);
		KJNMPCFNBMD.MoveRotation(Quaternion.identity);
		KJNMPCFNBMD.velocity = Vector3.zero;
		KJNMPCFNBMD.angularVelocity = Vector3.zero;
	}
}
