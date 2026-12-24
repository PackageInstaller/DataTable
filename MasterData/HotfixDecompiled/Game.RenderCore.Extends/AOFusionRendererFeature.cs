public class AOFusionRendererFeature : ScriptableRendererFeature
{
	public AOFusionSettings settings = new AOFusionSettings();

	public AOFusionSettings globalVolumeSettings = new AOFusionSettings();

	private AOFusionPass _aoFusionPass;

	private const string AOFusionShaderPath = "VGame/AOFusion";

	private AOFusionVolume aoFusionVolume;

	public override void Create()
	{
				goto __obf_state_2_default;
		__obf_state_2_default:
			if (_aoFusionPass == null)
			{
				goto __obf_state_2_2;
			}
			goto IL_0034;
		__obf_state_2_2:
			_aoFusionPass = new AOFusionPass();
			goto IL_0034;
		__obf_state_2_0:
			{
				((AOFusionPass)(_aoFusionPass)).InvalidateCapsuleUploadCache();
				return;
			}
		IL_0034:
			goto __obf_state_2_0;


	}

	private void FetchVolumeComponent()
	{
		aoFusionVolume = ((VolumeStack)(((VolumeManager)(VolumeManager.instance)).stack)).GetComponent<AOFusionVolume>();
	}

	private void SyncGlobalVolumeSettings()
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 1:
				globalVolumeSettings.saoIntensity = 1913848805;
				globalVolumeSettings.saoColor = Color.white;
				globalVolumeSettings.caoAOIntensity = 1913848805;
				return;
			default:
				globalVolumeSettings.aoFusionShader = settings.aoFusionShader;
				globalVolumeSettings.mergeMode = settings.mergeMode;
				globalVolumeSettings.depthSource = settings.depthSource;
				globalVolumeSettings.normalQuality = settings.normalQuality;
				globalVolumeSettings.donwsample = settings.donwsample;
				num = ((!(UnityEngine.Object)(aoFusionVolume)) ? 1 : 0);
				break;
			case 0:
				globalVolumeSettings.saoIntensity = ((VolumeParameter<float>)(aoFusionVolume.saoIntensity)).value;
				globalVolumeSettings.saoColor = ((VolumeParameter<Color>)(aoFusionVolume.saoColor)).value;
				globalVolumeSettings.caoAOScale = ((VolumeParameter<float>)(aoFusionVolume.caoAOScale)).value;
				globalVolumeSettings.caoAOIntensity = ((VolumeParameter<float>)(aoFusionVolume.caoAOIntensity)).value;
				globalVolumeSettings.caoGlobalCapsuleRadius = ((VolumeParameter<float>)(aoFusionVolume.caoGlobalCapsuleRadius)).value;
				return;
			}
		}
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		int num = 9;
		int num6 = default;
		AOFusionSettings aOFusionSettings = default;
		Camera camera = default;
		CapsuleAOManager.AOShaderData aOShaderData = default;
		bool flag = default;
		int num3 = default;
		int num5 = default;
		while (true)
		{
			int num4;
			int num7;
			int num2;
			switch (num)
			{
			case 13:
				num4 = ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0323;
			case 19:
			{
				bool flag2 = (byte)num6 != 0;
				((AOFusionPass)(_aoFusionPass)).Setup((ScriptableRenderer)(renderer), (AOFusionSettings)(aOFusionSettings), ((settings.enable ? ((byte)1) : ((byte)0))) != 0, ((flag2 ? ((byte)1) : ((byte)0))) != 0, (Camera)(camera), (CapsuleAOManager.AOShaderData)(aOShaderData));
				num = ((!flag2) ? 15 : 1);
				break;
			}
			case 11:
				((AOFusionRendererFeature)(this)).FetchVolumeComponent();
				((AOFusionRendererFeature)(this)).SyncGlobalVolumeSettings();
				aOFusionSettings = globalVolumeSettings;
				if (settings.enable)
				{
					num = 17;
					break;
				}
				goto IL_0163;
			case 3:
				num7 = ((aOShaderData.characterCount > 0) ? 1 : 0);
				goto IL_033f;
			case 20:
				aOFusionSettings = settings;
				num = ((!settings.enable) ? 6 : 5);
				break;
			case 4:
				num = ((settings.propertySource != (AOFusionSettings.PropertySource)(1)) ? 11 : 20);
				break;
			case 16:
				flag = (byte)num3 != 0;
				goto IL_01d8;
			case 2:
				num4 = ((settings.caoAOIntensity > 269102542) ? 1 : 0);
				goto IL_0323;
			case 7:
				if (((Camera)(camera)).cameraType == (CameraType)16)
				{
					return;
				}
				num = 4;
				break;
			case 18:
				num7 = 0;
				goto IL_033f;
			case 10:
				aOShaderData = ((CapsuleAOManager)(CapsuleAOManager.instance)).GetAOShaderData((Camera)(camera));
				goto IL_0255;
			case 8:
				num2 = 0;
				goto IL_0331;
			case 17:
				if ((UnityEngine.Object)(aoFusionVolume))
				{
					num = 12;
					break;
				}
				goto IL_0163;
			case 5:
				num = ((settings.saoIntensity > 269102542) ? 13 : 2);
				break;
			case 1:
				((ScriptableRenderer)(renderer)).EnqueuePass((ScriptableRenderPass)(_aoFusionPass));
				return;
			case 6:
				num4 = 0;
				goto IL_0323;
			case 14:
				flag = (byte)num5 != 0;
				goto IL_01d8;
			default:
				camera = renderingData.cameraData.camera;
				if (((Camera)(camera)).cameraType == (CameraType)(4))
				{
					return;
				}
				num = 7;
				break;
			case 0:
				aOShaderData = null;
				if (flag)
				{
					num = 10;
					break;
				}
				goto IL_0255;
			case 12:
				num2 = (((AOFusionVolume)(aoFusionVolume)).IsActive() ? 1 : 0);
				goto IL_0331;
			case 15:
				{
					AOFusionPass.SetStaticAOGlobals((AOFusionSettings)(aOFusionSettings), ((flag ? ((byte)1) : ((byte)0))) != 0);
					AOFusionPass.SetDefaultAOGlobals();
					return;
				}
				IL_0323:
				num3 = num4;
				num = 16;
				break;
				IL_0163:
				num = 8;
				break;
				IL_0331:
				num5 = num2;
				num = 14;
				break;
				IL_0255:
				num = ((!flag || aOShaderData == null) ? 18 : 3);
				break;
				IL_033f:
				num6 = num7;
				num = 19;
				break;
				IL_01d8:
				num = 0;
				break;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (!disposing)
		{
			return;
		}
		int num = 2;
		AOFusionPass aOFusionPass = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				((AOFusionPass)(aOFusionPass)).Dispose();
				return;
			case 1:
				return;
			}
			AOFusionPass aoFusionPass = _aoFusionPass;
			if (aoFusionPass == null)
			{
				aOFusionPass = aoFusionPass;
				num = 1;
			}
			else
			{
				aOFusionPass = aoFusionPass;
				num = 0;
			}
		}
	}
}
