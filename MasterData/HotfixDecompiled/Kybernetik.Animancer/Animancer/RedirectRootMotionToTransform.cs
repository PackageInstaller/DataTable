namespace Animancer
{
	[AddComponentMenu("Animancer/Redirect Root Motion To Transform")]
	[HelpURL("https://kybernetik.com.au/animancer/api/Animancer/RedirectRootMotionToTransform")]
	public class RedirectRootMotionToTransform : RedirectRootMotion<Transform>
	{
		public override Vector3 Position
		{
			get
			{
				return Target.position;
			}
			set
			{
				Target.position = value;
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
				Target.rotation = value;
			}
		}
	}
}
