namespace Animancer
{
	[AddComponentMenu("Animancer/Redirect Root Motion To Rigidbody")]
	[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/RedirectRootMotionToRigidbody")]
	public class RedirectRootMotionToRigidbody : RedirectRootMotion<Rigidbody>
	{
		public override Vector3 Position
		{
			get
			{
				return Target.position;
			}
			set
			{
				Target.MovePosition(value);
			}
		}

		public override Quaternion Rotation
		{
			get
			{
				return Target.rotation;
			}
			set
			{
				Target.MoveRotation(value);
			}
		}
	}
}
