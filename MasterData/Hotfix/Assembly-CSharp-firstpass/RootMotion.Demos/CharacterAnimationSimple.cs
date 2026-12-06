using UnityEngine;

namespace RootMotion.Demos;

public class CharacterAnimationSimple : CharacterAnimationBase
{
	public CharacterThirdPerson characterController;

	public float pivotOffset;

	public AnimationCurve moveSpeed;

	private Animator JODIKCJCEIP;

	protected override void Start()
	{
		base.Start();
		JODIKCJCEIP = GetComponentInChildren<Animator>();
	}

	private void Update()
	{
		float num = moveSpeed.Evaluate(characterController.animState.PALNGIABCAP.z);
		JODIKCJCEIP.SetFloat("Speed", num);
		characterController.FEEJPOONKEC(characterController.transform.forward * Time.deltaTime * num, Quaternion.identity);
	}

	public override Vector3 BKNBAOAFIOH()
	{
		if (pivotOffset == 0f)
		{
			return transform.position;
		}
		return transform.position + transform.forward * pivotOffset;
	}
}
