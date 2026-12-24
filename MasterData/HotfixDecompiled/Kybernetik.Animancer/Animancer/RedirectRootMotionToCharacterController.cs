namespace Animancer
{
	[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/RedirectRootMotionToCharacterController")]
	[AddComponentMenu("Animancer/Redirect Root Motion To Character Controller")]
	public class RedirectRootMotionToCharacterController : RedirectRootMotion<CharacterController>
	{
		public override Vector3 Position
		{
			get
			{
				return Target.transform.position;
			}
			set
			{
				Target.Move(value - Position);
			}
		}

		public override Quaternion Rotation
		{
			get
			{
				return Target.transform.rotation;
			}
			set
			{
				Target.transform.rotation = value;
			}
		}

		protected override void OnAnimatorMove()
		{
			if (ApplyRootMotion)
			{
				Target.Move(Animator.deltaPosition);
				Target.transform.rotation *= Animator.deltaRotation;
			}
		}
	}
}
