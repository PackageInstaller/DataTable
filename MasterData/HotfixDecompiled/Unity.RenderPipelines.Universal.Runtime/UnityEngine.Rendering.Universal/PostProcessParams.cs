namespace UnityEngine.Rendering.Universal
{
	internal struct PostProcessParams
	{
		public Material blitMaterial;

		public GraphicsFormat requestHDRFormat;

		public static PostProcessParams Create()
		{
			if (WrappersManagerImpl.IsPatched(2089))
			{
				return WrappersManagerImpl.GetPatch(2089).__Gen_Wrap_677();
			}
			PostProcessParams result = default;
			result.blitMaterial = null;
			result.requestHDRFormat = GraphicsFormat.None;
			return result;
		}
	}
}
