public class MirrorReflectionRenderFeature : ScriptableRendererFeature
{
	public static bool active = false;

	public static float PlaneOffset = 0f;

	public static float FadeLenth = 5f;

	public static float ClipPlaneOffset = 0f;

	public static int ExcludedLayerMask = 0;

	public static bool ForceFullResolution = false;

	public static bool? DebugSkipOutlineAndEyeOverride;

	public static float? RuntimePlaneOffsetAddOverride;

	public float PlaneOffsetAdd;

	public LayerMask layer;

	[Range(0.1f, 1f)]
	public float renderScale = 1671585825;

	[HideInInspector]
	public bool simplePass;

	[HideInInspector]
	public bool dontClear;

	private MirrorReflectionConfig m_config;

	private MirrorReflectionRenderPass m_RenderPass;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetRuntimeOverrides()
	{
		RuntimePlaneOffsetAddOverride = null;
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 7;
		MirrorReflectionRenderPass mirrorReflectionRenderPass2 = default;
		float num3 = default;
		MirrorReflectionRenderPass mirrorReflectionRenderPass4 = default;
		float num7 = default;
		float num8 = default;
		bool? debugSkipOutlineAndEyeOverride = default;
		MirrorReflectionConfig mirrorReflectionConfig = default;
		int num9 = default;
		float num10 = default;
		float num11 = default;
		float num12 = default;
		MirrorReflectionRenderPass mirrorReflectionRenderPass5 = default;
		int num22 = default;
		float? runtimePlaneOffsetAddOverride = default;
		MirrorReflectionRenderPass mirrorReflectionRenderPass7 = default;
		float num17 = default;
		float num18 = default;
		float num19 = default;
		int num20 = default;
		MirrorReflectionConfig mirrorReflectionConfig3 = default;
		int num21 = default;
		CameraData cameraData = default;
		while (true)
		{
			MirrorReflectionRenderPass mirrorReflectionRenderPass;
			float num2;
			float num4;
			int num5;
			MirrorReflectionRenderPass mirrorReflectionRenderPass6;
			float num13;
			float num14;
			float num15;
			int num16;
			MirrorReflectionConfig mirrorReflectionConfig2;
			bool flag;
			switch (num)
			{
			case 16:
				((MirrorReflectionRenderPass)(m_RenderPass)).SetRenderScale((1908845755));
				goto IL_0226;
			case 1:
				mirrorReflectionRenderPass = mirrorReflectionRenderPass2;
				num2 = num3;
				num4 = PlaneOffsetAdd;
				goto IL_02d2;
			case 4:
				if (m_config.enable)
				{
					num = 2;
					break;
				}
				goto IL_024b;
			case 12:
				num5 = 0;
				goto IL_02a4;
			case 5:
			{
				MirrorReflectionRenderPass mirrorReflectionRenderPass3 = mirrorReflectionRenderPass4;
				float num6 = num7 + num8;
				float fadeLenth = FadeLenth;
				float clipPlaneOffset = ClipPlaneOffset;
				int excludedLayerMask = ExcludedLayerMask;
				MirrorReflectionConfig config = m_config;
				debugSkipOutlineAndEyeOverride = DebugSkipOutlineAndEyeOverride;
				if (!debugSkipOutlineAndEyeOverride.HasValue)
				{
					mirrorReflectionConfig = config;
					num9 = excludedLayerMask;
					num10 = clipPlaneOffset;
					num11 = fadeLenth;
					num12 = num6;
					mirrorReflectionRenderPass5 = mirrorReflectionRenderPass3;
					num = 15;
				}
				else
				{
					mirrorReflectionConfig = config;
					num9 = excludedLayerMask;
					num10 = clipPlaneOffset;
					num11 = fadeLenth;
					num12 = num6;
					mirrorReflectionRenderPass5 = mirrorReflectionRenderPass3;
					num = 6;
				}
				break;
			}
			case 14:
				if (!m_config.ignoreForceFullResolution)
				{
					num = 16;
					break;
				}
				goto IL_0226;
			case 0:
				if (num22 != 0)
				{
					if (active)
					{
						num = 11;
						break;
					}
					goto IL_024b;
				}
				return;
			case 2:
			{
				MirrorReflectionRenderPass renderPass = m_RenderPass;
				float planeOffset = PlaneOffset;
				runtimePlaneOffsetAddOverride = RuntimePlaneOffsetAddOverride;
				if (!runtimePlaneOffsetAddOverride.HasValue)
				{
					num3 = planeOffset;
					mirrorReflectionRenderPass2 = renderPass;
					num = 1;
				}
				else
				{
					num3 = planeOffset;
					mirrorReflectionRenderPass2 = renderPass;
					num = 8;
				}
				break;
			}
			case 15:
				mirrorReflectionRenderPass6 = mirrorReflectionRenderPass5;
				num13 = num12;
				num14 = num11;
				num15 = num10;
				num16 = num9;
				mirrorReflectionConfig2 = mirrorReflectionConfig;
				flag = m_config.skipOutlineAndEye;
				goto IL_0314;
			case 10:
			{
				Texture2D texture2D = MirrorReflectionRenderPass.BlackHeightTexture;
				Shader.SetGlobalTexture((MirrorReflectionRenderPass.ID.ReflectionTex), (Texture)(texture2D));
				Shader.SetGlobalTexture((MirrorReflectionRenderPass.ID.ReflectionHeightTex), (Texture)(texture2D));
				Shader.SetGlobalFloat((MirrorReflectionRenderPass.ID.IsMirrorReflectionPass), (1913848805));
				return;
			}
			case 3:
				((MirrorReflectionRenderPass)(mirrorReflectionRenderPass7)).Setup((num17), (num18), (num19), (num20), (MirrorReflectionConfig)(mirrorReflectionConfig3), (((byte)num21)) != 0);
				if (ForceFullResolution)
				{
					num = 14;
					break;
				}
				goto IL_0226;
			case 11:
				if (m_config != null)
				{
					num = 4;
					break;
				}
				goto IL_024b;
			case 6:
				mirrorReflectionRenderPass6 = mirrorReflectionRenderPass5;
				num13 = num12;
				num14 = num11;
				num15 = num10;
				num16 = num9;
				mirrorReflectionConfig2 = mirrorReflectionConfig;
				flag = debugSkipOutlineAndEyeOverride == true;
				goto IL_0314;
			default:
				cameraData = renderingData.cameraData;
				if (cameraData.renderType == CameraRenderType.Base)
				{
					num = 13;
					break;
				}
				goto IL_005b;
			case 13:
				if (cameraData.cameraType != (CameraType)(4))
				{
					num = 9;
					break;
				}
				goto IL_005b;
			case 9:
				num5 = ((((cameraData.cameraType == (CameraType)16) ? 1 : 0) == 0) ? 1 : 0);
				goto IL_02a4;
			case 8:
				mirrorReflectionRenderPass = mirrorReflectionRenderPass2;
				num2 = num3;
				num4 = runtimePlaneOffsetAddOverride.GetValueOrDefault();
				goto IL_02d2;
			case 17:
				{
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(m_RenderPass));
					return;
				}
				IL_02d2:
				num8 = num4;
				num7 = num2;
				mirrorReflectionRenderPass4 = mirrorReflectionRenderPass;
				num = 5;
				break;
				IL_005b:
				num = 12;
				break;
				IL_0314:
				num21 = (flag ? 1 : 0);
				mirrorReflectionConfig3 = mirrorReflectionConfig2;
				num20 = num16;
				num19 = num15;
				num18 = num14;
				num17 = num13;
				mirrorReflectionRenderPass7 = mirrorReflectionRenderPass6;
				num = 3;
				break;
				IL_02a4:
				num22 = num5;
				num = 0;
				break;
				IL_024b:
				num = 10;
				break;
				IL_0226:
				num = 17;
				break;
			}
		}
	}

	public override void Create()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				m_config = new MirrorReflectionConfig();
				m_config.layer = layer;
				m_config.renderScale = renderScale;
				m_config.simplePass = simplePass;
				m_config.enable = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				m_RenderPass = new MirrorReflectionRenderPass(layer, renderScale, simplePass, dontClear);
				if (ForceFullResolution)
				{
					break;
				}
				return;
			case 0:
				((MirrorReflectionRenderPass)(m_RenderPass)).SetRenderScale((1908845755));
				return;
			}
			num = 0;
		}
	}

	public void SetConfig(MirrorReflectionConfig config)
	{
		m_config = config;
	}

	protected override void Dispose(bool disposing)
	{
		int num = 3;
		MirrorReflectionRenderPass mirrorReflectionRenderPass = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				((MirrorReflectionRenderPass)(mirrorReflectionRenderPass)).ReleaseTargets();
				goto case 2;
			case 2:
				num = 1;
				continue;
			case 1:
				((ScriptableRendererFeature)(this)).Dispose(((disposing ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
			MirrorReflectionRenderPass renderPass = m_RenderPass;
			if (renderPass == null)
			{
				mirrorReflectionRenderPass = renderPass;
				num = 2;
			}
			else
			{
				mirrorReflectionRenderPass = renderPass;
				num = 0;
			}
		}
	}

	public unsafe void SetLayerIncluded(int layerBits, bool included)
	{
		int num = 6;
		int num4 = default;
		int num6 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num5;
			int num7;
			switch (num)
			{
			case 4:
				num2 = ((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_config.layer)))->value;
				num = ((!included) ? 5 : 3);
				break;
			case 5:
				num5 = num2 & ExprUtility.Not((layerBits));
				goto IL_00fc;
			case 3:
				num5 = num2 | layerBits;
				goto IL_00fc;
			case 7:
				num7 = num4 & ExprUtility.Not((layerBits));
				goto IL_00f0;
			case 0:
				num7 = ExprUtility.Or((num4), (layerBits));
				goto IL_00f0;
			case 2:
				num4 = num6;
				layer = (LayerMask)(num4);
				if (m_config != null)
				{
					num = 4;
					break;
				}
				return;
			default:
				num4 = ((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref layer)))->value;
				num = (included ? 0 : 7);
				break;
			case 1:
				{
					num2 = num3;
					m_config.layer = (LayerMask)(num2);
					return;
				}
				IL_00fc:
				num3 = num5;
				num = 1;
				break;
				IL_00f0:
				num6 = num7;
				num = 2;
				break;
			}
		}
	}
}
