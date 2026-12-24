[ExecuteInEditMode]
[ExecuteAlways]
[DefaultExecutionOrder(100)]
public class GlobalLightingManager : VGameSceneComponentBase, IStaticComponentPriority
{
	private static readonly int SkyboxTintId = Shader.PropertyToID((string)("_Tint"));

	[SerializeField]
	public int _priority;

	[SerializeField]
	public bool isCustomAffectD;

	[SerializeField]
	public bool isCustomAffectS;

	[SerializeField]
	[Range(0f, 5f)]
	public float pershadowInt = 1852678144;

	[SerializeField]
	[Range(0f, 1f)]
	public float pershadowRange;

	[SerializeField]
	public AmbientMode ambientMode = (AmbientMode)3;

	[SerializeField]
	public Material skyboxMaterial;

	[SerializeField]
	[ColorUsage(true, true)]
	public Color amibientColor;

	[SerializeField]
	[ColorUsage(true, true)]
	public Color ambientEquatorColor;

	[SerializeField]
	[ColorUsage(true, true)]
	public Color ambientGroundColor;

	[SerializeField]
	[Range(0f, 5f)]
	public float ambientIntensity = 1908845755;

	[SerializeField]
	[Range(0f, 5f)]
	public float custom_ambientIntensity = 1908845755;

	[SerializeField]
	public DefaultReflectionMode defaultReflectionMode;

	[SerializeField]
	[Range(0f, 5f)]
	public float reflectionIntensity = 1908845755;

	[SerializeField]
	[Range(0f, 5f)]
	public float custom_reflectionIntensity = 1908845755;

	[SerializeField]
	[HideInInspector]
	private bool _initializedFromRenderSettings;

	private bool _dirty;

	private bool _chara2SceneApplied;

	private float _appliedPershadowInt;

	private float _appliedPershadowRange;

	private VGameSceneAmbinetData _cacheData;

	public override EVGameSceneComponentType ComponentType { get; }

	public int Priority => _priority;

	public int InstanceId => ((UnityEngine.Object)(this)).GetInstanceID();

