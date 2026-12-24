namespace UnityEngine.Rendering.Universal
{
	internal static class LayerUtility
	{
		private static LayerBatch[] s_LayerBatches;

		public static uint maxTextureCount { get; private set; }

		public static void InitializeBudget(uint maxTextureCount)
		{
			if (WrappersManagerImpl.IsPatched(710))
			{
				WrappersManagerImpl.GetPatch(710).__Gen_Wrap_290(maxTextureCount);
			}
			else
			{
				LayerUtility.maxTextureCount = math.max(4u, maxTextureCount);
			}
		}

		private static bool CanBatchLightsInLayer(int layerIndex1, int layerIndex2, SortingLayer[] sortingLayers, ILight2DCullResult lightCullResult)
		{
			if (WrappersManagerImpl.IsPatched(725))
			{
				return WrappersManagerImpl.GetPatch(725).__Gen_Wrap_294(layerIndex1, layerIndex2, sortingLayers, lightCullResult);
			}
			int id = sortingLayers[layerIndex1].id;
			int id2 = sortingLayers[layerIndex2].id;
			foreach (Light2D visibleLight in lightCullResult.visibleLights)
			{
				if (visibleLight.IsLitLayer(id) != visibleLight.IsLitLayer(id2))
				{
					return false;
				}
			}
			foreach (ShadowCasterGroup2D visibleShadow in lightCullResult.visibleShadows)
			{
				foreach (ShadowCaster2D shadowCaster in visibleShadow.GetShadowCasters())
				{
					if (shadowCaster.IsShadowedLayer(id) != shadowCaster.IsShadowedLayer(id2))
					{
						return false;
					}
				}
			}
			return true;
		}

		private static int FindUpperBoundInBatch(int startLayerIndex, SortingLayer[] sortingLayers, ILight2DCullResult lightCullResult)
		{
			if (WrappersManagerImpl.IsPatched(724))
			{
				return WrappersManagerImpl.GetPatch(724).__Gen_Wrap_295(startLayerIndex, sortingLayers, lightCullResult);
			}
			for (int i = startLayerIndex + 1; i < sortingLayers.Length; i++)
			{
				if (!CanBatchLightsInLayer(startLayerIndex, i, sortingLayers, lightCullResult))
				{
					return i - 1;
				}
			}
			return sortingLayers.Length - 1;
		}

		private static void InitializeBatchInfos(SortingLayer[] cachedSortingLayers)
		{
			if (WrappersManagerImpl.IsPatched(722))
			{
				WrappersManagerImpl.GetPatch(722).__Gen_Wrap_1(cachedSortingLayers);
				return;
			}
			int num = cachedSortingLayers.Length;
			bool flag = s_LayerBatches == null;
			if (s_LayerBatches == null)
			{
				s_LayerBatches = new LayerBatch[num];
			}
			if (flag)
			{
				for (int i = 0; i < s_LayerBatches.Length; i++)
				{
					s_LayerBatches[i].InitRTIds(i);
				}
			}
		}

		public static LayerBatch[] CalculateBatches(ILight2DCullResult lightCullResult, out int batchCount)
		{
			if (WrappersManagerImpl.IsPatched(721))
			{
				return WrappersManagerImpl.GetPatch(721).__Gen_Wrap_296(lightCullResult, out batchCount);
			}
			SortingLayer[] cachedSortingLayer = Light2DManager.GetCachedSortingLayer();
			InitializeBatchInfos(cachedSortingLayer);
			batchCount = 0;
			int num = 0;
			while (num < cachedSortingLayer.Length)
			{
				int id = cachedSortingLayer[num].id;
				LightStats lightStatsByLayer = lightCullResult.GetLightStatsByLayer(id);
				ref LayerBatch reference = ref s_LayerBatches[batchCount++];
				int num2 = FindUpperBoundInBatch(num, cachedSortingLayer, lightCullResult);
				short num3 = (short)cachedSortingLayer[num].value;
				short lowerBound = ((num == 0) ? short.MinValue : num3);
				short num4 = (short)cachedSortingLayer[num2].value;
				short upperBound = ((num2 == cachedSortingLayer.Length - 1) ? short.MaxValue : num4);
				SortingLayerRange layerRange = new SortingLayerRange(lowerBound, upperBound);
				reference.startLayerID = id;
				reference.endLayerValue = num4;
				reference.layerRange = layerRange;
				reference.lightStats = lightStatsByLayer;
				num = num2 + 1;
			}
			return s_LayerBatches;
		}
	}
}
