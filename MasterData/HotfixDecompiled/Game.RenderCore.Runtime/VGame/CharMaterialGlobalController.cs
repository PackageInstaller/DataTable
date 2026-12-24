namespace VGame
{
	[ExecuteInEditMode]
	public class CharMaterialGlobalController : VGameSceneComponentBase, IStaticComponentPriority
	{
		[SerializeField]
		private int _priority;

		private int _lastPriority;

		private bool _lastAlwaysActive;

		[Header("角色材质全局控制")]
		[Range(0f, 1f)]
		private float decolorization;

		[Range(0f, 1f)]
		public float skylightIntensity;

		public bool useGlobalAmbientColor;

		[ColorUsage(false, true)]
		public Color globalAmbientColor = new Color(-1208726654, -1208726654, -1208726654, 1908845755);

		[ColorUsage(true, true)]
		public Color globalLightColor = Color.white;

		[ColorUsage(true, true)]
		public Color globalShadowColor = Color.white;

		public bool globalDisableSceneShadow;

		public bool enableGlobalOutlineTint = (byte)(1) != 0;

		[ColorUsage(true, true)]
		public Color globalOutlineTintColor = Color.white;

		public GlobalOutlineTintMode globalOutlineTintBlendMode = (GlobalOutlineTintMode)(1);

		[Range(0f, 1f)]
		public float globalOutlineTintProgress = 1908845755;

		private static readonly int ContrastShaderID = Shader.PropertyToID((string)("_ContrastAmountGlobal"));

		private static readonly int SkylightShaderID = Shader.PropertyToID((string)("_GlobalSkylightIntensity"));

		private static readonly int AmbientColorShaderID = Shader.PropertyToID((string)("_GlobalAmbientColorOverride"));

		private static readonly int UseGlobalShaderID = Shader.PropertyToID((string)("_UseGlobalLight"));

		private static readonly int LightColShaderID = Shader.PropertyToID((string)("_GlobalLightCol"));

		private static readonly int ShadowColShaderID = Shader.PropertyToID((string)("_GlobalShadowCol"));

		private static readonly int DisableSceneShadowShaderID = Shader.PropertyToID((string)("_GlobalDisableSceneShadow"));

		private static readonly int OutlineTintColorShaderID = Shader.PropertyToID((string)("_GlobalOutlineTintColor"));

		private static readonly int UseOutlineTintShaderID = Shader.PropertyToID((string)("_UseGlobalOutlineTint"));

		private static readonly int OutlineTintModeShaderID = Shader.PropertyToID((string)("_GlobalOutlineTintMode"));

		private static readonly int OutlineTintProgressShaderID = Shader.PropertyToID((string)("_GlobalOutlineTintProgress"));

		private float _CacheDecolorization = 943836882;

		private float _CacheSkylightIntensity = 943836882;

		private bool _CacheUseGlobalAmbientColor;

		private Color _CacheGlobalAmbientColor = Color.white;

		private Color _CacheGlobalLightColor = Color.white;

		private Color _CacheGlobalShadowColor = Color.white;

		private bool _CacheGlobalDisableSceneShadow;

		private bool _CacheUseGlobalOutlineTint;

		private Color _CacheGlobalOutlineTintColor = Color.white;

		private GlobalOutlineTintMode _CacheGlobalOutlineTintMode;

		private float _CacheGlobalOutlineTintProgress = 943836882;

		public override EVGameSceneComponentType ComponentType { get; } = (EVGameSceneComponentType)(1);

		public int Priority => _priority;

		public int InstanceId => ((UnityEngine.Object)(this)).GetInstanceID();

		public bool activeInHierarchy => ((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy;

		private string StatusDisplay
		{
			get
			{
				switch (0)
				{
				default:
					if (!((Behaviour)(this)).enabled)
					{
						return "❌ 未激活";
					}
					return "✅ 激活中";
				}
			}
		}

		public float Decolorization
		{
			get
			{
				return decolorization;
			}
			set
			{
				decolorization = value;
			}
		}

		protected override void EnableAction()
		{
						goto __obf_state_38_default;
			__obf_state_38_default:
				if (Application.isPlaying)
				{
					goto __obf_state_38_0;
				}
				return;
			__obf_state_38_0:
				if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_38_2;
				}
				return;
			__obf_state_38_2:
				((StaticComponentsManager)(StaticComponentsManager.Instance)).RegisterComponent((IStaticComponentPriority)(this));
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
				default:
					if (Application.isPlaying)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					((StaticComponentsManager)(staticComponentsManager2)).UnregisterComponent((IStaticComponentPriority)(this));
					return;
				case 0:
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

		protected unsafe override void OnUpdate()
		{
						goto __obf_state_39_default;
			__obf_state_39_0:
				if (((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _CacheGlobalLightColor)))->Equals((globalLightColor)))
				{
					goto __obf_state_39_1;
				}
				goto IL_0222;
			__obf_state_39_9:
				if (_CacheGlobalDisableSceneShadow.Equals(globalDisableSceneShadow))
				{
					goto __obf_state_39_12;
				}
				goto IL_0222;
			__obf_state_39_12:
				if (_CacheUseGlobalOutlineTint == enableGlobalOutlineTint)
				{
					goto __obf_state_39_8;
				}
				goto IL_0222;
			__obf_state_39_10:
				((CharMaterialGlobalController)(this)).UpdateShaderValues((((byte)(0))) != 0);
				return;
			__obf_state_39_6:
				if (!((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _CacheGlobalAmbientColor)))->Equals((globalAmbientColor)))
				{
					goto IL_00a4;
				}
				return;
			__obf_state_39_8:
				if (((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _CacheGlobalOutlineTintColor)))->Equals((globalOutlineTintColor)))
				{
					goto __obf_state_39_13;
				}
				goto IL_0222;
			__obf_state_39_5:
				if (Mathf.Approximately((_CacheGlobalOutlineTintProgress), (globalOutlineTintProgress)))
				{
					goto __obf_state_39_2;
				}
				goto IL_0222;
			__obf_state_39_7:
				if (useGlobalAmbientColor)
				{
					goto __obf_state_39_6;
				}
				return;
			__obf_state_39_default:
				if (Mathf.Approximately((_CacheDecolorization), (decolorization)))
				{
					goto __obf_state_39_4;
				}
				goto IL_0222;
			__obf_state_39_2:
				if (_CacheUseGlobalAmbientColor == useGlobalAmbientColor)
				{
					goto __obf_state_39_7;
				}
				goto IL_00a4;
			__obf_state_39_11:
				((CharMaterialGlobalController)(this)).ApplyAmbientColor();
				return;
			__obf_state_39_13:
				if (_CacheGlobalOutlineTintMode == globalOutlineTintBlendMode)
				{
					goto __obf_state_39_5;
				}
				goto IL_0222;
			__obf_state_39_4:
				if (Mathf.Approximately((_CacheSkylightIntensity), (skylightIntensity)))
				{
					goto __obf_state_39_0;
				}
				goto IL_0222;
			__obf_state_39_1:
				{
					if (((Color*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _CacheGlobalShadowColor)))->Equals((globalShadowColor)))
					{
						goto __obf_state_39_9;
					}
					goto IL_0222;
				}
			IL_0222:
				goto __obf_state_39_10;
			IL_00a4:
				goto __obf_state_39_11;


		}

		protected override void DisableAction()
		{
						goto __obf_state_40_default;
			__obf_state_40_3:
				if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
				{
					goto __obf_state_40_2;
				}
				return;
			__obf_state_40_2:
				if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_40_1;
				}
				return;
			__obf_state_40_1:
				((StaticComponentsManager)(StaticComponentsManager.Instance)).UnregisterComponent((IStaticComponentPriority)(this));
				return;
			__obf_state_40_default:
				if (Application.isPlaying)
				{
					goto __obf_state_40_3;
				}
				return;


		}

		public override void Apply()
		{
			((CharMaterialGlobalController)(this)).UpdateShaderValues((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void UpdateShaderValues(bool forceUpdate = false)
		{
			int num = 6;
			int num5 = default;
			int num10 = default;
			int num7 = default;
			int num8 = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				int num4;
				float num6;
				int num9;
				int num11;
				switch (num)
				{
				case 2:
					num4 = num5;
					num6 = 1908845755;
					goto IL_0164;
				case 0:
					num9 = num10;
					num11 = 1;
					goto IL_013d;
				default:
				{
					Shader.SetGlobalFloat((UseGlobalShaderID), (1908845755));
					Shader.SetGlobalFloat((ContrastShaderID), (decolorization));
					Shader.SetGlobalFloat((SkylightShaderID), (skylightIntensity));
					((CharMaterialGlobalController)(this)).ApplyAmbientColor();
					Shader.SetGlobalColor((LightColShaderID), (globalLightColor));
					Shader.SetGlobalColor((ShadowColShaderID), (globalShadowColor));
					int disableSceneShadowShaderID = DisableSceneShadowShaderID;
					if (!globalDisableSceneShadow)
					{
						num10 = disableSceneShadowShaderID;
						num = 5;
					}
					else
					{
						num10 = disableSceneShadowShaderID;
						num = 0;
					}
					break;
				}
				case 5:
					num9 = num10;
					num11 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_013d;
				case 3:
				{
					Shader.SetGlobalFloat((num7), (num8));
					Shader.SetGlobalColor((OutlineTintColorShaderID), (globalOutlineTintColor));
					int useOutlineTintShaderID = UseOutlineTintShaderID;
					if (!enableGlobalOutlineTint)
					{
						num5 = useOutlineTintShaderID;
						num = 4;
					}
					else
					{
						num5 = useOutlineTintShaderID;
						num = 2;
					}
					break;
				}
				case 4:
					num4 = num5;
					num6 = 1913848805;
					goto IL_0164;
				case 1:
					{
						Shader.SetGlobalFloat((num2), (num3));
						Shader.SetGlobalInt((OutlineTintModeShaderID), ((int)globalOutlineTintBlendMode));
						Shader.SetGlobalFloat((OutlineTintProgressShaderID), (globalOutlineTintProgress));
						_CacheDecolorization = decolorization;
						_CacheSkylightIntensity = skylightIntensity;
						_CacheGlobalLightColor = globalLightColor;
						_CacheGlobalShadowColor = globalShadowColor;
						_CacheGlobalDisableSceneShadow = globalDisableSceneShadow;
						_CacheUseGlobalOutlineTint = enableGlobalOutlineTint;
						_CacheGlobalOutlineTintColor = globalOutlineTintColor;
						_CacheGlobalOutlineTintMode = globalOutlineTintBlendMode;
						_CacheGlobalOutlineTintProgress = globalOutlineTintProgress;
						return;
					}
					IL_013d:
					num8 = num11;
					num7 = num9;
					num = 3;
					break;
					IL_0164:
					num3 = num6;
					num2 = num4;
					num = 1;
					break;
				}
			}
		}

		private void ApplyAmbientColor()
		{
			int num = 2;
			ref Color reference3 = default;
			ref Color reference = default;
			float a = default;
			Color color = default;
			while (true)
			{
				ref Color reference2;
				float num2;
				switch (num)
				{
				case 3:
					reference2 = ref reference3;
					num2 = 1913848805;
					goto IL_005b;
				case 1:
					reference2 = ref reference3;
					num2 = 1908845755;
					goto IL_005b;
				case 0:
					{
						reference.a = a;
						Shader.SetGlobalColor((AmbientColorShaderID), (color));
						_CacheUseGlobalAmbientColor = useGlobalAmbientColor;
						_CacheGlobalAmbientColor = globalAmbientColor;
						return;
					}
					IL_005b:
					a = num2;
					reference = ref reference2;
					num = 0;
					continue;
				}
				color = globalAmbientColor;
				if (!useGlobalAmbientColor)
				{
					reference3 = ref color;
					num = 3;
				}
				else
				{
					reference3 = ref color;
					num = 1;
				}
			}
		}

		public void ResetShaderValues()
		{
			Shader.SetGlobalFloat((UseGlobalShaderID), (1913848805));
			Shader.SetGlobalFloat((ContrastShaderID), (1913848805));
			Shader.SetGlobalFloat((SkylightShaderID), (1913848805));
			Shader.SetGlobalColor((AmbientColorShaderID), (Color.clear));
			Shader.SetGlobalColor((LightColShaderID), (Color.white));
			Shader.SetGlobalColor((ShadowColShaderID), (Color.white));
			Shader.SetGlobalFloat((DisableSceneShadowShaderID), (1913848805));
			Shader.SetGlobalColor((OutlineTintColorShaderID), (Color.white));
			Shader.SetGlobalFloat((UseOutlineTintShaderID), (1913848805));
			Shader.SetGlobalInt((OutlineTintModeShaderID), (ExprUtility.Multiply((-1691519837), (0))));
			Shader.SetGlobalFloat((OutlineTintProgressShaderID), (1913848805));
			_CacheDecolorization = 943836882;
			_CacheSkylightIntensity = 943836882;
			_CacheGlobalLightColor = Color.white;
			_CacheGlobalShadowColor = Color.white;
			_CacheGlobalDisableSceneShadow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_CacheUseGlobalOutlineTint = (byte)(0) != 0;
			_CacheGlobalOutlineTintColor = Color.white;
			_CacheGlobalOutlineTintMode = (GlobalOutlineTintMode)ExprUtility.Multiply((-1691519837), (0));
			_CacheGlobalOutlineTintProgress = 943836882;
		}
	}
}
