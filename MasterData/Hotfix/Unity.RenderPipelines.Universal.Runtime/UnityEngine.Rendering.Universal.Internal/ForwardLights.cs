using System;
using System.Collections.Generic;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal.Internal;

public class ForwardLights
{
	private static class LightConstantBuffer
	{
		public static int _MainLightPosition;

		public static int _MainLightColor;

		public static int _MainLightWorldToLight;

		public static int _MainLightCookieTexture;

		public static int _AdditionalLightsCount;

		public static int _AdditionalLightsPosition;

		public static int _AdditionalLightsColor;

		public static int _AdditionalLightsAttenuation;

		public static int _AdditionalLightsSpotDir;

		public static int _AdditionalLightOcclusionProbeChannel;

		public static int _AdditionalLightsCookieIndexs;

		public static int _AdditionalPointLightsWorldToLight;

		public static int _AdditionalSpotLightsWorldToLight;

		public static List<int> _PointCookieTextures;

		public static List<int> _SpotCookieTextures;
	}

	private class LightCookie
	{
		public Texture texure;

		public Matrix4x4 worldToLight;

		public LightCookie()
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private int m_AdditionalLightsBufferId;

	private int m_AdditionalLightsIndicesId;

	private int m_AdditionalLightsCookieBufferId;

	private const string k_SetupLightConstants = "Setup Light Constants";

	private MixedLightingSetup m_MixedLightingSetup;

	private Vector4 k_DefaultLightPosition = new Vector4(0f, 0f, 1f, 0f);

	private Vector4 k_DefaultLightColor = Color.black;

	private Vector4 k_DefaultLightAttenuation = new Vector4(0f, 1f, 0f, 1f);

	private Vector4 k_DefaultLightSpotDirection = new Vector4(0f, 0f, 1f, 0f);

	private Vector4 k_DefaultLightsProbeChannel = new Vector4(-1f, 1f, -1f, -1f);

	private Vector4[] m_AdditionalLightPositions;

	private Vector4[] m_AdditionalLightColors;

	private Vector4[] m_AdditionalLightAttenuations;

	private Vector4[] m_AdditionalLightSpotDirections;

	private Vector4[] m_AdditionalLightOcclusionProbeChannels;

	private float[] m_AdditionalLightCookieIndexs;

	private Matrix4x4[] m_AdditionalPointLightsWorldToLight;

	private Matrix4x4[] m_AdditionalSpotLightsWorldToLight;

	private bool m_UseStructuredBuffer;

	private int mainCookieCount;

	private int pointCookieCount;

	private int spotCookieCount;

	private int m_AdditionalLightSlotsInUse;

