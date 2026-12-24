namespace UnityEngine
{
	[RequiredByNativeCode]
	[NativeHeader("Modules/Physics/BoxCollider.h")]
	public class BoxCollider : Collider
	{
		public Vector3 center
		{
			get
			{
				get_center_Injected(out var ret);
				return ret;
			}
			set
			{
				set_center_Injected(ref value);
			}
		}

		public Vector3 size
		{
			get
			{
				get_size_Injected(out var ret);
				return ret;
			}
			set
			{
				set_size_Injected(ref value);
			}
		}

		[Obsolete("Use BoxCollider.size instead. (UnityUpgradable) -> size")]
		public Vector3 extents
		{
			get
			{
				return size * 0.5f;
			}
			set
			{
				size = value * 2f;
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_center_Injected(out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_center_Injected(ref Vector3 value);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_size_Injected(out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_size_Injected(ref Vector3 value);
	}
}
