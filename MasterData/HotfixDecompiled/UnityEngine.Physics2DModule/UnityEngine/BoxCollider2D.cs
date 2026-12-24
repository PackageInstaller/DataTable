namespace UnityEngine
{
	[NativeHeader("Modules/Physics2D/Public/BoxCollider2D.h")]
	public sealed class BoxCollider2D : Collider2D
	{
		public Vector2 size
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

		public extern float edgeRadius
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool autoTiling
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[Obsolete("BoxCollider2D.center has been deprecated. Use BoxCollider2D.offset instead (UnityUpgradable) -> offset", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Vector2 center
		{
			get
			{
				return Vector2.zero;
			}
			set
			{
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void get_size_Injected(out Vector2 ret);

		[MethodImpl((MethodImplOptions)4096)]
		[SpecialName]
		private extern void set_size_Injected(ref Vector2 value);
	}
}
