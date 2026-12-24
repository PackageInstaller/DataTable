namespace UnityEngine.Rendering.Universal
{
	public static class LightExtensions
	{
		public static UniversalAdditionalLightData GetUniversalAdditionalLightData(this Light light)
		{
			if (WrappersManagerImpl.IsPatched(2386))
			{
				return WrappersManagerImpl.GetPatch(2386).__Gen_Wrap_788(light);
			}
			GameObject gameObject = light.gameObject;
			if (!gameObject.TryGetComponent<UniversalAdditionalLightData>(out var component))
			{
				return gameObject.AddComponent<UniversalAdditionalLightData>();
			}
			return component;
		}
	}
}
