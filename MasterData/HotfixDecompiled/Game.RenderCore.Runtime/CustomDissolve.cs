[ExecuteAlways]
public class CustomDissolve : MonoBehaviour
{
	[Serializable]
	public enum BlendMode
	{
		Opaque,
		Cutout,
		Translucent
	}

	[Serializable]
	public struct MaterialDatas
	{
		public float blend;

		public float cutout;

		public float srcblend;

		public float destblend;
	}

	[Serializable]
	public enum UV_Mode
	{
		ObjectPosition,
		WorldPosition
	}

	[Serializable]
	public enum ChannelMask
	{
		R,
		G,
		B,
		A
	}

	public enum DebugMode
	{
		SecondPattern,
		UV,
		DissolveMask,
		Noise,
		None
	}

	public delegate void OnEditorTriggerEnter(Collider other);

	public delegate void OnEditorTriggerExit(Collider other);

	public delegate void OnEditorTriggerStay(Collider other);

	[Serializable]
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9 = new <>c();

		public static Predicate<Material> <>9__98_0;

		public static Predicate<GameObject> <>9__98_1;

		public static Predicate<Renderer> <>9__98_2;

		public static Predicate<Collider> <>9__98_3;

		public static Predicate<Collider> <>9__98_4;

		public static Predicate<Collider> <>9__98_5;

		internal bool <Cleanup>b__98_0(Material mat)
		{
			return (UnityEngine.Object)(mat) == (UnityEngine.Object)(null);
		}

