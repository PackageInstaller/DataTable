namespace UnityEngine
{
	[RequireComponent(typeof(Transform), typeof(Rigidbody2D))]
	[NativeHeader("Modules/Physics2D/Joint2D.h")]
	public class Joint2D : Behaviour
	{
		public extern Rigidbody2D connectedBody
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}
	}
}
