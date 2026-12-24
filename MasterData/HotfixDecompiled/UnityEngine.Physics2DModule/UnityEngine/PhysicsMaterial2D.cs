namespace UnityEngine
{
	[NativeHeader("Modules/Physics2D/Public/PhysicsMaterial2D.h")]
	public sealed class PhysicsMaterial2D : Object
	{
		public extern float bounciness
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float friction
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public PhysicsMaterial2D()
		{
			Create_Internal(this, null);
		}

		public PhysicsMaterial2D(string name)
		{
			Create_Internal(this, name);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("Create_Binding")]
		private static extern void Create_Internal([Writable] PhysicsMaterial2D scriptMaterial, string name);
	}
}
