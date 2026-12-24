namespace UnityEngine
{
	[NativeHeader("Modules/Physics/PhysicMaterial.h")]
	public class PhysicMaterial : Object
	{
		public extern float dynamicFriction
		{
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float staticFriction
		{
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern PhysicMaterialCombine frictionCombine
		{
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public PhysicMaterial()
		{
			Internal_CreateDynamicsMaterial(this, "DynamicMaterial");
		}

		public PhysicMaterial(string name)
		{
			Internal_CreateDynamicsMaterial(this, name);
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void Internal_CreateDynamicsMaterial([Writable] PhysicMaterial mat, string name);
	}
}
