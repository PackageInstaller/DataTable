public class ContactShadowPass : ScriptableRenderPass
{
	private static readonly string profilerTag = "Contact Shadow Pass";

	private ProfilingSampler _profilingSampler = new ProfilingSampler(profilerTag);

	private Material m_ContactShadowMat;

	private Material m_ContactShadowTAAMat;

	private ContactShadowFeature.ContactShadowSetting _setting;

	private ScriptableRenderer _renderer;

	private CommandBuffer _cachedCommandBuffer;

	private int _contactShadowKernel;

	private int _timer;

	private bool isFirst;

	public static readonly string ContactShadowMapKernel = "ContactShadowMap";

	public static readonly string ContactShadowmapName = "_ContactShadowmapDraw";

	public static readonly string ContactShadowmap1Name = "_ContactShadowmap1";

	public static readonly string ContactShadowmap2Name = "_ContactShadowmap2";

	public static readonly string ContactShadowmapFinalName = "_ContactShadowmap";

	public static readonly string ContactShadowmapResolutionScale = "_ContactShadowmapResolutionScale";

	public static readonly int ContactShadowTextureUav = Shader.PropertyToID((string)("_ContactShadowTextureUAV"));

	public static readonly int ContactShadowParamsParameters = Shader.PropertyToID((string)("_ContactShadowParamsParameters"));

	public static readonly int ContactShadowParamsParameters2 = Shader.PropertyToID((string)("_ContactShadowParamsParameters2"));

	public static readonly int ContactShadowParamsParameters3 = Shader.PropertyToID((string)("_ContactShadowParamsParameters3"));

	private RenderTexture _contactShadowmap;

	private RenderTexture _contactShadowmap1;

	private RenderTexture _contactShadowmap2;

	private static readonly int ContactShadowmapHistory = Shader.PropertyToID((string)("_ContactShadowmapHistory"));

	private static readonly int FrameBlendWeight = Shader.PropertyToID((string)("_FrameBlendWeight"));

	private void DestroyMaterial()
	{
				goto __obf_state_18_default;
		__obf_state_18_1:
			RenderUtility.SafeDestroy((UnityEngine.Object)(m_ContactShadowTAAMat));
			return;
		__obf_state_18_3:
			RenderUtility.SafeDestroy((UnityEngine.Object)(m_ContactShadowMat));
			goto IL_0074;
		__obf_state_18_2:
			if ((UnityEngine.Object)(m_ContactShadowTAAMat) != (UnityEngine.Object)(null))
			{
				goto __obf_state_18_1;
			}
			return;
		__obf_state_18_default:
			{
				if ((UnityEngine.Object)(m_ContactShadowMat) != (UnityEngine.Object)(null))
				{
					goto __obf_state_18_3;
				}
				goto IL_0074;
			}
		IL_0074:
			goto __obf_state_18_2;


	}

	public void Dispose()
	{
				goto __obf_state_19_default;
		__obf_state_19_5:
			if ((UnityEngine.Object)(_contactShadowmap1) != (UnityEngine.Object)(null))
			{
				goto __obf_state_19_2;
			}
			goto IL_0095;
		__obf_state_19_4:
			if ((UnityEngine.Object)(_contactShadowmap2) != (UnityEngine.Object)(null))
			{
				goto __obf_state_19_1;
			}
			return;
		__obf_state_19_default:
			Shader.DisableKeyword((string)("_CONTACT_SHADOW"));
			((ContactShadowPass)(this)).DestroyMaterial();
			if ((UnityEngine.Object)(_contactShadowmap) != (UnityEngine.Object)(null))
			{
				goto __obf_state_19_3;
			}
			goto IL_00e1;
		__obf_state_19_1:
			((RenderTexture)(_contactShadowmap2)).Release();
			return;
		__obf_state_19_2:
			((RenderTexture)(_contactShadowmap1)).Release();
			goto IL_0095;
		__obf_state_19_3:
			{
				((RenderTexture)(_contactShadowmap)).Release();
				goto IL_00e1;
			}
		IL_00e1:
			goto __obf_state_19_5;
		IL_0095:
			goto __obf_state_19_4;


	}

	public void Setup(ContactShadowFeature.ContactShadowSetting setting, ScriptableRenderer renderer)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 1:
				if ((UnityEngine.Object)(m_ContactShadowTAAMat) == (UnityEngine.Object)(null))
				{
					num = 3;
					break;
				}
				return;
			default:
				((ContactShadowPass)(this)).DestroyMaterial();
				_timer = 0;
				_setting = setting;
				_renderer = renderer;
				((ScriptableRenderPass)(this)).renderPassEvent = (RenderPassEvent)((int)setting._event);
				_contactShadowKernel = ((ComputeShader)(setting.contactShadowCs)).FindKernel((string)(ContactShadowMapKernel));
				num = (setting.enable ? 4 : 0);
				break;
			case 4:
				Shader.EnableKeyword((string)("_CONTACT_SHADOW"));
				goto IL_0042;
			case 0:
				Shader.DisableKeyword((string)("_CONTACT_SHADOW"));
				goto IL_0042;
			case 3:
				{
					m_ContactShadowTAAMat = new Material(_setting.contactShadowTAAShader);
					return;
				}
				IL_0042:
				num = 1;
				break;
			}
		}
	}

	public ContactShadowPass()
	{
		_timer = 0;
	}

	public override void Configure(CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor)
	{
	}

	public unsafe override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
	{
		int num = 3;
		ref Vector4 reference3 = default;
		float num4 = default;
		float num6 = default;
		Vector4 vector = default;
		Vector4 vector2 = default;
		Vector4 vector3 = default;
		int num8 = default;
		int num9 = default;
		Camera camera = default;
		ref Vector4 reference = default;
		float x = default;
		float y = default;
		int num2 = default;
		while (true)
		{
			ref Vector4 reference2;
			float num3;
			float num5;
			int num7;
			switch (num)
			{
			case 5:
				reference2 = ref reference3;
				num3 = num4;
				num5 = num6;
				num7 = Time.renderedFrameCount % 8;
				goto IL_0278;
			case 4:
			{
				float val = Mathf.Clamp((_setting.fadeDistance), (1913848805), (_setting.maxDistance));
				float maxDistance = _setting.maxDistance;
				float w = 1908845755 / Math.Max(-1114971619, val);
				float y2 = Mathf.Min((_setting.minDistance), (maxDistance));
				float z = Mathf.Clamp((_setting.fadeInDistance), (-1114971619), (maxDistance));
				vector = new Vector4(_setting.length, _setting.distanceScaleFactor, maxDistance, w);
				vector2 = new Vector4(1913848805, y2, z, _setting.rayBias * 755033775);
				float num10 = _setting.sampleCount;
				float num11 = ExprUtility.Multiply((_setting.thicknessScale), (-649406715));
				if (!_setting.useDither)
				{
					num6 = num11;
					num4 = num10;
					reference3 = ref vector3;
					num = 0;
				}
				else
				{
					num6 = num11;
					num4 = num10;
					reference3 = ref vector3;
					num = 5;
				}
				break;
			}
			case 2:
				((ContactShadowPass)(this)).CreateRenderTexture((num8), (num9), (string)(ContactShadowmap1Name), ref _contactShadowmap1);
				((ContactShadowPass)(this)).CreateRenderTexture((num8), (num9), (string)(ContactShadowmap2Name), ref _contactShadowmap2);
				goto IL_015a;
			case 0:
				reference2 = ref reference3;
				num3 = num4;
				num5 = num6;
				num7 = 0;
				goto IL_0278;
			default:
				camera = renderingData.cameraData.camera;
				num8 = Mathf.Max((64), (Mathf.CeilToInt(((float)((Camera)(camera)).pixelWidth * _setting.resolutionScale))));
				num9 = Mathf.Max((64), (Mathf.CeilToInt((ExprUtility.Multiply((((Camera)(camera)).pixelHeight), (_setting.resolutionScale))))));
				((ContactShadowPass)(this)).CreateRenderTexture((num8), (num9), (string)(ContactShadowmapName), ref _contactShadowmap);
				if (_setting.taaEnable)
				{
					num = 2;
					break;
				}
				goto IL_015a;
			case 1:
				{
					reference = new Vector4(x, y, num2, _setting.opacity);
					CommandBuffer commandBuffer = CommandBufferPool.Get((string)(profilerTag));
					ProfilingScope profilingScope = new ProfilingScope(commandBuffer, _profilingSampler);
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 6:
								num = ((!isFirst) ? 2 : 4);
								continue;
							case 0:
								((CommandBuffer)(commandBuffer)).SetComputeVectorParam((ComputeShader)(_setting.contactShadowCs), (ContactShadowParamsParameters), (vector));
								((CommandBuffer)(commandBuffer)).SetComputeVectorParam((ComputeShader)(_setting.contactShadowCs), (ContactShadowParamsParameters2), (vector2));
								((CommandBuffer)(commandBuffer)).SetComputeVectorParam((ComputeShader)(_setting.contactShadowCs), (ContactShadowParamsParameters3), (vector3));
								((CommandBuffer)(commandBuffer)).SetComputeFloatParam((ComputeShader)(_setting.contactShadowCs), (string)(ContactShadowmapResolutionScale), (_setting.resolutionScale));
								((CommandBuffer)(commandBuffer)).SetComputeTextureParam((ComputeShader)(_setting.contactShadowCs), (_contactShadowKernel), (ContactShadowTextureUav), ((Texture)(_contactShadowmap)));
								((CommandBuffer)(commandBuffer)).DispatchCompute((ComputeShader)(_setting.contactShadowCs), (_contactShadowKernel), (Mathf.CeilToInt(((float)((Camera)(camera)).pixelWidth / -2021744766))), (Mathf.CeilToInt(((float)((Camera)(camera)).pixelHeight / -2021744766))), (1));
								goto IL_06c2;
							case 1:
								if (_setting.taaEnable)
								{
									num = 11;
									continue;
								}
								goto IL_0430;
							default:
								if (_setting.renderMode == ContactShadowFeature.ShadowRenderMode.ComputeShader)
								{
									num = 7;
									continue;
								}
								goto IL_0563;
							case 9:
								((Material)(m_ContactShadowMat)).SetVector((ContactShadowParamsParameters), (vector));
								((Material)(m_ContactShadowMat)).SetVector((ContactShadowParamsParameters2), (vector2));
								((Material)(m_ContactShadowMat)).SetVector((ContactShadowParamsParameters3), (vector3));
								((Material)(m_ContactShadowMat)).SetFloat((string)(ContactShadowmapResolutionScale), (_setting.resolutionScale));
								((CommandBuffer)(commandBuffer)).Blit((Texture)(null), ((Texture)(_contactShadowmap)), (Material)(m_ContactShadowMat), (ExprUtility.Multiply((-1691519837), (0))));
								goto IL_06c2;
							case 11:
								if ((UnityEngine.Object)(m_ContactShadowTAAMat))
								{
									num = 6;
									continue;
								}
								goto IL_0430;
							case 5:
								m_ContactShadowMat = new Material(_setting.contactShadowPixelShader);
								goto IL_06ee;
							case 2:
								((CommandBuffer)(commandBuffer)).Blit((Texture)(_contactShadowmap), ((Texture)(_contactShadowmap1)));
								((CommandBuffer)(commandBuffer)).SetGlobalTexture((string)(ContactShadowmapFinalName), ((Texture)(_contactShadowmap1)));
								isFirst = (byte)(1) != 0;
								break;
							case 10:
								if ((UnityEngine.Object)(m_ContactShadowMat) == (UnityEngine.Object)(null))
								{
									num = 5;
									continue;
								}
								goto IL_06ee;
							case 4:
							{
								((Material)(m_ContactShadowTAAMat)).SetFloat((FrameBlendWeight), (1674237483));
								((Material)(m_ContactShadowTAAMat)).SetTexture((string)(ContactShadowmapName), (Texture)(_contactShadowmap));
								((Material)(m_ContactShadowTAAMat)).SetTexture((ContactShadowmapHistory), (Texture)(_contactShadowmap1));
								((CommandBuffer)(commandBuffer)).Blit((Texture)(_contactShadowmap), ((Texture)(_contactShadowmap2)), (Material)(m_ContactShadowTAAMat));
								((CommandBuffer)(commandBuffer)).SetGlobalTexture((string)(ContactShadowmapFinalName), ((Texture)(_contactShadowmap2)));
								RenderTexture contactShadowmap = _contactShadowmap2;
								RenderTexture contactShadowmap2 = _contactShadowmap1;
								_contactShadowmap1 = contactShadowmap;
								_contactShadowmap2 = contactShadowmap2;
								break;
							}
							case 7:
								if (SystemInfo.supportsComputeShaders)
								{
									num = 0;
									continue;
								}
								goto IL_0563;
							case 8:
								{
									((CommandBuffer)(commandBuffer)).SetGlobalTexture((string)(ContactShadowmapFinalName), ((Texture)(_contactShadowmap)));
									break;
								}
								IL_0430:
								num = 8;
								continue;
								IL_06ee:
								num = 9;
								continue;
								IL_06c2:
								num = 1;
								continue;
								IL_0563:
								num = 10;
								continue;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)profilingScope/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					switch (0)
					{
					}
					((ScriptableRenderContext*)((nint)(&context)))->ExecuteCommandBuffer((CommandBuffer)(commandBuffer));
					CommandBufferPool.Release((CommandBuffer)(commandBuffer));
					return;
				}
				IL_0278:
				num2 = num7;
				y = num5;
				x = num3;
				reference = ref reference2;
				num = 1;
				break;
				IL_015a:
				num = 4;
				break;
			}
		}
	}

	public override void OnCameraCleanup(CommandBuffer cmd)
	{
		((ScriptableRenderPass)(this)).OnCameraCleanup((CommandBuffer)(cmd));
	}

	public void CreateRenderTexture(int shadowmapWidth, int shadowmapHeight, string rtName, ref RenderTexture rt)
	{
				goto __obf_state_20_default;
		__obf_state_20_default:
			if (!(UnityEngine.Object)(rt) == (UnityEngine.Object)(null))
			{
				goto __obf_state_20_4;
			}
			goto IL_0172;
		__obf_state_20_2:
			if ((UnityEngine.Object)(rt) != (UnityEngine.Object)(null))
			{
				goto __obf_state_20_3;
			}
			goto IL_006c;
		__obf_state_20_3:
			((RenderTexture)(rt)).Release();
			goto IL_006c;
		__obf_state_20_4:
			if (((Texture)(rt)).width == shadowmapWidth)
			{
				goto __obf_state_20_1;
			}
			goto IL_0172;
		__obf_state_20_0:
			{
				GraphicsFormat format = (GraphicsFormat)8;
				rt = new RenderTexture(shadowmapWidth, shadowmapHeight, ExprUtility.Multiply((-1691519837), (0)), format);
				((UnityEngine.Object)(rt)).name = (string)(rtName);
				((RenderTexture)(rt)).useMipMap = (((byte)(0))) != 0;
				((RenderTexture)(rt)).autoGenerateMips = (((byte)(0))) != 0;
				((RenderTexture)(rt)).enableRandomWrite = (((byte)(1))) != 0;
				((Texture)(rt)).wrapMode = (TextureWrapMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
				((Texture)(rt)).filterMode = (FilterMode)(1);
				((RenderTexture)(rt)).Create();
				return;
			}
		__obf_state_20_1:
			{
				if (((Texture)(rt)).height != shadowmapHeight)
				{
					goto IL_0172;
				}
				return;
			}
		IL_0172:
			goto __obf_state_20_2;
		IL_006c:
			goto __obf_state_20_0;


	}
}