	public ForwardLights()
	{
		m_UseStructuredBuffer = RenderingUtils.useStructuredBuffer;
		LightConstantBuffer._MainLightPosition = Shader.PropertyToID("_MainLightPosition");
		LightConstantBuffer._MainLightColor = Shader.PropertyToID("_MainLightColor");
		LightConstantBuffer._MainLightWorldToLight = Shader.PropertyToID("_MainLightWorldToLight");
		LightConstantBuffer._MainLightCookieTexture = Shader.PropertyToID("_MainLightCookieTexture");
		LightConstantBuffer._AdditionalLightsCount = Shader.PropertyToID("_AdditionalLightsCount");
		if (m_UseStructuredBuffer)
		{
			m_AdditionalLightsBufferId = Shader.PropertyToID("_AdditionalLightsBuffer");
			m_AdditionalLightsIndicesId = Shader.PropertyToID("_AdditionalLightsIndices");
			m_AdditionalLightsCookieBufferId = Shader.PropertyToID("_AdditionalLightsCookieBuffer");
		}
		else
		{
			LightConstantBuffer._AdditionalLightsPosition = Shader.PropertyToID("_AdditionalLightsPosition");
			LightConstantBuffer._AdditionalLightsColor = Shader.PropertyToID("_AdditionalLightsColor");
			LightConstantBuffer._AdditionalLightsAttenuation = Shader.PropertyToID("_AdditionalLightsAttenuation");
			LightConstantBuffer._AdditionalLightsSpotDir = Shader.PropertyToID("_AdditionalLightsSpotDir");
			LightConstantBuffer._AdditionalLightOcclusionProbeChannel = Shader.PropertyToID("_AdditionalLightsOcclusionProbes");
			LightConstantBuffer._AdditionalLightsCookieIndexs = Shader.PropertyToID("_AdditionalLightsCookieIndexs");
			LightConstantBuffer._AdditionalPointLightsWorldToLight = Shader.PropertyToID("_AdditionalPointLightsWorldToLight");
			LightConstantBuffer._AdditionalSpotLightsWorldToLight = Shader.PropertyToID("_AdditionalSpotLightsWorldToLight");
			int maxVisibleAdditionalLights = UniversalRenderPipeline.maxVisibleAdditionalLights;
			int maxVisibleAdditionalLightWithCookies = UniversalRenderPipeline.maxVisibleAdditionalLightWithCookies;
			m_AdditionalLightPositions = new Vector4[maxVisibleAdditionalLights];
			m_AdditionalLightColors = new Vector4[maxVisibleAdditionalLights];
			m_AdditionalLightAttenuations = new Vector4[maxVisibleAdditionalLights];
			m_AdditionalLightSpotDirections = new Vector4[maxVisibleAdditionalLights];
			m_AdditionalLightOcclusionProbeChannels = new Vector4[maxVisibleAdditionalLights];
			m_AdditionalLightCookieIndexs = new float[maxVisibleAdditionalLights];
			m_AdditionalPointLightsWorldToLight = new Matrix4x4[maxVisibleAdditionalLightWithCookies];
			m_AdditionalSpotLightsWorldToLight = new Matrix4x4[maxVisibleAdditionalLightWithCookies];
		}
		LightConstantBuffer._PointCookieTextures = new List<int>();
		LightConstantBuffer._SpotCookieTextures = new List<int>();
		for (int i = 0; i < UniversalRenderPipeline.maxVisibleAdditionalLightWithCookies; i++)
		{
			LightConstantBuffer._PointCookieTextures.Add(Shader.PropertyToID("_PointCookieTexture" + (i + 1)));
			LightConstantBuffer._SpotCookieTextures.Add(Shader.PropertyToID("_SpotCookieTexture" + (i + 1)));
		}
	}

	public void Setup(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int additionalLightsCount = renderingData.lightData.additionalLightsCount;
		bool shadeAdditionalLightsPerVertex = renderingData.lightData.shadeAdditionalLightsPerVertex;
		CommandBuffer commandBuffer = CommandBufferPool.Get("Setup Light Constants");
		SetupShaderLightConstants(commandBuffer, ref renderingData);
		CoreUtils.SetKeyword(commandBuffer, ShaderKeywordStrings.AdditionalLightsVertex, (additionalLightsCount > 0) & shadeAdditionalLightsPerVertex);
		CoreUtils.SetKeyword(commandBuffer, ShaderKeywordStrings.AdditionalLightsPixel, additionalLightsCount > 0 && !shadeAdditionalLightsPerVertex);
		CoreUtils.SetKeyword(commandBuffer, ShaderKeywordStrings.MixedLightingSubtractive, renderingData.lightData.supportsMixedLighting && m_MixedLightingSetup == MixedLightingSetup.Subtractive);
		CoreUtils.SetKeyword(commandBuffer, ShaderKeywordStrings.MixedLightingShadowMask, renderingData.lightData.supportsMixedLighting && m_MixedLightingSetup == MixedLightingSetup.ShadowMask);
		CoreUtils.SetKeyword(commandBuffer, ShaderKeywordStrings.MainLightCookie, mainCookieCount > 0);
		CoreUtils.SetKeyword(commandBuffer, ShaderKeywordStrings.AdditionalLightsCookie, pointCookieCount + spotCookieCount > 0 && !shadeAdditionalLightsPerVertex);
		context.ExecuteCommandBuffer(commandBuffer);
		CommandBufferPool.Release(commandBuffer);
	}

