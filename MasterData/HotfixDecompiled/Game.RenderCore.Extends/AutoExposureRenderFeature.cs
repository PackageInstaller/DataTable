public class AutoExposureRenderFeature : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		public RenderPassEvent renderPassEvent = (RenderPassEvent)(550);

		[Header("Computer Settings")]
		[HideInInspector]
		public ComputeShader computeShader;

		[Space(10f)]
		[Header("Fragment Settings")]
		public Shader fragmentCalculateExposureShader;

		public Shader fragmentApplyShader;

		public Shader fragmentBlitDataShader;

		public Shader blitScreenShader;
	}

	private enum PassType
	{
		Compute,
		Fragment,
		None
	}

	public Settings settings;

	private AutoExposureOverride autoExposure;

	private AutoExposureComputeRenderPass computeRenderPass;

	private AutoExposureFragmentRenderPass fragmentRenderPass;

	private const string calculateExposurePath = "VGame/AutoExposure/FragmentCalculateExposure";

	private const string applyExposurePath = "VGame/AutoExposure/FragmentApply";

	private const string blitDataPath = "VGame/AutoExposure/FragmentBlitData";

	private const string blitScreenPath = "VGame/AutoExposure/BlitScreen";

	private bool warningReported;

	private PassType passType = (PassType)2;

	private bool DeviceSupportsComputeShaders()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			case 0:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			case 2:
				return (byte)(0) != 0;
			}
			num = ((SystemInfo.graphicsShaderLevel >= 45) ? 0 : 2);
		}
	}

	private void OnEnable()
	{
		SceneManager.activeSceneChanged += (UnityAction<Scene, Scene>)(new UnityAction<Scene, Scene>(Recreate));
	}

	private void OnDisable()
	{
		SceneManager.activeSceneChanged -= (UnityAction<Scene, Scene>)(new UnityAction<Scene, Scene>(Recreate));
	}

	private void Recreate(Scene current, Scene next)
	{
		((ScriptableRendererFeature)(this)).Create();
	}

	public override void Create()
	{
		((AutoExposureRenderFeature)(this)).Setup();
	}

	internal void Setup()
	{
		((ScriptableRendererFeature)(this)).Dispose((((byte)(1))) != 0);
	}

	protected override void Dispose(bool disposing)
	{
		int num = 6;
		AutoExposureComputeRenderPass autoExposureComputeRenderPass = default;
		AutoExposureFragmentRenderPass autoExposureFragmentRenderPass = default;
		while (true)
		{
			switch (num)
			{
			default:
			{
				AutoExposureComputeRenderPass autoExposureComputeRenderPass2 = computeRenderPass;
				if (autoExposureComputeRenderPass2 == null)
				{
					autoExposureComputeRenderPass = autoExposureComputeRenderPass2;
					num = 2;
				}
				else
				{
					autoExposureComputeRenderPass = autoExposureComputeRenderPass2;
					num = 5;
				}
				break;
			}
			case 2:
				num = 3;
				break;
			case 3:
			{
				computeRenderPass = null;
				AutoExposureFragmentRenderPass autoExposureFragmentRenderPass2 = fragmentRenderPass;
				if (autoExposureFragmentRenderPass2 == null)
				{
					autoExposureFragmentRenderPass = autoExposureFragmentRenderPass2;
					num = 4;
				}
				else
				{
					autoExposureFragmentRenderPass = autoExposureFragmentRenderPass2;
					num = 0;
				}
				break;
			}
			case 5:
				((AutoExposureComputeRenderPass)(autoExposureComputeRenderPass)).Dispose();
				goto case 2;
			case 0:
				((AutoExposureFragmentRenderPass)(autoExposureFragmentRenderPass)).Dispose();
				goto case 4;
			case 4:
				num = 1;
				break;
			case 1:
				fragmentRenderPass = null;
				((ScriptableRendererFeature)(this)).Dispose(((disposing ? ((byte)1) : ((byte)0))) != 0);
				return;
			}
		}
	}

	internal bool RegisterAutoExposureStackComponent()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 2:
				return (byte)(0) != 0;
			case 1:
				return ((AutoExposureOverride)(autoExposure)).IsActive();
			}
			autoExposure = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<AutoExposureOverride>();
			num = ((UnityEngine.Object)(autoExposure) == (UnityEngine.Object)(null) ? 2 : 1);
		}
	}

	private void InitializeCompute()
	{
				goto __obf_state_10_default;
		__obf_state_10_1:
			((AutoExposureFragmentRenderPass)(fragmentRenderPass)).Dispose();
			fragmentRenderPass = null;
			return;
		__obf_state_10_default:
			if (computeRenderPass == null)
			{
				goto __obf_state_10_0;
			}
			goto IL_0051;
		__obf_state_10_2:
			if (fragmentRenderPass != null)
			{
				goto __obf_state_10_1;
			}
			return;
		__obf_state_10_0:
			{
				computeRenderPass = new AutoExposureComputeRenderPass();
				((ScriptableRenderPass)(computeRenderPass)).renderPassEvent = (RenderPassEvent)((int)settings.renderPassEvent);
				goto IL_0051;
			}
		IL_0051:
			goto __obf_state_10_2;


	}

	private void InitializeFragment()
	{
				goto __obf_state_11_default;
		__obf_state_11_default:
			if (fragmentRenderPass == null)
			{
				goto __obf_state_11_2;
			}
			goto IL_0026;
		__obf_state_11_2:
			fragmentRenderPass = new AutoExposureFragmentRenderPass();
			((ScriptableRenderPass)(fragmentRenderPass)).renderPassEvent = (RenderPassEvent)((int)settings.renderPassEvent);
			goto IL_0026;
		__obf_state_11_3:
			((AutoExposureComputeRenderPass)(computeRenderPass)).Dispose();
			computeRenderPass = null;
			return;
		__obf_state_11_1:
			{
				if (computeRenderPass != null)
				{
					goto __obf_state_11_3;
				}
				return;
			}
		IL_0026:
			goto __obf_state_11_1;


	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 8;
		AutoExposureFragmentRenderPass autoExposureFragmentRenderPass = default;
		AutoExposureComputeRenderPass autoExposureComputeRenderPass = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (IsExcludedCameraType((CameraType)((int)((Camera)(renderingData.cameraData.camera)).cameraType)))
				{
					return;
				}
				num = 13;
				break;
			case 12:
				if (!(UnityEngine.Object)(settings.blitScreenShader) == (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				return;
			case 4:
				((AutoExposureFragmentRenderPass)(autoExposureFragmentRenderPass)).Setup((AutoExposureOverride)(autoExposure), (Shader)(settings.fragmentCalculateExposureShader), (Shader)(settings.fragmentApplyShader), (Shader)(settings.fragmentBlitDataShader), (Shader)(settings.blitScreenShader));
				goto case 7;
			case 13:
				if (!((AutoExposureRenderFeature)(this)).RegisterAutoExposureStackComponent())
				{
					return;
				}
				num = 16;
				break;
			case 7:
				num = 11;
				break;
			case 2:
				if ((UnityEngine.Object)(settings.fragmentBlitDataShader) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 12;
				break;
			case 0:
				num = 3;
				break;
			case 1:
			{
				((AutoExposureRenderFeature)(this)).InitializeFragment();
				AutoExposureFragmentRenderPass autoExposureFragmentRenderPass2 = fragmentRenderPass;
				if (autoExposureFragmentRenderPass2 == null)
				{
					autoExposureFragmentRenderPass = autoExposureFragmentRenderPass2;
					num = 7;
				}
				else
				{
					autoExposureFragmentRenderPass = autoExposureFragmentRenderPass2;
					num = 4;
				}
				break;
			}
			case 9:
				((AutoExposureRenderFeature)(this)).InitializeCompute();
				if ((UnityEngine.Object)(settings.computeShader) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 14;
				break;
			case 10:
				if ((UnityEngine.Object)(settings.fragmentApplyShader) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
				break;
			case 14:
			{
				passType = (PassType)ExprUtility.Multiply((-1691519837), (0));
				AutoExposureComputeRenderPass autoExposureComputeRenderPass2 = computeRenderPass;
				if (autoExposureComputeRenderPass2 == null)
				{
					autoExposureComputeRenderPass = autoExposureComputeRenderPass2;
					num = 0;
				}
				else
				{
					autoExposureComputeRenderPass = autoExposureComputeRenderPass2;
					num = 6;
				}
				break;
			}
			case 15:
				passType = (PassType)(1);
				if (!(UnityEngine.Object)(settings.fragmentCalculateExposureShader) == (UnityEngine.Object)(null))
				{
					num = 10;
					break;
				}
				return;
			case 5:
				if (((AutoExposureRenderFeature)(this)).DeviceSupportsComputeShaders())
				{
					num = 9;
					break;
				}
				goto IL_0141;
			case 3:
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(computeRenderPass));
				return;
			case 6:
				((AutoExposureComputeRenderPass)(autoExposureComputeRenderPass)).Setup((AutoExposureOverride)(autoExposure), (ComputeShader)(settings.computeShader));
				goto case 0;
			case 16:
				if (((VolumeParameter<AutoExposureRenderingMode>)(autoExposure.renderingMode)).value == AutoExposureRenderingMode.Compute)
				{
					num = 5;
					break;
				}
				goto IL_0141;
			case 11:
				{
					((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(fragmentRenderPass));
					return;
				}
				IL_0141:
				num = 15;
				break;
			}
		}
	}

	public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
	{
		int num = 6;
		AutoExposureFragmentRenderPass autoExposureFragmentRenderPass = default;
		AutoExposureComputeRenderPass autoExposureComputeRenderPass = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				((ScriptableRenderPass)(autoExposureFragmentRenderPass)).ConfigureInput((ScriptableRenderPassInput)(ExprUtility.Add((2018297415), (-2018297411))));
				return;
			default:
				if (passType == PassType.Compute)
				{
					num = 3;
					break;
				}
				goto case 7;
			case 2:
				return;
			case 4:
			{
				AutoExposureFragmentRenderPass autoExposureFragmentRenderPass2 = fragmentRenderPass;
				if (autoExposureFragmentRenderPass2 == null)
				{
					autoExposureFragmentRenderPass = autoExposureFragmentRenderPass2;
					num = 2;
				}
				else
				{
					autoExposureFragmentRenderPass = autoExposureFragmentRenderPass2;
					num = 1;
				}
				break;
			}
			case 0:
				if (passType == (PassType)(1))
				{
					num = 4;
					break;
				}
				return;
			case 3:
			{
				AutoExposureComputeRenderPass autoExposureComputeRenderPass2 = computeRenderPass;
				if (autoExposureComputeRenderPass2 == null)
				{
					autoExposureComputeRenderPass = autoExposureComputeRenderPass2;
					num = 7;
				}
				else
				{
					autoExposureComputeRenderPass = autoExposureComputeRenderPass2;
					num = 5;
				}
				break;
			}
			case 5:
				((ScriptableRenderPass)(autoExposureComputeRenderPass)).ConfigureInput((ScriptableRenderPassInput)(4));
				goto case 7;
			case 7:
				num = 0;
				break;
			}
		}
	}
}
