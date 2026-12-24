namespace UnityEngine
{
	[NativeHeader("Modules/Physics/SphereCollider.h")]
	[RequiredByNativeCode]
	public class SphereCollider : Collider
	{
		public Vector3 center
		{
			get
			{
				get_center_Injected(out var ret);
				return ret;
			}
		}

		public extern float radius
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_center_Injected(out Vector3 ret);
	}
}