	private void InitializeLightConstants(NativeArray<VisibleLight> lights, int lightIndex, out Vector4 lightPos, out Vector4 lightColor, out Vector4 lightAttenuation, out Vector4 lightSpotDir, out Vector4 lightOcclusionProbeChannel, out LightCookie cookie)
	{
		lightPos = k_DefaultLightPosition;
		lightColor = k_DefaultLightColor;
		lightAttenuation = k_DefaultLightAttenuation;
		lightSpotDir = k_DefaultLightSpotDirection;
		lightOcclusionProbeChannel = k_DefaultLightsProbeChannel;
		cookie = null;
		if (lightIndex < 0)
		{
			return;
		}
		VisibleLight visibleLight = lights.get_Item(lightIndex);
		if (visibleLight.lightType == LightType.Directional)
		{
			Vector4 vector = -visibleLight.localToWorldMatrix.GetColumn(2);
			lightPos = new Vector4(vector.x, vector.y, vector.z, 0f);
		}
		else
		{
			Vector4 column = visibleLight.localToWorldMatrix.GetColumn(3);
			lightPos = new Vector4(column.x, column.y, column.z, 1f);
		}
		lightColor = visibleLight.finalColor;
		if (visibleLight.lightType != LightType.Directional)
		{
			float num = visibleLight.range * visibleLight.range;
			float num2 = 0.64000005f * num - num;
			_ = 1f / num2;
			float y = (0f - num) / num2;
			float x = 1f / Mathf.Max(0.0001f, visibleLight.range * visibleLight.range);
			lightAttenuation.x = x;
			lightAttenuation.y = y;
		}
		if (visibleLight.lightType == LightType.Spot)
		{
			Vector4 column2 = visibleLight.localToWorldMatrix.GetColumn(2);
			lightSpotDir = new Vector4(0f - column2.x, 0f - column2.y, 0f - column2.z, 0f);
			float num3 = Mathf.Cos((float)Math.PI / 180f * visibleLight.spotAngle * 0.5f);
			float num4 = ((!(visibleLight.light != null)) ? Mathf.Cos(2f * Mathf.Atan(Mathf.Tan(visibleLight.spotAngle * 0.5f * ((float)Math.PI / 180f)) * 46f / 64f) * 0.5f) : Mathf.Cos(visibleLight.light.innerSpotAngle * ((float)Math.PI / 180f) * 0.5f));
			float num5 = Mathf.Max(0.001f, num4 - num3);
			float num6 = 1f / num5;
			float w = (0f - num3) * num6;
			lightAttenuation.z = num6;
			lightAttenuation.w = w;
		}
		Light light = visibleLight.light;
		if ((bool)light.cookie)
		{
			cookie = new LightCookie();
			cookie.texure = light.cookie;
			cookie.worldToLight = light.transform.worldToLocalMatrix;
			if (visibleLight.lightType == LightType.Directional)
			{
				cookie.worldToLight = Matrix4x4.Scale(new Vector3(1f / light.cookieSize, 1f / light.cookieSize, 1f)) * cookie.worldToLight;
			}
		}
		int num7 = ((light != null) ? light.bakingOutput.occlusionMaskChannel : (-1));
		lightOcclusionProbeChannel.x = ((num7 == -1) ? 0f : ((float)num7));
		lightOcclusionProbeChannel.y = ((num7 == -1) ? 1f : 0f);
		if (light != null && light.bakingOutput.lightmapBakeType == LightmapBakeType.Mixed && m_MixedLightingSetup == MixedLightingSetup.None && visibleLight.light.shadows != LightShadows.None)
		{
			m_MixedLightingSetup = (MixedLightingSetup)light.bakingOutput.mixedLightingMode;
		}
	}

	private void SetupShaderLightConstants(CommandBuffer cmd, ref RenderingData renderingData)
	{
		m_MixedLightingSetup = MixedLightingSetup.None;
		mainCookieCount = 0;
		pointCookieCount = 0;
		spotCookieCount = 0;
		SetupMainLightConstants(cmd, ref renderingData.lightData);
		SetupAdditionalLightConstants(cmd, ref renderingData);
	}

	private void SetupMainLightConstants(CommandBuffer cmd, ref LightData lightData)
	{
		InitializeLightConstants(lightData.visibleLights, lightData.mainLightIndex, out var lightPos, out var lightColor, out var _, out var _, out var _, out var cookie);
		cmd.SetGlobalVector(LightConstantBuffer._MainLightPosition, lightPos);
		cmd.SetGlobalVector(LightConstantBuffer._MainLightColor, lightColor);
		if (cookie != null)
		{
			mainCookieCount = 1;
			cmd.SetGlobalMatrix(LightConstantBuffer._MainLightWorldToLight, cookie.worldToLight);
			cmd.SetGlobalTexture(LightConstantBuffer._MainLightCookieTexture, cookie.texure);
		}
	}

