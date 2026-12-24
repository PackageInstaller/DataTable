public class MirrorReflectionManager
{
	public static MirrorReflectionManager Instance;

	private MirrorReflectionRenderFeature _renderFeature;

	private List<MirrorReflectionSceneMark> _mirrorReflection;

	static MirrorReflectionManager()
	{
		if (Instance == null)
		{
			Instance = new MirrorReflectionManager();
		}
	}

	public MirrorReflectionManager()
	{
		int num = 6;
		int num2 = default;
		ScriptableRenderer scriptableRenderer = default;
		MirrorReflectionRenderFeature mirrorReflectionRenderFeature = default;
		UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
		while (true)
		{
			switch (num)
			{
			case 5:
				if (num2 >= ((ScriptableRenderer)(scriptableRenderer)).rendererFeatures.Count)
				{
					return;
				}
				num = 4;
				continue;
			case 4:
				mirrorReflectionRenderFeature = ((ScriptableRenderer)(scriptableRenderer)).rendererFeatures[num2] as MirrorReflectionRenderFeature;
				num = ((!(UnityEngine.Object)(mirrorReflectionRenderFeature) == (UnityEngine.Object)(null)) ? 0 : 1);
				continue;
			case 1:
				num2 += 1;
				goto IL_00ad;
			case 3:
				scriptableRenderer = ((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer;
				if (scriptableRenderer == null)
				{
					return;
				}
				num = 2;
				continue;
			case 0:
				_renderFeature = mirrorReflectionRenderFeature;
				return;
			case 2:
				{
					num2 = 0;
					goto IL_00ad;
				}
				IL_00ad:
				num = 5;
				continue;
			}
			_mirrorReflection = new List<MirrorReflectionSceneMark>();
			base..ctor();
			universalRenderPipelineAsset = UniversalRenderPipeline.asset;
			if (!(UnityEngine.Object)(universalRenderPipelineAsset) == (UnityEngine.Object)(null))
			{
				num = 3;
				continue;
			}
			return;
		}
	}

	public void AddMirrorReflection(MirrorReflectionSceneMark item)
	{
				goto __obf_state_16_default;
		__obf_state_16_3:
			_mirrorReflection.Add(item);
			((MirrorReflectionManager)(this)).SetDirty();
			goto IL_003f;
		__obf_state_16_default:
			if (!_mirrorReflection.Contains(item))
			{
				goto __obf_state_16_3;
			}
			goto IL_003f;
		__obf_state_16_1:
			if (_mirrorReflection.Count > ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				goto __obf_state_16_2;
			}
			return;
		__obf_state_16_2:
			{
				MirrorReflectionSceneMark mirrorReflectionSceneMark = ((MirrorReflectionManager)(this)).GetActiveMark();
				Log.LogWarning((string)($"MirrorReflectionSceneMark Count: {_mirrorReflection.Count},只有{((UnityEngine.Object)(mirrorReflectionSceneMark)).name}的参数会生效 (Priority {mirrorReflectionSceneMark.Priority})"));
				return;
			}
		IL_003f:
			goto __obf_state_16_1;


	}

	private MirrorReflectionSceneMark GetActiveMark()
	{
		MirrorReflectionSceneMark mirrorReflectionSceneMark2 = default;
		int num2 = default;
		MirrorReflectionSceneMark mirrorReflectionSceneMark = default;
				goto __obf_state_17_default;
		__obf_state_17_4:
			mirrorReflectionSceneMark2 = _mirrorReflection[num2];
			if (!(UnityEngine.Object)(mirrorReflectionSceneMark2) == (UnityEngine.Object)(null))
			{
				goto __obf_state_17_2;
			}
			goto IL_005e;
		__obf_state_17_default:
			mirrorReflectionSceneMark = null;
			num2 = 0;
			goto IL_0046;
		__obf_state_17_2:
			if (!(UnityEngine.Object)(mirrorReflectionSceneMark) == (UnityEngine.Object)(null))
			{
				goto __obf_state_17_1;
			}
			goto IL_0086;
		__obf_state_17_1:
			if (mirrorReflectionSceneMark2.Priority < mirrorReflectionSceneMark.Priority)
			{
				goto IL_005e;
			}
			goto IL_0086;
		__obf_state_17_5:
			if (num2 < _mirrorReflection.Count)
			{
				goto __obf_state_17_4;
			}
			return mirrorReflectionSceneMark;
		__obf_state_17_3:
			{
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0046;
			}
		IL_0046:
			goto __obf_state_17_5;
		IL_005e:
			goto __obf_state_17_3;
		IL_0086:
			mirrorReflectionSceneMark = mirrorReflectionSceneMark2;
			goto IL_005e;


	}

	public void RemoveMirrorReflection(MirrorReflectionSceneMark item)
	{
		_mirrorReflection.Remove(item);
		((MirrorReflectionManager)(this)).SetDirty();
	}

	public MirrorReflectionRenderFeature GetMirrorReflection()
	{
		return _renderFeature;
	}

	public unsafe void SetDirty()
	{
		int num = 2;
		MirrorReflectionSceneMark mirrorReflectionSceneMark = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				MirrorReflectionRenderFeature.active = (byte)(0) != 0;
				return;
			case 1:
				MirrorReflectionRenderFeature.active = (byte)(0) != 0;
				return;
			default:
				num = ((_mirrorReflection.Count == 0) ? 1 : 3);
				break;
			case 3:
				mirrorReflectionSceneMark = ((MirrorReflectionManager)(this)).GetActiveMark();
				num = ((UnityEngine.Object)(mirrorReflectionSceneMark) == (UnityEngine.Object)(null) ? 0 : 4);
				break;
			case 4:
				MirrorReflectionRenderFeature.active = (mirrorReflectionSceneMark.DisableReflectionOnMobile ? 1 : 0) == 0;
				MirrorReflectionRenderFeature.PlaneOffset = mirrorReflectionSceneMark.PlaneOffset;
				MirrorReflectionRenderFeature.FadeLenth = mirrorReflectionSceneMark.FadeLength;
				MirrorReflectionRenderFeature.ClipPlaneOffset = mirrorReflectionSceneMark.ClipPlaneOffset;
				MirrorReflectionRenderFeature.ExcludedLayerMask = ((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mirrorReflectionSceneMark.ExcludeLayers)))->value;
				MirrorReflectionRenderFeature.ForceFullResolution = mirrorReflectionSceneMark.ForceFullResolution;
				return;
			}
		}
	}

	public void ChangeQuality()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(_renderFeature) == (UnityEngine.Object)(null))
				{
					return;
				}
				break;
			case 0:
			{
				MirrorReflectionConfig mirrorReflectionConfig = new MirrorReflectionConfig();
				((MirrorReflectionRenderFeature)(_renderFeature)).SetConfig((MirrorReflectionConfig)(mirrorReflectionConfig));
				return;
			}
			}
			num = 0;
		}
	}

	public unsafe void ChangeQuality(MirrorReflectionConfig sceneConfig, MirrorReflectionConfig characterConfig)
	{
		int num = 11;
		int num2 = default;
		int num4 = default;
		bool flag = default;
		MirrorReflectionConfig mirrorReflectionConfig5 = default;
		MirrorReflectionConfig mirrorReflectionConfig7 = default;
		int skipOutlineAndEye2 = default;
		int num6 = default;
		MirrorReflectionConfig mirrorReflectionConfig = default;
		MirrorReflectionConfig mirrorReflectionConfig3 = default;
		while (true)
		{
			MirrorReflectionConfig mirrorReflectionConfig6;
			bool skipOutlineAndEye;
			int num5;
			int num3;
			switch (num)
			{
			case 8:
				num2 = num4;
				if (flag)
				{
					num = 4;
					break;
				}
				goto IL_0061;
			case 1:
				mirrorReflectionConfig6 = mirrorReflectionConfig5;
				skipOutlineAndEye = characterConfig.skipOutlineAndEye;
				goto IL_01f1;
			case 3:
				num5 = (characterConfig.enable ? 1 : 0);
				goto IL_01b9;
			case 4:
				num2 |= ((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref characterConfig.layer)))->value;
				goto IL_0061;
			case 9:
				mirrorReflectionConfig6 = mirrorReflectionConfig5;
				skipOutlineAndEye = sceneConfig.skipOutlineAndEye;
				goto IL_01f1;
			case 5:
				num3 = 0;
				goto IL_0201;
			case 2:
				mirrorReflectionConfig7.skipOutlineAndEye = (byte)skipOutlineAndEye2 != 0;
				num = ((!sceneConfig.enable) ? 5 : 7);
				break;
			case 6:
				flag = (byte)num6 != 0;
				mirrorReflectionConfig = new MirrorReflectionConfig();
				mirrorReflectionConfig.enable = (byte)ExprUtility.Or((sceneConfig.enable ? 1 : 0), (flag ? 1 : 0)) != 0;
				mirrorReflectionConfig.simplePass = sceneConfig.simplePass;
				mirrorReflectionConfig3 = ((sceneConfig.enable || characterConfig == null) ? sceneConfig : characterConfig);
				num = 0;
				break;
			default:
				if ((UnityEngine.Object)(_renderFeature) == (UnityEngine.Object)(null) || sceneConfig == null)
				{
					return;
				}
				num = ((characterConfig == null) ? 12 : 3);
				break;
			case 12:
				num5 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_01b9;
			case 0:
			{
				MirrorReflectionConfig mirrorReflectionConfig2 = mirrorReflectionConfig3;
				mirrorReflectionConfig.renderScale = mirrorReflectionConfig2.renderScale;
				mirrorReflectionConfig.ignoreForceFullResolution = mirrorReflectionConfig2.ignoreForceFullResolution;
				MirrorReflectionConfig mirrorReflectionConfig4 = mirrorReflectionConfig;
				if (!flag)
				{
					mirrorReflectionConfig5 = mirrorReflectionConfig4;
					num = 9;
				}
				else
				{
					mirrorReflectionConfig5 = mirrorReflectionConfig4;
					num = 1;
				}
				break;
			}
			case 7:
				num3 = ((LayerMask*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sceneConfig.layer)))->value;
				goto IL_0201;
			case 10:
				{
					mirrorReflectionConfig.layer = (LayerMask)(num2);
					((MirrorReflectionRenderFeature)(_renderFeature)).SetConfig((MirrorReflectionConfig)(mirrorReflectionConfig));
					return;
				}
				IL_0061:
				num = 10;
				break;
				IL_0201:
				num4 = num3;
				num = 8;
				break;
				IL_01f1:
				skipOutlineAndEye2 = (skipOutlineAndEye ? 1 : 0);
				mirrorReflectionConfig7 = mirrorReflectionConfig6;
				num = 2;
				break;
				IL_01b9:
				num6 = num5;
				num = 6;
				break;
			}
		}
	}
}
