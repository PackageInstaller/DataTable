namespace Slate
{
	public class DirectorCamera : MonoBehaviour, IDirectableCamera
	{
		public const float DEFAULT_FOCAL_DISTANCE = 0.1f;

		public const float DEFAULT_FOCAL_LENGTH = 0f;

		public const float DEFAULT_FOCAL_APERTURE = 0.1f;

		[SerializeField]
		[HideInInspector]
		private bool _autoHandleActiveState = (byte)(1) != 0;

		[SerializeField]
		[HideInInspector]
		private bool _matchMainWhenActive = (byte)(1) != 0;

		[SerializeField]
		[HideInInspector]
		private bool _setMainWhenActive = (byte)(1) != 0;

		[SerializeField]
		[HideInInspector]
		private bool _ignoreFOVChanges;

		[SerializeField]
		[HideInInspector]
		private bool _dontDestroyOnLoad;

		public const float MAX_DAMP = 3f;

		[CompilerGenerated]
		private static Action<IDirectableCamera> m_onCut;

		[CompilerGenerated]
		private static Action m_onActivate;

		[CompilerGenerated]
		private static Action m_onDeactivate;

		private static DirectorCamera _current;

		private static Camera _cam;

		private static IDirectableCamera lastTargetShot;

		private static float noiseTimer;

		private static Vector3 noisePosOffset;

		private static Vector3 noiseRotOffset;

		private static Vector3 noiseTargetPosOffset;

		private static Vector3 noiseTargetRotOffset;

		private static Vector3 noiseCamPosVel;

		private static Vector3 noiseCamRotVel;

		public static DirectorCamera current
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						_current = UnityEngine.Object.FindObjectOfType<DirectorCamera>();
						if ((UnityEngine.Object)(_current) == (UnityEngine.Object)(null))
						{
							num = 1;
							continue;
						}
						break;
					default:
						if ((UnityEngine.Object)(_current) == (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						break;
					case 1:
						_current = ((GameObject)(new GameObject("★ Director Camera Root"))).AddComponent<DirectorCamera>();
						((Camera)(((DirectorCamera)(_current)).cam)).nearClipPlane = (755033775);
						((Camera)(((DirectorCamera)(_current)).cam)).farClipPlane = (474423589);
						DirectorCamera.AttachToDialogueSystemsRoot((DirectorCamera)(_current));
						break;
					}
					break;
				}
				return _current;
			}
		}

		public Camera cam
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						_cam = ((UnityEngine.Component)(this)).GetComponentInChildren<Camera>((((byte)(1))) != 0);
						if ((UnityEngine.Object)(_cam) == (UnityEngine.Object)(null))
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						_cam = ((DirectorCamera)(this)).CreateRenderCamera();
						break;
					default:
						if ((UnityEngine.Object)(_cam) == (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
				return _cam;
			}
		}

		public Vector3 position
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(DirectorCamera.current)).transform)).position;
			}
			set
			{
				((Transform)(((UnityEngine.Component)(DirectorCamera.current)).transform)).position = (value);
			}
		}

		public Quaternion rotation
		{
			get
			{
				return ((Transform)(((UnityEngine.Component)(DirectorCamera.current)).transform)).rotation;
			}
			set
			{
				((Transform)(((UnityEngine.Component)(DirectorCamera.current)).transform)).rotation = (value);
			}
		}

		public float fieldOfView
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Camera)(((DirectorCamera)(this)).cam)).fieldOfView;
					case 1:
						return ((Camera)(((DirectorCamera)(this)).cam)).orthographicSize;
					}
					num = ((!((Camera)(((DirectorCamera)(this)).cam)).orthographic) ? 0 : 1);
				}
			}
			set
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!DirectorCamera.ignoreFOVChanges)
						{
							break;
						}
						return;
					case 0:
						((Camera)(((DirectorCamera)(this)).cam)).fieldOfView = (value);
						((Camera)(((DirectorCamera)(this)).cam)).orthographicSize = (value);
						return;
					}
					num = 0;
				}
			}
		}

		public float focalDistance { get; set; }

		public float focalLength { get; set; }

		public float focalAperture { get; set; }

		public static bool matchMainWhenActive
		{
			get
			{
				return DirectorCamera.current._matchMainWhenActive;
			}
			set
			{
				DirectorCamera.current._matchMainWhenActive = value;
			}
		}

		public static bool setMainWhenActive
		{
			get
			{
				return DirectorCamera.current._setMainWhenActive;
			}
			set
			{
				DirectorCamera.current._setMainWhenActive = value;
			}
		}

		public static bool autoHandleActiveState
		{
			get
			{
				return DirectorCamera.current._autoHandleActiveState;
			}
			set
			{
				DirectorCamera.current._autoHandleActiveState = value;
			}
		}

		public static bool ignoreFOVChanges
		{
			get
			{
				return DirectorCamera.current._ignoreFOVChanges;
			}
			set
			{
				DirectorCamera.current._ignoreFOVChanges = value;
			}
		}

		public static bool dontDestroyOnLoad
		{
			get
			{
				return DirectorCamera.current._dontDestroyOnLoad;
			}
			set
			{
				DirectorCamera.current._dontDestroyOnLoad = value;
			}
		}

		public static Camera renderCamera => ((DirectorCamera)(DirectorCamera.current)).cam;

		public static GameCamera gameCamera { get; set; }

		public static bool isEnabled { get; private set; }

		public static event Action<IDirectableCamera> onCut
		{
			[CompilerGenerated]
			add
			{
				Action<IDirectableCamera> action = DirectorCamera.m_onCut;
				while (true)
				{
					switch (0)
					{
					}
					Action<IDirectableCamera> action2 = action;
					Action<IDirectableCamera> value2 = (Action<IDirectableCamera>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref DirectorCamera.m_onCut, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<IDirectableCamera> action = DirectorCamera.m_onCut;
				while (true)
				{
					switch (0)
					{
					}
					Action<IDirectableCamera> action2 = action;
					Action<IDirectableCamera> value2 = (Action<IDirectableCamera>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref DirectorCamera.m_onCut, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public static event Action onActivate
		{
			[CompilerGenerated]
			add
			{
				Action action = DirectorCamera.m_onActivate;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref DirectorCamera.m_onActivate, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = DirectorCamera.m_onActivate;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref DirectorCamera.m_onActivate, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public static event Action onDeactivate
		{
			[CompilerGenerated]
			add
			{
				Action action = DirectorCamera.m_onDeactivate;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref DirectorCamera.m_onDeactivate, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = DirectorCamera.m_onDeactivate;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref DirectorCamera.m_onDeactivate, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		private void Awake()
		{
						goto __obf_state_275_default;
			__obf_state_275_4:
				UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject));
				goto IL_0059;
			__obf_state_275_2:
				if ((UnityEngine.Object)(_current) != (UnityEngine.Object)(this))
				{
					goto __obf_state_275_0;
				}
				goto IL_0071;
			__obf_state_275_1:
				_current = this;
				if (DirectorCamera.dontDestroyOnLoad)
				{
					goto __obf_state_275_4;
				}
				goto IL_0059;
			__obf_state_275_default:
				if ((UnityEngine.Object)(_current) != (UnityEngine.Object)(null))
				{
					goto __obf_state_275_2;
				}
				goto IL_0071;
			__obf_state_275_0:
				DirectorCamera.DestroyGameObjectSafe((GameObject)(((UnityEngine.Component)(this)).gameObject));
				return;
			__obf_state_275_3:
				{
					DirectorCamera.Disable();
					return;
				}
			IL_0071:
				goto __obf_state_275_1;
			IL_0059:
				goto __obf_state_275_3;


		}

		private static void AttachToDialogueSystemsRoot(DirectorCamera directorCamera)
		{
			Transform transform = default;
						goto __obf_state_276_default;
			__obf_state_276_default:
				if ((UnityEngine.Object)(directorCamera) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_276_0;
			__obf_state_276_0:
				transform = DialogueManager.Systems;
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_276_2;
				}
				return;
			__obf_state_276_2:
				if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(directorCamera)).transform)).parent) != (UnityEngine.Object)(transform))
				{
					goto __obf_state_276_3;
				}
				return;
			__obf_state_276_3:
				((Transform)(((UnityEngine.Component)(directorCamera)).transform)).SetParent((Transform)(transform), (((byte)(1))) != 0);
				return;


		}

		public static void DestroyCurrent()
		{
			int num = 0;
			DirectorCamera directorCamera = default;
			while (true)
			{
				switch (num)
				{
				default:
					directorCamera = _current;
					if ((UnityEngine.Object)(directorCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					_current = null;
					_cam = null;
					lastTargetShot = null;
					DirectorCamera.DestroyGameObjectSafe((GameObject)(((UnityEngine.Component)(directorCamera)).gameObject));
					return;
				}
				num = 1;
			}
		}

		private static void DestroyGameObjectSafe(GameObject target)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					UnityEngine.Object.Destroy((UnityEngine.Object)(target));
					return;
				}
				num = 0;
			}
		}

		private Camera CreateRenderCamera()
		{
			_cam = ((GameObject)(new GameObject("Render Camera"))).AddComponent<Camera>();
			((GameObject)(((UnityEngine.Component)(_cam)).gameObject)).AddComponent<AudioListener>();
			((GameObject)(((UnityEngine.Component)(_cam)).gameObject)).AddComponent<FlareLayer>();
			((Transform)(((UnityEngine.Component)(_cam)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
			return _cam;
		}

		public static void Enable()
		{
		}

		public static void Disable()
		{
			if (DirectorCamera.m_onDeactivate != null)
			{
				DirectorCamera.m_onDeactivate();
			}
						goto __obf_state_277_default;
			__obf_state_277_default:
				if (DirectorCamera.autoHandleActiveState)
				{
					goto __obf_state_277_6;
				}
				goto IL_0135;
			__obf_state_277_2:
				((GameObject)(((UnityEngine.Component)(DirectorCamera.renderCamera)).gameObject)).tag = (string)("Untagged");
				goto IL_00de;
			__obf_state_277_1:
				((GameObject)(((UnityEngine.Component)(DirectorCamera.gameCamera)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_012a;
			__obf_state_277_6:
				((GameObject)(((UnityEngine.Component)(DirectorCamera.renderCamera)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				goto IL_0135;
			__obf_state_277_3:
				if (DirectorCamera.setMainWhenActive)
				{
					goto __obf_state_277_2;
				}
				goto IL_00de;
			__obf_state_277_4:
				if ((UnityEngine.Object)(DirectorCamera.gameCamera) != (UnityEngine.Object)(null))
				{
					goto __obf_state_277_1;
				}
				goto IL_012a;
			__obf_state_277_5:
				{
					DirectorCamera.isEnabled = (((byte)(0))) != 0;
					return;
				}
			IL_0135:
				goto __obf_state_277_3;
			IL_012a:
				goto __obf_state_277_5;
			IL_00de:
				goto __obf_state_277_4;


		}

		public static void Update(IDirectableCamera source, IDirectableCamera target, EaseType interpolation, float weight, float damping = 0f)
		{
			int num;
			if (source == null)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_0431;
			IL_058f:
			num = 16;
			goto IL_000c;
			IL_000c:
			int num18 = default;
			int num28 = default;
			int num8 = default;
			int num29 = default;
			int num22 = default;
			Vector3 vector = default;
			Quaternion quaternion3 = default;
			float num23 = default;
			float num24 = default;
			float num25 = default;
			float num26 = default;
			int num14 = default;
			int num11 = default;
			int num3 = default;
			float num5 = default;
			int num6 = default;
			float num15 = default;
			int num16 = default;
			IDirectableCamera directableCamera3 = default;
			Quaternion quaternion2 = default;
			int num20 = default;
			float num30 = default;
			int num31 = default;
			float num32 = default;
			int num33 = default;
			Vector3 vector3 = default;
			int num34 = default;
			while (true)
			{
				int num17;
				float num19;
				int num27;
				Vector3 vector2;
				int num7;
				float num9;
				int num21;
				int num13;
				Quaternion quaternion;
				IDirectableCamera directableCamera2;
				int num10;
				float num12;
				int num2;
				float num4;
				switch (num)
				{
				case 17:
					num17 = num18;
					num19 = ((IDirectableCamera)(target)).focalLength;
					goto IL_06bc;
				case 8:
					num27 = num28;
					vector2 = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (((IDirectableCamera)(source)).position), (((IDirectableCamera)(target)).position), (weight));
					goto IL_060c;
				case 22:
					num7 = num8;
					num9 = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (((IDirectableCamera)(source)).focalDistance), (((IDirectableCamera)(target)).focalDistance), (weight));
					goto IL_0690;
				case 0:
					DirectorCamera.m_onCut(target);
					goto IL_04b6;
				case 7:
					if (num29 != 0 && DirectorCamera.m_onCut != null)
					{
						num = 0;
						continue;
					}
					goto IL_04b6;
				case 21:
					break;
				case 15:
					num21 = num22;
					((DirectorCamera)(DirectorCamera.current)).position = (Vector3.Lerp((((DirectorCamera)(DirectorCamera.current)).position), (vector), (Time.deltaTime * (-875652431 / damping))));
					((DirectorCamera)(DirectorCamera.current)).rotation = (Quaternion.Lerp((((DirectorCamera)(DirectorCamera.current)).rotation), (quaternion3), (Time.deltaTime * (-875652431 / damping))));
					((DirectorCamera)(DirectorCamera.current)).fieldOfView = (Mathf.Lerp((((DirectorCamera)(DirectorCamera.current)).fieldOfView), (num23), (Time.deltaTime * (-875652431 / damping))));
					((DirectorCamera)(DirectorCamera.current)).focalDistance = (Mathf.Lerp((((DirectorCamera)(DirectorCamera.current)).focalDistance), (num24), (ExprUtility.Multiply((Time.deltaTime), (ExprUtility.Divide((-875652431), (damping)))))));
					((DirectorCamera)(DirectorCamera.current)).focalLength = (Mathf.Lerp((((DirectorCamera)(DirectorCamera.current)).focalLength), (num25), (Time.deltaTime * ExprUtility.Divide((-875652431), (damping)))));
					((DirectorCamera)(DirectorCamera.current)).focalAperture = (Mathf.Lerp((((DirectorCamera)(DirectorCamera.current)).focalAperture), (num26), (Time.deltaTime * (-875652431 / damping))));
					goto IL_0722;
				case 18:
					num27 = num28;
					vector2 = ((IDirectableCamera)(target)).position;
					goto IL_060c;
				case 12:
					num21 = num22;
					((DirectorCamera)(DirectorCamera.current)).position = (vector);
					((DirectorCamera)(DirectorCamera.current)).rotation = (quaternion3);
					((DirectorCamera)(DirectorCamera.current)).fieldOfView = (num23);
					((DirectorCamera)(DirectorCamera.current)).focalDistance = (num24);
					((DirectorCamera)(DirectorCamera.current)).focalLength = (num25);
					((DirectorCamera)(DirectorCamera.current)).focalAperture = (num26);
					goto IL_0722;
				case 23:
					num13 = num14;
					quaternion = ((IDirectableCamera)(target)).rotation;
					goto IL_0638;
				case 5:
					goto end_IL_000c;
				case 14:
					goto IL_03d1;
				case 24:
					goto IL_03e6;
				case 2:
					goto IL_03fc;
				case 25:
				{
					IDirectableCamera directableCamera = DirectorCamera.gameCamera;
					directableCamera2 = directableCamera;
					goto IL_05e2;
				}
				case 9:
					goto IL_0420;
				case 4:
					num17 = num18;
					num19 = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (((IDirectableCamera)(source)).focalLength), (((IDirectableCamera)(target)).focalLength), (weight));
					goto IL_06bc;
				case 27:
					num10 = num11;
					num12 = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (((IDirectableCamera)(source)).focalAperture), (((IDirectableCamera)(target)).focalAperture), (weight));
					goto IL_06e8;
				case 19:
					goto IL_048e;
				case 13:
					goto IL_04a3;
				case 26:
					num13 = num14;
					quaternion = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (((IDirectableCamera)(source)).rotation), (((IDirectableCamera)(target)).rotation), (weight));
					goto IL_0638;
				case 20:
					goto IL_0502;
				default:
					goto IL_0517;
				case 3:
					num10 = num11;
					num12 = ((IDirectableCamera)(target)).focalAperture;
					goto IL_06e8;
				case 16:
					goto IL_0548;
				case 28:
					num7 = num8;
					num9 = ((IDirectableCamera)(target)).focalDistance;
					goto IL_0690;
				case 10:
				{
					IDirectableCamera directableCamera = DirectorCamera.current;
					directableCamera2 = directableCamera;
					goto IL_05e2;
				}
				case 6:
					num2 = num3;
					num4 = ((IDirectableCamera)(target)).fieldOfView;
					goto IL_0664;
				case 29:
					num2 = num3;
					num4 = Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (((IDirectableCamera)(source)).fieldOfView), (((IDirectableCamera)(target)).fieldOfView), (weight));
					goto IL_0664;
				case 11:
					{
						lastTargetShot = target;
						return;
					}
					IL_0664:
					num5 = num4;
					num6 = num2;
					num = 21;
					continue;
					IL_06e8:
					num15 = num12;
					num16 = num10;
					num = 9;
					continue;
					IL_05e2:
					directableCamera3 = directableCamera2;
					num = 5;
					continue;
					IL_0638:
					quaternion2 = quaternion;
					num20 = num13;
					num = 19;
					continue;
					IL_0722:
					num29 = num21;
					num = 7;
					continue;
					IL_06bc:
					num30 = num19;
					num31 = num17;
					num = 24;
					continue;
					IL_04b6:
					num = 11;
					continue;
					IL_0690:
					num32 = num9;
					num33 = num7;
					num = 20;
					continue;
					IL_060c:
					vector3 = vector2;
					num34 = num27;
					num = 14;
					continue;
				}
				int num35 = num6;
				num23 = num5;
				if (!(weight < 1908845755))
				{
					num8 = num35;
					num = 28;
				}
				else
				{
					num8 = num35;
					num = 22;
				}
				continue;
				IL_0548:
				bool flag = ((target == lastTargetShot) ? 1 : 0) == 0;
				if (!(weight < 1908845755))
				{
					num28 = (flag ? 1 : 0);
					num = 18;
				}
				else
				{
					num28 = (flag ? 1 : 0);
					num = 8;
				}
				continue;
				IL_04a3:
				int num36 = num22;
				if (damping > 1913848805)
				{
					num22 = num36;
					num = 15;
					continue;
				}
				goto IL_0714;
				IL_03d1:
				int num37 = num34;
				vector = vector3;
				if (!(weight < 1908845755))
				{
					num14 = num37;
					num = 23;
				}
				else
				{
					num14 = num37;
					num = 26;
				}
				continue;
				IL_0517:
				num = ((UnityEngine.Object)(DirectorCamera.gameCamera) != (UnityEngine.Object)(null) ? 25 : 10);
				continue;
				IL_0420:
				num36 = num16;
				num26 = num15;
				if (num36 == 0)
				{
					num22 = num36;
					num = 13;
					continue;
				}
				goto IL_0714;
				IL_048e:
				int num38 = num20;
				quaternion3 = quaternion2;
				if (!(weight < 1908845755))
				{
					num3 = num38;
					num = 6;
				}
				else
				{
					num3 = num38;
					num = 29;
				}
				continue;
				IL_0502:
				int num39 = num33;
				num24 = num32;
				if (!(weight < 1908845755))
				{
					num18 = num39;
					num = 17;
				}
				else
				{
					num18 = num39;
					num = 4;
				}
				continue;
				IL_0714:
				num22 = num36;
				num = 12;
				continue;
				IL_03e6:
				int num40 = num31;
				num25 = num30;
				if (!(weight < 1908845755))
				{
					num11 = num40;
					num = 3;
				}
				else
				{
					num11 = num40;
					num = 27;
				}
				continue;
				end_IL_000c:
				break;
			}
			source = directableCamera3;
			goto IL_0431;
			IL_0431:
			if (target == null)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_058f;
			IL_03fc:
			target = DirectorCamera.current;
			goto IL_058f;
		}

		public unsafe static void ApplyNoise(float magnitude, float weight)
		{
			float num3 = default;
			float num4 = default;
			float num2 = default;
						goto __obf_state_278_default;
			__obf_state_278_default:
				num3 = Mathf.Lerp((-300083321), (-1116974225), (magnitude));
				num4 = Mathf.Lerp((-2146324607), (-649406715), (magnitude));
				num2 = Mathf.Lerp((-875652431), (1908845755), (magnitude));
				if (noiseTimer <= 1913848805)
				{
					goto __obf_state_278_0;
				}
				goto IL_0022;
			__obf_state_278_0:
				noiseTimer = UnityEngine.Random.Range((-300083321), (-1530698754));
				noiseTargetPosOffset = (UnityEngine.Random.insideUnitSphere) * (num3);
				noiseTargetRotOffset = (UnityEngine.Random.insideUnitSphere) * (num4);
				goto IL_0022;
			__obf_state_278_2:
				{
					noiseTimer = ExprUtility.Subtract((noiseTimer), (Time.deltaTime));
					noisePosOffset = Vector3.SmoothDamp((noisePosOffset), (noiseTargetPosOffset), ref noiseCamPosVel, (num2));
					noiseRotOffset = Vector3.SmoothDamp((noiseRotOffset), (noiseTargetRotOffset), ref noiseCamRotVel, (num2));
					((Transform)(((UnityEngine.Component)(DirectorCamera.renderCamera)).transform)).localPosition = (Vector3.Lerp((Vector3.zero), (noisePosOffset), (weight)));
					Slate.UnityObjectUtility.SetLocalEulerAngles((Transform)(((UnityEngine.Component)(DirectorCamera.renderCamera)).transform), (Vector3.Lerp((Vector3.zero), (noiseRotOffset), (weight))));
					return;
				}
			IL_0022:
				goto __obf_state_278_2;


		}

		GameObject IDirectableCamera.get_gameObject()
		{
			return ((UnityEngine.Component)(this)).gameObject;
		}
	}
}