	private void SetupAdditionalLightConstants(CommandBuffer cmd, ref RenderingData renderingData)
	{
		ref LightData lightData = ref renderingData.lightData;
		CullingResults cullResults = renderingData.cullResults;
		bool shadeAdditionalLightsPerVertex = renderingData.lightData.shadeAdditionalLightsPerVertex;
		NativeArray<VisibleLight> visibleLights = lightData.visibleLights;
		int maxVisibleAdditionalLights = UniversalRenderPipeline.maxVisibleAdditionalLights;
		int maxVisibleAdditionalLightWithCookies = UniversalRenderPipeline.maxVisibleAdditionalLightWithCookies;
		int num = SetupPerObjectLightIndices(cullResults, ref lightData);
		if (num > 0)
		{
			if (m_UseStructuredBuffer)
			{
				NativeArray<ShaderInput.LightData> data = new NativeArray<ShaderInput.LightData>(num, Allocator.Temp);
				NativeArray<ShaderInput.CookieData> data2 = new NativeArray<ShaderInput.CookieData>(num, Allocator.Temp);
				int i = 0;
				int num2 = 0;
				ShaderInput.LightData value = default;
				for (; i < visibleLights.Length; i++)
				{
					if (num2 >= maxVisibleAdditionalLights)
					{
						break;
					}
					VisibleLight visibleLight = visibleLights.get_Item(i);
					if (lightData.mainLightIndex == i)
					{
						continue;
					}
					InitializeLightConstants(visibleLights, i, out value.position, out value.color, out value.attenuation, out value.spotDirection, out value.occlusionProbeChannels, out var cookie);
					data.set_Item(num2, value);
					if (shadeAdditionalLightsPerVertex)
					{
						cookie = null;
					}
					ShaderInput.CookieData value2 = new ShaderInput.CookieData
					{
						cookieIndex = 0,
						worldToLightMatrix = Matrix4x4.identity
					};
					if (cookie != null)
					{
						value2.worldToLightMatrix = cookie.worldToLight;
						if (visibleLight.lightType == LightType.Point && pointCookieCount < maxVisibleAdditionalLightWithCookies)
						{
							value2.cookieIndex = pointCookieCount + 1;
							cmd.SetGlobalTexture(LightConstantBuffer._PointCookieTextures.get_Item(pointCookieCount), cookie.texure);
							pointCookieCount++;
						}
						else if (visibleLight.lightType == LightType.Spot && spotCookieCount < maxVisibleAdditionalLightWithCookies)
						{
							value2.cookieIndex = -(spotCookieCount + 1);
							cmd.SetGlobalTexture(LightConstantBuffer._SpotCookieTextures.get_Item(spotCookieCount), cookie.texure);
							spotCookieCount++;
						}
					}
					data2.set_Item(num2, value2);
					num2++;
				}
				ComputeBuffer lightDataBuffer = ShaderData.instance.GetLightDataBuffer(num);
				lightDataBuffer.SetData(data);
				int lightAndReflectionProbeIndexCount = cullResults.lightAndReflectionProbeIndexCount;
				ComputeBuffer lightIndicesBuffer = ShaderData.instance.GetLightIndicesBuffer(lightAndReflectionProbeIndexCount);
				ComputeBuffer cookieDataBuffer = ShaderData.instance.GetCookieDataBuffer(num);
				cookieDataBuffer.SetData(data2);
				cmd.SetGlobalBuffer(m_AdditionalLightsBufferId, lightDataBuffer);
				cmd.SetGlobalBuffer(m_AdditionalLightsIndicesId, lightIndicesBuffer);
				cmd.SetGlobalBuffer(m_AdditionalLightsCookieBufferId, cookieDataBuffer);
				data.Dispose();
				cookieDataBuffer.Dispose();
			}
			else
			{
				int num3 = 0;
				for (int j = 0; j < visibleLights.Length; j++)
				{
					if (num3 >= maxVisibleAdditionalLights)
					{
						break;
					}
					VisibleLight visibleLight2 = visibleLights.get_Item(j);
					if (lightData.mainLightIndex == j)
					{
						continue;
					}
					InitializeLightConstants(visibleLights, j, out m_AdditionalLightPositions[num3], out m_AdditionalLightColors[num3], out m_AdditionalLightAttenuations[num3], out m_AdditionalLightSpotDirections[num3], out m_AdditionalLightOcclusionProbeChannels[num3], out var cookie2);
					if (shadeAdditionalLightsPerVertex)
					{
						cookie2 = null;
					}
					m_AdditionalLightCookieIndexs[num3] = 0f;
					if (cookie2 != null)
					{
						if (visibleLight2.lightType == LightType.Point && pointCookieCount < maxVisibleAdditionalLightWithCookies)
						{
							m_AdditionalLightCookieIndexs[num3] = pointCookieCount + 1;
							m_AdditionalPointLightsWorldToLight[pointCookieCount] = cookie2.worldToLight;
							cmd.SetGlobalTexture(LightConstantBuffer._PointCookieTextures.get_Item(pointCookieCount), cookie2.texure);
							pointCookieCount++;
						}
						else if (visibleLight2.lightType == LightType.Spot && spotCookieCount < maxVisibleAdditionalLightWithCookies)
						{
							m_AdditionalLightCookieIndexs[num3] = -(spotCookieCount + 1);
							m_AdditionalSpotLightsWorldToLight[spotCookieCount] = cookie2.worldToLight;
							cmd.SetGlobalTexture(LightConstantBuffer._SpotCookieTextures.get_Item(spotCookieCount), cookie2.texure);
							spotCookieCount++;
						}
					}
					num3++;
				}
				for (int k = num3; k < m_AdditionalLightSlotsInUse; k++)
				{
					m_AdditionalLightPositions[k] = k_DefaultLightPosition;
					m_AdditionalLightColors[k] = k_DefaultLightColor;
					m_AdditionalLightAttenuations[k] = k_DefaultLightAttenuation;
					m_AdditionalLightSpotDirections[k] = k_DefaultLightSpotDirection;
					m_AdditionalLightOcclusionProbeChannels[k] = k_DefaultLightsProbeChannel;
					m_AdditionalLightCookieIndexs[k] = 0f;
				}
				m_AdditionalLightSlotsInUse = num3;
				cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightsPosition, m_AdditionalLightPositions);
				cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightsColor, m_AdditionalLightColors);
				cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightsAttenuation, m_AdditionalLightAttenuations);
				cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightsSpotDir, m_AdditionalLightSpotDirections);
				cmd.SetGlobalVectorArray(LightConstantBuffer._AdditionalLightOcclusionProbeChannel, m_AdditionalLightOcclusionProbeChannels);
				cmd.SetGlobalFloatArray(LightConstantBuffer._AdditionalLightsCookieIndexs, m_AdditionalLightCookieIndexs);
				cmd.SetGlobalMatrixArray(LightConstantBuffer._AdditionalPointLightsWorldToLight, m_AdditionalPointLightsWorldToLight);
				cmd.SetGlobalMatrixArray(LightConstantBuffer._AdditionalSpotLightsWorldToLight, m_AdditionalSpotLightsWorldToLight);
			}
			cmd.SetGlobalVector(LightConstantBuffer._AdditionalLightsCount, new Vector4(lightData.maxPerObjectAdditionalLightsCount, 0f, 0f, 0f));
		}
		else
		{
			cmd.SetGlobalVector(LightConstantBuffer._AdditionalLightsCount, Vector4.zero);
		}
	}

	private int SetupPerObjectLightIndices(CullingResults cullResults, ref LightData lightData)
	{
		if (lightData.additionalLightsCount == 0)
		{
			return lightData.additionalLightsCount;
		}
		NativeArray<VisibleLight> visibleLights = lightData.visibleLights;
		NativeArray<int> lightIndexMap = cullResults.GetLightIndexMap(Allocator.Temp);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < visibleLights.Length; i++)
		{
			if (num2 >= UniversalRenderPipeline.maxVisibleAdditionalLights)
			{
				break;
			}
			visibleLights.get_Item(i);
			if (i == lightData.mainLightIndex)
			{
				lightIndexMap.set_Item(i, -1);
				num++;
			}
			else
			{
				lightIndexMap.get_Item(i) -= num;
				num2++;
			}
		}
		for (int j = num + num2; j < lightIndexMap.Length; j++)
		{
			lightIndexMap.set_Item(j, -1);
		}
		cullResults.SetLightIndexMap(lightIndexMap);
		if (m_UseStructuredBuffer && num2 > 0)
		{
			int lightAndReflectionProbeIndexCount = cullResults.lightAndReflectionProbeIndexCount;
			cullResults.FillLightAndReflectionProbeIndices(ShaderData.instance.GetLightIndicesBuffer(lightAndReflectionProbeIndexCount));
		}
		lightIndexMap.Dispose();
		return num2;
	}
}
