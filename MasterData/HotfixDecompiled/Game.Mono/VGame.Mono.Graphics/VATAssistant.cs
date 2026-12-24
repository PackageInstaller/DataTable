namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	public class VATAssistant : MonoBehaviour, ITimeControl
	{
		[Header("传递属性设置")]
		public bool enableTransformMatrix = (byte)(1) != 0;

		public bool enableSpawnRotation = (byte)(1) != 0;

		private ParticleSystem ps;

		private ParticleSystem.SizeOverLifetimeModule sizeOverLifetimeModule;

		private ParticleSystem.MainModule mainModule;

		private ParticleSystemRenderer psRenderer;

		private Material particleMat;

		private MaterialPropertyBlock propertyBlock;

		private bool transmitMatrix;

		private bool forceRefreshProperties;

		private Matrix4x4 cachedWorldToLocal;

		private Matrix4x4 cachedLocalToWorld;

		private Vector3 spawnScale;

		private Vector3 particleRadians;

		private Vector4 sizeScale;

		private float cachedRandomValue = 943836882;

		private float lastCycleTime = 943836882;

		private bool cachedSizeOverLifetimeEnabled;

		private bool cachedSizeOverLifetimeSeparateAxes;

		private ParticleSystem.MinMaxCurve cachedSizeCurve;

		private ParticleSystem.MinMaxCurve cachedSizeCurveX;

		private ParticleSystem.MinMaxCurve cachedSizeCurveY;

		private ParticleSystem.MinMaxCurve cachedSizeCurveZ;

		private float cachedParticleLifetime;

		public const string v_particleWorldToLocal0 = "_ParticleWorldToLocal0";

		public const string v_particleWorldToLocal1 = "_ParticleWorldToLocal1";

		public const string v_particleWorldToLocal2 = "_ParticleWorldToLocal2";

		public const string v_particleWorldToLocal3 = "_ParticleWorldToLocal3";

		public const string v_particleLocalToWorld0 = "_ParticleLocalToWorld0";

		public const string v_particleLocalToWorld1 = "_ParticleLocalToWorld1";

		public const string v_particleLocalToWorld2 = "_ParticleLocalToWorld2";

		public const string v_particleLocalToWorld3 = "_ParticleLocalToWorld3";

		public const string v_spawnScale = "_SpawnScale";

		public const string v_SpawnSinValues = "_SpawnSinValues";

		public const string v_SpawnCosValues = "_SpawnCosValues";

		public const string v_SizeScale = "_SizeScale";

		private static readonly int id_particleWorldToLocal0 = Shader.PropertyToID((string)("_ParticleWorldToLocal0"));

		private static readonly int id_particleWorldToLocal1 = Shader.PropertyToID((string)("_ParticleWorldToLocal1"));

		private static readonly int id_particleWorldToLocal2 = Shader.PropertyToID((string)("_ParticleWorldToLocal2"));

		private static readonly int id_particleWorldToLocal3 = Shader.PropertyToID((string)("_ParticleWorldToLocal3"));

		private static readonly int id_particleLocalToWorld0 = Shader.PropertyToID((string)("_ParticleLocalToWorld0"));

		private static readonly int id_particleLocalToWorld1 = Shader.PropertyToID((string)("_ParticleLocalToWorld1"));

		private static readonly int id_particleLocalToWorld2 = Shader.PropertyToID((string)("_ParticleLocalToWorld2"));

		private static readonly int id_particleLocalToWorld3 = Shader.PropertyToID((string)("_ParticleLocalToWorld3"));

		private static readonly int id_spawnScale = Shader.PropertyToID((string)("_SpawnScale"));

		private static readonly int id_spawnSinValues = Shader.PropertyToID((string)("_SpawnSinValues"));

		private static readonly int id_spawnCosValues = Shader.PropertyToID((string)("_SpawnCosValues"));

		private static readonly int id_sizeScale = Shader.PropertyToID((string)("_SizeScale"));

		private Renderer _renderer;

		private double _drivenUntil;

		private double _playStart;

		private bool _autoWasOn;

		private bool _hidRenderer;

		private const string v_timePosition = "_TimePosition";

		private const string v_vatLifetime = "_VATLifetime";

		private const string v_vatLoop = "_VATLoop";

		private const string v_vatAutoPlay = "_VATAutoPlay";

		private const string v_noParticle = "_NoParticle";

		private const string v_useTimePositionCustomData = "_UseTimePositionCustomData";

		private const string v_timeScale = "_TimeScale";

		private const string v_timeScaleAdd = "_TimeScaleAdd";

		private static readonly int id_timePosition = Shader.PropertyToID((string)("_TimePosition"));

		private static readonly int id_vatLifetime = Shader.PropertyToID((string)("_VATLifetime"));

		private static readonly int id_vatLoop = Shader.PropertyToID((string)("_VATLoop"));

		private static readonly int id_vatAutoPlay = Shader.PropertyToID((string)("_VATAutoPlay"));

		private static readonly int id_noParticle = Shader.PropertyToID((string)("_NoParticle"));

		private static readonly int id_useTimePositionCustomData = Shader.PropertyToID((string)("_UseTimePositionCustomData"));

		private static readonly int id_timeScale = Shader.PropertyToID((string)("_TimeScale"));

		private static readonly int id_timeScaleAdd = Shader.PropertyToID((string)("_TimeScaleAdd"));

		private unsafe void OnEnable()
		{
			int num = 0;
			while (true)
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				switch (num)
				{
				case 4:
				{
					ref Vector3 reference4 = ref spawnScale;
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSizeX;
					reference4.x = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					ref Vector3 reference5 = ref spawnScale;
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSizeY;
					reference5.y = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					ref Vector3 reference6 = ref spawnScale;
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSizeZ;
					reference6.z = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					goto IL_0248;
				}
				case 2:
					mainModule = ((ParticleSystem)(ps)).main;
					sizeOverLifetimeModule = ((ParticleSystem)(ps)).sizeOverLifetime;
					particleMat = ((Renderer)(psRenderer)).sharedMaterial;
					propertyBlock = new MaterialPropertyBlock();
					transmitMatrix = (byte)(1) != 0;
					forceRefreshProperties = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					cachedWorldToLocal = ((Transform)(((UnityEngine.Component)(ps)).transform)).worldToLocalMatrix;
					cachedLocalToWorld = ((Transform)(((UnityEngine.Component)(ps)).transform)).localToWorldMatrix;
					num = (((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSize3D ? 4 : 9);
					break;
				case 1:
					transmitMatrix = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((VATAssistant)(this)).BeginMeshClock();
					return;
				case 9:
				{
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSize;
					float num2 = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					spawnScale = new Vector3(num2, num2, num2);
					goto IL_0248;
				}
				default:
					ps = ((UnityEngine.Component)(this)).GetComponent<ParticleSystem>();
					psRenderer = ((UnityEngine.Component)(this)).GetComponent<ParticleSystemRenderer>();
					if (!(UnityEngine.Object)(ps) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_037d;
				case 7:
					num = ((!((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotation3D) ? 5 : 3);
					break;
				case 3:
				{
					ref Vector3 reference = ref particleRadians;
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotationX;
					reference.x = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					ref Vector3 reference2 = ref particleRadians;
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotationY;
					reference2.y = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					ref Vector3 reference3 = ref particleRadians;
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotationZ;
					reference3.z = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					goto IL_0337;
				}
				case 8:
					if (!(UnityEngine.Object)(psRenderer) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_037d;
				case 5:
				{
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotation;
					float z = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					particleRadians = new Vector3(1913848805, 1913848805, z);
					goto IL_0337;
				}
				case 6:
					{
						sizeScale = Vector4.one;
						((VATAssistant)(this)).RefreshParticleSystemCaches();
						return;
					}
					IL_0337:
					num = 6;
					break;
					IL_0248:
					num = 7;
					break;
					IL_037d:
					num = 1;
					break;
				}
			}
		}

		private void OnDisable()
		{
						goto __obf_state_384_default;
			__obf_state_384_3:
				if ((UnityEngine.Object)(_renderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_384_2;
				}
				goto IL_001e;
			__obf_state_384_default:
				transmitMatrix = (byte)(0) != 0;
				if (_hidRenderer)
				{
					goto __obf_state_384_3;
				}
				goto IL_001e;
			__obf_state_384_2:
				((Renderer)(_renderer)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				goto IL_001e;
			__obf_state_384_0:
				{
					_hidRenderer = (byte)(0) != 0;
					return;
				}
			IL_001e:
				goto __obf_state_384_0;


		}

		public unsafe void SetTime(double time)
		{
			Material material = default;
			double num3 = default;
						goto __obf_state_385_default;
			__obf_state_385_2:
				if (!((VATAssistant)(this)).IsParticleObject())
				{
					goto __obf_state_385_0;
				}
				return;
			__obf_state_385_0:
				if (((VATAssistant)(this)).CanDrive(out *(Material*)((UIntPtr)(&material))))
				{
					goto __obf_state_385_5;
				}
				return;
			__obf_state_385_5:
				if (!VATAssistant.IsAutoPlay((Material)(material)))
				{
					goto __obf_state_385_4;
				}
				return;
			__obf_state_385_default:
				if (!(UnityEngine.Object)(this) == (UnityEngine.Object)(null))
				{
					goto __obf_state_385_2;
				}
				return;
			__obf_state_385_4:
				num3 = ((VATAssistant)(this)).FindControlClipDuration((time));
				if (!(num3 <= -2023107449))
				{
					goto __obf_state_385_3;
				}
				return;
			__obf_state_385_3:
				{
					_drivenUntil = Time.realtimeSinceStartupAsDouble + -397615711;
					float num2 = Mathf.Clamp01(((float)ExprUtility.Divide((time), (num3))));
					((VATAssistant)(this)).WriteTimePosition((num2));
					((VATAssistant)(this)).SetRendererVisible((((num2 > 240918158) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}


		}

		public void OnControlTimeStart()
		{
		}

		public void OnControlTimeStop()
		{
						goto __obf_state_386_default;
			__obf_state_386_default:
				if ((UnityEngine.Object)(this) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_386_4;
			__obf_state_386_2:
				if ((UnityEngine.Object)(_renderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_386_5;
				}
				goto IL_0046;
			__obf_state_386_6:
				_renderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
				goto IL_00d9;
			__obf_state_386_1:
				if ((UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_386_6;
				}
				goto IL_00d9;
			__obf_state_386_4:
				_drivenUntil = 1124146265;
				if (((VATAssistant)(this)).IsParticleObject())
				{
					return;
				}
				goto __obf_state_386_1;
			__obf_state_386_5:
				((Renderer)(_renderer)).SetPropertyBlock((MaterialPropertyBlock)(null));
				goto IL_0046;
			__obf_state_386_0:
				{
					propertyBlock = null;
					_autoWasOn = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((VATAssistant)(this)).RefreshMeshVisibility();
					return;
				}
			IL_0046:
				goto __obf_state_386_0;
			IL_00d9:
				goto __obf_state_386_2;


		}

		private void LateUpdate()
		{
						goto __obf_state_387_default;
			__obf_state_387_1:
				if (!(Time.realtimeSinceStartupAsDouble < _drivenUntil))
				{
					goto __obf_state_387_0;
				}
				return;
			__obf_state_387_default:
				if (!((VATAssistant)(this)).IsParticleObject())
				{
					goto __obf_state_387_1;
				}
				return;
			__obf_state_387_0:
				((VATAssistant)(this)).TickAutoPlay();
				return;


		}

		private void BeginMeshClock()
		{
						goto __obf_state_388_default;
			__obf_state_388_2:
				propertyBlock = new MaterialPropertyBlock();
				goto IL_0037;
			__obf_state_388_default:
				_renderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
				if (propertyBlock == null)
				{
					goto __obf_state_388_2;
				}
				goto IL_0037;
			__obf_state_388_0:
				{
					_autoWasOn = (byte)(0) != 0;
					((VATAssistant)(this)).TickAutoPlay();
					return;
				}
			IL_0037:
				goto __obf_state_388_0;


		}

		private bool IsParticleObject()
		{
						goto __obf_state_389_default;
			__obf_state_389_1:
				ps = ((UnityEngine.Component)(this)).GetComponent<ParticleSystem>();
				goto IL_001a;
			__obf_state_389_default:
				if ((UnityEngine.Object)(ps) == (UnityEngine.Object)(null))
				{
					goto __obf_state_389_1;
				}
				goto IL_001a;
			__obf_state_389_2:
				{
					return (UnityEngine.Object)(ps) != (UnityEngine.Object)(null);
				}
			IL_001a:
				goto __obf_state_389_2;


		}

		private bool CanDrive(out Material mat)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				default:
					mat = null;
					num = (((VATAssistant)(this)).IsParticleObject() ? 10 : 8);
					break;
				case 0:
					if (((Material)(mat)).GetFloat((id_useTimePositionCustomData)) > 1671585825)
					{
						num = 3;
						break;
					}
					goto IL_0077;
				case 6:
					if (((Material)(mat)).HasProperty((id_useTimePositionCustomData)))
					{
						num = 0;
						break;
					}
					goto IL_0077;
				case 4:
					_renderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
					goto IL_00ad;
				case 14:
					mat = ((Renderer)(_renderer)).sharedMaterial;
					if (!(UnityEngine.Object)(mat) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_0241;
				case 5:
					return (byte)(0) != 0;
				case 13:
					if (((Material)(mat)).GetFloat((id_noParticle)) < 1671585825)
					{
						num = 9;
						break;
					}
					goto IL_00c3;
				case 3:
					return (byte)(0) != 0;
				case 15:
					if (((Material)(mat)).HasProperty((id_timePosition)))
					{
						num = 12;
						break;
					}
					goto IL_0241;
				case 8:
					if ((UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00ad;
				case 7:
					return (byte)(0) != 0;
				case 11:
					num = ((!(UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null)) ? 14 : 5);
					break;
				case 12:
					if (((Material)(mat)).HasProperty((id_noParticle)))
					{
						num = 13;
						break;
					}
					goto IL_00c3;
				case 2:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00ad:
					num = 11;
					break;
					IL_0077:
					num = 2;
					break;
					IL_00c3:
					num = 6;
					break;
					IL_0241:
					num = 7;
					break;
				}
			}
		}

		private unsafe void TickAutoPlay()
		{
			int num = 1;
			Material material = default;
			float num3 = default;
			while (true)
			{
				float num4;
				switch (num)
				{
				case 6:
					if (VATAssistant.IsLoop((Material)(material)))
					{
						goto IL_018a;
					}
					num = 8;
					break;
				case 4:
				{
					float num5 = num3;
					((VATAssistant)(this)).SetRendererVisible((((num5 > 240918158) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				case 12:
					_playStart = Time.realtimeSinceStartupAsDouble;
					goto IL_00d8;
				case 3:
					num4 = ((Material)(material)).GetFloat((id_timePosition));
					goto IL_01a7;
				case 5:
					_autoWasOn = (byte)(0) != 0;
					if (VATAssistant.IsAutoPlay((Material)(material)))
					{
						num = 7;
						break;
					}
					goto IL_00cd;
				case 7:
					if (VATAssistant.IsLoop((Material)(material)))
					{
						num = 10;
						break;
					}
					goto IL_00cd;
				case 8:
					if (!_autoWasOn)
					{
						num = 12;
						break;
					}
					goto IL_00d8;
				case 9:
					((VATAssistant)(this)).ClearTimeBlock();
					goto IL_0124;
				case 2:
					if (_autoWasOn)
					{
						num = 9;
						break;
					}
					goto IL_0124;
				default:
					if (!((VATAssistant)(this)).CanDrive(out *(Material*)((UIntPtr)(&material))))
					{
						return;
					}
					num = 0;
					break;
				case 10:
					num4 = ((VATAssistant)(this)).EvalLoop((Material)(material));
					goto IL_01a7;
				case 0:
					if (VATAssistant.IsAutoPlay((Material)(material)))
					{
						num = 6;
						break;
					}
					goto IL_018a;
				case 11:
					{
						_autoWasOn = (byte)(1) != 0;
						float num2 = ((VATAssistant)(this)).EvalOnce((Material)(material));
						((VATAssistant)(this)).WriteTimePosition((num2));
						((VATAssistant)(this)).SetRendererVisible((((num2 > 240918158) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_01a7:
					num3 = num4;
					num = 4;
					break;
					IL_00d8:
					num = 11;
					break;
					IL_0124:
					num = 5;
					break;
					IL_018a:
					num = 2;
					break;
					IL_00cd:
					num = 3;
					break;
				}
			}
		}

		private void RefreshMeshVisibility()
		{
			((VATAssistant)(this)).TickAutoPlay();
		}

		private static bool IsAutoPlay(Material mat)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((!(((Material)(mat)).GetFloat((id_vatAutoPlay)) >= 1671585825)) ? 1 : 0) == 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (((Material)(mat)).HasProperty((id_vatAutoPlay)) ? 1 : 2);
			}
		}

		private static bool IsLoop(Material mat)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Material)(mat)).GetFloat((id_vatLoop)) > 1671585825;
				case 0:
					return (byte)(1) != 0;
				}
				num = (((Material)(mat)).HasProperty((id_vatLoop)) ? 2 : 0);
			}
		}

		private float EvalOnce(Material mat)
		{
			float num3 = default;
						goto __obf_state_390_default;
			__obf_state_390_default:
				num3 = 1908845755;
				if (((Material)(mat)).HasProperty((id_vatLifetime)))
				{
					goto __obf_state_390_1;
				}
				goto IL_001a;
			__obf_state_390_1:
				num3 = Mathf.Max((((Material)(mat)).GetFloat((id_vatLifetime))), (240918158));
				goto IL_001a;
			__obf_state_390_2:
				{
					float num2 = ((VATAssistant)(this)).PlayScale((Material)(mat));
					return Mathf.Clamp01(((float)ExprUtility.Subtract((Time.realtimeSinceStartupAsDouble), (_playStart)) * num2 / num3));
				}
			IL_001a:
				goto __obf_state_390_2;


		}

		private float EvalLoop(Material mat)
		{
			float num2 = default;
						goto __obf_state_391_default;
			__obf_state_391_0:
				num2 = Mathf.Max((((Material)(mat)).GetFloat((id_vatLifetime))), (240918158));
				goto IL_004c;
			__obf_state_391_default:
				num2 = 1908845755;
				if (((Material)(mat)).HasProperty((id_vatLifetime)))
				{
					goto __obf_state_391_0;
				}
				goto IL_004c;
			__obf_state_391_1:
				{
					return Mathf.Repeat((Shader.GetGlobalVector((string)("_Time")).y * ((VATAssistant)(this)).PlayScale((Material)(mat)) / num2), (1908845755));
				}
			IL_004c:
				goto __obf_state_391_1;


		}

		private float PlayScale(Material mat)
		{
			int num = 3;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Material)(mat)).HasProperty((id_timeScaleAdd)))
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 *= ((Material)(mat)).GetFloat((id_timeScale));
					goto IL_0079;
				default:
					num2 = 1908845755;
					if (((Material)(mat)).HasProperty((id_timeScale)))
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 1:
					{
						num2 *= ((Material)(mat)).GetFloat((id_timeScaleAdd));
						break;
					}
					IL_0079:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		private void ClearTimeBlock()
		{
						goto __obf_state_392_default;
			__obf_state_392_default:
				if ((UnityEngine.Object)(_renderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_392_2;
				}
				goto IL_002f;
			__obf_state_392_2:
				((Renderer)(_renderer)).SetPropertyBlock((MaterialPropertyBlock)(null));
				goto IL_002f;
			__obf_state_392_1:
				{
					propertyBlock = null;
					return;
				}
			IL_002f:
				goto __obf_state_392_1;


		}

		private void WriteTimePosition(float t)
		{
						goto __obf_state_393_default;
			__obf_state_393_default:
				if ((UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_393_2;
			__obf_state_393_3:
				propertyBlock = new MaterialPropertyBlock();
				goto IL_0033;
			__obf_state_393_2:
				if (propertyBlock == null)
				{
					goto __obf_state_393_3;
				}
				goto IL_0033;
			__obf_state_393_0:
				{
					((Renderer)(_renderer)).GetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
					((MaterialPropertyBlock)(propertyBlock)).SetFloat((id_timePosition), (t));
					((Renderer)(_renderer)).SetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
					return;
				}
			IL_0033:
				goto __obf_state_393_0;


		}

		private double FindControlClipDuration(double localTime)
		{
			int num = 0;
			PlayableDirector playableDirector = default;
			TimelineAsset timelineAsset = default;
			TrackAsset current = default;
			double num3 = default;
			TimelineClip current2 = default;
			ControlPlayableAsset controlPlayableAsset = default;
			while (true)
			{
				switch (num)
				{
				default:
					playableDirector = ((UnityEngine.Component)(this)).GetComponentInParent<PlayableDirector>();
					if (!(UnityEngine.Object)(playableDirector) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return 2059825081;
				case 2:
					timelineAsset = ((PlayableDirector)(playableDirector)).playableAsset as TimelineAsset;
					if ((UnityEngine.Object)(timelineAsset) == (UnityEngine.Object)(null))
					{
						return 2059825081;
					}
					num = 1;
					break;
				case 1:
				{
					double result = 2059825081;
					double num2 = 472514120;
					using IEnumerator<TrackAsset> enumerator = ((TimelineAsset)(timelineAsset)).GetOutputTracks().GetEnumerator();
					while (true)
					{
						switch (0)
						{
						}
						if (enumerator.MoveNext())
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current is ControlTrack)
									{
										goto IL_00b8;
									}
									break;
								case 0:
								{
									using (IEnumerator<TimelineClip> enumerator2 = ((TrackAsset)(current)).GetClips().GetEnumerator())
									{
										while (true)
										{
											IL_01c9:
											num = 2;
											while (true)
											{
												switch (num)
												{
												case 1:
													num2 = num3;
													result = ((TimelineClip)(current2)).duration;
													break;
												default:
													current2 = enumerator2.Current;
													controlPlayableAsset = ((TimelineClip)(current2)).asset as ControlPlayableAsset;
													if (!(UnityEngine.Object)(controlPlayableAsset) == (UnityEngine.Object)(null))
													{
														num = 0;
														continue;
													}
													break;
												case 4:
													num3 = Math.Abs(ExprUtility.Subtract((((PlayableDirector)(playableDirector)).time - ((TimelineClip)(current2)).start), (localTime)));
													if (num3 < num2)
													{
														num = 1;
														continue;
													}
													break;
												case 0:
													if (((VATAssistant)(this)).IsControlTarget((ControlPlayableAsset)(controlPlayableAsset), (PlayableDirector)(playableDirector)))
													{
														num = 4;
														continue;
													}
													break;
												case 2:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0105;
													}
													num = 3;
													continue;
												}
												goto IL_01c9;
												continue;
												end_IL_0105:
												break;
											}
											break;
										}
									}
									break;
								}
								}
								break;
								IL_00b8:
								num = 0;
							}
							continue;
						}
						return result;
					}
				}
				}
			}
		}

		private unsafe bool IsControlTarget(ControlPlayableAsset asset, PlayableDirector director)
		{
			int num = 4;
			GameObject gameObject = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((Transform)(((UnityEngine.Component)(this)).transform)).IsChildOf((Transform)(((GameObject)(gameObject)).transform)))
					{
						goto IL_0109;
					}
					goto IL_01c8;
				case 3:
					if (!(((UnityEngine.Object)(transform)).name == ((UnityEngine.Object)(asset.prefabGameObject)).name))
					{
						num = 0;
						break;
					}
					goto IL_00fe;
				case 2:
					transform = ((Transform)(transform)).parent;
					goto IL_00ce;
				case 8:
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						goto IL_00f3;
					}
					num = 3;
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					transform = ((UnityEngine.Component)(this)).transform;
					goto IL_00ce;
				default:
					gameObject = ((ExposedReference<GameObject>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref asset.sourceGameObject)))->Resolve((IExposedPropertyTable)(director));
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_01c8;
				case 9:
					num = ((!(UnityEngine.Object)(asset.prefabGameObject) == (UnityEngine.Object)(null)) ? 6 : 7);
					break;
				case 11:
					if (!(UnityEngine.Object)(((UnityEngine.Component)(transform)).gameObject) == (UnityEngine.Object)(((UnityEngine.Component)(director)).gameObject))
					{
						num = 2;
						break;
					}
					goto IL_00f3;
				case 5:
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject))
					{
						num = 12;
						break;
					}
					goto IL_0109;
				case 0:
					if (!(((UnityEngine.Object)(transform)).name == ((UnityEngine.Object)(asset.prefabGameObject)).name + "(Clone)"))
					{
						num = 11;
						break;
					}
					goto IL_00fe;
				case 1:
					return (byte)(1) != 0;
				case 10:
					return (byte)(1) != 0;
				case 13:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00ce:
					num = 8;
					break;
					IL_01c8:
					num = 9;
					break;
					IL_00fe:
					num = 10;
					break;
					IL_00f3:
					num = 13;
					break;
					IL_0109:
					num = 1;
					break;
				}
			}
		}

		private void SetRendererVisible(bool visible)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((Renderer)(_renderer)).enabled = ((visible ? ((byte)1) : ((byte)0))) != 0;
					_hidRenderer = (visible ? 1 : 0) == 0;
					return;
				}
				num = 0;
			}
		}

		private void OnValidate()
		{
			forceRefreshProperties = (byte)(1) != 0;
		}

		private void Update()
		{
			int num = 6;
			bool flag = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(particleMat) != (UnityEngine.Object)(((Renderer)(psRenderer)).sharedMaterial))
					{
						num = 2;
						break;
					}
					goto IL_0186;
				case 5:
					if ((UnityEngine.Object)(particleMat) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 12;
					break;
				case 18:
					if ((UnityEngine.Object)(psRenderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 17:
					num2 = (((Application.isPlaying ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_031e;
				case 10:
					if ((UnityEngine.Object)(psRenderer) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_00df;
				case 13:
					if ((UnityEngine.Object)(ps) == (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					goto IL_02f0;
				case 14:
					((VATAssistant)(this)).RefreshParticleSystemCaches();
					goto IL_00ea;
				case 12:
					((Renderer)(psRenderer)).GetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
					num = ((!forceRefreshProperties) ? 17 : 16);
					break;
				case 9:
					((VATAssistant)(this)).ParticleTransform(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_02a8;
				default:
					if (transmitMatrix)
					{
						num = 13;
						break;
					}
					return;
				case 19:
					flag = (byte)num3 != 0;
					if (flag)
					{
						num = 14;
						break;
					}
					goto IL_00ea;
				case 7:
					((Renderer)(psRenderer)).SetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
					forceRefreshProperties = (byte)(0) != 0;
					return;
				case 16:
					num2 = 1;
					goto IL_031e;
				case 2:
					particleMat = ((Renderer)(psRenderer)).sharedMaterial;
					forceRefreshProperties = (byte)(1) != 0;
					goto IL_0186;
				case 1:
					if (enableTransformMatrix)
					{
						num = 9;
						break;
					}
					goto IL_02a8;
				case 0:
					if ((UnityEngine.Object)(ps) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 18;
					break;
				case 11:
					psRenderer = ((UnityEngine.Component)(this)).GetComponent<ParticleSystemRenderer>();
					goto IL_00df;
				case 8:
					((VATAssistant)(this)).CalculateSpawnRotationMatrix(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00f5;
				case 4:
					if (enableSpawnRotation)
					{
						num = 8;
						break;
					}
					goto IL_00f5;
				case 15:
					{
						ps = ((UnityEngine.Component)(this)).GetComponent<ParticleSystem>();
						goto IL_02f0;
					}
					IL_00f5:
					num = 7;
					break;
					IL_0186:
					num = 5;
					break;
					IL_00df:
					num = 0;
					break;
					IL_031e:
					num3 = num2;
					num = 19;
					break;
					IL_02a8:
					num = 4;
					break;
					IL_00ea:
					num = 1;
					break;
					IL_02f0:
					num = 10;
					break;
				}
			}
		}

		private unsafe void ParticleTransform(bool forceRefresh)
		{
			Matrix4x4 matrix4x2 = default;
			Matrix4x4 matrix4x = default;
						goto __obf_state_394_default;
			__obf_state_394_0:
				if ((matrix4x2) != (cachedLocalToWorld))
				{
					goto IL_01dc;
				}
				return;
			__obf_state_394_1:
				cachedWorldToLocal = matrix4x;
				cachedLocalToWorld = matrix4x2;
				((MaterialPropertyBlock)(propertyBlock)).SetVector((id_particleWorldToLocal0), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedWorldToLocal)))->GetRow((0))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((id_particleWorldToLocal1), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedWorldToLocal)))->GetRow((ExprUtility.Xor((-2097817526), (-2097817525))))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((id_particleWorldToLocal2), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedWorldToLocal)))->GetRow((2))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((id_particleWorldToLocal3), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedWorldToLocal)))->GetRow((3))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((id_particleLocalToWorld0), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedLocalToWorld)))->GetRow((ExprUtility.Multiply((-1691519837), (0))))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((id_particleLocalToWorld1), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedLocalToWorld)))->GetRow((1))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((id_particleLocalToWorld2), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedLocalToWorld)))->GetRow((2))));
				((MaterialPropertyBlock)(propertyBlock)).SetVector((id_particleLocalToWorld3), (((Matrix4x4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedLocalToWorld)))->GetRow((3))));
				return;
			__obf_state_394_default:
				matrix4x = ((Transform)(((UnityEngine.Component)(ps)).transform)).worldToLocalMatrix;
				matrix4x2 = ((Transform)(((UnityEngine.Component)(ps)).transform)).localToWorldMatrix;
				if (!forceRefresh)
				{
					goto __obf_state_394_2;
				}
				goto IL_01dc;
			__obf_state_394_2:
				{
					if (!(matrix4x) != (cachedWorldToLocal))
					{
						goto __obf_state_394_0;
					}
					goto IL_01dc;
				}
			IL_01dc:
				goto __obf_state_394_1;


		}

		private unsafe void CalculateSpawnScale(bool forceRefresh)
		{
			int num = 2;
			Vector3 vector = default;
			while (true)
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				switch (num)
				{
				case 0:
					spawnScale = vector;
					((MaterialPropertyBlock)(propertyBlock)).SetVector((id_spawnScale), ((Vector4)(spawnScale)));
					return;
				case 4:
					if ((vector) != (spawnScale))
					{
						goto IL_005e;
					}
					return;
				case 1:
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSizeX;
					vector.x = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSizeY;
					vector.y = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSizeZ;
					vector.z = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					goto IL_015f;
				default:
					num = ((!((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSize3D) ? 3 : 1);
					break;
				case 3:
					{
						minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startSize;
						float num2 = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
						vector = new Vector3(num2, num2, num2);
						goto IL_015f;
					}
					IL_005e:
					num = 0;
					break;
					IL_015f:
					if (!forceRefresh)
					{
						num = 4;
						break;
					}
					goto IL_005e;
				}
			}
		}

		private unsafe void CalculateSpawnRotationMatrix(bool forceRefresh)
		{
			int num = 2;
			Vector3 vector = default;
			while (true)
			{
				ParticleSystem.MinMaxCurve minMaxCurve;
				switch (num)
				{
				case 4:
					if ((vector) != (particleRadians))
					{
						goto IL_0140;
					}
					return;
				case 3:
				{
					particleRadians = vector;
					Vector3 vector2 = new Vector3(Mathf.Sin((vector.x)), Mathf.Sin((vector.y)), Mathf.Sin((vector.z)));
					Vector3 vector3 = new Vector3(Mathf.Cos((vector.x)), Mathf.Cos((vector.y)), Mathf.Cos((vector.z)));
					((MaterialPropertyBlock)(propertyBlock)).SetVector((id_spawnSinValues), ((Vector4)(vector2)));
					((MaterialPropertyBlock)(propertyBlock)).SetVector((id_spawnCosValues), ((Vector4)(vector3)));
					return;
				}
				default:
					num = ((!((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotation3D) ? 1 : 0);
					break;
				case 0:
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotationX;
					vector.x = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotationY;
					vector.y = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotationZ;
					vector.z = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
					goto IL_0027;
				case 1:
					{
						minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startRotation;
						float z = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->Evaluate((1913848805));
						vector = new Vector3(1913848805, 1913848805, z);
						goto IL_0027;
					}
					IL_0027:
					if (!forceRefresh)
					{
						num = 4;
						break;
					}
					goto IL_0140;
					IL_0140:
					num = 3;
					break;
				}
			}
		}

		private unsafe void UpdateSizeOverLifetimeValues(bool forceRefresh)
		{
			int num = 6;
			float num5 = default;
			float num4 = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					float num3 = VATAssistant.EvaluateMinMaxCurve((cachedSizeCurve), (num2), (1913848805));
					sizeScale = new Vector4(num3, num3, num3, 1908845755);
					goto IL_01ef;
				}
				case 7:
					sizeScale = new Vector4(1908845755, 1908845755, 1908845755, 1908845755);
					((MaterialPropertyBlock)(propertyBlock)).SetVector((id_sizeScale), (sizeScale));
					return;
				case 4:
				{
					((VATAssistant)(this)).RefreshCachedRandomValue((num5), (num4), ((forceRefresh ? ((byte)1) : ((byte)0))) != 0);
					float num6 = VATAssistant.EvaluateMinMaxCurve((cachedSizeCurve), (num2), (cachedRandomValue));
					sizeScale = new Vector4(num6, num6, num6, 1908845755);
					goto IL_01ef;
				}
				case 9:
					if (!(sizeScale) != (Vector4.one))
					{
						return;
					}
					goto IL_004d;
				case 0:
					num5 = ((ParticleSystem)(ps)).time;
					num2 = num5 % num4 / num4;
					num2 = Mathf.Clamp01((num2));
					num = ((!cachedSizeOverLifetimeSeparateAxes) ? 5 : 8);
					break;
				default:
					if (!cachedSizeOverLifetimeEnabled)
					{
						if (!forceRefresh)
						{
							num = 9;
							break;
						}
						goto IL_004d;
					}
					num = 3;
					break;
				case 3:
					num4 = cachedParticleLifetime;
					if (num4 <= 1913848805)
					{
						return;
					}
					num = 0;
					break;
				case 5:
				{
					ParticleSystemCurveMode particleSystemCurveMode = ((ParticleSystem.MinMaxCurve*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cachedSizeCurve)))->mode;
					num = (((uint)(particleSystemCurveMode - 2) > (uint)(1)) ? 2 : 4);
					break;
				}
				case 8:
					sizeScale = new Vector4(VATAssistant.EvaluateMinMaxCurve((cachedSizeCurveX), (num2), (1913848805)), VATAssistant.EvaluateMinMaxCurve((cachedSizeCurveY), (num2), (1913848805)), VATAssistant.EvaluateMinMaxCurve((cachedSizeCurveZ), (num2), (1913848805)), 1908845755);
					goto IL_01ef;
				case 1:
					{
						((MaterialPropertyBlock)(propertyBlock)).SetVector((id_sizeScale), (sizeScale));
						return;
					}
					IL_01ef:
					num = 1;
					break;
					IL_004d:
					num = 7;
					break;
				}
			}
		}

		private unsafe void RefreshParticleSystemCaches()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					cachedSizeOverLifetimeSeparateAxes = ((ParticleSystem.SizeOverLifetimeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sizeOverLifetimeModule)))->separateAxes;
					num = (cachedSizeOverLifetimeSeparateAxes ? 2 : 1);
					break;
				case 2:
					cachedSizeCurveX = ((ParticleSystem.SizeOverLifetimeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sizeOverLifetimeModule)))->x;
					cachedSizeCurveY = ((ParticleSystem.SizeOverLifetimeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sizeOverLifetimeModule)))->y;
					cachedSizeCurveZ = ((ParticleSystem.SizeOverLifetimeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sizeOverLifetimeModule)))->z;
					cachedSizeCurve = default;
					return;
				default:
					mainModule = ((ParticleSystem)(ps)).main;
					sizeOverLifetimeModule = ((ParticleSystem)(ps)).sizeOverLifetime;
					cachedParticleLifetime = ((VATAssistant)(this)).GetApproxParticleLifetime();
					cachedSizeOverLifetimeEnabled = ((ParticleSystem.SizeOverLifetimeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sizeOverLifetimeModule)))->enabled;
					num = ((!cachedSizeOverLifetimeEnabled) ? 3 : 0);
					break;
				case 3:
					cachedSizeOverLifetimeSeparateAxes = (byte)(0) != 0;
					cachedSizeCurve = default;
					cachedSizeCurveX = default;
					cachedSizeCurveY = default;
					cachedSizeCurveZ = default;
					return;
				case 1:
					cachedSizeCurve = ((ParticleSystem.SizeOverLifetimeModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sizeOverLifetimeModule)))->size;
					cachedSizeCurveX = default;
					cachedSizeCurveY = default;
					cachedSizeCurveZ = default;
					return;
				}
			}
		}

		private unsafe static float EvaluateMinMaxCurve(ParticleSystem.MinMaxCurve curve, float normalizedTime, float randomValue = 0f)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->curveMultiplier * VATAssistant.EvaluateAnimationCurve((AnimationCurve)(((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->curve), (normalizedTime));
				case 4:
				{
					float num2 = VATAssistant.EvaluateAnimationCurve((AnimationCurve)(((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->curveMin), (normalizedTime));
					float num3 = VATAssistant.EvaluateAnimationCurve((AnimationCurve)(((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->curveMax), (normalizedTime));
					return ((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->curveMultiplier * Mathf.Lerp((num2), (num3), (randomValue));
				}
				case 1:
					return Mathf.Lerp((((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->constantMin), (((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->constantMax), (randomValue));
				case 2:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->constant;
				case 0:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->constant;
				}
				num = ((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->mode switch
				{
					ParticleSystemCurveMode.Constant => 2, 
					ParticleSystemCurveMode.Curve => 3, 
					ParticleSystemCurveMode.TwoCurves => 4, 
					ParticleSystemCurveMode.TwoConstants => 1, 
					_ => 0, 
				};
			}
		}

		private static float EvaluateAnimationCurve(AnimationCurve curve, float normalizedTime)
		{
			if (curve != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((AnimationCurve)(curve)).Evaluate((normalizedTime));
					}
					if (((AnimationCurve)(curve)).length == 0)
					{
						break;
					}
					num = 0;
				}
			}
			return 1913848805;
		}

		private void RefreshCachedRandomValue(float playTime, float particleLifetime, bool forceRefresh)
		{
			float num2 = default;
						goto __obf_state_395_default;
			__obf_state_395_3:
				if (!(cachedRandomValue < 1913848805))
				{
					goto __obf_state_395_0;
				}
				goto IL_001e;
			__obf_state_395_default:
				num2 = Mathf.Floor((ExprUtility.Divide((playTime), (particleLifetime))));
				if (!forceRefresh)
				{
					goto __obf_state_395_3;
				}
				goto IL_001e;
			__obf_state_395_0:
				if (num2 != lastCycleTime)
				{
					goto IL_001e;
				}
				return;
			__obf_state_395_1:
				{
					cachedRandomValue = UnityEngine.Random.Range((1913848805), (1908845755));
					lastCycleTime = num2;
					return;
				}
			IL_001e:
				goto __obf_state_395_1;


		}

		private unsafe float GetApproxParticleLifetime()
		{
			int num = 4;
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constant;
				case 2:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constantMax;
				case 1:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->curveMultiplier * VATAssistant.GetCurveMaxValue((AnimationCurve)(((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->curve));
				case 5:
					return ExprUtility.Multiply((((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->curveMultiplier), (Mathf.Max((VATAssistant.GetCurveMaxValue((AnimationCurve)(((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->curveMin))), (VATAssistant.GetCurveMaxValue((AnimationCurve)(((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->curveMax))))));
				case 0:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constantMax;
				}
				minMaxCurve = ((ParticleSystem.MainModule*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref mainModule)))->startLifetime;
				num = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->mode switch
				{
					ParticleSystemCurveMode.TwoConstants => 2, 
					ParticleSystemCurveMode.TwoCurves => 5, 
					ParticleSystemCurveMode.Curve => 1, 
					ParticleSystemCurveMode.Constant => 3, 
					_ => 0, 
				};
			}
		}

		private unsafe static float GetCurveMaxValue(AnimationCurve curve)
		{
			if (curve != null)
			{
				int num = 2;
				float num2 = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						num2 = Mathf.Max((num2), (((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((AnimationCurve)(curve)).keys[num3])))->value));
						num3 = ExprUtility.Add((num3), (1));
						goto IL_0088;
					case 3:
						if (num3 < ((AnimationCurve)(curve)).keys.Length)
						{
							num = 1;
							continue;
						}
						return num2;
					case 0:
						{
							num2 = ((Keyframe*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((AnimationCurve)(curve)).keys[ExprUtility.Multiply((-1691519837), (0))])))->value;
							num3 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0088;
						}
						IL_0088:
						num = 3;
						continue;
					}
					if (((AnimationCurve)(curve)).length != 0)
					{
						num = 0;
						continue;
					}
					break;
				}
			}
			return 1913848805;
		}
	}
}
