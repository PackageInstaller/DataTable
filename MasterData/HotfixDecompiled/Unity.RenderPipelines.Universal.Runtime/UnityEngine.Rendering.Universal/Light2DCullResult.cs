namespace UnityEngine.Rendering.Universal
{
	internal class Light2DCullResult : ILight2DCullResult
	{
		private List<Light2D> m_VisibleLights = new List<Light2D>();

		private List<ShadowCasterGroup2D> m_VisibleShadows = new List<ShadowCasterGroup2D>();

		public List<Light2D> visibleLights
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(597))
				{
					return WrappersManagerImpl.GetPatch(597).__Gen_Wrap_240(this);
				}
				return m_VisibleLights;
			}
		}

		public List<ShadowCasterGroup2D> visibleShadows
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(598))
				{
					return WrappersManagerImpl.GetPatch(598).__Gen_Wrap_241(this);
				}
				return m_VisibleShadows;
			}
		}

		public bool IsSceneLit()
		{
			if (WrappersManagerImpl.IsPatched(599))
			{
				return WrappersManagerImpl.GetPatch(599).__Gen_Wrap_0(this);
			}
			return Light2DManager.lights.Count > 0;
		}

		public LightStats GetLightStatsByLayer(int layer)
		{
			if (WrappersManagerImpl.IsPatched(600))
			{
				return WrappersManagerImpl.GetPatch(600).__Gen_Wrap_242(this, layer);
			}
			LightStats result = default;
			foreach (Light2D visibleLight in visibleLights)
			{
				if (visibleLight.IsLitLayer(layer))
				{
					result.totalLights++;
					if (visibleLight.normalMapQuality != Light2D.NormalMapQuality.Disabled)
					{
						result.totalNormalMapUsage++;
					}
					if (visibleLight.volumeIntensity > 0f)
					{
						result.totalVolumetricUsage++;
					}
					result.blendStylesUsed |= (uint)(1 << visibleLight.blendStyleIndex);
					if (visibleLight.lightType != Light2D.LightType.Global)
					{
						result.blendStylesWithLights |= (uint)(1 << visibleLight.blendStyleIndex);
					}
				}
			}
			return result;
		}

		public void SetupCulling(ref ScriptableCullingParameters cullingParameters, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(601))
			{
				WrappersManagerImpl.GetPatch(601).__Gen_Wrap_246(this, ref cullingParameters, camera);
				return;
			}
			m_VisibleLights.Clear();
			foreach (Light2D light in Light2DManager.lights)
			{
				if ((camera.cullingMask & (1 << light.gameObject.layer)) == 0)
				{
					continue;
				}
				if (light.lightType == Light2D.LightType.Global)
				{
					m_VisibleLights.Add(light);
					continue;
				}
				Vector3 position = light.boundingSphere.position;
				bool flag = false;
				for (int i = 0; i < cullingParameters.cullingPlaneCount; i++)
				{
					Plane cullingPlane = cullingParameters.GetCullingPlane(i);
					if (math.dot(position, cullingPlane.normal) + cullingPlane.distance < 0f - light.boundingSphere.radius)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					m_VisibleLights.Add(light);
				}
			}
			m_VisibleLights.Sort((Light2D l1, Light2D l2) => l1.lightOrder - l2.lightOrder);
			m_VisibleShadows.Clear();
			if (ShadowCasterGroup2DManager.shadowCasterGroups == null)
			{
				return;
			}
			foreach (ShadowCasterGroup2D shadowCasterGroup in ShadowCasterGroup2DManager.shadowCasterGroups)
			{
				List<ShadowCaster2D> shadowCasters = shadowCasterGroup.GetShadowCasters();
				if (shadowCasters == null)
				{
					continue;
				}
				foreach (ShadowCaster2D item in shadowCasters)
				{
					foreach (Light2D visibleLight in m_VisibleLights)
					{
						if (item.IsLit(visibleLight) && !m_VisibleShadows.Contains(shadowCasterGroup))
						{
							m_VisibleShadows.Add(shadowCasterGroup);
							break;
						}
					}
					if (m_VisibleShadows.Contains(shadowCasterGroup))
					{
						break;
					}
				}
			}
		}
	}
}
