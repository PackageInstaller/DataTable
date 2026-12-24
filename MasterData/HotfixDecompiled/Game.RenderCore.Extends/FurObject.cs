[ExecuteAlways]
public class FurObject : MonoBehaviour
{
	public enum FurShape
	{
		AnimalFur,
		Felt
	}

	private const string CharacterBaseShaderName = "VGame/Character/Base";

	private const string CharacterFurShaderName = "VGame/Character/Fur";

	private const int CharacterFeltQueue = 2010;

	private static readonly int _MainTexID = Shader.PropertyToID((string)("_MainTex"));

	private static readonly int _AlbedoSmoothnessID = Shader.PropertyToID((string)("_AlbedoSmoothness"));

	private static readonly int _SrcBlendID = Shader.PropertyToID((string)("_SrcBlend"));

	private static readonly int _DstBlendID = Shader.PropertyToID((string)("_DstBlend"));

	[Header("材质")]
	[SerializeField]
	public bool byMaterial;

	[SerializeField]
	public Shader furLayerShader;

	[SerializeField]
	public Material FallbackMaterial;

	[SerializeField]
	public Material PresetMaterial;

	[HideInInspector]
	[SerializeField]
	private Material[] uberMaterials;

	[HideInInspector]
	private Shader defaultShader;

	[Header("Fur")]
	[CNName("使用毛发方向图", "")]
	[SerializeField]
	private bool flowMapEditorMode;

	[CNName("毛发的形状：毛毡和动物毛", "")]
	public FurShape furShape = (FurShape)ExprUtility.Xor((-2097817526), (-2097817525));

	[CNName("Fallback预览", "")]
	[SerializeField]
	private bool previewFallback;

	[CNName("LOD预览", "")]
	[SerializeField]
	private bool previewLOD;

	[CNName("LOD预览等级", "")]
	[SerializeField]
	private FurObjectDataManager.Level previewLODLevel = (FurObjectDataManager.Level)3;

	internal Material[] lowMaterialsCollection;

	internal Material[] midMaterialsCollection;

	internal Material[] highMaterialsCollection;

	internal Dictionary<FurObjectDataManager.Level, Material[]> materialsCollection = new Dictionary<FurObjectDataManager.Level, Material[]>();

	[CNName("Albedo(rgba)", "")]
	public Texture2D _BaseMap;

	[CNName("毛发UV飘逸FlowMap", "")]
	public Texture2D _FlowMap;

	[CNRange("FlowMap的权重U方向", 0f, 2f, "")]
	public float _FlowMapScaleX = 1908845755;

	[CNRange("FlowMap的权重V方向", 0f, 2f, "")]
	public float _FlowMapScaleY = 1908845755;

	[Header("FurSetting")]
	[CNName("Uv的偏移程度:XY=UV偏移;ZW=UV扰动", "")]
	public Vector4 _UvOffset = new Vector4(1908845755, 1908845755, 1657413863, 1657413863);

	[CNRange("毛发的长度", 0f, 2f, "")]
	public float _FurLength = 1946853697;

	[CNRange("毛发噪声的密度", 1f, 1000f, "")]
	public float _FurAlphaScale = -1059642007;

	[CNRange("毛发噪声的偏移", 0f, 1f, "")]
	public float _NoiseOffset = -1738766548;

	[CNRange("毛发噪声的缩放", 0f, 2f, "")]
	public float _NoiseScale = 127611074;

	[Header("Lighting")]
	[CNName("漫反射的颜色", "")]
	public Color _DiffColor = Color.white;

	[CNName("暗部的颜色", "")]
	public Color _DarkColor = Color.white;

	[CNRange("光照渐变强度", 0f, 1f, "")]
	public float _GradientIntensity = 1671585825;

	[CNRange("遮蔽渐变的强度", 0f, 1f, "")]
	public float _OcclusionGradientIntensity = 1671585825;

	[CNRange("主光饱和度限制", 0f, 1f, "")]
	public float _LightSaturationLimited = 1908845755;

	[CNName("毛发环境光遮蔽的颜色，a通道为强度", "")]
	public Color _OcclusionColor = new Color(1671585825, 1671585825, 1671585825, 1913848805);

