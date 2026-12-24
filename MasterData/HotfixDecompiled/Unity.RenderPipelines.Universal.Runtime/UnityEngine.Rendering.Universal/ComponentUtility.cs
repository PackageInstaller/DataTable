namespace UnityEngine.Rendering.Universal
{
	public static class ComponentUtility
	{
		public static bool IsUniversalCamera(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(990))
			{
				return WrappersManagerImpl.GetPatch(990).__Gen_Wrap_0(camera);
			}
			return camera.GetComponent<UniversalAdditionalCameraData>() != null;
		}

		public static bool IsUniversalLight(Light light)
		{
			if (WrappersManagerImpl.IsPatched(991))
			{
				return WrappersManagerImpl.GetPatch(991).__Gen_Wrap_0(light);
			}
			return light.GetComponent<UniversalAdditionalLightData>() != null;
		}
	}
}