		internal bool <Cleanup>b__98_1(GameObject obj)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return obj.Equals(null);
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null)) ? 1 : 2);
			}
		}

		internal bool <Cleanup>b__98_2(Renderer ren)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ren.Equals(null);
				case 2:
					return (byte)(1) != 0;
				}
				num = ((UnityEngine.Object)(ren) == (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		internal bool <Cleanup>b__98_3(Collider colider)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return colider.Equals(null);
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((!(UnityEngine.Object)(colider) == (UnityEngine.Object)(null)) ? 2 : 1);
			}
		}

		internal bool <Cleanup>b__98_4(Collider colider)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return colider.Equals(null);
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((UnityEngine.Object)(colider) == (UnityEngine.Object)(null) ? 2 : 0);
			}
		}

		internal bool <Cleanup>b__98_5(Collider colider)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return colider.Equals(null);
				case 2:
					return (byte)(1) != 0;
				}
				num = ((UnityEngine.Object)(colider) == (UnityEngine.Object)(null) ? 2 : 1);
			}
		}
	}

	[SerializeField]
	public bool bNeedUpdateBlendMode = (byte)(1) != 0;

	[SerializeField]
	public bool _bFollowCamera;

	[SerializeField]
	public Camera _cam;

	private bool _lastFollowCameraState;

	[SerializeField]
	public List<GameObject> gameobjects = new List<GameObject>();

	[SerializeField]
	public List<Material> materials = new List<Material>();

	[Range(0f, 1f)]
	[SerializeField]
	public float bDissolve;

	private bool isForceFreshMaterial;

	private MaterialPropertyBlock materialPropertyBlock;

	private List<Renderer> m_renderers = new List<Renderer>();

	[SerializeField]
	private Texture2D _T_CustomDissolve;

	[SerializeField]
	private Vector4 _Show_ST = new Vector4(1908845755, 1908845755, 1913848805, 1913848805);

	[SerializeField]
	private Vector4 _T_CustomDissolve_ST = new Vector4(1908845755, 1908845755, 1913848805, 1913848805);

	[Range(0.5f, 15f)]
	[SerializeField]
	private float _UVScale = -2146324607;

	[SerializeField]
	public GameObject Controller;

	[SerializeField]
	private Vector3 _CustomDissolveVolumePosWS = Vector3.zero;

	[SerializeField]
	private bool _bNeed_Invert;

	private float _CustomDissolve_Invert;

	[Range(0f, 1f)]
	[SerializeField]
	private float _ScanRimlightThreshold = -1530698754;

	[Range(0f, 1f)]
	[SerializeField]
	private float _ScanContentThreshold = -1530698754;

	[Range(0f, 1f)]
	[SerializeField]
	private float _ScanEdgeThreshold = -1889653745;

	[Range(0f, 1f)]
	[SerializeField]
	private float _ScanThreshold = 1852678144;

	private Vector3 _DISSOLVE_THRESHOLD;

	[SerializeField]
	public ChannelMask _ScanChannel1;

	[SerializeField]
	public ChannelMask _ScanChannel2 = (ChannelMask)(1);

	[Range(0f, 1f)]
	[SerializeField]
	private float _Speed;

	[SerializeField]
	private Matrix4x4 _MatrixTRS;

	[SerializeField]
	private Vector3 _CustomDissolveVolumeRotation;

	[SerializeField]
	private Vector3 _CustomDissolve_Size;

	private int m_posWS_ID;

	private int m_Invert_ID;

	private int m_MatrixTRS_ID;

	private int m_Size_ID;

	private int m_Tex_ID;

	private int m_TexST_ID;

	private int m_State_ID;

	private int m_Channel1_ID;

	private int m_Channel2_ID;

	private int m_Threshold_ID;

	private int m_Debug_ID;

	private int m_Speed_ID;

	private int m_UVMode_ID;

	private int m_Cutout_ID;

	private int m_Blend_ID;

	private Vector4 _PositionMode = new Vector4(1913848805, 1908845755, 1913848805, 1908845755);

	public Collider SelfCollider;

	public List<Collider> OtherColliders = new List<Collider>();

	[SerializeField]
	public BlendMode m_blend = (BlendMode)ExprUtility.Xor((-2097817526), (-2097817525));

	[Range(0f, 1f)]
	[SerializeField]
	public float m_CutoutOff = 1671585825;

	private Dictionary<Material, MaterialDatas> m_materialDatas = new Dictionary<Material, MaterialDatas>();

	[SerializeField]
	public UV_Mode UV = (UV_Mode)(1);

	[SerializeField]
	public bool bTriplanar = (byte)(1) != 0;

	public static List<CustomDissolve> collection;

	public DebugMode debugmode = (DebugMode)ExprUtility.Add((2018297415), (-2018297411));

	public OnEditorTriggerEnter EnterCallBack;

	public OnEditorTriggerExit ExitCallBack;

	public OnEditorTriggerStay StayCallBack;

	private List<Collider> LastColliders = new List<Collider>();

	private List<Collider> TempColiders = new List<Collider>();

	public static Vector4 GetVectorFromChannelMask(ChannelMask mask)
	{
		return (mask switch
		{
			ChannelMask.G => 4, 
			ChannelMask.A => 0, 
			ChannelMask.B => 2, 
			ChannelMask.R => 3, 
			_ => 1, 
		}) switch
		{
			0 => new Vector4(1913848805, 1913848805, 1913848805, 1908845755), 
			2 => new Vector4(1913848805, 1913848805, 1908845755, 1913848805), 
			4 => new Vector4(1913848805, 1908845755, 1913848805, 1913848805), 
			1 => new Vector4(1908845755, 1913848805, 1913848805, 1913848805), 
			_ => new Vector4(1908845755, 1913848805, 1913848805, 1913848805), 
		};
	}

	protected virtual void OnDestroy()
	{
		((CustomDissolve)(this)).RestoreMaterials();
	}

	protected virtual void OnDisable()
	{
		((CustomDissolve)(this)).RestoreMaterials();
	}

	protected virtual void Awake()
	{
		((CustomDissolve)(this)).GetCubeData();
		((CustomDissolve)(this)).CollectMaterials();
		((CustomDissolve)(this)).SetupShaderPropertyIDs();
		((CustomDissolve)(this)).Update();
	}

	private void Start()
	{
		((CustomDissolve)(this)).GetCubeData();
		((CustomDissolve)(this)).CollectMaterials();
		((CustomDissolve)(this)).SetupShaderPropertyIDs();
		((CustomDissolve)(this)).Update();
	}

	protected virtual void Update()
	{
		((CustomDissolve)(this)).FollowCamera();
		((CustomDissolve)(this)).SetupShaderPropertyIDs();
		((CustomDissolve)(this)).UpdateMaterials();
	}

	private void OnTriggerEnter(Collider other)
	{
		Renderer renderer = ((GameObject)(((UnityEngine.Component)(other)).gameObject)).GetComponent<Renderer>();
		((CustomDissolve)(this)).UpdateState((Renderer)(renderer), (((byte)(1))) != 0);
	}

	private void OnTriggerExit(Collider other)
	{
		Renderer renderer = ((GameObject)(((UnityEngine.Component)(other)).gameObject)).GetComponent<Renderer>();
		((CustomDissolve)(this)).UpdateState((Renderer)(renderer), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
	}

	private void FollowCamera()
	{
		int num = 2;
		Vector3 vector = default;
		while (true)
		{
			switch (num)
			{
			case 0:
			{
				Vector3 vector2 = (((Transform)(((UnityEngine.Component)(_cam)).transform)).position) - (vector);
				((Transform)(((UnityEngine.Component)(this)).transform)).rotation = (Quaternion.LookRotation((vector2), (((Transform)(((UnityEngine.Component)(_cam)).transform)).up)));
				return;
			}
			case 1:
				vector = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
				num = ((!(UnityEngine.Object)(_cam) != (UnityEngine.Object)(null)) ? 3 : 0);
				continue;
			case 3:
				UnityEngine.Debug.LogError(("相机未设置"));
				_bFollowCamera = (byte)(0) != 0;
				return;
			}
			_lastFollowCameraState = _bFollowCamera;
			if (!_bFollowCamera)
			{
				return;
			}
			num = 1;
		}
	}

	public void SetupShaderPropertyIDs()
	{
		int num = 6;
		float w = default;
		UV_Mode uV = default;
		int num3 = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			case 4:
				_PositionMode = new Vector4(1913848805, 1908845755, 1913848805, w);
				return;
			case 5:
				if (uV != (UV_Mode)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return;
				}
				num = 3;
				continue;
			case 0:
				w = num3;
				uV = UV;
				num = ((uV != UV_Mode.ObjectPosition) ? 5 : 4);
				continue;
			case 2:
				num2 = 1;
				goto IL_027e;
			case 1:
				num2 = 0;
				goto IL_027e;
			case 3:
				{
					_PositionMode = new Vector4(1913848805, 1913848805, 1908845755, w);
					return;
				}
				IL_027e:
				num3 = num2;
				num = 0;
				continue;
			}
			m_posWS_ID = Shader.PropertyToID((string)("_CustomDissolveVolumePosWS"));
			m_Invert_ID = Shader.PropertyToID((string)("_CustomDissolve_Invert"));
			m_MatrixTRS_ID = Shader.PropertyToID((string)("_MatrixTRS"));
			m_Size_ID = Shader.PropertyToID((string)("_CustomDissolve_Size"));
			m_Tex_ID = Shader.PropertyToID((string)("_T_CustomDissolve"));
			m_TexST_ID = Shader.PropertyToID((string)("_T_CustomDissolve_ST"));
			m_State_ID = Shader.PropertyToID((string)("_ScanState"));
			m_Threshold_ID = Shader.PropertyToID((string)("_DISSOLVE_THRESHOLD"));
			m_Channel1_ID = Shader.PropertyToID((string)("_ScanChannel1"));
			m_Channel2_ID = Shader.PropertyToID((string)("_ScanChannel2"));
			m_Debug_ID = Shader.PropertyToID((string)("_Debug"));
			m_UVMode_ID = Shader.PropertyToID((string)("_PositionMode"));
			m_Speed_ID = Shader.PropertyToID((string)("_DISSOLVE_SPEED"));
			m_Cutout_ID = Shader.PropertyToID((string)("_AlphaClip"));
			m_Blend_ID = Shader.PropertyToID((string)("_Blend"));
			_T_CustomDissolve_ST = new Vector4(ExprUtility.Divide((_Show_ST.x), (_UVScale)), _Show_ST.y / _UVScale, _Show_ST.z, _Show_ST.w);
			_DISSOLVE_THRESHOLD = new Vector3(_ScanContentThreshold, _ScanEdgeThreshold, _ScanThreshold);
			num = (bTriplanar ? 2 : 1);
		}
	}

	public void UpdateBlendModes()
	{
		int num = 0;
		Material current = default;
		float num2 = default;
		Material material3 = default;
		object obj2 = default;
		int num3 = default;
		Material material2 = default;
		object obj = default;
		while (true)
		{
			switch (num)
			{
			case 2:
				if (bNeedUpdateBlendMode)
				{
					num = 1;
					break;
				}
				switch (0)
				{
				}
				((CustomDissolve)(this)).RestoreMaterials();
				return;
			default:
				if (materials.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				num = 2;
				break;
			case 1:
			{
				List<Material>.Enumerator enumerator = materials.GetEnumerator();
				try
				{
					while (true)
					{
						num = 13;
						while (true)
						{
							Material material4;
							object obj3;
							int num4;
							switch (num)
							{
							case 1:
								if (m_blend == (BlendMode)(1))
								{
									return;
								}
								goto IL_02f8;
							case 8:
								((Material)(current)).DisableKeyword((string)("_ALPHATEST_ON"));
								num2 = 1908845755;
								if (((Material)(current)).HasProperty((string)("_SrcBlend")))
								{
									num = 0;
									continue;
								}
								goto IL_02c8;
							case 11:
								if (((Material)(current)).HasProperty((string)("_AlphaClip")))
								{
									num = 4;
									continue;
								}
								goto IL_0180;
							case 17:
								((Material)(material3)).SetFloat((string)(obj2), (num3));
								goto IL_0180;
							case 9:
								num = ((m_blend != (BlendMode)(1)) ? 8 : 14);
								continue;
							case 16:
								((Material)(current)).SetFloat((string)("_SrcBlend"), (1908845755));
								goto IL_0175;
							case 13:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 0:
								((Material)(current)).SetFloat((string)("_SrcBlend"), (-2146324607));
								goto IL_02c8;
							case 15:
								if (((Material)(current)).HasProperty((string)("_Cutoff")))
								{
									num = 7;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								num2 = 1913848805;
								if (((Material)(current)).IsKeywordEnabled((string)("_ALPHATEST_ON")))
								{
									num = 1;
									continue;
								}
								goto IL_02f8;
							case 2:
								if (((Material)(current)).HasProperty((string)("_Blend")))
								{
									num = 19;
									continue;
								}
								goto IL_02d3;
							case 7:
								((Material)(current)).SetFloat((string)("_Cutoff"), (m_CutoutOff));
								break;
							case 12:
								((Material)(current)).SetFloat((string)("_DstBlend"), (1913848805));
								goto IL_0376;
							case 5:
								material4 = material2;
								obj3 = obj;
								num4 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0406;
							case 10:
								material4 = material2;
								obj3 = obj;
								num4 = 1;
								goto IL_0406;
							case 20:
								if (((Material)(current)).HasProperty((string)("_DstBlend")))
								{
									num = 12;
									continue;
								}
								goto IL_0376;
							case 14:
								((Material)(current)).EnableKeyword((string)("_ALPHATEST_ON"));
								num2 = -1492999995;
								if (((Material)(current)).HasProperty((string)("_SrcBlend")))
								{
									num = 16;
									continue;
								}
								goto IL_0175;
							case 6:
								((Material)(current)).SetFloat((string)("_DstBlend"), (-649406715));
								goto IL_0376;
							case 19:
								((Material)(current)).SetFloat((string)("_Blend"), (num2));
								goto IL_02d3;
							case 4:
							{
								Material material = current;
								if (m_blend != (BlendMode)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									obj = "_AlphaClip";
									material2 = material;
									num = 5;
								}
								else
								{
									obj = "_AlphaClip";
									material2 = material;
									num = 10;
								}
								continue;
							}
							case 18:
								{
									if (((Material)(current)).HasProperty((string)("_DstBlend")))
									{
										num = 6;
										continue;
									}
									goto IL_0376;
								}
								IL_0175:
								num = 20;
								continue;
								IL_02f8:
								num = 9;
								continue;
								IL_02c8:
								num = 18;
								continue;
								IL_0406:
								num3 = num4;
								obj2 = obj3;
								material3 = material4;
								num = 17;
								continue;
								IL_0376:
								num = 2;
								continue;
								IL_02d3:
								num = 11;
								continue;
								IL_0180:
								num = 15;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}

	public unsafe void GetCubeData()
	{
		int num = 5;
		CustomDissolve customDissolve = default;
		CustomDissolve customDissolve3 = default;
		float customDissolve_Invert = default;
		while (true)
		{
			CustomDissolve customDissolve2;
			float num2;
			switch (num)
			{
			case 2:
				customDissolve2 = customDissolve;
				num2 = 1913848805;
				goto IL_00f1;
			case 4:
				customDissolve3._CustomDissolve_Invert = customDissolve_Invert;
				if ((UnityEngine.Object)(Controller) == (UnityEngine.Object)(null))
				{
					num = 0;
					break;
				}
				goto IL_004f;
			case 1:
				customDissolve2 = customDissolve;
				num2 = 1908845755;
				goto IL_00f1;
			case 0:
				Controller = ((UnityEngine.Component)(this)).gameObject;
				SelfCollider = ((GameObject)(Controller)).GetComponent<Collider>();
				goto IL_004f;
			default:
				_CustomDissolveVolumePosWS = Vector3.zero;
				_CustomDissolveVolumeRotation = Vector3.zero;
				_CustomDissolve_Size = Vector3.one;
				if (!_bNeed_Invert)
				{
					customDissolve = this;
					num = 2;
				}
				else
				{
					customDissolve = this;
					num = 1;
				}
				break;
			case 3:
				{
					_CustomDissolveVolumePosWS = ((Transform)(((GameObject)(Controller)).transform)).position;
					Quaternion quaternion2 = ((Transform)(((GameObject)(Controller)).transform)).rotation;
					_CustomDissolveVolumeRotation = ((Quaternion*)((nint)(&quaternion2)))->eulerAngles;
					_CustomDissolve_Size = ((Transform)(((GameObject)(Controller)).transform)).lossyScale;
					Matrix4x4 matrix4x = Matrix4x4.TRS((_CustomDissolveVolumePosWS), (Quaternion.Euler((_CustomDissolveVolumeRotation))), (_CustomDissolve_Size));
					_MatrixTRS = ((Matrix4x4*)((nint)(&matrix4x)))->inverse;
					_DISSOLVE_THRESHOLD = new Vector3(_ScanContentThreshold, _ScanEdgeThreshold, _ScanThreshold);
					_T_CustomDissolve_ST = new Vector4(_Show_ST.x / _UVScale, _Show_ST.y / _UVScale, _Show_ST.z, _Show_ST.w);
					return;
				}
				IL_004f:
				num = 3;
				break;
				IL_00f1:
				customDissolve_Invert = num2;
				customDissolve3 = customDissolve2;
				num = 4;
				break;
			}
		}
	}

	public void UpdateMaterials()
	{
		((CustomDissolve)(this)).GetCubeData();
		((CustomDissolve)(this)).UpdateMaterialParameters();
	}

	private unsafe void UpdateMaterialParameters()
	{
		Matrix4x4 matrix4x = Matrix4x4.TRS((_CustomDissolveVolumePosWS), (Quaternion.Euler((_CustomDissolveVolumeRotation))), (_CustomDissolve_Size));
		_MatrixTRS = ((Matrix4x4*)((nint)(&matrix4x)))->inverse;
		Shader.SetGlobalTexture((m_Tex_ID), (Texture)(_T_CustomDissolve));
		Shader.SetGlobalVector((m_TexST_ID), (_T_CustomDissolve_ST));
		Shader.SetGlobalVector((m_posWS_ID), ((Vector4)(_CustomDissolveVolumePosWS)));
		Shader.SetGlobalFloat((m_Invert_ID), (_CustomDissolve_Invert));
		Shader.SetGlobalFloat((m_Speed_ID), (_Speed));
		Shader.SetGlobalVector((m_Size_ID), ((Vector4)(_CustomDissolve_Size)));
		Shader.SetGlobalMatrix((m_MatrixTRS_ID), (_MatrixTRS));
		Shader.SetGlobalVector((m_Threshold_ID), ((Vector4)(_DISSOLVE_THRESHOLD)));
		Shader.SetGlobalVector((m_Channel1_ID), (CustomDissolve.GetVectorFromChannelMask((CustomDissolve.ChannelMask)((int)_ScanChannel1))));
		Shader.SetGlobalVector((m_Channel2_ID), (CustomDissolve.GetVectorFromChannelMask((CustomDissolve.ChannelMask)((int)_ScanChannel2))));
		Shader.SetGlobalVector((m_UVMode_ID), (_PositionMode));
		Shader.SetGlobalFloat((Shader.PropertyToID((string)("_ScanRimlightThreshold"))), (_ScanRimlightThreshold));
	}

	private void LateUpdate()
	{
		((CustomDissolve)(this)).UpdateMaterials();
	}

	public void UpdateState(Renderer render, bool state)
	{
		int num = 3;
		Material material5 = default;
		int num7 = default;
		int num8 = default;
		Material material = default;
		Material material3 = default;
		int num4 = default;
		int num2 = default;
		Material[] array = default;
		while (true)
		{
			Material material2;
			int num3;
			int num5;
			switch (num)
			{
			default:
				if ((UnityEngine.Object)(render) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 6;
				continue;
			case 2:
				((Material)(material5)).SetFloat((num7), (num8));
				goto IL_0054;
			case 0:
				materials.Add(material);
				goto IL_00ba;
			case 1:
				material2 = material3;
				num3 = num4;
				num5 = 1;
				break;
			case 10:
				if (num2 >= array.Length)
				{
					return;
				}
				num = 4;
				continue;
			case 9:
				num2 += 1;
				goto IL_015b;
			case 11:
				material2 = material3;
				num3 = num4;
				num5 = 0;
				break;
			case 7:
				if (!materials.Contains(material))
				{
					num = 0;
					continue;
				}
				goto IL_00ba;
			case 5:
			{
				Material material4 = material;
				int num6 = Shader.PropertyToID((string)("_ScanState"));
				if (!state)
				{
					num4 = num6;
					material3 = material4;
					num = 11;
				}
				else
				{
					num4 = num6;
					material3 = material4;
					num = 1;
				}
				continue;
			}
			case 4:
				material = array[num2];
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					num = 8;
					continue;
				}
				goto IL_00ba;
			case 8:
				if (((Material)(material)).HasProperty((Shader.PropertyToID((string)("_ScanState")))))
				{
					num = 5;
					continue;
				}
				goto IL_0054;
			case 6:
				{
					array = ((Renderer)(render)).sharedMaterials;
					num2 = 0;
					goto IL_015b;
				}
				IL_0054:
				if (state)
				{
					num = 7;
					continue;
				}
				goto IL_00ba;
				IL_015b:
				num = 10;
				continue;
				IL_00ba:
				num = 9;
				continue;
			}
			num8 = num5;
			num7 = num3;
			material5 = material2;
			num = 2;
		}
	}

	public void EditorTriggerDetector()
	{
		EnterCallBack = OnEnter;
		ExitCallBack = OnExit;
		StayCallBack = OnStay;
	}

	public void UpdateDebugMaterials(bool bEnable, int debugmode)
	{
		int num = 1;
		Renderer renderer = default;
		Material[] array2 = default;
		int num3 = default;
		GameObject current = default;
		Renderer[] array = default;
		int num2 = default;
		Material material = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (gameobjects.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				break;
			case 0:
			{
				List<GameObject>.Enumerator enumerator = gameobjects.GetEnumerator();
				try
				{
					while (true)
					{
						num = 6;
						while (true)
						{
							switch (num)
							{
							case 14:
								((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
								array2 = ((Renderer)(renderer)).sharedMaterials;
								num3 = 0;
								goto IL_028e;
							case 13:
								materialPropertyBlock = new MaterialPropertyBlock();
								goto IL_01ee;
							case 6:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 15;
								continue;
							default:
								current = enumerator.Current;
								if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
								{
									num = 10;
									continue;
								}
								break;
							case 1:
								renderer = array[num2];
								if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
								{
									num = 5;
									continue;
								}
								goto IL_029a;
							case 10:
								array = ((GameObject)(current)).GetComponentsInChildren<Renderer>();
								num2 = 0;
								goto IL_02a6;
							case 7:
								material = array2[num3];
								if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
								{
									num = 9;
									continue;
								}
								goto IL_00ed;
							case 11:
								num3 = ExprUtility.Add((num3), (1));
								goto IL_028e;
							case 5:
								if (materialPropertyBlock == null)
								{
									num = 13;
									continue;
								}
								goto IL_01ee;
							case 0:
								((Material)(material)).EnableKeyword((string)("CUSTOM_DEBUG"));
								goto IL_019a;
							case 3:
								((Material)(material)).DisableKeyword((string)("CUSTOM_DEBUG"));
								goto IL_019a;
							case 4:
								num2 += 1;
								goto IL_02a6;
							case 9:
								if (((Material)(material)).IsKeywordEnabled((string)("_CUSTOM_DISSOLVE")))
								{
									num = (bEnable ? 0 : 3);
									continue;
								}
								goto IL_00ed;
							case 12:
								if (num3 >= array2.Length)
								{
									goto IL_029a;
								}
								num = 7;
								continue;
							case 8:
								if (num2 < array.Length)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								{
									((Material)(material)).SetFloat((Shader.PropertyToID((string)("_Debug"))), (debugmode));
									goto IL_00ed;
								}
								IL_01ee:
								num = 14;
								continue;
								IL_029a:
								num = 4;
								continue;
								IL_019a:
								num = 2;
								continue;
								IL_028e:
								num = 12;
								continue;
								IL_00ed:
								num = 11;
								continue;
								IL_02a6:
								num = 8;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			num = 0;
		}
	}

	public void UpdateDebug()
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			case 3:
				((CustomDissolve)(this)).UpdateDebugMaterials((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (2));
				return;
			case 1:
				((CustomDissolve)(this)).UpdateDebugMaterials((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (3));
				return;
			case 5:
				((CustomDissolve)(this)).UpdateDebugMaterials((((byte)(1))) != 0, (1));
				return;
			case 4:
				((CustomDissolve)(this)).UpdateDebugMaterials((((byte)(0))) != 0, (0));
				return;
			case 0:
				((CustomDissolve)(this)).UpdateDebugMaterials((((byte)(1))) != 0, (ExprUtility.Add((2018297415), (-2018297411))));
				return;
			}
			switch (debugmode)
			{
			case DebugMode.UV:
				num = 1;
				break;
			case DebugMode.SecondPattern:
				num = 0;
				break;
			default:
				return;
			case DebugMode.DissolveMask:
				num = 3;
				break;
			case DebugMode.None:
				num = 4;
				break;
			case DebugMode.Noise:
				num = 5;
				break;
			}
		}
	}

	private void OnEnable()
	{
		((CustomDissolve)(this)).RefreshMaterial();
	}

	public void RefreshMaterial()
	{
		((CustomDissolve)(this)).CollectColiders();
		((CustomDissolve)(this)).CollectMaterials();
		((CustomDissolve)(this)).UpdateBlendModes();
		((CustomDissolve)(this)).UpdateMaterials();
	}

	private unsafe bool CheckCollidersIntersect(Collider collider1, Collider collider2)
	{
				goto __obf_state_1_default;
		__obf_state_1_1:
			if (!(UnityEngine.Object)(collider2) == (UnityEngine.Object)(null))
			{
				goto __obf_state_1_0;
			}
			goto IL_0036;
		__obf_state_1_default:
			if (!(UnityEngine.Object)(collider1) == (UnityEngine.Object)(null))
			{
				goto __obf_state_1_1;
			}
			goto IL_0036;
		__obf_state_1_3:
			return (byte)(0) != 0;
		__obf_state_1_0:
			{
				Bounds bounds = ((Collider)(collider1)).bounds;
				Bounds bounds2 = ((Collider)(collider2)).bounds;
				return ((Bounds*)((nint)(&bounds)))->Intersects((bounds2));
			}
		IL_0036:
			goto __obf_state_1_3;


	}

	private void UpdateInEditor()
	{
		int num = 5;
		Collider current = default;
		OnEditorTriggerEnter onEditorTriggerEnter = default;
		OnEditorTriggerStay onEditorTriggerStay = default;
		OnEditorTriggerExit onEditorTriggerExit = default;
		while (true)
		{
			switch (num)
			{
			case 1:
				if (!((GameObject)(((UnityEngine.Component)(SelfCollider)).gameObject)).activeInHierarchy)
				{
					return;
				}
				num = 0;
				break;
			case 4:
				if (((Collider)(SelfCollider)).enabled)
				{
					num = 1;
					break;
				}
				return;
			case 0:
				if (OtherColliders.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 2;
					break;
				}
				return;
			default:
				if ((UnityEngine.Object)(SelfCollider) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 4;
				break;
			case 2:
				if (LastColliders.Count > 0)
				{
					num = 3;
					break;
				}
				return;
			case 3:
			{
				List<Collider>.Enumerator enumerator = OtherColliders.GetEnumerator();
				try
				{
					while (true)
					{
						IL_01d5:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0100;
								}
								num = 3;
								continue;
							default:
								current = enumerator.Current;
								num = (((CustomDissolve)(this)).CheckCollidersIntersect((Collider)(SelfCollider), (Collider)(current)) ? 8 : 1);
								continue;
							case 10:
							{
								OnEditorTriggerEnter enterCallBack = EnterCallBack;
								if (enterCallBack == null)
								{
									onEditorTriggerEnter = enterCallBack;
									num = 12;
								}
								else
								{
									onEditorTriggerEnter = enterCallBack;
									num = 6;
								}
								continue;
							}
							case 7:
								if (!LastColliders.Contains(current))
								{
									num = 10;
									continue;
								}
								break;
							case 1:
								if (LastColliders.Contains(current))
								{
									num = 0;
									continue;
								}
								break;
							case 11:
								onEditorTriggerStay(current);
								goto case 9;
							case 4:
							case 12:
								break;
							case 0:
							{
								OnEditorTriggerExit exitCallBack = ExitCallBack;
								if (exitCallBack == null)
								{
									onEditorTriggerExit = exitCallBack;
									num = 4;
								}
								else
								{
									onEditorTriggerExit = exitCallBack;
									num = 5;
								}
								continue;
							}
							case 9:
								num = 7;
								continue;
							case 8:
							{
								OnEditorTriggerStay stayCallBack = StayCallBack;
								if (stayCallBack == null)
								{
									onEditorTriggerStay = stayCallBack;
									num = 9;
								}
								else
								{
									onEditorTriggerStay = stayCallBack;
									num = 11;
								}
								continue;
							}
							case 6:
								onEditorTriggerEnter(current);
								break;
							case 5:
								onEditorTriggerExit(current);
								break;
							}
							goto IL_01d5;
							continue;
							end_IL_0100:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				LastColliders = TempColiders;
				return;
			}
			}
		}
	}

	private void OnEnter(Collider other)
	{
		int num = 0;
		Renderer renderer = default;
		while (true)
		{
			switch (num)
			{
			default:
				renderer = ((GameObject)(((UnityEngine.Component)(other)).gameObject)).GetComponent<Renderer>();
				if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					return;
				}
				break;
			case 1:
				((CustomDissolve)(this)).UpdateState((Renderer)(renderer), (((byte)(1))) != 0);
				TempColiders.Add(other);
				LastColliders = TempColiders;
				return;
			}
			num = 1;
		}
	}

	private void OnExit(Collider other)
	{
		Renderer renderer = default;
				goto __obf_state_2_default;
		__obf_state_2_2:
			((CustomDissolve)(this)).UpdateState((Renderer)(renderer), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			if (TempColiders.Contains(other))
			{
				goto __obf_state_2_3;
			}
			goto IL_001f;
		__obf_state_2_default:
			renderer = ((GameObject)(((UnityEngine.Component)(other)).gameObject)).GetComponent<Renderer>();
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
			{
				return;
			}
			goto __obf_state_2_2;
		__obf_state_2_3:
			TempColiders.Remove(other);
			goto IL_001f;
		__obf_state_2_0:
			{
				LastColliders = TempColiders;
				return;
			}
		IL_001f:
			goto __obf_state_2_0;


	}

	private void OnStay(Collider other)
	{
	}

	public void ClearSettings()
	{
		((CustomDissolve)(this)).GetCubeData();
		((CustomDissolve)(this)).RestoreMaterials();
		gameobjects.Clear();
		materials.Clear();
		m_renderers.Clear();
		LastColliders.Clear();
		OtherColliders.Clear();
		TempColiders.Clear();
		m_materialDatas.Clear();
	}

	public void CollectMaterials()
	{
		int num = 1;
		Material material = default;
		Material[] array = default;
		int num2 = default;
		int num3 = default;
		Renderer[] array3 = default;
		Renderer renderer = default;
		Renderer[] array2 = default;
		GameObject current = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (gameobjects.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				break;
			case 0:
			{
				materials.Clear();
				List<GameObject>.Enumerator enumerator = gameobjects.GetEnumerator();
				try
				{
					while (true)
					{
						IL_01ed:
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 10:
								material = array[num2];
								if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
								{
									num = 7;
									continue;
								}
								goto IL_01ac;
							case 9:
								if (num3 < array3.Length)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								array = ((Renderer)(renderer)).sharedMaterials;
								num2 = 0;
								goto IL_02a0;
							case 1:
								renderer = array3[num3];
								if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								break;
							case 8:
								array3 = array2;
								num3 = 0;
								goto IL_018c;
							case 5:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0071;
								}
								num = 12;
								continue;
							case 2:
								((CustomDissolve)(this)).UpdateMaterialParameters();
								((CustomDissolve)(this)).UpdateState((Renderer)(renderer), (((byte)(0))) != 0);
								num3 += 1;
								goto IL_018c;
							case 7:
								if (!materials.Contains(material))
								{
									num = 6;
									continue;
								}
								goto IL_01f9;
							case 4:
								if (num2 < array.Length)
								{
									num = 10;
									continue;
								}
								goto IL_01ac;
							case 6:
								materials.Add(material);
								goto IL_01f9;
							case 11:
								array2 = ((GameObject)(current)).GetComponentsInChildren<Renderer>();
								if (array2 == null)
								{
									goto end_IL_0071;
								}
								num = 8;
								continue;
							case 0:
								((Material)(material)).EnableKeyword((string)("_CUSTOM_DISSOLVE"));
								((Material)(material)).SetFloat((string)("_UseGlobalDissolve"), (1908845755));
								num2 = ExprUtility.Add((num2), (1));
								goto IL_02a0;
							default:
								{
									current = enumerator.Current;
									if ((UnityEngine.Object)(current) == (UnityEngine.Object)(null))
									{
										goto end_IL_0071;
									}
									num = 11;
									continue;
								}
								IL_02a0:
								num = 4;
								continue;
								IL_01f9:
								num = 0;
								continue;
								IL_01ac:
								num = 2;
								continue;
								IL_018c:
								num = 9;
								continue;
							}
							goto IL_01ed;
							continue;
							end_IL_0071:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				}
				((CustomDissolve)(this)).CollectMaterialBlendModes();
				return;
			}
			}
			num = 0;
		}
	}

	public void CollectMaterialBlendModes()
	{
		int num = 3;
		MaterialDatas value = default;
		Material material = default;
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 10:
				value.cutout = ((Material)(material)).GetFloat((string)("_AlphaClip"));
				goto IL_0165;
			case 11:
				if (((Material)(material)).HasProperty((string)("_AlphaClip")))
				{
					num = 10;
					continue;
				}
				goto IL_0165;
			case 2:
				if (((Material)(material)).HasProperty((string)("_DstBlend")))
				{
					num = 8;
					continue;
				}
				goto IL_00fa;
			case 1:
				m_materialDatas.TryAdd(material, value);
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_009f;
			case 4:
				if (num2 >= materials.Count)
				{
					return;
				}
				num = 6;
				continue;
			case 5:
				value.srcblend = ((Material)(material)).GetFloat((string)("_SrcBlend"));
				goto IL_00ef;
			case 9:
				if (((Material)(material)).HasProperty((string)("_SrcBlend")))
				{
					num = 5;
					continue;
				}
				goto IL_00ef;
			default:
				if (materials.Count <= 0)
				{
					return;
				}
				num = 0;
				continue;
			case 7:
				value.blend = ((Material)(material)).GetFloat((string)("_Blend"));
				break;
			case 8:
				value.destblend = ((Material)(material)).GetFloat((string)("_DstBlend"));
				goto IL_00fa;
			case 0:
				m_materialDatas.Clear();
				num2 = 0;
				goto IL_009f;
			case 6:
				{
					material = materials[num2];
					value = default;
					if (((Material)(material)).HasProperty((string)("_Blend")))
					{
						num = 7;
						continue;
					}
					break;
				}
				IL_00fa:
				num = 1;
				continue;
				IL_00ef:
				num = 2;
				continue;
				IL_0165:
				num = 9;
				continue;
				IL_009f:
				num = 4;
				continue;
			}
			num = 11;
		}
	}

	public void CollectColiders()
	{
		int num = 0;
		Collider collider = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (gameobjects.Count <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				break;
			case 1:
			{
				OtherColliders.Clear();
				SelfCollider = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<Collider>();
				List<GameObject>.Enumerator enumerator = gameobjects.GetEnumerator();
				try
				{
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (!OtherColliders.Contains(collider))
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								OtherColliders.Add(collider);
								break;
							case 3:
								if (!(UnityEngine.Object)(collider) == (UnityEngine.Object)(SelfCollider))
								{
									num = 4;
									continue;
								}
								return;
							default:
								collider = ((GameObject)(enumerator.Current)).GetComponent<Collider>();
								if ((UnityEngine.Object)(collider) == (UnityEngine.Object)(null))
								{
									return;
								}
								num = 3;
								continue;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			num = 1;
		}
	}

	public void RestoreMaterials()
	{
		int num = 1;
		Material current = default;
		float srcblend = default;
		float blend = default;
		float destblend = default;
		float cutout = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (materials.Count <= 0)
				{
					return;
				}
				break;
			case 0:
			{
				List<Material>.Enumerator enumerator = materials.GetEnumerator();
				try
				{
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 12:
								((Material)(current)).SetFloat((string)("_SrcBlend"), (srcblend));
								goto IL_0297;
							case 6:
								if (((Material)(current)).HasProperty((string)("_AlphaClip")))
								{
									num = 5;
									continue;
								}
								goto IL_0143;
							case 0:
								((Material)(current)).SetFloat((string)("_Blend"), (blend));
								goto IL_0137;
							default:
								current = enumerator.Current;
								if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
								{
									num = 4;
									continue;
								}
								break;
							case 3:
								((Material)(current)).DisableKeyword((string)("_ALPHATEST_ON"));
								break;
							case 1:
								((Material)(current)).SetFloat((string)("_DstBlend"), (destblend));
								goto IL_009c;
							case 4:
							{
								m_materialDatas.TryGetValue(current, out var value);
								blend = value.blend;
								cutout = value.cutout;
								srcblend = value.srcblend;
								destblend = value.destblend;
								((Material)(current)).SetFloat((Shader.PropertyToID((string)("_ScanState"))), (1913848805));
								((Material)(current)).DisableKeyword((string)("_CUSTOM_DISSOLVE"));
								((Material)(current)).SetFloat((string)("_UseGlobalDissolve"), (1913848805));
								if (((Material)(current)).HasProperty((string)("_Blend")))
								{
									num = 0;
									continue;
								}
								goto IL_0137;
							}
							case 7:
								if (((Material)(current)).HasProperty((string)("_SrcBlend")))
								{
									num = 12;
									continue;
								}
								goto IL_0297;
							case 5:
								((Material)(current)).SetFloat((string)("_AlphaClip"), (cutout));
								goto IL_0143;
							case 9:
								if (((Material)(current)).HasProperty((string)("_DstBlend")))
								{
									num = 1;
									continue;
								}
								goto IL_009c;
							case 10:
								((Material)(current)).EnableKeyword((string)("_ALPHATEST_ON"));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 11;
								continue;
							case 8:
								{
									num = ((cutout > 1913848805) ? 10 : 3);
									continue;
								}
								IL_0137:
								num = 6;
								continue;
								IL_0297:
								num = 9;
								continue;
								IL_0143:
								num = 7;
								continue;
								IL_009c:
								num = 8;
								continue;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			num = 0;
		}
	}

	public void Cleanup()
	{
		int num = 10;
		List<Collider> list12 = default;
		Predicate<Collider> match6 = default;
		Predicate<Collider> match = default;
		List<Collider> list = default;
		List<Material> list7 = default;
		Predicate<Material> match4 = default;
		Predicate<GameObject> match2 = default;
		List<GameObject> list2 = default;
		List<Collider> list10 = default;
		Predicate<Collider> match5 = default;
		List<Renderer> list4 = default;
		Predicate<Renderer> match3 = default;
		while (true)
		{
			List<Collider> list8;
			Predicate<Collider> predicate4;
			List<Material> list6;
			Predicate<Material> predicate3;
			List<GameObject> list5;
			Predicate<GameObject> predicate2;
			List<Collider> list11;
			Predicate<Collider> predicate6;
			List<Collider> list9;
			Predicate<Collider> predicate5;
			List<Renderer> list3;
			Predicate<Renderer> predicate;
			switch (num)
			{
			case 2:
				list12.RemoveAll(match6);
				list8 = TempColiders;
				predicate4 = <>c.<>9__98_5;
				if (predicate4 == null)
				{
					match = predicate4;
					list = list8;
					num = 0;
					break;
				}
				goto IL_026d;
			case 12:
				list6 = list7;
				predicate3 = (<>c.<>9__98_0 = (Material mat) => (UnityEngine.Object)(mat) == (UnityEngine.Object)(null));
				goto IL_01db;
			case 1:
				list7.RemoveAll(match4);
				list5 = gameobjects;
				predicate2 = <>c.<>9__98_1;
				if (predicate2 == null)
				{
					match2 = predicate2;
					list2 = list5;
					num = 11;
					break;
				}
				goto IL_01f6;
			case 5:
				list11 = list12;
				predicate6 = (<>c.<>9__98_4 = (Collider colider) =>
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return colider.Equals(null);
						default:
							num2 = ((UnityEngine.Object)(colider) == (UnityEngine.Object)(null) ? 2 : 0);
							break;
						case 2:
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
					}
				});
				goto IL_024f;
			case 6:
				list10.RemoveAll(match5);
				list11 = OtherColliders;
				predicate6 = <>c.<>9__98_4;
				if (predicate6 == null)
				{
					match6 = predicate6;
					list12 = list11;
					num = 5;
					break;
				}
				goto IL_024f;
			case 7:
				list4.RemoveAll(match3);
				list9 = LastColliders;
				predicate5 = <>c.<>9__98_3;
				if (predicate5 == null)
				{
					match5 = predicate5;
					list10 = list9;
					num = 8;
					break;
				}
				goto IL_0231;
			case 8:
				list9 = list10;
				predicate5 = (<>c.<>9__98_3 = (Collider colider) =>
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((!(UnityEngine.Object)(colider) == (UnityEngine.Object)(null)) ? 2 : 1);
							break;
						case 2:
							return colider.Equals(null);
						case 1:
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
					}
				});
				goto IL_0231;
			case 0:
				list8 = list;
				predicate4 = (<>c.<>9__98_5 = (Collider colider) =>
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							return colider.Equals(null);
						default:
							num2 = ((UnityEngine.Object)(colider) == (UnityEngine.Object)(null) ? 2 : 1);
							break;
						case 2:
							return (byte)(1) != 0;
						}
					}
				});
				goto IL_026d;
			case 9:
				list3 = list4;
				predicate = (<>c.<>9__98_2 = (Renderer ren) =>
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((UnityEngine.Object)(ren) == (UnityEngine.Object)(null) ? 2 : 1);
							break;
						case 1:
							return ren.Equals(null);
						case 2:
							return (byte)(1) != 0;
						}
					}
				});
				goto IL_0213;
			default:
				materials = ((IEnumerable<Material>)(((IEnumerable<Material>)(materials)).Distinct())).ToList();
				list6 = materials;
				predicate3 = <>c.<>9__98_0;
				if (predicate3 == null)
				{
					match4 = predicate3;
					list7 = list6;
					num = 12;
					break;
				}
				goto IL_01db;
			case 11:
				list5 = list2;
				predicate2 = (<>c.<>9__98_1 = (GameObject obj) =>
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null)) ? 1 : 2);
							break;
						case 1:
							return obj.Equals(null);
						case 2:
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
					}
				});
				goto IL_01f6;
			case 3:
				list2.RemoveAll(match2);
				list3 = m_renderers;
				predicate = <>c.<>9__98_2;
				if (predicate == null)
				{
					match3 = predicate;
					list4 = list3;
					num = 9;
					break;
				}
				goto IL_0213;
			case 4:
				{
					list.RemoveAll(match);
					return;
				}
				IL_01f6:
				match2 = predicate2;
				list2 = list5;
				num = 3;
				break;
				IL_0213:
				match3 = predicate;
				list4 = list3;
				num = 7;
				break;
				IL_01db:
				match4 = predicate3;
				list7 = list6;
				num = 1;
				break;
				IL_0231:
				match5 = predicate5;
				list10 = list9;
				num = 6;
				break;
				IL_024f:
				match6 = predicate6;
				list12 = list11;
				num = 2;
				break;
				IL_026d:
				match = predicate4;
				list = list8;
				num = 4;
				break;
			}
		}
	}
}
