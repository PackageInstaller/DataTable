namespace UnityEngine
{
	[RequiredByNativeCode]
	[NativeHeader("Modules/Physics/CapsuleCollider.h")]
	public class CapsuleCollider : Collider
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

		public extern float radius
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float height
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern int direction
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		internal Vector2 GetGlobalExtents()
		{
			GetGlobalExtents_Injected(out var ret);
			return ret;
		}

		internal Matrix4x4 CalculateTransform()
		{
			CalculateTransform_Injected(out var ret);
			return ret;
		}

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_center_Injected(out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_center_Injected(ref Vector3 value);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void GetGlobalExtents_Injected(out Vector2 ret);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void CalculateTransform_Injected(out Matrix4x4 ret);
	}
}