	[CNName("平行光毛发穿透", "")]
	public float _LightFilter = 622423191;

	[HideInInspector]
	public BlendMode _SrcBlend = (BlendMode)ExprUtility.Xor((-2097817526), (-2097817525));

	[HideInInspector]
	public BlendMode _DstBlend;

	[HideInInspector]
	public int RenderQueue = 3000;

	private FurObjectDataManager.Level curLevel = (FurObjectDataManager.Level)-1;

	private Renderer _renderer;

	private Camera _curCamera;

	internal bool IsCharacter
	{
		get
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (byMaterial ? 0 : 6);
					break;
				case 3:
					return FurObject.IsCharacterSource((Material)(PresetMaterial), (Shader)(furLayerShader));
				case 8:
					num = ((!(((UnityEngine.Object)(((Material)(PresetMaterial)).shader)).name == "VGame/Character/Fur")) ? 3 : 2);
					break;
				case 0:
					num = ((!(UnityEngine.Object)(PresetMaterial) != (UnityEngine.Object)(null)) ? 5 : 8);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return ((UnityEngine.Object)(furLayerShader)).name == "VGame/Character/Fur";
				case 6:
					num = ((UnityEngine.Object)(furLayerShader) != (UnityEngine.Object)(null) ? 7 : 4);
					break;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				}
			}
		}
	}

	internal static bool IsCharacterSource(Material source, Shader shader)
	{
				goto __obf_state_28_default;
		__obf_state_28_default:
			if ((UnityEngine.Object)(source) != (UnityEngine.Object)(null))
			{
				goto __obf_state_28_3;
			}
			goto IL_004a;
		__obf_state_28_0:
			if ((UnityEngine.Object)(shader) != (UnityEngine.Object)(null))
			{
				goto __obf_state_28_2;
			}
			goto IL_004a;
		__obf_state_28_3:
			if (((UnityEngine.Object)(((Material)(source)).shader)).name == "VGame/Character/Base")
			{
				goto __obf_state_28_0;
			}
			goto IL_004a;
		__obf_state_28_2:
			return ((UnityEngine.Object)(shader)).name == "VGame/Character/Fur";
		__obf_state_28_1:
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
		IL_004a:
			goto __obf_state_28_1;


	}

	internal void ApplyCharacterProperties(Material material, int layer)
	{
				goto __obf_state_29_default;
		__obf_state_29_0:
			((Material)(material)).SetTexture((_MainTexID), (Texture)(_BaseMap));
			goto IL_001a;
		__obf_state_29_default:
			((Material)(material)).renderQueue = (2010 + layer);
			((Material)(material)).SetShaderPassEnabled((string)("Character"), (((byte)(1))) != 0);
			((Material)(material)).SetInt((_SrcBlendID), (1));
			((Material)(material)).SetInt((_DstBlendID), (ExprUtility.Multiply((-1691519837), (0))));
			if ((UnityEngine.Object)(_BaseMap))
			{
				goto __obf_state_29_0;
			}
			goto IL_001a;
		__obf_state_29_2:
			{
				((Material)(material)).SetFloat((_AlbedoSmoothnessID), (_GradientIntensity * 1671585825));
				return;
			}
		IL_001a:
			goto __obf_state_29_2;


	}

	private unsafe void Awake()
	{
		defaultShader = Shader.Find((string)("VGame/Scene/Fur"));
		FurObjectDataManager.InitShaders((Shader)(furLayerShader));
		FurObjectDataManager.InitLODData((FurObject)(this), ((byMaterial ? ((byte)1) : ((byte)0))) != 0, (Material)(PresetMaterial), (Shader)(furLayerShader));
		_renderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
		((FurObject)(this)).ChangeLOD((((byte)(0))) != 0, (((byte)(0))) != 0);
		FurObjectDataManager.UpdateMaterials((FurObject)(this), ref uberMaterials);
	}

	private void OnDestroy()
	{
		int num2 = default;
		Material[] array = default;
		Material material = default;
				goto __obf_state_30_default;
		__obf_state_30_6:
			if (num2 >= array.Length)
			{
				goto IL_00cb;
			}
			goto __obf_state_30_1;
		__obf_state_30_0:
			num2 += ExprUtility.Xor((-2097817526), (-2097817525));
			goto IL_0052;
		__obf_state_30_1:
			material = array[num2];
			if ((UnityEngine.Object)(material))
			{
				goto __obf_state_30_3;
			}
			goto IL_00b5;
		__obf_state_30_default:
			if (Application.isPlaying)
			{
				goto __obf_state_30_5;
			}
			return;
		__obf_state_30_3:
			RenderUtility.SafeDestroy((UnityEngine.Object)(material));
			goto IL_00b5;
		__obf_state_30_5:
			if (uberMaterials != null)
			{
				goto __obf_state_30_7;
			}
			goto IL_00cb;
		__obf_state_30_7:
			array = uberMaterials;
			num2 = 0;
			goto IL_0052;
		__obf_state_30_4:
			{
				lowMaterialsCollection = null;
				midMaterialsCollection = null;
				highMaterialsCollection = null;
				return;
			}
		IL_0052:
			goto __obf_state_30_6;
		IL_00cb:
			goto __obf_state_30_4;
		IL_00b5:
			goto __obf_state_30_0;


	}

	private void ChoseFurShapeAlphaMode()
	{
		int num = 5;
		FurShape furShape = default;
		int num3 = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			case 2:
				num2 = (int)this.furShape;
				goto IL_00cd;
			case 3:
				if (furShape == (FurShape)(1))
				{
					num = 1;
					break;
				}
				return;
			default:
				num = (((FurObject)(this)).IsCharacter ? 4 : 2);
				break;
			case 6:
				furShape = (FurShape)num3;
				num = ((furShape == FurShape.AnimalFur) ? 0 : 3);
				break;
			case 0:
				_SrcBlend = (BlendMode)5;
				_DstBlend = (BlendMode)ExprUtility.Add((-201418147), (201418157));
				RenderQueue = 3010;
				return;
			case 4:
				num2 = 1;
				goto IL_00cd;
			case 1:
				{
					_SrcBlend = (BlendMode)(1);
					_DstBlend = (BlendMode)(0);
					RenderQueue = 2010;
					return;
				}
				IL_00cd:
				num3 = num2;
				num = 6;
				break;
			}
		}
	}

	private void Update()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				((FurObject)(this)).ChangeLOD((((byte)(1))) != 0, (((byte)(0))) != 0);
				return;
			}
			if (Application.isPlaying)
			{
				num = 1;
				continue;
			}
			return;
		}
	}

	public unsafe void Refresh()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				((Renderer)(_renderer)).sharedMaterials = (uberMaterials);
				return;
			}
			FurObjectDataManager.InitShaders((Shader)(furLayerShader));
			materialsCollection.Clear();
			lowMaterialsCollection = null;
			midMaterialsCollection = null;
			highMaterialsCollection = null;
			FurObjectDataManager.GetSubMaterial((FurObject)(this), ref uberMaterials, ((byMaterial ? ((byte)1) : ((byte)0))) != 0, (Material)(PresetMaterial), (Shader)(furLayerShader));
			FurObjectDataManager.UpdateMaterials((FurObject)(this), ref uberMaterials);
			_renderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
			if ((UnityEngine.Object)(_renderer))
			{
				num = 1;
				continue;
			}
			return;
		}
	}

	private unsafe void ChangeLOD(bool update = false, bool editor = false)
	{
		int num = 2;
		FurObjectDataManager.Level level = default;
		int num2 = default;
		while (true)
		{
			int num3;
			switch (num)
			{
			case 5:
				num3 = 0;
				goto IL_0109;
			default:
				level = ((FurObject)(this)).GetCurLevel();
				num = ((UnityEngine.Object)(_renderer) ? 3 : 5);
				break;
			case 4:
			{
				curLevel = level;
				Material[] array = FurObjectDataManager.GetLevel((FurObjectDataManager.Level)((int)level), ref uberMaterials, (FurObject)(this), (Dictionary<FurObjectDataManager.Level, Material[]>)(materialsCollection));
				((Renderer)(_renderer)).sharedMaterials = (array);
				if ((((FurObject)(this)).IsCharacter & update) && !editor)
				{
					num = 0;
					break;
				}
				return;
			}
			case 3:
				num3 = ((((curLevel == level) ? 1 : 0) == 0) ? 1 : 0);
				goto IL_0109;
			case 0:
				FurObjectDataManager.UpdateMaterials((FurObject)(this), ref uberMaterials);
				return;
			case 1:
				{
					if (((uint)num2 | (editor ? 1u : 0u)) != 0)
					{
						num = 4;
						break;
					}
					return;
				}
				IL_0109:
				num2 = num3;
				num = 1;
				break;
			}
		}
	}

	private unsafe FurObjectDataManager.Level GetCurLevel()
	{
		FurObjectDataManager.Level result = default;
		int num5 = default;
		int num2 = default;
		float num4 = default;
		while (true)
		{
			switch (num)
			{
			case 9:
				if (!((GameObject)(((UnityEngine.Component)(_curCamera)).gameObject)).activeSelf)
				{
					goto IL_003c;
				}
				goto IL_0170;
			default:
				result = (FurObjectDataManager.Level)(0);
				if (!Application.isPlaying)
				{
					return (FurObjectDataManager.Level)3;
				}
				if (!FurObjectDataManager.disableLod)
				{
					num = 2;
					continue;
				}
				num5 = ((FurObjectDataManager.fixedLevel != FurObjectDataManager.Level.None) ? ((int)FurObjectDataManager.fixedLevel) : 3);
				num = 3;
				continue;
			case 10:
				UnityEngine.Debug.LogWarning(("Can not find camera for fur lod."));
				return (FurObjectDataManager.Level)3;
			case 2:
				if (!(UnityEngine.Object)(_curCamera) == (UnityEngine.Object)(null))
				{
					num = 9;
					continue;
				}
				goto IL_003c;
			case 4:
				if (num2 < FurObjectDataManager.lodDistances.Length)
				{
					num = 8;
					continue;
				}
				break;
			case 7:
			{
				Vector3 vector = (((Transform)(((UnityEngine.Component)(this)).transform)).position) - (((Transform)(((UnityEngine.Component)(_curCamera)).transform)).position);
				num4 = ((Vector3*)((nint)(&vector)))->sqrMagnitude;
				num2 = 0;
				goto IL_0164;
			}
			case 3:
				result = (FurObjectDataManager.Level)num5;
				break;
			case 0:
				result = (FurObjectDataManager.Level)(3 - num2);
				break;
			case 8:
			{
				float num3 = FurObjectDataManager.lodDistances[num2];
				num = ((!(num4 <= num3 * num3)) ? 1 : 0);
				continue;
			}
			case 5:
				_curCamera = Camera.main;
				if ((UnityEngine.Object)(_curCamera) == (UnityEngine.Object)(null))
				{
					num = 10;
					continue;
				}
				goto IL_0170;
			case 1:
				{
					num2 += 1;
					goto IL_0164;
				}
				IL_003c:
				num = 5;
				continue;
				IL_0164:
				num = 4;
				continue;
				IL_0170:
				num = 7;
				continue;
			}
			break;
		}
		return result;
	}

	private unsafe static float CalculatePerspectiveDistance(Vector3 objectPos, Vector3 cameraPos, float fieldOfView, float bias)
	{
		Vector3 vector = (objectPos) - (cameraPos);
		float num = ((Vector3*)((nint)(&vector)))->sqrMagnitude;
		float num2 = FurObject.CalculateFOVHalfAngle((fieldOfView));
		float num3 = ExprUtility.Multiply((-1492999995), (num2)) / bias;
		return ExprUtility.Multiply((num), (ExprUtility.Multiply((num3), (num3))));
	}

	private static float CalculateFOVHalfAngle(float fieldOfView)
	{
		return Mathf.Tan((ExprUtility.Multiply((-290689601 * fieldOfView), (1671585825))));
	}

	public unsafe void SetAlpha(float alpha)
	{
		FurObjectDataManager.SetAplha(ref uberMaterials, (alpha));
	}
}