	public bool activeInHierarchy => ((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy;

	protected override void Init()
	{
	}

	public override void Apply()
	{
		((GlobalLightingManager)(this)).CheckDirty();
		((GlobalLightingManager)(this)).SyncToManager();
		((GlobalLightingManager)(this)).SyncAmbientColorFromSkyboxMaterial();
		((GlobalLightingManager)(this)).ApplyShaderVariables();
		((GlobalLightingManager)(this)).UpdateCharacter2Scene();
		_dirty = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
	}

	protected override void EnableAction()
	{
				goto __obf_state_6_default;
		__obf_state_6_default:
			if (Application.isPlaying)
			{
				goto __obf_state_6_0;
			}
			return;
		__obf_state_6_1:
			((StaticComponentsManager)(StaticComponentsManager.Instance)).RegisterComponent((IStaticComponentPriority)(this));
			return;
		__obf_state_6_0:
			if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
			{
				goto __obf_state_6_1;
			}
			return;


	}

	protected override void DisableAction()
	{
				goto __obf_state_7_default;
		__obf_state_7_1:
			if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
			{
				goto __obf_state_7_2;
			}
			return;
		__obf_state_7_3:
			if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
			{
				goto __obf_state_7_1;
			}
			return;
		__obf_state_7_default:
			if (Application.isPlaying)
			{
				goto __obf_state_7_3;
			}
			return;
		__obf_state_7_2:
			((StaticComponentsManager)(StaticComponentsManager.Instance)).UnregisterComponent((IStaticComponentPriority)(this));
			return;


	}

	private void OnDestroy()
	{
		int num = 4;
		StaticComponentsManager staticComponentsManager2 = default;
		while (true)
		{
			switch (num)
			{
			case 2:
				((StaticComponentsManager)(staticComponentsManager2)).UnregisterComponent((IStaticComponentPriority)(this));
				return;
			case 1:
			{
				StaticComponentsManager staticComponentsManager = StaticComponentsManager.Instance;
				if ((object)staticComponentsManager == null)
				{
					staticComponentsManager2 = staticComponentsManager;
					num = 0;
				}
				else
				{
					staticComponentsManager2 = staticComponentsManager;
					num = 2;
				}
				break;
			}
			case 0:
				return;
			default:
				if (Application.isPlaying)
				{
					num = 3;
					break;
				}
				return;
			case 3:
				if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
				{
					num = 1;
					break;
				}
				return;
			}
		}
	}

	protected override void OnUpdate()
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 0:
				if (((GlobalLightingManager)(this)).IsCharacter2SceneChanged())
				{
					num = 3;
					break;
				}
				return;
			case 1:
				_dirty = (byte)(0) != 0;
				((GlobalLightingManager)(this)).SyncToManager();
				((GlobalLightingManager)(this)).ApplyShaderVariables();
				((GlobalLightingManager)(this)).UpdateCharacter2Scene();
				((GlobalLightingManager)(this)).SyncAmbientColorToSkyboxMaterial();
				return;
			default:
				((GlobalLightingManager)(this)).CheckDirty();
				num = (_dirty ? 1 : 0);
				break;
			case 3:
				((GlobalLightingManager)(this)).UpdateCharacter2Scene();
				return;
			}
		}
	}

	public void UpdateCharacter2Scene()
	{
		Shader.SetGlobalFloat((string)("_Chara2Scene_PerShadowInt"), (pershadowInt));
		Shader.SetGlobalFloat((string)("_ShadowTrick"), (pershadowRange));
		_chara2SceneApplied = (byte)(1) != 0;
		_appliedPershadowInt = pershadowInt;
		_appliedPershadowRange = pershadowRange;
	}

	private bool IsCharacter2SceneChanged()
	{
				goto __obf_state_8_default;
		__obf_state_8_default:
			if (_chara2SceneApplied)
			{
				goto __obf_state_8_1;
			}
			goto IL_0065;
		__obf_state_8_3:
			return ((_appliedPershadowRange == pershadowRange) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
		__obf_state_8_1:
			if (_appliedPershadowInt == pershadowInt)
			{
				goto __obf_state_8_3;
			}
			goto IL_0065;
		__obf_state_8_2:
			{
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		IL_0065:
			goto __obf_state_8_2;


	}

	public void UpdateSkyBox()
	{
		((GlobalLightingManager)(this)).ApplyShaderVariables();
	}

	public void ApplyShaderVariables()
	{
		int num = 1;
		ref Vector4 reference7 = default;
		Vector4 vector = default;
		ref Vector4 reference3 = default;
		float num3 = default;
		float num5 = default;
		ref Vector4 reference5 = default;
		float num8 = default;
		ref Vector4 reference = default;
		float x = default;
		float y = default;
		float z = default;
		while (true)
		{
			ref Vector4 reference6;
			float num10;
			ref Vector4 reference2;
			float num2;
			float num4;
			float num6;
			switch (num)
			{
			case 0:
				reference6 = ref reference7;
				num10 = 1908845755;
				goto IL_0090;
			default:
				if (!isCustomAffectD)
				{
					reference7 = ref vector;
					num = 2;
				}
				else
				{
					reference7 = ref vector;
					num = 0;
				}
				break;
			case 3:
				reference2 = ref reference3;
				num2 = num3;
				num4 = num5;
				num6 = 1913848805;
				goto IL_00c0;
			case 2:
				reference6 = ref reference7;
				num10 = 1913848805;
				goto IL_0090;
			case 4:
			{
				ref Vector4 reference4 = ref reference5;
				float num7 = num8;
				float num9 = custom_ambientIntensity;
				if (!isCustomAffectS)
				{
					num5 = num9;
					num3 = num7;
					reference3 = ref reference4;
					num = 3;
				}
				else
				{
					num5 = num9;
					num3 = num7;
					reference3 = ref reference4;
					num = 6;
				}
				break;
			}
			case 6:
				reference2 = ref reference3;
				num2 = num3;
				num4 = num5;
				num6 = 1908845755;
				goto IL_00c0;
			case 5:
				{
					reference = new Vector4(x, y, z, custom_reflectionIntensity);
					Shader.SetGlobalVector((string)("_CustomGIFactor"), (vector));
					return;
				}
				IL_0090:
				num8 = num10;
				reference5 = ref reference6;
				num = 4;
				break;
				IL_00c0:
				z = num6;
				y = num4;
				x = num2;
				reference = ref reference2;
				num = 5;
				break;
			}
		}
	}

	private unsafe void SyncToManager()
	{
		ref VGameSceneAmbinetData reference = ref VGameSceneLightingSettings.GetSceneAmbinetData();
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->SetAmbientMode((AmbientMode)((int)ambientMode));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->SetSkybox((Material)(skyboxMaterial));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->SetAmbientSkyColor((amibientColor));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->SetAmbientLight((amibientColor));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->SetAmbientEquatorColor((ambientEquatorColor));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->SetAmbientGroundColor((ambientGroundColor));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->SetAmbientIntensity((ambientIntensity));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->SetDefaultReflectionMode((DefaultReflectionMode)((int)defaultReflectionMode));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)))->SetReflectionIntensity((reflectionIntensity));
	}

	private void SyncAmbientColorFromSkyboxMaterial()
	{
				goto __obf_state_9_default;
		__obf_state_9_default:
			if ((UnityEngine.Object)(skyboxMaterial) != (UnityEngine.Object)(null))
			{
				goto __obf_state_9_0;
			}
			return;
		__obf_state_9_0:
			if (((Material)(skyboxMaterial)).HasProperty((SkyboxTintId)))
			{
				goto __obf_state_9_1;
			}
			return;
		__obf_state_9_1:
			amibientColor = ((Material)(skyboxMaterial)).GetColor((SkyboxTintId));
			return;


	}

	private void SyncAmbientColorToSkyboxMaterial()
	{
				goto __obf_state_10_default;
		__obf_state_10_default:
			if ((UnityEngine.Object)(skyboxMaterial) != (UnityEngine.Object)(null))
			{
				goto __obf_state_10_1;
			}
			return;
		__obf_state_10_0:
			((Material)(skyboxMaterial)).SetColor((SkyboxTintId), (amibientColor));
			return;
		__obf_state_10_1:
			if (((Material)(skyboxMaterial)).HasProperty((SkyboxTintId)))
			{
				goto __obf_state_10_0;
			}
			return;


	}

	private unsafe void CheckDirty()
	{
		_cacheData.Dirty = (byte)(0) != 0;
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cacheData)))->SetAmbientMode((AmbientMode)((int)ambientMode));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cacheData)))->SetSkybox((Material)(skyboxMaterial));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cacheData)))->SetAmbientSkyColor((amibientColor));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cacheData)))->SetAmbientLight((amibientColor));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cacheData)))->SetAmbientEquatorColor((ambientEquatorColor));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cacheData)))->SetAmbientGroundColor((ambientGroundColor));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cacheData)))->SetAmbientIntensity((ambientIntensity));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cacheData)))->SetDefaultReflectionMode((DefaultReflectionMode)((int)defaultReflectionMode));
		((VGameSceneAmbinetData*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _cacheData)))->SetReflectionIntensity((reflectionIntensity));
		_dirty = _cacheData.Dirty;
	}
}
