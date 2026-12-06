using UnityEngine;

namespace RootMotion.Demos;

public class CharacterAnimationThirdPerson : CharacterAnimationBase
{
	public CharacterThirdPerson characterController;

	[SerializeField]
	private float turnSensitivity = 0.2f;

	[SerializeField]
	private float turnSpeed = 5f;

	[SerializeField]
	private float runCycleLegOffset = 0.2f;

	[SerializeField]
	[Range(0.1f, 3f)]
	private float animSpeedMultiplier = 1f;

	protected Animator JODIKCJCEIP;

	private Vector3 GFFBOJEENAO;

	private const string NPOOMNKIDFD = "Grounded Directional";

	private const string BCBKEPKPKPP = "Grounded Strafe";

	private float JNJCPFFGNOJ;

	private float FCFCIEMONPC;

	private bool CCMNPOINKEG;

	public override bool OJOGOFDLFAD
	{
		get
		{
			if (!JODIKCJCEIP.GetCurrentAnimatorStateInfo(0).IsName("Grounded Directional"))
			{
				return JODIKCJCEIP.GetCurrentAnimatorStateInfo(0).IsName("Grounded Strafe");
			}
			return true;
		}
	}

	private void OnAnimatorMove()
	{
		Vector3 vector = JODIKCJCEIP.deltaRotation * Vector3.forward;
		JNJCPFFGNOJ += Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		characterController.FEEJPOONKEC(JODIKCJCEIP.deltaPosition, JODIKCJCEIP.deltaRotation);
	}

	protected virtual void Update()
	{
		if (Time.deltaTime != 0f)
		{
			DEBMMLPHKPF = JODIKCJCEIP.updateMode == AnimatorUpdateMode.AnimatePhysics;
			if (characterController.animState.HJKPCMBFLKK && !CCMNPOINKEG)
			{
				float value = (float)((Mathf.Repeat(JODIKCJCEIP.GetCurrentAnimatorStateInfo(0).normalizedTime + runCycleLegOffset, 1f) < 0.5f) ? 1 : (-1)) * characterController.animState.PALNGIABCAP.z;
				JODIKCJCEIP.SetFloat("JumpLeg", value);
			}
			CCMNPOINKEG = characterController.animState.HJKPCMBFLKK;
			float num = 0f - KJPLDFOPIAE(GFFBOJEENAO) - JNJCPFFGNOJ;
			JNJCPFFGNOJ = 0f;
			GFFBOJEENAO = transform.forward;
			num *= turnSensitivity * 0.01f;
			num = Mathf.Clamp(num / Time.deltaTime, -1f, 1f);
			JODIKCJCEIP.SetFloat("Turn", Mathf.Lerp(JODIKCJCEIP.GetFloat("Turn"), num, Time.deltaTime * turnSpeed));
			JODIKCJCEIP.SetFloat("Forward", characterController.animState.PALNGIABCAP.z);
			JODIKCJCEIP.SetFloat("Right", characterController.animState.PALNGIABCAP.x);
			JODIKCJCEIP.SetBool("Crouch", characterController.animState.EFMPIBOCGGO);
			JODIKCJCEIP.SetBool("OnGround", characterController.animState.ALMLMODJEIC);
			JODIKCJCEIP.SetBool("IsStrafing", characterController.animState.DHJCAEBIPNJ);
			if (!characterController.animState.ALMLMODJEIC)
			{
				JODIKCJCEIP.SetFloat("Jump", characterController.animState.EFJNLHMCNIG);
			}
			if (characterController.doubleJumpEnabled)
			{
				JODIKCJCEIP.SetBool("DoubleJump", characterController.animState.DGEKIHOJIAC);
			}
			characterController.animState.DGEKIHOJIAC = false;
			if (characterController.animState.ALMLMODJEIC && characterController.animState.PALNGIABCAP.z > 0f)
			{
				JODIKCJCEIP.speed = animSpeedMultiplier;
			}
			else
			{
				JODIKCJCEIP.speed = 1f;
			}
		}
	}

	public override Vector3 BKNBAOAFIOH()
	{
		return JODIKCJCEIP.pivotPosition;
	}

	protected override void Start()
	{
		base.Start();
		JODIKCJCEIP = GetComponent<Animator>();
		GFFBOJEENAO = transform.forward;
	}
}
