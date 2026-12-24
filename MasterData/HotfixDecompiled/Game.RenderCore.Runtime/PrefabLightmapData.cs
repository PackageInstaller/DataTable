[ExecuteAlways]
public class PrefabLightmapData : VGameSceneComponentBase, IStaticComponentPriority
{
	[SerializeField]
	public int _priority;

	[SerializeField]
	private bool bEnableProfile;

	public static string LProfile_Name = "";

	[SerializeField]
	private LightingProfile lightingProfile;

	private List<Renderer> m_cachedynamic = new List<Renderer>();

	private LightingProfile _lastLightingProfile;

	public override EVGameSceneComponentType ComponentType { get; } = (EVGameSceneComponentType)(4);

	public int Priority => _priority;

	public int InstanceId => ((UnityEngine.Object)(this)).GetInstanceID();

	public bool activeInHierarchy => ((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy;

	public bool EnableProfile
	{
		get
		{
			return bEnableProfile;
		}
		set
		{
			bEnableProfile = value;
		}
	}

	protected override void Init()
	{
		_lastLightingProfile = lightingProfile;
	}

	public override void Apply()
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(lightingProfile) == (UnityEngine.Object)(null))
				{
					return;
				}
				break;
			case 0:
				((PrefabLightmapData)(this)).SwitchObjectActive();
				((PrefabLightmapData)(this)).UpdateReflectionProbes();
				VGameSceneLightingSettings.UpdateLightmap((VGameSceneLightmapData)(lightingProfile.m_LightmapData));
				VGameSceneLightingSettings.SetLightProbe((LightProbes)(lightingProfile.m_StoragedLightProbes.lightProbes));
				VGameSceneLightingSettings.SetLightBakingOutputs((Transform)(((UnityEngine.Component)(this)).transform), (List<StoragedLightBakingOutputInfo>)(lightingProfile.m_LightBakingOutputInfo));
				_lastLightingProfile = lightingProfile;
				return;
			}
			num = 0;
		}
	}

	protected override void EnableAction()
	{
				goto __obf_state_11_default;
		__obf_state_11_default:
			if (Application.isPlaying)
			{
				goto __obf_state_11_2;
			}
			return;
		__obf_state_11_2:
			if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
			{
				goto __obf_state_11_0;
			}
			return;
		__obf_state_11_0:
			((StaticComponentsManager)(StaticComponentsManager.Instance)).RegisterComponent((IStaticComponentPriority)(this));
			return;


	}

	protected override void DisableAction()
	{
				goto __obf_state_12_default;
		__obf_state_12_3:
			((StaticComponentsManager)(StaticComponentsManager.Instance)).UnregisterComponent((IStaticComponentPriority)(this));
			return;
		__obf_state_12_default:
			if (Application.isPlaying)
			{
				goto __obf_state_12_1;
			}
			return;
		__obf_state_12_1:
			if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
			{
				goto __obf_state_12_0;
			}
			return;
		__obf_state_12_0:
			if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
			{
				goto __obf_state_12_3;
			}
			return;


	}

	private void OnDestroy()
	{
		int num = 2;
		StaticComponentsManager staticComponentsManager2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (Application.isPlaying)
				{
					num = 0;
					break;
				}
				return;
			case 0:
				if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				return;
			case 4:
				return;
			case 3:
				((StaticComponentsManager)(staticComponentsManager2)).UnregisterComponent((IStaticComponentPriority)(this));
				return;
			case 1:
			{
				StaticComponentsManager staticComponentsManager = StaticComponentsManager.Instance;
				if ((object)staticComponentsManager == null)
				{
					staticComponentsManager2 = staticComponentsManager;
					num = 4;
				}
				else
				{
					staticComponentsManager2 = staticComponentsManager;
					num = 3;
				}
				break;
			}
			}
		}
	}

	public void SetProfile(LightingProfile lightingProfile)
	{
		this.lightingProfile = lightingProfile;
	}

	public bool UpdateCacheRenderer(GameObject go)
	{
		int num = 7;
		int num2 = default;
		Renderer[] array = default;
		bool result = default;
		while (true)
		{
			switch (num)
			{
			case 9:
				if (num2 < array.Length)
				{
					num = 0;
					break;
				}
				return result;
			case 5:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_011c;
			default:
				num = ((UnityEngine.Object)(go) == (UnityEngine.Object)(null) ? 4 : 2);
				break;
			case 3:
				if (array.Length != 0)
				{
					num = 1;
					break;
				}
				goto IL_0070;
			case 1:
				result = (byte)(1) != 0;
				num2 = 0;
				goto IL_011c;
			case 6:
				if (!m_cachedynamic.Contains(array[num2]))
				{
					num = 8;
					break;
				}
				goto IL_0068;
			case 2:
				array = ((GameObject)(go)).GetComponentsInChildren<Renderer>();
				if (array != null)
				{
					num = 3;
					break;
				}
				goto IL_0070;
			case 8:
				m_cachedynamic.Add(array[num2]);
				goto IL_0068;
			case 4:
				return (byte)(0) != 0;
			case 0:
				if (!(UnityEngine.Object)(array[num2]) == (UnityEngine.Object)(null))
				{
					num = 6;
					break;
				}
				goto IL_0068;
			case 10:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				IL_011c:
				num = 9;
				break;
				IL_0068:
				num = 5;
				break;
				IL_0070:
				num = 10;
				break;
			}
		}
	}

	public void UpdateReflectionProbes()
	{
		int num2 = default;
		Transform transform = default;
		StoragedReflectProbeInfo storagedReflectProbeInfo = default;
		ReflectionProbe reflectionProbe = default;
				goto __obf_state_13_default;
		__obf_state_13_8:
			if (num2 >= lightingProfile.m_ReflectProbeInfo.Count)
			{
				return;
			}
			goto __obf_state_13_6;
		__obf_state_13_3:
			num2 = 0;
			goto IL_0064;
		__obf_state_13_0:
			transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)(storagedReflectProbeInfo.probePath));
			if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
			{
				goto __obf_state_13_1;
			}
			goto IL_007b;
		__obf_state_13_1:
			reflectionProbe = ((UnityEngine.Component)(transform)).GetComponent<ReflectionProbe>();
			if (!(UnityEngine.Object)(reflectionProbe) == (UnityEngine.Object)(null))
			{
				goto __obf_state_13_5;
			}
			goto IL_007b;
		__obf_state_13_4:
			num2 += 1;
			goto IL_0064;
		__obf_state_13_2:
			if (!(UnityEngine.Object)(storagedReflectProbeInfo.bakedTex) == (UnityEngine.Object)(null))
			{
				goto __obf_state_13_0;
			}
			goto IL_007b;
		__obf_state_13_5:
			((ReflectionProbe)(reflectionProbe)).mode = (ReflectionProbeMode)(2);
			((ReflectionProbe)(reflectionProbe)).customBakedTexture = (Texture)(storagedReflectProbeInfo.bakedTex);
			goto IL_007b;
		__obf_state_13_6:
			storagedReflectProbeInfo = lightingProfile.m_ReflectProbeInfo[num2];
			if (!string.IsNullOrEmpty(storagedReflectProbeInfo.probePath))
			{
				goto __obf_state_13_2;
			}
			goto IL_007b;
		__obf_state_13_default:
			{
				if (!(UnityEngine.Object)(lightingProfile) == (UnityEngine.Object)(null))
				{
					goto __obf_state_13_3;
				}
				return;
			}
		IL_007b:
			goto __obf_state_13_4;
		IL_0064:
			goto __obf_state_13_8;


	}

	private void SwitchObjectActive()
	{
		int num = 22;
		int num4 = default;
		Transform transform3 = default;
		Transform transform = default;
		int num3 = default;
		Transform transform2 = default;
		Transform transform5 = default;
		int num2 = default;
		int num5 = default;
		Transform transform4 = default;
		while (true)
		{
			switch (num)
			{
			case 10:
				num = ((num4 < _lastLightingProfile.ActiveObjects.Count) ? 24 : 25);
				continue;
			case 6:
				((GameObject)(((UnityEngine.Component)(transform3)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_03b5;
			case 3:
				if (((GameObject)(((UnityEngine.Component)(transform)).gameObject)).activeSelf)
				{
					num = 20;
					continue;
				}
				goto IL_0221;
			case 5:
				num3 = 0;
				goto IL_0142;
			case 23:
				num4 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00c1;
			case 19:
				transform2 = ((UnityEngine.Component)(this)).transform;
				if ((UnityEngine.Object)(_lastLightingProfile) != (UnityEngine.Object)(null))
				{
					num = 23;
					continue;
				}
				goto IL_007b;
			case 16:
				if (((GameObject)(((UnityEngine.Component)(transform3)).gameObject)).activeSelf)
				{
					num = 6;
					continue;
				}
				goto IL_03b5;
			case 20:
				((GameObject)(((UnityEngine.Component)(transform)).gameObject)).SetActive((((byte)(0))) != 0);
				goto IL_0221;
			case 14:
				if (!((GameObject)(((UnityEngine.Component)(transform5)).gameObject)).activeSelf)
				{
					num = 17;
					continue;
				}
				goto IL_015a;
			case 13:
				num = ((num2 < lightingProfile.ActiveObjects.Count) ? 15 : 5);
				continue;
			case 11:
				num5 += 1;
				break;
			case 4:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_009c;
			default:
				if ((UnityEngine.Object)(_lastLightingProfile) == (UnityEngine.Object)(lightingProfile))
				{
					return;
				}
				num = 19;
				continue;
			case 9:
				if (!((GameObject)(((UnityEngine.Component)(transform4)).gameObject)).activeSelf)
				{
					num = 8;
					continue;
				}
				goto IL_0084;
			case 25:
				num5 = ExprUtility.Multiply((-1691519837), (0));
				break;
			case 18:
				if (num5 < _lastLightingProfile.InactiveObjects.Count)
				{
					num = 2;
					continue;
				}
				goto IL_007b;
			case 17:
				((GameObject)(((UnityEngine.Component)(transform5)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_015a;
			case 21:
				if (num3 >= lightingProfile.InactiveObjects.Count)
				{
					return;
				}
				num = 7;
				continue;
			case 1:
				num3 += 1;
				goto IL_0142;
			case 2:
				transform5 = ((Transform)(transform2)).Find((string)(_lastLightingProfile.InactiveObjects[num5]));
				if ((UnityEngine.Object)(transform5) != (UnityEngine.Object)(null))
				{
					num = 14;
					continue;
				}
				goto IL_015a;
			case 8:
				((GameObject)(((UnityEngine.Component)(transform4)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				goto IL_0084;
			case 15:
				transform4 = ((Transform)(transform2)).Find((string)(lightingProfile.ActiveObjects[num2]));
				if ((UnityEngine.Object)(transform4) != (UnityEngine.Object)(null))
				{
					num = 9;
					continue;
				}
				goto IL_0084;
			case 24:
				transform3 = ((Transform)(transform2)).Find((string)(_lastLightingProfile.ActiveObjects[num4]));
				if ((UnityEngine.Object)(transform3) != (UnityEngine.Object)(null))
				{
					num = 16;
					continue;
				}
				goto IL_03b5;
			case 0:
				num4 = ExprUtility.Add((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_00c1;
			case 7:
				transform = ((Transform)(transform2)).Find((string)(lightingProfile.InactiveObjects[num3]));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				goto IL_0221;
			case 12:
				{
					num2 = 0;
					goto IL_009c;
				}
				IL_03b5:
				num = 0;
				continue;
				IL_007b:
				num = 12;
				continue;
				IL_00c1:
				num = 10;
				continue;
				IL_0084:
				num = 4;
				continue;
				IL_0142:
				num = 21;
				continue;
				IL_009c:
				num = 13;
				continue;
				IL_0221:
				num = 1;
				continue;
				IL_015a:
				num = 11;
				continue;
			}
			num = 18;
		}
	}
}
