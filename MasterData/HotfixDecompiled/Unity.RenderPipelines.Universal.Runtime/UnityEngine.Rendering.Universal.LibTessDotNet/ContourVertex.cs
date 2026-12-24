namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal struct ContourVertex
	{
		public Vec3 Position;

		public object Data;

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(2914))
			{
				return WrappersManagerImpl.GetPatch(2914).__Gen_Wrap_919(ref this);
			}
			return $"{Position}, {Data}";
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
