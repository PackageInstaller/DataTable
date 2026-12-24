namespace Extends.AnalyticalVolumetricLight
{
	public class AnalyticalVolumetricLightPass : ScriptableRenderPass
	{
		internal static class ShaderConstants
		{
			public static readonly int _AVLBufferTexture = Shader.PropertyToID((string)("_AVLBufferTexture"));

			public static readonly int _RenderingResolution = Shader.PropertyToID((string)("_RenderingResolution"));

			public static readonly int _CameraWorldSpacePosition = Shader.PropertyToID((string)("_CameraWorldSpacePosition"));

			public static readonly int _CameraNearFrustumMatrix = Shader.PropertyToID((string)("_CameraNearFrustumMatrix"));

			public static readonly int _CameraToWorldMatrix = Shader.PropertyToID((string)("_CameraToWorldMatrix"));
		}

		private const int SP_RENDER_PASS = 0;

		private const int SP_UPSCALE_PASS = 1;

		private const string RENDERING_PROFILING_NAME = "AVLRendering";

		private readonly Shader _shader;

		private readonly Material _passMaterial;

		private readonly RenderTargetIdentifier _bufferRTI;

		private AnalyticalVolumetricLightSettings _settings;

		private RTHandle _colorAttachment;

		private RTHandle _depthAttachment;

		private ScriptableRenderer _renderer;

		public AnalyticalVolumetricLightPass(AnalyticalVolumetricLightSettings settings)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					_settings = settings;
					_shader = settings.renderingShader;
					if ((UnityEngine.Object)(_shader) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					_passMaterial = CoreUtils.CreateEngineMaterial((Shader)(_shader));
					_bufferRTI = new RenderTargetIdentifier(ShaderConstants._AVLBufferTexture);
					return;
				}
				num = 0;
			}
		}

		public void Setup(ScriptableRenderer renderer)
		{
			((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)(511);
			_renderer = renderer;
		}

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int num = 6;
			ref RenderTextureDescriptor reference3 = default;
			ref CameraData cameraData = default;
			CommandBuffer commandBuffer = default;
			RenderTextureDescriptor renderTextureDescriptor = default;
			ref RenderTextureDescriptor reference = default;
			int num2 = default;
			while (true)
			{
				ref RenderTextureDescriptor reference2;
				int num3;
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(_passMaterial) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 4:
					reference2 = ref reference3;
					num3 = 2107430259 ^ 0x7D9CD543;
					goto IL_0178;
				case 0:
					reference2 = ref reference3;
					num3 = 57;
					goto IL_0178;
				case 7:
					if (renderingData.lightData.additionalLightsScatteringCount == 0)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					cameraData = ref renderingData.cameraData;
					commandBuffer = CommandBufferPool.Get((string)("AVLRendering"));
					int width = (int)ExprUtility.Multiply((((Camera)(cameraData.camera)).scaledPixelWidth), (_settings.renderingQuality));
					int height = (int)ExprUtility.Multiply((((Camera)(cameraData.camera)).scaledPixelHeight), (_settings.renderingQuality));
					renderTextureDescriptor = new RenderTextureDescriptor(width, height);
					if (!_settings.enableHDR)
					{
						reference3 = ref renderTextureDescriptor;
						num = 0;
					}
					else
					{
						reference3 = ref renderTextureDescriptor;
						num = 4;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(_shader) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 3:
					if (!renderingData.cameraData.postProcessEnabled)
					{
						return;
					}
					num = 7;
					break;
				case 5:
					{
						((RenderTextureDescriptor*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->graphicsFormat = (GraphicsFormat)(num2);
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->msaaSamples = (1);
						((RenderTextureDescriptor*)((nint)(&renderTextureDescriptor)))->useMipMap = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
						((CommandBuffer)(commandBuffer)).GetTemporaryRT((ShaderConstants._AVLBufferTexture), (renderTextureDescriptor2));
						((AnalyticalVolumetricLightPass)(this)).SetupMaterial((cameraData));
						((CommandBuffer)(commandBuffer)).Blit((Texture)(null), (_bufferRTI), (Material)(_passMaterial), (ExprUtility.Multiply((-1691519837), (0))));
						((CommandBuffer)(commandBuffer)).Blit((_bufferRTI), ((RTHandle)(((ScriptableRenderer)(_renderer)).cameraColorTargetHandle)), (Material)(_passMaterial), (1));
						((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
						((CommandBuffer)(commandBuffer)).Clear();
						CommandBufferPool.Release((CommandBuffer)(commandBuffer));
						return;
					}
					IL_0178:
					num2 = num3;
					reference = ref reference2;
					num = 5;
					break;
				}
			}
		}

		public void Cleanup()
		{
			CoreUtils.Destroy((UnityEngine.Object)(_passMaterial));
		}

		public override void FrameCleanup(CommandBuffer cmd)
		{
			((CommandBuffer)(cmd)).ReleaseTemporaryRT((ShaderConstants._AVLBufferTexture));
		}

		private void SetupMaterial(CameraData cameraData)
		{
			int num = (int)((float)((Camera)(cameraData.camera)).scaledPixelWidth * _settings.renderingQuality);
			int num2 = (int)((float)((Camera)(cameraData.camera)).scaledPixelHeight * _settings.renderingQuality);
			((Material)(_passMaterial)).SetVector((ShaderConstants._RenderingResolution), (new Vector4(num, num2, 1913848805, 1913848805)));
			((Material)(_passMaterial)).SetVector((ShaderConstants._CameraWorldSpacePosition), ((Vector4)(((Transform)(((UnityEngine.Component)(cameraData.camera)).transform)).position)));
			((Material)(_passMaterial)).SetMatrix((ShaderConstants._CameraNearFrustumMatrix), (((AnalyticalVolumetricLightPass)(this)).FrustumCorners((Camera)(cameraData.camera))));
			((Material)(_passMaterial)).SetMatrix((ShaderConstants._CameraToWorldMatrix), (((Camera)(cameraData.camera)).cameraToWorldMatrix));
		}

		private unsafe Matrix4x4 FrustumCorners(Camera cam)
		{
			Transform transform = ((UnityEngine.Component)(cam)).transform;
			Vector3[] array = new Vector3[4];
			((Camera)(cam)).CalculateFrustumCorners((new Rect(1913848805, 1913848805, 1908845755, 1908845755)), (((Camera)(cam)).nearClipPlane), (Camera.MonoOrStereoscopicEye)((int)((Camera)(cam)).stereoActiveEye), (array));
			Matrix4x4 result = Matrix4x4.identity;
			((Matrix4x4*)((nint)(&result)))->SetRow((ExprUtility.Multiply((-1691519837), (0))), ((Vector4)(((Transform)(transform)).TransformPoint((array[0])))));
			((Matrix4x4*)((nint)(&result)))->SetRow((1), ((Vector4)(((Transform)(transform)).TransformPoint((array[3])))));
			((Matrix4x4*)((nint)(&result)))->SetRow((2), ((Vector4)(((Transform)(transform)).TransformPoint((array[1])))));
			((Matrix4x4*)((nint)(&result)))->SetRow((3), ((Vector4)(((Transform)(transform)).TransformPoint((array[2])))));
			return result;
		}
	}
}
