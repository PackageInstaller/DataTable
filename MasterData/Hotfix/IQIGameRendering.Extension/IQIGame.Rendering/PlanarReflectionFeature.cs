using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public class PlanarReflectionFeature : ScriptableRendererFeature
{
	public enum TextureSize
	{
		Size512 = 0x200,
		Size1024 = 0x400,
		Size2048 = 0x800
	}

	public enum UpdateMode
	{
		EveryFrame = 1,
		Every2Frames = 2,
		Every4Frames = 4
	}

	[Serializable]
	public struct Setting
	{
		public string cameraTag;

		public RenderPassEvent passEvent;

		public LayerMask reflectionLayerMask;

		public TextureSize textureSize;

		public UpdateMode updateMode;

		public bool renderSkybox;

		public bool useHDR;

		[Min(0f)]
		public float characterHeightFadeStart;

		[Min(0f)]
		public float characterHeightFadeEnd;
	}

	private class PlanarReflectionPass : ScriptableRenderPass
	{
		private static readonly int PlanarReflectionTextureId = Shader.PropertyToID("_PlanarReflectionTexture");

		private static readonly int PlanarReflectionVPId = Shader.PropertyToID("_PlanarReflectionVP");

		private static readonly int PlanarReflectionInvVPId = Shader.PropertyToID("_PlanarReflectionInvVP");

		private static readonly int PlanarReflectionHeightFadeParamsId = Shader.PropertyToID("_PlanarReflectionHeightFadeParams");

		private const float DefaultReflectionDistance = 200f;

		private const float DefaultClipPlaneOffset = 0.05f;

		private const float DefaultCharacterHeightFadeStart = 0.15f;

		private const float DefaultCharacterHeightFadeEnd = 0.8f;

		private static readonly ShaderTagId ReflectionShaderTag = new ShaderTagId(GameRender.ToneShadingReflectionMode);

		private Setting setting;

		private Camera reflectionCamera;

		private RenderTexture reflectionTexture;

		private Material reflectionSkyboxMaterial;

		private int reflectionSkyboxPassIndex = -1;

		private Matrix4x4 reflectionVP = Matrix4x4.identity;

		private int renderedFrame = -1;

		public PlanarReflectionPass(Setting setting)
		{
			UpdateSetting(setting);
		}

		public void UpdateSetting(Setting setting)
		{
			this.setting = setting;
			renderPassEvent = setting.passEvent;
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			Camera camera = renderingData.cameraData.camera;
			if (camera == null)
			{
				return;
			}
			int num = Mathf.Max(1, (int)setting.updateMode);
			if (Application.isPlaying && renderedFrame >= 0 && Time.frameCount % num != 0)
			{
				SetGlobals();
				return;
			}
			EnsureReflectionCamera();
			EnsureRenderTexture(ref renderingData.cameraData);
			if (!(reflectionCamera == null) && !(reflectionTexture == null))
			{
				CommandBuffer commandBuffer = CommandBufferPool.Get("PlanarReflection");
				try
				{
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
					RenderReflectionPass(context, camera, ref renderingData, commandBuffer);
					commandBuffer.SetGlobalTexture(PlanarReflectionTextureId, reflectionTexture);
					commandBuffer.SetGlobalMatrix(PlanarReflectionVPId, reflectionVP);
					commandBuffer.SetGlobalVector(PlanarReflectionHeightFadeParamsId, GetHeightFadeParams(0f));
					context.ExecuteCommandBuffer(commandBuffer);
					commandBuffer.Clear();
				}
				finally
				{
					CommandBufferPool.Release(commandBuffer);
				}
				renderedFrame = Time.frameCount;
			}
		}

		public void Dispose()
		{
			ReleaseRenderTexture();
			if (reflectionCamera != null)
			{
				DestroyObject(reflectionCamera.gameObject);
				reflectionCamera = null;
			}
		}

		public void ReleaseIfUnused()
		{
			if (!(reflectionTexture == null))
			{
				ReleaseRenderTexture();
				renderedFrame = -1;
			}
		}

		private void SetGlobals()
		{
			Shader.SetGlobalTexture(PlanarReflectionTextureId, reflectionTexture);
			Shader.SetGlobalMatrix(PlanarReflectionVPId, reflectionVP);
			Shader.SetGlobalVector(PlanarReflectionHeightFadeParamsId, GetHeightFadeParams(0f));
		}

		private Vector4 GetHeightFadeParams(float planeHeight)
		{
			float num = setting.characterHeightFadeStart;
			float num2 = setting.characterHeightFadeEnd;
			if (num2 <= num)
			{
				num = 0.15f;
				num2 = 0.8f;
			}
			return new Vector4(planeHeight, num, num2, 0f);
		}

		private void EnsureReflectionCamera()
		{
			if (!(reflectionCamera != null))
			{
				GameObject gameObject = new GameObject("Planar Reflection Camera");
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				reflectionCamera = gameObject.AddComponent<Camera>();
				reflectionCamera.enabled = false;
				UniversalAdditionalCameraData universalAdditionalCameraData = gameObject.AddComponent<UniversalAdditionalCameraData>();
				universalAdditionalCameraData.renderPostProcessing = false;
				universalAdditionalCameraData.requiresColorOption = CameraOverrideOption.Off;
				universalAdditionalCameraData.requiresDepthOption = CameraOverrideOption.Off;
			}
		}

		private void EnsureRenderTexture(ref CameraData cameraData)
		{
			GetReflectionTextureSize(ref cameraData, out var width, out var height);
			RenderTextureFormat renderTextureFormat = (setting.useHDR ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.ARGB32);
			if (!(reflectionTexture != null) || reflectionTexture.width != width || reflectionTexture.height != height || reflectionTexture.format != renderTextureFormat)
			{
				ReleaseRenderTexture();
				reflectionTexture = new RenderTexture(width, height, 16, renderTextureFormat)
				{
					name = "Planar Reflection Texture",
					filterMode = FilterMode.Bilinear,
					wrapMode = TextureWrapMode.Clamp,
					useMipMap = false,
					autoGenerateMips = false
				};
				reflectionTexture.Create();
			}
		}

		private void GetReflectionTextureSize(ref CameraData cameraData, out int width, out int height)
		{
			int num = Mathf.Max(1, (int)setting.textureSize);
			RenderTextureDescriptor cameraTargetDescriptor = cameraData.cameraTargetDescriptor;
			int num2 = cameraTargetDescriptor.width;
			int num3 = cameraTargetDescriptor.height;
			if (cameraData.camera != null && cameraData.camera.targetTexture == null && cameraData.targetTexture == null && GameRenderLOD.Instance.AdaptiveRenderScaleMultiplier < 1f)
			{
				float adaptiveBaseRenderScale = GameRenderLOD.Instance.AdaptiveBaseRenderScale;
				num2 = AdaptiveReflectionResolution.BaseDimension(cameraData.camera.pixelWidth, adaptiveBaseRenderScale);
				num3 = AdaptiveReflectionResolution.BaseDimension(cameraData.camera.pixelHeight, adaptiveBaseRenderScale);
			}
			if (num2 <= 0 || num3 <= 0)
			{
				Camera camera = cameraData.camera;
				num2 = ((camera != null) ? camera.pixelWidth : num);
				num3 = ((camera != null) ? camera.pixelHeight : num);
			}
			num2 = Mathf.Max(1, num2);
			num3 = Mathf.Max(1, num3);
			int num4 = Mathf.Min(num, Mathf.Max(num2, num3));
			if (num2 >= num3)
			{
				width = num4;
				height = Mathf.Max(1, Mathf.RoundToInt((float)num4 * ((float)num3 / (float)num2)));
			}
			else
			{
				height = num4;
				width = Mathf.Max(1, Mathf.RoundToInt((float)num4 * ((float)num2 / (float)num3)));
			}
		}

		private void ReleaseRenderTexture()
		{
			ClearGlobalsIfOwned();
			if (reflectionCamera != null && reflectionCamera.targetTexture == reflectionTexture)
			{
				reflectionCamera.targetTexture = null;
			}
			if (!(reflectionTexture == null))
			{
				reflectionTexture.Release();
				DestroyObject(reflectionTexture);
				reflectionTexture = null;
			}
		}

		private void ClearGlobalsIfOwned()
		{
			if (!(reflectionTexture == null) && !(Shader.GetGlobalTexture(PlanarReflectionTextureId) != reflectionTexture))
			{
				Shader.SetGlobalTexture(PlanarReflectionTextureId, Texture2D.blackTexture);
				Shader.SetGlobalMatrix(PlanarReflectionVPId, Matrix4x4.identity);
				Shader.SetGlobalMatrix(PlanarReflectionInvVPId, Matrix4x4.identity);
				Shader.SetGlobalVector(PlanarReflectionHeightFadeParamsId, Vector4.zero);
			}
		}

		private static void DestroyObject(UnityEngine.Object obj)
		{
			if (!(obj == null))
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		private void RenderReflectionPass(ScriptableRenderContext context, Camera sourceCamera, ref RenderingData renderingData, CommandBuffer cmd)
		{
			Vector3 zero = Vector3.zero;
			Vector3 up = Vector3.up;
			float w = 0f - Vector3.Dot(up, zero);
			Matrix4x4 matrix4x = CalculateReflectionMatrix(new Vector4(up.x, up.y, up.z, w));
			reflectionCamera.CopyFrom(sourceCamera);
			reflectionCamera.cameraType = CameraType.Reflection;
			reflectionCamera.enabled = false;
			reflectionCamera.targetTexture = reflectionTexture;
			reflectionCamera.aspect = (float)reflectionTexture.width / (float)reflectionTexture.height;
			reflectionCamera.pixelRect = new Rect(0f, 0f, reflectionTexture.width, reflectionTexture.height);
			reflectionCamera.cullingMask = setting.reflectionLayerMask;
			reflectionCamera.farClipPlane = Mathf.Min(sourceCamera.farClipPlane, 200f);
			reflectionCamera.clearFlags = (setting.renderSkybox ? sourceCamera.clearFlags : CameraClearFlags.Color);
			reflectionCamera.backgroundColor = sourceCamera.backgroundColor;
			reflectionCamera.useOcclusionCulling = false;
			reflectionCamera.transform.position = matrix4x.MultiplyPoint(sourceCamera.transform.position);
			Vector3 forward = matrix4x.MultiplyVector(sourceCamera.transform.forward);
			Vector3 upwards = matrix4x.MultiplyVector(sourceCamera.transform.up);
			reflectionCamera.transform.rotation = Quaternion.LookRotation(forward, upwards);
			Matrix4x4 matrix4x2 = sourceCamera.worldToCameraMatrix * matrix4x;
			reflectionCamera.worldToCameraMatrix = matrix4x2;
			Vector4 clipPlane = CameraSpacePlane(matrix4x2, zero, up, 0.05f, 1f);
			Matrix4x4 matrix4x3 = sourceCamera.CalculateObliqueMatrix(clipPlane);
			reflectionCamera.projectionMatrix = matrix4x3;
			reflectionCamera.cullingMatrix = matrix4x3 * matrix4x2;
			Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(matrix4x3, renderIntoTexture: true);
			Matrix4x4 matrix4x4 = gPUProjectionMatrix * matrix4x2;
			reflectionVP = GetTextureProjectionMatrix() * matrix4x4;
			Matrix4x4 inverse = (GL.GetGPUProjectionMatrix(sourceCamera.projectionMatrix, renderIntoTexture: true) * matrix4x2).inverse;
			if (!reflectionCamera.TryGetCullingParameters(stereoAware: false, out var cullingParameters))
			{
				return;
			}
			CullingResults cullingResults = context.Cull(ref cullingParameters);
			bool invertCulling = GL.invertCulling;
			GL.invertCulling = true;
			try
			{
				context.SetupCameraProperties(reflectionCamera);
				cmd.SetRenderTarget(reflectionTexture);
				cmd.SetViewport(new Rect(0f, 0f, reflectionTexture.width, reflectionTexture.height));
				cmd.ClearRenderTarget(clearDepth: true, clearColor: true, reflectionCamera.backgroundColor);
				RenderingUtils.SetViewAndProjectionMatrices(cmd, matrix4x2, gPUProjectionMatrix, setInverseMatrices: false);
				cmd.SetGlobalTexture(PlanarReflectionTextureId, reflectionTexture);
				cmd.SetGlobalMatrix(PlanarReflectionVPId, reflectionVP);
				cmd.SetGlobalMatrix(PlanarReflectionInvVPId, inverse);
				cmd.SetGlobalVector(PlanarReflectionHeightFadeParamsId, GetHeightFadeParams(zero.y));
				context.ExecuteCommandBuffer(cmd);
				cmd.Clear();
				DrawRenderers(context, ref renderingData, ref cullingResults, RenderQueueRange.opaque, SortingCriteria.CommonOpaque);
				if (setting.renderSkybox && DrawReflectionSkybox(cmd, sourceCamera))
				{
					context.ExecuteCommandBuffer(cmd);
					cmd.Clear();
				}
				DrawRenderers(context, ref renderingData, ref cullingResults, RenderQueueRange.transparent, SortingCriteria.CommonTransparent);
			}
			finally
			{
				GL.invertCulling = invertCulling;
				context.SetupCameraProperties(sourceCamera);
				cmd.SetRenderTarget(renderingData.cameraData.renderer.cameraColorTarget, renderingData.cameraData.renderer.cameraDepthTarget);
				cmd.SetViewport(sourceCamera.pixelRect);
				RenderingUtils.SetViewAndProjectionMatrices(cmd, renderingData.cameraData.GetViewMatrix(), renderingData.cameraData.GetGPUProjectionMatrix(), setInverseMatrices: false);
				context.ExecuteCommandBuffer(cmd);
				cmd.Clear();
			}
		}

		private bool DrawReflectionSkybox(CommandBuffer cmd, Camera sourceCamera)
		{
			Material material = null;
			Skybox component = sourceCamera.GetComponent<Skybox>();
			material = ((!(component != null) || !component.enabled || !(component.material != null)) ? RenderSettings.skybox : component.material);
			if (material == null)
			{
				return false;
			}
			if (reflectionSkyboxMaterial != material)
			{
				reflectionSkyboxMaterial = material;
				reflectionSkyboxPassIndex = reflectionSkyboxMaterial.FindPass(GameRender.ToneShadingReflectionMode);
			}
			if (reflectionSkyboxPassIndex < 0)
			{
				return false;
			}
			cmd.DrawMesh(RenderingUtils.fullscreenMesh, Matrix4x4.identity, reflectionSkyboxMaterial, 0, reflectionSkyboxPassIndex);
			return true;
		}

		private void DrawRenderers(ScriptableRenderContext context, ref RenderingData renderingData, ref CullingResults cullingResults, RenderQueueRange renderQueueRange, SortingCriteria sortingCriteria)
		{
			SortingSettings sortingSettings = new SortingSettings(reflectionCamera);
			sortingSettings.criteria = sortingCriteria;
			SortingSettings sortingSettings2 = sortingSettings;
			DrawingSettings drawingSettings = new DrawingSettings(ReflectionShaderTag, sortingSettings2);
			drawingSettings.perObjectData = renderingData.perObjectData;
			drawingSettings.mainLightIndex = renderingData.lightData.mainLightIndex;
			drawingSettings.enableDynamicBatching = renderingData.supportsDynamicBatching;
			drawingSettings.enableInstancing = true;
			DrawingSettings drawingSettings2 = drawingSettings;
			FilteringSettings filteringSettings = new FilteringSettings(renderQueueRange, setting.reflectionLayerMask);
			context.DrawRenderers(cullingResults, ref drawingSettings2, ref filteringSettings);
		}

		private static Vector4 CameraSpacePlane(Matrix4x4 worldToCamera, Vector3 positionWS, Vector3 normalWS, float offset, float sideSign)
		{
			Vector3 point = positionWS + normalWS * offset;
			Vector3 lhs = worldToCamera.MultiplyPoint(point);
			Vector3 rhs = worldToCamera.MultiplyVector(normalWS).normalized * sideSign;
			return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
		}

		private static Matrix4x4 CalculateReflectionMatrix(Vector4 plane)
		{
			Matrix4x4 identity = Matrix4x4.identity;
			identity.m00 = 1f - 2f * plane.x * plane.x;
			identity.m01 = -2f * plane.x * plane.y;
			identity.m02 = -2f * plane.x * plane.z;
			identity.m03 = -2f * plane.x * plane.w;
			identity.m10 = -2f * plane.y * plane.x;
			identity.m11 = 1f - 2f * plane.y * plane.y;
			identity.m12 = -2f * plane.y * plane.z;
			identity.m13 = -2f * plane.y * plane.w;
			identity.m20 = -2f * plane.z * plane.x;
			identity.m21 = -2f * plane.z * plane.y;
			identity.m22 = 1f - 2f * plane.z * plane.z;
			identity.m23 = -2f * plane.z * plane.w;
			identity.m30 = 0f;
			identity.m31 = 0f;
			identity.m32 = 0f;
			identity.m33 = 1f;
			return identity;
		}

		private static Matrix4x4 GetTextureProjectionMatrix()
		{
			Matrix4x4 identity = Matrix4x4.identity;
			identity.m00 = 0.5f;
			identity.m03 = 0.5f;
			identity.m11 = 0.5f;
			identity.m13 = 0.5f;
			return identity;
		}
	}

	public Setting setting = new Setting
	{
		cameraTag = GameRender.DefaultMainCamera,
		passEvent = RenderPassEvent.BeforeRenderingOpaques,
		reflectionLayerMask = -1,
		textureSize = TextureSize.Size1024,
		updateMode = UpdateMode.EveryFrame,
		renderSkybox = true,
		useHDR = false,
		characterHeightFadeStart = 0.15f,
		characterHeightFadeEnd = 0.8f
	};

	private PlanarReflectionPass pass;

	public override void Create()
	{
		pass?.Dispose();
		pass = new PlanarReflectionPass(setting);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (pass != null)
		{
			if (!GameRenderPostProcess.Instance.IsGlobalTextureRequired(GameRenderPostProcess.GlobalTextureType.MirrorReflection))
			{
				pass.ReleaseIfUnused();
			}
			else if (!renderingData.cameraData.isSceneViewCamera && GameRender.CameraTagEqual(setting.cameraTag, ref renderingData.cameraData))
			{
				pass.UpdateSetting(setting);
				renderer.EnqueuePass(pass);
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			pass?.Dispose();
			pass = null;
		}
	}
}
