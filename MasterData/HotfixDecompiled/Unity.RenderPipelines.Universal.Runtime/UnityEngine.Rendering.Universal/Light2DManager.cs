namespace UnityEngine.Rendering.Universal
{
	internal static class Light2DManager
	{
		private static SortingLayer[] s_SortingLayers;

		public static List<Light2D> lights { get; } = new List<Light2D>();

		public static void RegisterLight(Light2D light)
		{
			if (WrappersManagerImpl.IsPatched(571))
			{
				WrappersManagerImpl.GetPatch(571).__Gen_Wrap_1(light);
				return;
			}
			lights.Add(light);
			ErrorIfDuplicateGlobalLight(light);
		}

		public static void DeregisterLight(Light2D light)
		{
			if (WrappersManagerImpl.IsPatched(573))
			{
				WrappersManagerImpl.GetPatch(573).__Gen_Wrap_1(light);
			}
			else
			{
				lights.Remove(light);
			}
		}

		public static void ErrorIfDuplicateGlobalLight(Light2D light)
		{
			if (WrappersManagerImpl.IsPatched(527))
			{
				WrappersManagerImpl.GetPatch(527).__Gen_Wrap_1(light);
			}
			else
			{
				if (light.lightType != Light2D.LightType.Global)
				{
					return;
				}
				int[] affectedSortingLayers = light.affectedSortingLayers;
				foreach (int num in affectedSortingLayers)
				{
					if (ContainsDuplicateGlobalLight(num, light.blendStyleIndex))
					{
						Debug.LogError("More than one global light on layer " + SortingLayer.IDToName(num) + " for light blend style index " + light.blendStyleIndex);
					}
				}
			}
		}

		public static bool GetGlobalColor(int sortingLayerIndex, int blendStyleIndex, out Color color)
		{
			if (WrappersManagerImpl.IsPatched(609))
			{
				return WrappersManagerImpl.GetPatch(609).__Gen_Wrap_247(sortingLayerIndex, blendStyleIndex, out color);
			}
			bool flag = false;
			color = Color.black;
			foreach (Light2D light in lights)
			{
				if (light.lightType == Light2D.LightType.Global && light.blendStyleIndex == blendStyleIndex && light.IsLitLayer(sortingLayerIndex))
				{
					if (true)
					{
						color = light.color * light.intensity;
						return true;
					}
					if (!flag)
					{
						color = light.color * light.intensity;
						flag = true;
					}
				}
			}
			return flag;
		}

		private static bool ContainsDuplicateGlobalLight(int sortingLayerIndex, int blendStyleIndex)
		{
			if (WrappersManagerImpl.IsPatched(529))
			{
				return WrappersManagerImpl.GetPatch(529).__Gen_Wrap_230(sortingLayerIndex, blendStyleIndex);
			}
			int num = 0;
			foreach (Light2D light in lights)
			{
				if (light.lightType == Light2D.LightType.Global && light.blendStyleIndex == blendStyleIndex && light.IsLitLayer(sortingLayerIndex))
				{
					if (num > 0)
					{
						return true;
					}
					num++;
				}
			}
			return false;
		}

		public static SortingLayer[] GetCachedSortingLayer()
		{
			if (WrappersManagerImpl.IsPatched(565))
			{
				return WrappersManagerImpl.GetPatch(565).__Gen_Wrap_237();
			}
			if (s_SortingLayers == null)
			{
				s_SortingLayers = SortingLayer.layers;
			}
			return s_SortingLayers;
		}
	}
}
