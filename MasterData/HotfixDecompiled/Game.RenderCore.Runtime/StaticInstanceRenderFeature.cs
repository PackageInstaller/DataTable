public class StaticInstanceRenderFeature : ScriptableRendererFeature
{
	private class Pass : ScriptableRenderPass
	{
		public string name;

		public int renderQueue;

		public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(StaticInstanceManager.instance) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
				{
					CommandBuffer commandBuffer = CommandBufferPool.Get((string)(name));
					((StaticInstanceManager)(StaticInstanceManager.instance)).Draw((CommandBuffer)(commandBuffer), (renderQueue), (ExprUtility.Multiply((-1691519837), (0))));
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
					CommandBufferPool.Release((CommandBuffer)(commandBuffer));
					return;
				}
				}
				num = 1;
			}
		}
	}

	public static bool active = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

	public static bool LowQualityMode = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

	private Plane[] m_frustumPlanes = new Plane[6];

	private Pass m_passOpaque;

	private Pass m_passAlphaTest;

	private Pass m_passTransparent;

	public override void Create()
	{
		Pass pass = new Pass
		{
			name = "StaticInstance.Opaque",
			renderQueue = ExprUtility.Add((1943620627), (-1943618627))
		};
		((ScriptableRenderPass)(pass)).renderPassEvent = (RenderPassEvent)(250);
		m_passOpaque = pass;
		Pass pass2 = new Pass
		{
			name = "StaticInstance.AlphaTest",
			renderQueue = 2450
		};
		((ScriptableRenderPass)(pass2)).renderPassEvent = (RenderPassEvent)(350);
		m_passAlphaTest = pass2;
		Pass pass3 = new Pass
		{
			name = "StaticInstance.Transparent",
			renderQueue = 3000
		};
		((ScriptableRenderPass)(pass3)).renderPassEvent = (RenderPassEvent)(449);
		m_passTransparent = pass3;
	}

	public unsafe override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (!active)
		{
			return;
		}
		int num = 7;
		int num3 = default;
		Camera camera = default;
		Pass pass2 = default;
		int num5 = default;
		float3 float5 = default;
		float3x4 float3x5 = default;
		int num6 = default;
		int num2 = default;
		int num7 = default;
		int num4 = default;
		Pass pass = default;
		int mainLightIndex = default;
		UniversalRenderer universalRenderer = default;
		while (true)
		{
			int num10;
			Pass pass3;
			int num9;
			int num8;
			switch (num)
			{
			case 5:
				num3 = ((Camera)(camera)).cullingMask;
				goto IL_036f;
			case 13:
				((ScriptableRenderPass)(pass2)).ConfigureClear((ClearFlag)(num5), (Color.black));
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_passOpaque));
				if (!LowQualityMode)
				{
					num = 0;
					break;
				}
				return;
			case 3:
			{
				Matrix4x4 matrix4x = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetProjectionMatrix((0));
				Matrix4x4 matrix4x2 = ((CameraData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.cameraData)))->GetViewMatrix((0));
				GeometryUtility.CalculateFrustumPlanes(((matrix4x) * (matrix4x2)), (m_frustumPlanes));
				float5 = (float3)(((Transform)(((UnityEngine.Component)(renderingData.cameraData.camera)).transform)).position);
				float3x5 = (float3x4)(0);
				num6 = 0;
				goto IL_0215;
			}
			case 4:
				num10 = 0;
				goto IL_0444;
			case 0:
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_passAlphaTest));
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_passTransparent));
				return;
			case 18:
				num2 = num7;
				num3 = -1;
				camera = renderingData.cameraData.camera;
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					num = 5;
					break;
				}
				goto IL_036f;
			case 12:
			{
				bool flag = (byte)num4 != 0;
				Pass passOpaque = m_passOpaque;
				if (!flag)
				{
					pass = passOpaque;
					num = 1;
				}
				else
				{
					pass = passOpaque;
					num = 2;
				}
				break;
			}
			case 9:
				mainLightIndex = renderingData.lightData.mainLightIndex;
				num = ((mainLightIndex < 0) ? 6 : 19);
				break;
			case 1:
				pass3 = pass;
				num9 = 0;
				goto IL_046e;
			case 17:
				num10 = ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0444;
			case 11:
				num = ((num6 < 4) ? 10 : 9);
				break;
			case 6:
				num8 = 0;
				goto IL_0436;
			case 14:
				num10 = ((((((UniversalRenderer)(universalRenderer)).actualRenderingMode == (RenderingMode)(1)) ? 1 : 0) == 0) ? 1 : 0);
				goto IL_0444;
			case 2:
				pass3 = pass;
				num9 = 1;
				goto IL_046e;
			case 19:
			{
				VisibleLight visibleLight = (*(NativeArray<VisibleLight>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref renderingData.lightData.visibleLights)))[(mainLightIndex)];
				num8 = ((Light)(((VisibleLight*)((nint)(&visibleLight)))->light)).cullingMask;
				goto IL_0436;
			}
			default:
				if ((UnityEngine.Object)(StaticInstanceManager.instance) != (UnityEngine.Object)(null))
				{
					num = 8;
					break;
				}
				return;
			case 15:
				universalRenderer = renderer as UniversalRenderer;
				num = ((universalRenderer != null) ? 14 : 17);
				break;
			case 10:
				(*(float3x4*)((nint)(&float3x5)))[(num6)] = (float3)(-(((Plane*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_frustumPlanes[num6])))->normal));
				num6 += 1;
				goto IL_0215;
			case 8:
				if (SystemInfo.supportsInstancing)
				{
					num = 3;
					break;
				}
				return;
			case 16:
				{
					((StaticInstanceManager)(StaticInstanceManager.instance)).Cull((float5), (float3x5), (num2), (num3), (Camera)(camera));
					num = ((renderingData.cameraData.renderType == CameraRenderType.Base) ? 15 : 4);
					break;
				}
				IL_036f:
				num = 16;
				break;
				IL_0436:
				num7 = num8;
				num = 18;
				break;
				IL_0444:
				num4 = num10;
				num = 12;
				break;
				IL_046e:
				num5 = num9;
				pass2 = pass3;
				num = 13;
				break;
				IL_0215:
				num = 11;
				break;
			}
		}
	}
}
