namespace UnityEngine.Rendering.Universal
{
	public static class ShadowUtils
	{
		internal static readonly bool m_ForceShadowPointSampling;

		internal const int kMinimumPunctualLightHardShadowResolution = 8;

		internal const int kMinimumPunctualLightSoftShadowResolution = 16;

		static ShadowUtils()
		{
			m_ForceShadowPointSampling = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Metal && GraphicsSettings.HasShaderDefine(Graphics.activeTier, BuiltinShaderDefine.UNITY_METAL_SHADOWS_USE_POINT_FILTERING);
		}

		[IDTag(1)]
		public static bool ExtractDirectionalLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, int cascadeIndex, int shadowmapWidth, int shadowmapHeight, int shadowResolution, float shadowNearPlane, out Vector4 cascadeSplitDistance, out ShadowSliceData shadowSliceData, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix)
		{
			if (WrappersManagerImpl.IsPatched(2253))
			{
				return WrappersManagerImpl.GetPatch(2253).__Gen_Wrap_733(ref cullResults, ref shadowData, shadowLightIndex, cascadeIndex, shadowmapWidth, shadowmapHeight, shadowResolution, shadowNearPlane, out cascadeSplitDistance, out shadowSliceData, out viewMatrix, out projMatrix);
			}
			bool result = ExtractDirectionalLightMatrix(ref cullResults, ref shadowData, shadowLightIndex, cascadeIndex, shadowmapWidth, shadowmapHeight, shadowResolution, shadowNearPlane, out cascadeSplitDistance, out shadowSliceData);
			viewMatrix = shadowSliceData.viewMatrix;
			projMatrix = shadowSliceData.projectionMatrix;
			return result;
		}

