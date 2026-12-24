namespace UnityEngine
{
	[NativeHeader("Modules/Physics2D/AnchoredJoint2D.h")]
	public class AnchoredJoint2D : Joint2D
	{
		public Vector2 connectedAnchor
		{
			get
			{
				get_connectedAnchor_Injected(out var ret);
				return ret;
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_connectedAnchor_Injected(out Vector2 ret);
	}
}
