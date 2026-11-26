using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public sealed class UnityCharacterAnimator : MonoBehaviour
{
	private static readonly int Speed = Animator.StringToHash("Speed");

	private static readonly int Ground = Animator.StringToHash("OnGround");

	private static readonly int Crouch = Animator.StringToHash("Crouch");

	private static readonly int Jump = Animator.StringToHash("Jump");

	private static readonly int JumpLeg = Animator.StringToHash("JumpLeg");

	[SerializeField]
	public Character _character;

	private bool _isCharacterNull;

	private void Update()
	{
		if (!_isCharacterNull)
		{
			float deltaTime = Time.deltaTime;
			Animator animator = _character.GetAnimator();
			Vector3 vector = transform.InverseTransformDirection(_character.GetMovementDirection());
			if (vector == Vector3.zero)
			{
				animator.SetBool("Running", value: false);
			}
			else
			{
				animator.SetBool("Running", value: true);
			}
			float num = ((_character.useRootMotion && (bool)_character.GetRootMotionController()) ? vector.z : Mathf.InverseLerp(0f, _character.GetMaxSpeed(), _character.GetSpeed()));
			animator.SetFloat(Speed, num, 0.1f, deltaTime);
			animator.SetBool(Ground, _character.IsGrounded());
			animator.SetBool(Crouch, _character.IsCrouching());
			if (_character.IsFalling())
			{
				animator.SetFloat(Jump, _character.GetVelocity().y, 0.1f, deltaTime);
			}
			float value = ((Mathf.Repeat(animator.GetCurrentAnimatorStateInfo(0).normalizedTime + 0.2f, 1f) < 0.5f) ? 1f : (-1f)) * num;
			if (_character.IsGrounded())
			{
				animator.SetFloat(JumpLeg, value);
			}
		}
	}

	private void Start()
	{
		_isCharacterNull = _character == null;
	}
}