		[IDTag(0)]
		public static bool ExtractDirectionalLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, int cascadeIndex, int shadowmapWidth, int shadowmapHeight, int shadowResolution, float shadowNearPlane, out Vector4 cascadeSplitDistance, out ShadowSliceData shadowSliceData)
		{
			if (WrappersManagerImpl.IsPatched(2254))
			{
				return WrappersManagerImpl.GetPatch(2254).__Gen_Wrap_732(ref cullResults, ref shadowData, shadowLightIndex, cascadeIndex, shadowmapWidth, shadowmapHeight, shadowResolution, shadowNearPlane, out cascadeSplitDistance, out shadowSliceData);
			}
			bool result = cullResults.ComputeDirectionalShadowMatricesAndCullingPrimitives(shadowLightIndex, cascadeIndex, shadowData.mainLightShadowCascadesCount, shadowData.mainLightShadowCascadesSplit, shadowResolution, shadowNearPlane, out shadowSliceData.viewMatrix, out shadowSliceData.projectionMatrix, out shadowSliceData.splitData);
			cascadeSplitDistance = shadowSliceData.splitData.cullingSphere;
			shadowSliceData.offsetX = cascadeIndex % 2 * shadowResolution;
			shadowSliceData.offsetY = cascadeIndex / 2 * shadowResolution;
			shadowSliceData.resolution = shadowResolution;
			shadowSliceData.shadowTransform = GetShadowTransform(shadowSliceData.projectionMatrix, shadowSliceData.viewMatrix);
			shadowSliceData.splitData.shadowCascadeBlendCullingFactor = 1f;
			if (shadowData.mainLightShadowCascadesCount > 1)
			{
				ApplySliceTransform(ref shadowSliceData, shadowmapWidth, shadowmapHeight);
			}
			return result;
		}

		public static bool ExtractSpotLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, out Matrix4x4 shadowMatrix, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData splitData)
		{
			if (WrappersManagerImpl.IsPatched(2257))
			{
				return WrappersManagerImpl.GetPatch(2257).__Gen_Wrap_734(ref cullResults, ref shadowData, shadowLightIndex, out shadowMatrix, out viewMatrix, out projMatrix, out splitData);
			}
			bool result = cullResults.ComputeSpotShadowMatricesAndCullingPrimitives(shadowLightIndex, out viewMatrix, out projMatrix, out splitData);
			shadowMatrix = GetShadowTransform(projMatrix, viewMatrix);
			return result;
		}

		public static bool ExtractPointLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, CubemapFace cubemapFace, float fovBias, out Matrix4x4 shadowMatrix, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData splitData)
		{
			if (WrappersManagerImpl.IsPatched(2258))
			{
				return WrappersManagerImpl.GetPatch(2258).__Gen_Wrap_735(ref cullResults, ref shadowData, shadowLightIndex, cubemapFace, fovBias, out shadowMatrix, out viewMatrix, out projMatrix, out splitData);
			}
			bool result = cullResults.ComputePointShadowMatricesAndCullingPrimitives(shadowLightIndex, cubemapFace, fovBias, out viewMatrix, out projMatrix, out splitData);
			viewMatrix.m10 = 0f - viewMatrix.m10;
			viewMatrix.m11 = 0f - viewMatrix.m11;
			viewMatrix.m12 = 0f - viewMatrix.m12;
			viewMatrix.m13 = 0f - viewMatrix.m13;
			shadowMatrix = GetShadowTransform(projMatrix, viewMatrix);
			return result;
		}

		[IDTag(0)]
		public static void RenderShadowSlice(CommandBuffer cmd, ref ScriptableRenderContext context, ref ShadowSliceData shadowSliceData, ref ShadowDrawingSettings settings, Matrix4x4 proj, Matrix4x4 view)
		{
			if (WrappersManagerImpl.IsPatched(2259))
			{
				WrappersManagerImpl.GetPatch(2259).__Gen_Wrap_736(cmd, ref context, ref shadowSliceData, ref settings, proj, view);
				return;
			}
			cmd.SetGlobalDepthBias(1f, 2.5f);
			cmd.SetViewport(new Rect(shadowSliceData.offsetX, shadowSliceData.offsetY, shadowSliceData.resolution, shadowSliceData.resolution));
			cmd.SetViewProjectionMatrices(view, proj);
			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			context.DrawShadows(ref settings);
			cmd.DisableScissorRect();
			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			cmd.SetGlobalDepthBias(0f, 0f);
		}

		[IDTag(1)]
		public static void RenderShadowSlice(CommandBuffer cmd, ref ScriptableRenderContext context, ref ShadowSliceData shadowSliceData, ref ShadowDrawingSettings settings)
		{
			if (WrappersManagerImpl.IsPatched(2260))
			{
				WrappersManagerImpl.GetPatch(2260).__Gen_Wrap_737(cmd, ref context, ref shadowSliceData, ref settings);
			}
			else
			{
				RenderShadowSlice(cmd, ref context, ref shadowSliceData, ref settings, shadowSliceData.projectionMatrix, shadowSliceData.viewMatrix);
			}
		}

		public static int GetMaxTileResolutionInAtlas(int atlasWidth, int atlasHeight, int tileCount)
		{
			if (WrappersManagerImpl.IsPatched(2261))
			{
				return WrappersManagerImpl.GetPatch(2261).__Gen_Wrap_738(atlasWidth, atlasHeight, tileCount);
			}
			int num = Mathf.Min(atlasWidth, atlasHeight);
			for (int num2 = atlasWidth / num * atlasHeight / num; num2 < tileCount; num2 = atlasWidth / num * atlasHeight / num)
			{
				num >>= 1;
			}
			return num;
		}

		public static void ApplySliceTransform(ref ShadowSliceData shadowSliceData, int atlasWidth, int atlasHeight)
		{
			if (WrappersManagerImpl.IsPatched(2256))
			{
				WrappersManagerImpl.GetPatch(2256).__Gen_Wrap_731(ref shadowSliceData, atlasWidth, atlasHeight);
				return;
			}
			Matrix4x4 identity = Matrix4x4.identity;
			float num = 1f / (float)atlasWidth;
			float num2 = 1f / (float)atlasHeight;
			identity.m00 = (float)shadowSliceData.resolution * num;
			identity.m11 = (float)shadowSliceData.resolution * num2;
			identity.m03 = (float)shadowSliceData.offsetX * num;
			identity.m13 = (float)shadowSliceData.offsetY * num2;
			shadowSliceData.shadowTransform = identity * shadowSliceData.shadowTransform;
		}

		public static Vector4 GetShadowBias(ref VisibleLight shadowLight, int shadowLightIndex, ref ShadowData shadowData, Matrix4x4 lightProjectionMatrix, float shadowResolution)
		{
			if (WrappersManagerImpl.IsPatched(2262))
			{
				return WrappersManagerImpl.GetPatch(2262).__Gen_Wrap_740(ref shadowLight, shadowLightIndex, ref shadowData, lightProjectionMatrix, shadowResolution);
			}
			if (shadowLightIndex < 0 || shadowLightIndex >= shadowData.bias.Count)
			{
				Debug.LogWarning($"{shadowLightIndex} is not a valid light index.");
				return Vector4.zero;
			}
			float num;
			if (shadowLight.lightType == LightType.Directional)
			{
				num = 2f / lightProjectionMatrix.m00;
			}
			else if (shadowLight.lightType == LightType.Spot)
			{
				num = Mathf.Tan(shadowLight.spotAngle * 0.5f * (MathF.PI / 180f)) * shadowLight.range;
			}
			else if (shadowLight.lightType == LightType.Point)
			{
				float pointLightShadowFrustumFovBiasInDegrees = AdditionalLightsShadowCasterPass.GetPointLightShadowFrustumFovBiasInDegrees((int)shadowResolution, shadowLight.light.shadows == LightShadows.Soft);
				num = Mathf.Tan((90f + pointLightShadowFrustumFovBiasInDegrees) * 0.5f * (MathF.PI / 180f)) * shadowLight.range;
			}
			else
			{
				Debug.LogWarning("Only point, spot and directional shadow casters are supported in universal pipeline");
				num = 0f;
			}
			float num2 = num / shadowResolution;
			float num3 = (0f - shadowData.bias[shadowLightIndex].x) * num2;
			float num4 = (0f - shadowData.bias[shadowLightIndex].y) * num2;
			if (shadowLight.lightType == LightType.Point)
			{
				num4 = 0f;
			}
			if (shadowData.supportsSoftShadows && shadowLight.light.shadows == LightShadows.Soft)
			{
				SoftShadowQuality softShadowQuality = SoftShadowQuality.Medium;
				if (shadowLight.light.TryGetComponent<UniversalAdditionalLightData>(out var component))
				{
					softShadowQuality = component.softShadowQuality;
				}
				float num5 = 2.5f;
				switch (softShadowQuality)
				{
				case SoftShadowQuality.High:
					num5 = 3.5f;
					break;
				case SoftShadowQuality.Medium:
					num5 = 2.5f;
					break;
				case SoftShadowQuality.Low:
					num5 = 1.5f;
					break;
				}
				num3 *= num5;
				num4 *= num5;
			}
			return new Vector4(num3, num4, 0f, 0f);
		}

		internal static void GetScaleAndBiasForLinearDistanceFade(float fadeDistance, float border, out float scale, out float bias)
		{
			if (WrappersManagerImpl.IsPatched(2265))
			{
				WrappersManagerImpl.GetPatch(2265).__Gen_Wrap_741(fadeDistance, border, out scale, out bias);
				return;
			}
			if (border < 0.0001f)
			{
				bias = (0f - fadeDistance) * (scale = 1000f);
				return;
			}
			border = 1f - border;
			border *= border;
			float num = border * fadeDistance;
			scale = 1f / (fadeDistance - num);
			bias = (0f - num) / (fadeDistance - num);
		}

		public static void SetupShadowCasterConstantBuffer(CommandBuffer cmd, ref VisibleLight shadowLight, Vector4 shadowBias)
		{
			if (WrappersManagerImpl.IsPatched(2266))
			{
				WrappersManagerImpl.GetPatch(2266).__Gen_Wrap_742(cmd, ref shadowLight, shadowBias);
				return;
			}
			cmd.SetGlobalVector("_ShadowBias", shadowBias);
			Vector3 vector = -shadowLight.localToWorldMatrix.GetColumn(2);
			cmd.SetGlobalVector("_LightDirection", new Vector4(vector.x, vector.y, vector.z, 0f));
			Vector3 vector2 = shadowLight.localToWorldMatrix.GetColumn(3);
			cmd.SetGlobalVector("_LightPosition", new Vector4(vector2.x, vector2.y, vector2.z, 1f));
		}

		private static RenderTextureDescriptor GetTemporaryShadowTextureDescriptor(int width, int height, int bits)
		{
			if (WrappersManagerImpl.IsPatched(2267))
			{
				return WrappersManagerImpl.GetPatch(2267).__Gen_Wrap_743(width, height, bits);
			}
			GraphicsFormat depthStencilFormat = GraphicsFormatUtility.GetDepthStencilFormat(bits, 0);
			RenderTextureDescriptor result = new RenderTextureDescriptor(width, height, GraphicsFormat.None, depthStencilFormat);
			result.shadowSamplingMode = ((!RenderingUtils.SupportsRenderTextureFormat(RenderTextureFormat.Shadowmap) || SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES2) ? ShadowSamplingMode.None : ShadowSamplingMode.CompareDepths);
			return result;
		}

		[Obsolete("Use AllocShadowRT or ShadowRTReAllocateIfNeeded")]
		public static RenderTexture GetTemporaryShadowTexture(int width, int height, int bits)
		{
			if (WrappersManagerImpl.IsPatched(2268))
			{
				return WrappersManagerImpl.GetPatch(2268).__Gen_Wrap_744(width, height, bits);
			}
			RenderTexture temporary = RenderTexture.GetTemporary(GetTemporaryShadowTextureDescriptor(width, height, bits));
			temporary.filterMode = ((!m_ForceShadowPointSampling) ? FilterMode.Bilinear : FilterMode.Point);
			temporary.wrapMode = TextureWrapMode.Clamp;
			return temporary;
		}

		public static bool ShadowRTNeedsReAlloc(RTHandle handle, int width, int height, int bits, int anisoLevel, float mipMapBias, string name)
		{
			if (WrappersManagerImpl.IsPatched(2269))
			{
				return WrappersManagerImpl.GetPatch(2269).__Gen_Wrap_745(handle, width, height, bits, anisoLevel, mipMapBias, name);
			}
			if (handle == null || handle.rt == null)
			{
				return true;
			}
			RenderTextureDescriptor temporaryShadowTextureDescriptor = GetTemporaryShadowTextureDescriptor(width, height, bits);
			if (m_ForceShadowPointSampling)
			{
				if (handle.rt.filterMode != FilterMode.Point)
				{
					return true;
				}
			}
			else if (handle.rt.filterMode != FilterMode.Bilinear)
			{
				return true;
			}
			return RenderingUtils.RTHandleNeedsReAlloc(handle, RTHandleResourcePool.CreateTextureDesc(temporaryShadowTextureDescriptor, TextureSizeMode.Explicit, anisoLevel, mipMapBias, (!m_ForceShadowPointSampling) ? FilterMode.Bilinear : FilterMode.Point, TextureWrapMode.Clamp, name), scaled: false);
		}

		public static RTHandle AllocShadowRT(int width, int height, int bits, int anisoLevel, float mipMapBias, string name)
		{
			if (WrappersManagerImpl.IsPatched(2270))
			{
				return WrappersManagerImpl.GetPatch(2270).__Gen_Wrap_746(width, height, bits, anisoLevel, mipMapBias, name);
			}
			return RTHandles.Alloc(GetTemporaryShadowTextureDescriptor(width, height, bits), (!m_ForceShadowPointSampling) ? FilterMode.Bilinear : FilterMode.Point, TextureWrapMode.Clamp, isShadowMap: true, 1, 0f, name);
		}

		public static bool ShadowRTReAllocateIfNeeded(ref RTHandle handle, int width, int height, int bits, int anisoLevel = 1, float mipMapBias = 0f, string name = "")
		{
			if (WrappersManagerImpl.IsPatched(2271))
			{
				return WrappersManagerImpl.GetPatch(2271).__Gen_Wrap_747(ref handle, width, height, bits, anisoLevel, mipMapBias, name);
			}
			if (ShadowRTNeedsReAlloc(handle, width, height, bits, anisoLevel, mipMapBias, name))
			{
				handle?.Release();
				handle = AllocShadowRT(width, height, bits, anisoLevel, mipMapBias, name);
				return true;
			}
			return false;
		}

		private static Matrix4x4 GetShadowTransform(Matrix4x4 proj, Matrix4x4 view)
		{
			if (WrappersManagerImpl.IsPatched(2255))
			{
				return WrappersManagerImpl.GetPatch(2255).__Gen_Wrap_730(proj, view);
			}
			if (SystemInfo.usesReversedZBuffer)
			{
				proj.m20 = 0f - proj.m20;
				proj.m21 = 0f - proj.m21;
				proj.m22 = 0f - proj.m22;
				proj.m23 = 0f - proj.m23;
			}
			Matrix4x4 matrix4x = proj * view;
			Matrix4x4 identity = Matrix4x4.identity;
			identity.m00 = 0.5f;
			identity.m11 = 0.5f;
			identity.m22 = 0.5f;
			identity.m03 = 0.5f;
			identity.m23 = 0.5f;
			identity.m13 = 0.5f;
			return identity * matrix4x;
		}

		internal static float SoftShadowQualityToShaderProperty(Light light, bool softShadowsEnabled)
		{
			if (WrappersManagerImpl.IsPatched(2272))
			{
				return WrappersManagerImpl.GetPatch(2272).__Gen_Wrap_748(light, softShadowsEnabled);
			}
			float num = (softShadowsEnabled ? 1f : 0f);
			if (light.TryGetComponent<UniversalAdditionalLightData>(out var component))
			{
				num *= (float)Math.Max((int)((component.softShadowQuality != SoftShadowQuality.UsePipelineSettings) ? new SoftShadowQuality?(component.softShadowQuality) : UniversalRenderPipeline.asset?.softShadowQuality).Value, 1);
			}
			return num;
		}

		internal static bool SupportsPerLightSoftShadowQuality()
		{
			if (WrappersManagerImpl.IsPatched(2273))
			{
				return WrappersManagerImpl.GetPatch(2273).__Gen_Wrap_40();
			}
			return true;
		}

		internal static void SetPerLightSoftShadowKeyword(CommandBuffer cmd, bool hasSoftShadows)
		{
			if (WrappersManagerImpl.IsPatched(2274))
			{
				WrappersManagerImpl.GetPatch(2274).__Gen_Wrap_30(cmd, hasSoftShadows);
			}
			else if (SupportsPerLightSoftShadowQuality())
			{
				CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", hasSoftShadows);
			}
		}

		internal static void SetSoftShadowQualityShaderKeywords(CommandBuffer cmd, ref ShadowData shadowData)
		{
			if (WrappersManagerImpl.IsPatched(2275))
			{
				WrappersManagerImpl.GetPatch(2275).__Gen_Wrap_749(cmd, ref shadowData);
				return;
			}
			CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", shadowData.isKeywordSoftShadowsEnabled);
			if (SupportsPerLightSoftShadowQuality())
			{
				CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_LOW", state: false);
				CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_MEDIUM", state: false);
				CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_HIGH", state: false);
				return;
			}
			if (shadowData.isKeywordSoftShadowsEnabled)
			{
				UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
				if ((object)asset != null && asset.softShadowQuality == SoftShadowQuality.Low)
				{
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_LOW", state: true);
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_MEDIUM", state: false);
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_HIGH", state: false);
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", state: false);
					return;
				}
			}
			if (shadowData.isKeywordSoftShadowsEnabled)
			{
				UniversalRenderPipelineAsset asset2 = UniversalRenderPipeline.asset;
				if ((object)asset2 != null && asset2.softShadowQuality == SoftShadowQuality.Medium)
				{
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_LOW", state: false);
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_MEDIUM", state: true);
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_HIGH", state: false);
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", state: false);
					return;
				}
			}
			if (shadowData.isKeywordSoftShadowsEnabled)
			{
				UniversalRenderPipelineAsset asset3 = UniversalRenderPipeline.asset;
				if ((object)asset3 != null && asset3.softShadowQuality == SoftShadowQuality.High)
				{
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_LOW", state: false);
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_MEDIUM", state: false);
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT_HIGH", state: true);
					CoreUtils.SetKeyword(cmd, "_SHADOWS_SOFT", state: false);
				}
			}
		}

		internal static bool IsValidShadowCastingLight(ref LightData lightData, int i)
		{
			if (WrappersManagerImpl.IsPatched(2276))
			{
				return WrappersManagerImpl.GetPatch(2276).__Gen_Wrap_750(ref lightData, i);
			}
			if (i == lightData.mainLightIndex)
			{
				return false;
			}
			ref VisibleLight reference = ref lightData.visibleLights.UnsafeElementAt(i);
			if (reference.lightType == LightType.Directional)
			{
				return false;
			}
			Light light = reference.light;
			if (light != null && light.shadows != LightShadows.None)
			{
				return !Mathf.Approximately(light.shadowStrength, 0f);
			}
			return false;
		}

		internal static int GetPunctualLightShadowSlicesCount(in LightType lightType)
		{
			if (WrappersManagerImpl.IsPatched(2277))
			{
				return WrappersManagerImpl.GetPatch(2277).__Gen_Wrap_751(ref lightType);
			}
			return lightType switch
			{
				LightType.Spot => 1, 
				LightType.Point => 6, 
				_ => 0, 
			};
		}

		internal static int MinimalPunctualLightShadowResolution(bool softShadow)
		{
			if (WrappersManagerImpl.IsPatched(2278))
			{
				return WrappersManagerImpl.GetPatch(2278).__Gen_Wrap_752(softShadow);
			}
			if (!softShadow)
			{
				return 8;
			}
			return 16;
		}
	}
}
