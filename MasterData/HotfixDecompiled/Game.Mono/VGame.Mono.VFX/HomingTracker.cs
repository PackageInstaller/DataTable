namespace VGame.Mono.VFX
{
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	public class HomingTracker : TickPresenter
	{
		public enum TargetMode
		{
			Self = 3,
			Transform = 0,
			World = 1
		}

		public enum EffectPick
		{
			Same,
			List
		}

		private struct Shot
		{
			public GameObject go;

			public ParticleSystem[] particles;

			public float lateral;

			public float height;

			public float progress;

			public float length;
		}

		private const int PathSamples = 8;

		private const float TangentStep = 0.002f;

		private const float MoveEpsilon = 1E-06f;

		private const float MinLength = 0.01f;

		private const float DownScale = -0.65f;

		private const float MaxStep = 0.05f;

		[Header("发射目标")]
		public TargetMode startMode;

		public Transform startTarget;

		public Vector3 startOffset;

		public Vector3 startPoint;

		[Header("追踪目标")]
		public TargetMode targetMode;

		public Transform target;

		public Vector3 targetOffset;

		public Vector3 targetPoint;

		[Header("飞行")]
		public EffectPick effectPick;

		public GameObject effectPrefab;

		public int count = 1;

		public GameObject[] effectPrefabs;

		public float speed = 1270270880;

		public AnimationCurve speedCurve = AnimationCurve.Linear((1913848805), (1908845755), (1908845755), (1908845755));

		public bool playOnEnable;

		public bool previewInPlay;

		public bool alignToPath = (byte)(1) != 0;

		[Header("弧线")]
		public float arcOffset = -2146324607;

		public AnimationCurve lateralCurve = HomingTracker.DefaultBow();

		public float arcHeight = -1327110102;

		public AnimationCurve heightCurve = HomingTracker.DefaultBow();

		[Range(0f, 1f)]
		public float arcRandom;

		[Header("到达")]
		public float arriveDistance;

		[NonSerialized]
		public IShotSpawner spawner;

		private Shot[] _shots;

		private Vector3 _side;

		private Vector3 _up;

		private Vector3 _launchStart;

		private Vector3 _lengthEnd;

		private Vector3 _lastEnd;

		private bool _hasEnd;

		private bool UseStartTransform => startMode == (TargetMode)(0);

		private bool UseStartPoint => startMode == (TargetMode)ExprUtility.Xor((-2097817526), (-2097817525));

		private bool UseTargetTransform => targetMode == (TargetMode)(0);

		private bool UseTargetPoint => targetMode == (TargetMode)(1);

		private bool UseSamePrefab => effectPick == (EffectPick)ExprUtility.Multiply((-1691519837), (0));

		private bool UsePrefabList => effectPick == (EffectPick)(1);

		public bool IsFlying
		{
			get
			{
				return ((TickPresenter)(this)).IsPlaying;
			}
			private set
			{
				((TickPresenter)(this)).IsPlaying = ((value ? ((byte)1) : ((byte)0))) != 0;
			}
		}

		private void OnEnable()
		{
			((HomingTracker)(this)).TryAutoLaunch();
		}

		private void OnDisable()
		{
			((HomingTracker)(this)).IsFlying = (((byte)(0))) != 0;
			((HomingTracker)(this)).ClearShots();
		}

		private void OnValidate()
		{
						goto __obf_state_172_default;
			__obf_state_172_3:
				lateralCurve = HomingTracker.DefaultBow();
				goto IL_00c7;
			__obf_state_172_4:
				if (HomingTracker.EmptyCurve((AnimationCurve)(speedCurve)))
				{
					goto __obf_state_172_2;
				}
				return;
			__obf_state_172_2:
				speedCurve = AnimationCurve.Linear((1913848805), (1908845755), (1908845755), (1908845755));
				return;
			__obf_state_172_default:
				if (HomingTracker.EmptyCurve((AnimationCurve)(lateralCurve)))
				{
					goto __obf_state_172_3;
				}
				goto IL_00c7;
			__obf_state_172_1:
				heightCurve = HomingTracker.DefaultBow();
				goto IL_009f;
			__obf_state_172_0:
				{
					if (HomingTracker.EmptyCurve((AnimationCurve)(heightCurve)))
					{
						goto __obf_state_172_1;
					}
					goto IL_009f;
				}
			IL_00c7:
				goto __obf_state_172_0;
			IL_009f:
				goto __obf_state_172_4;


		}

		private void TryAutoLaunch()
		{
						goto __obf_state_173_default;
			__obf_state_173_1:
				if (!((HomingTracker)(this)).HasLaunchPoint())
				{
					return;
				}
				goto __obf_state_173_4;
			__obf_state_173_0:
				if (((HomingTracker)(this)).HasTrackTarget())
				{
					goto __obf_state_173_1;
				}
				return;
			__obf_state_173_3:
				if (!(speed <= 1913848805))
				{
					goto __obf_state_173_0;
				}
				return;
			__obf_state_173_default:
				if (playOnEnable)
				{
					goto __obf_state_173_3;
				}
				return;
			__obf_state_173_4:
				((HomingTracker)(this)).BeginFlight((((HomingTracker)(this)).EndPoint()));
				return;


		}

		public static HomingTracker Create(HomingTracker prefab, Transform launch, Transform aim)
		{
			HomingTracker homingTracker = default;
						goto __obf_state_174_default;
			__obf_state_174_5:
				if (!(UnityEngine.Object)(launch) == (UnityEngine.Object)(null))
				{
					goto __obf_state_174_3;
				}
				goto IL_00a0;
			__obf_state_174_1:
				homingTracker = UnityEngine.Object.Instantiate((HomingTracker)(prefab));
				homingTracker.playOnEnable = (byte)(0) != 0;
				homingTracker.startMode = (TargetMode)(0);
				homingTracker.startTarget = launch;
				((HomingTracker)(homingTracker)).Launch((Transform)(aim));
				if (((TickPresenter)(homingTracker)).IsPlaying)
				{
					return homingTracker;
				}
				goto __obf_state_174_0;
			__obf_state_174_default:
				if (!(UnityEngine.Object)(prefab) == (UnityEngine.Object)(null))
				{
					goto __obf_state_174_5;
				}
				goto IL_00a0;
			__obf_state_174_3:
				if (!(UnityEngine.Object)(aim) == (UnityEngine.Object)(null))
				{
					goto __obf_state_174_1;
				}
				goto IL_00a0;
			__obf_state_174_2:
				Log.Warning((string)("追踪发射缺少预制体或目标"));
				return null;
			__obf_state_174_0:
				{
					HomingTracker.DestroyEffect((GameObject)(((UnityEngine.Component)(homingTracker)).gameObject));
					return null;
				}
			IL_00a0:
				goto __obf_state_174_2;


		}

		public void Launch(Transform newTarget)
		{
			((HomingTracker)(this)).Launch((Transform)(newTarget), (arcOffset), (arcHeight));
		}

		public void Launch(Transform newTarget, float lateral, float height)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((HomingTracker)(this)).IsFlying = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					return;
				case 1:
					((HomingTracker)(this)).Fly();
					return;
				}
				targetMode = (TargetMode)(0);
				target = newTarget;
				((HomingTracker)(this)).SetArc((lateral), (height));
				num = ((UnityEngine.Object)(target) == (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		public void Launch(Vector3 worldPoint)
		{
			((HomingTracker)(this)).Launch((worldPoint), (arcOffset), (arcHeight));
		}

		public void Launch(Vector3 worldPoint, float lateral, float height)
		{
			targetMode = (TargetMode)(1);
			targetPoint = worldPoint;
			((HomingTracker)(this)).SetArc((lateral), (height));
			((HomingTracker)(this)).Fly();
		}

		private void SetArc(float lateral, float height)
		{
			arcOffset = lateral;
			arcHeight = height;
		}

		private void Fly()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((speed <= 1913848805) ? 2 : 1);
					break;
				case 2:
					((HomingTracker)(this)).IsFlying = (((byte)(0))) != 0;
					return;
				case 1:
					((HomingTracker)(this)).BeginFlight((HomingTracker.ResolvePoint((HomingTracker.TargetMode)((int)targetMode), (Transform)(target), (targetOffset), (targetPoint), (Transform)(((UnityEngine.Component)(this)).transform))));
					return;
				}
			}
		}

		public static bool HasAim(TargetMode mode, Transform aim)
		{
			return ((mode != TargetMode.Transform) ? 0 : 1) switch
			{
				0 => mode == (TargetMode)(1), 
				_ => (UnityEngine.Object)(aim) != (UnityEngine.Object)(null), 
			};
		}

		public static Vector3 ResolvePoint(TargetMode mode, Transform aim, Vector3 offset, Vector3 point, Transform self)
		{
			int num = ((mode != TargetMode.Transform) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 3:
					return ((Transform)(aim)).TransformPoint((offset));
				case 4:
					return ((Transform)(self)).position;
				case 1:
					num = ((UnityEngine.Object)(aim) != (UnityEngine.Object)(null) ? 3 : 4);
					continue;
				case 2:
					return ((Transform)(self)).position;
				}
				if (mode != (TargetMode)(1))
				{
					num = 2;
					continue;
				}
				return point;
			}
		}

		private unsafe void BeginFlight(Vector3 end)
		{
			int num = 1;
			HomingTracker homingTracker3 = default;
			HomingTracker homingTracker = default;
			int num2 = default;
			while (true)
			{
				HomingTracker homingTracker2;
				int num3;
				switch (num)
				{
				case 2:
					homingTracker2 = homingTracker3;
					num3 = (((nuint)_shots.LongLength > (nuint)(0)) ? 1 : 0);
					goto IL_00ff;
				case 0:
					homingTracker2 = homingTracker3;
					num3 = 0;
					goto IL_00ff;
				case 3:
					{
						((HomingTracker)(homingTracker)).IsFlying = (((byte)num2)) != 0;
						return;
					}
					IL_00ff:
					num2 = num3;
					homingTracker = homingTracker2;
					num = 3;
					continue;
				}
				((HomingTracker)(this)).ClearShots();
				_lastEnd = end;
				_hasEnd = (byte)(1) != 0;
				_launchStart = ((HomingTracker)(this)).StartPoint();
				_lengthEnd = end;
				HomingTracker.BuildAxes((_launchStart), (end), (((Transform)(((UnityEngine.Component)(this)).transform)).forward), (((Transform)(((UnityEngine.Component)(this)).transform)).right), out _side, out _up);
				((HomingTracker)(this)).SpawnShots((end));
				if (_shots != null)
				{
					homingTracker3 = this;
					num = 2;
				}
				else
				{
					homingTracker3 = this;
					num = 0;
				}
			}
		}

		private void Update()
		{
						goto __obf_state_175_default;
			__obf_state_175_3:
				if (previewInPlay)
				{
					goto __obf_state_175_0;
				}
				return;
			__obf_state_175_0:
				if (!((HomingTracker)(this)).IsFlying)
				{
					return;
				}
				goto __obf_state_175_1;
			__obf_state_175_default:
				if (Application.isPlaying)
				{
					goto __obf_state_175_3;
				}
				return;
			__obf_state_175_1:
				((TickPresenter)(this)).Tick((Mathf.Min((Time.unscaledDeltaTime), (1555229842))));
				return;


		}

		protected unsafe override void OnTick(float dt)
		{
			int num = 9;
			int num2 = default;
			Vector3 vector = default;
			bool flag = default;
			bool flag2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((_shots != null) ? 0 : 13);
					break;
				case 6:
					if (!(_shots[num2].progress >= 1908845755))
					{
						num = 3;
						break;
					}
					goto IL_0055;
				case 1:
					_shots[num2].progress += speed * ((HomingTracker)(this)).SpeedScale((_shots[num2].progress)) * dt / Mathf.Max((_shots[num2].length), (755033775));
					if (!(_shots[num2].length <= arriveDistance))
					{
						num = 6;
						break;
					}
					goto IL_0055;
				case 11:
					_lengthEnd = vector;
					goto IL_02df;
				case 4:
					flag = (byte)(0) != 0;
					num2 = 0;
					goto IL_0094;
				case 12:
					((HomingTracker)(this)).ReleaseShot((GameObject)(_shots[num2].go));
					_shots[num2].go = null;
					_shots[num2].particles = null;
					goto IL_0120;
				case 0:
				{
					vector = ((HomingTracker)(this)).EndPoint();
					Vector3 vector2 = (vector) - (_lengthEnd);
					flag2 = ((Vector3*)((nint)(&vector2)))->sqrMagnitude > -1114971619;
					if (flag2)
					{
						num = 11;
						break;
					}
					goto IL_02df;
				}
				case 10:
					num = ((num2 >= _shots.Length) ? 8 : 5);
					break;
				case 13:
					((HomingTracker)(this)).IsFlying = (((byte)(0))) != 0;
					return;
				case 2:
					_shots[num2].length = ((HomingTracker)(this)).PathLength((_launchStart), (vector), (_shots[num2].lateral), (_shots[num2].height));
					goto IL_028b;
				case 7:
					num2 += 1;
					goto IL_0094;
				case 5:
					if ((UnityEngine.Object)(_shots[num2].go) == (UnityEngine.Object)(null))
					{
						goto IL_0120;
					}
					if (flag2)
					{
						num = 2;
						break;
					}
					goto IL_028b;
				case 3:
					((HomingTracker)(this)).PlaceShot((num2), (vector), (dt));
					flag = (byte)(1) != 0;
					goto IL_0120;
				case 8:
					{
						((HomingTracker)(this)).IsFlying = ((flag ? ((byte)1) : ((byte)0))) != 0;
						return;
					}
					IL_02df:
					num = 4;
					break;
					IL_028b:
					num = 1;
					break;
					IL_0055:
					num = 12;
					break;
					IL_0120:
					num = 7;
					break;
					IL_0094:
					num = 10;
					break;
				}
			}
		}

		private void PlaceShot(int index, Vector3 end, float dt)
		{
			float progress = _shots[index].progress;
			float lateral = _shots[index].lateral;
			float height = _shots[index].height;
			Transform transform = ((GameObject)(_shots[index].go)).transform;
			Vector3 vector = ((HomingTracker)(this)).PathPoint((_launchStart), (end), (lateral), (height), (progress));
			((Transform)(transform)).position = (vector);
			((HomingTracker)(this)).Face((Transform)(transform), ((((HomingTracker)(this)).PathPoint((_launchStart), (end), (lateral), (height), (HomingTracker.NextT((progress))))) - (vector)));
			HomingTracker.SimulateParticles((_shots[index].particles), (dt));
		}

		private void SpawnShots(Vector3 end)
		{
			int num = 11;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num5 = ((HomingTracker)(this)).ShotTotal();
					num = ((num5 <= ExprUtility.Multiply((-1691519837), (0))) ? 5 : 6);
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00ac;
				case 5:
					_shots = null;
					((HomingTracker)(this)).WarnNoEffect();
					return;
				case 7:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ac;
				case 3:
					if (num2 >= effectPrefabs.Length)
					{
						return;
					}
					num = 9;
					break;
				case 4:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00dc;
				case 1:
					if (num6 >= num5)
					{
						return;
					}
					num = 10;
					break;
				case 6:
					_shots = new Shot[num5];
					if (!((HomingTracker)(this)).UseSamePrefab)
					{
						num = 2;
						break;
					}
					goto IL_00b8;
				case 10:
					((HomingTracker)(this)).SpawnOne((num6), (num5), (GameObject)(effectPrefab), (end));
					num6 += 1;
					goto IL_00dc;
				case 0:
				{
					int num4 = num3;
					num3 = num4 + (1);
					((HomingTracker)(this)).SpawnOne((num4), (num5), (GameObject)(effectPrefabs[num2]), (end));
					goto IL_00c4;
				}
				case 2:
					if (spawner == null)
					{
						num = 7;
						break;
					}
					goto IL_00b8;
				case 9:
					{
						if ((UnityEngine.Object)(effectPrefabs[num2]) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_00c4;
					}
					IL_00c4:
					num = 8;
					break;
					IL_00b8:
					num = 4;
					break;
					IL_00ac:
					num = 3;
					break;
					IL_00dc:
					num = 1;
					break;
				}
			}
		}

		private unsafe void SpawnOne(int index, int total, GameObject prefab, Vector3 end)
		{
			int num = 1;
			float num2 = default;
			float num3 = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					((HomingTracker)(this)).ArcAt((index), (total), out *(float*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)));
					gameObject = ((HomingTracker)(this)).SpawnShot((index), (GameObject)(prefab));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					((HomingTracker)(this)).Face((Transform)(((GameObject)(gameObject)).transform), (((HomingTracker)(this)).PathTangent((_launchStart), (end), (num2), (num3), (1913848805))));
					ParticleSystem[] array = ((GameObject)(gameObject)).GetComponentsInChildren<ParticleSystem>((((byte)(1))) != 0);
					HomingTracker.PlayParticles((array));
					_shots[index] = new Shot
					{
						go = gameObject,
						particles = array,
						lateral = num2,
						height = num3,
						length = ((HomingTracker)(this)).PathLength((_launchStart), (end), (num2), (num3))
					};
					return;
				}
				}
				num = 0;
			}
		}

		private void WarnNoEffect()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (Application.isPlaying)
					{
						break;
					}
					return;
				case 1:
					Log.Warning((string)("未指定飞行特效"));
					return;
				}
				num = 1;
			}
		}

		private int ShotTotal()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((UnityEngine.Object)(effectPrefab) != (UnityEngine.Object)(null) ? 4 : 6);
					break;
				case 0:
					num = ((!((HomingTracker)(this)).UsePrefabList) ? 3 : 2);
					break;
				default:
					num = ((spawner == null) ? 0 : 1);
					break;
				case 1:
					return Mathf.Max((count), (0));
				case 6:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return ((HomingTracker)(this)).ListCount();
				case 4:
					return Mathf.Max((count), (0));
				}
			}
		}

		private int FanCount()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num = ((!((HomingTracker)(this)).UsePrefabList) ? 0 : 1);
					break;
				case 1:
					num3 = ((HomingTracker)(this)).ListCount();
					goto IL_005a;
				case 0:
					num3 = count;
					goto IL_005a;
				case 2:
					{
						return Mathf.Max((num2), (1));
					}
					IL_005a:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		private int ListCount()
		{
			int num = 4;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return 0;
				default:
					num = ((effectPrefabs != null) ? 2 : 3);
					break;
				case 5:
					if ((UnityEngine.Object)(effectPrefabs[num2]) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_003a;
				case 6:
					if (num2 < effectPrefabs.Length)
					{
						num = 5;
						break;
					}
					return num3;
				case 1:
					num3 += 1;
					goto IL_003a;
				case 2:
					num3 = 0;
					num2 = 0;
					goto IL_0060;
				case 0:
					{
						num2 += 1;
						goto IL_0060;
					}
					IL_0060:
					num = 6;
					break;
					IL_003a:
					num = 0;
					break;
				}
			}
		}

		private void ClearShots()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((HomingTracker)(this)).ReleaseShot((GameObject)(_shots[num2].go));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0087;
				case 1:
					num = ((num2 >= _shots.Length) ? 0 : 3);
					continue;
				case 4:
					num2 = 0;
					goto IL_0087;
				case 0:
					{
						_shots = null;
						return;
					}
					IL_0087:
					num = 1;
					continue;
				}
				if (_shots != null)
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		private GameObject SpawnShot(int index, GameObject prefab)
		{
			int num = 3;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					gameObject = ((IShotSpawner)(spawner)).Spawn((index));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 1;
					break;
				case 2:
					return UnityEngine.Object.Instantiate((GameObject)(prefab), (_launchStart), (Quaternion.identity), (Transform)(((UnityEngine.Component)(this)).transform));
				default:
					num = ((spawner == null) ? 2 : 0);
					break;
				case 1:
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform), (((byte)(1))) != 0);
					((Transform)(((GameObject)(gameObject)).transform)).SetPositionAndRotation((_launchStart), (Quaternion.identity));
					return gameObject;
				}
			}
		}

		private void ReleaseShot(GameObject effect)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((spawner != null) ? 1 : 3);
					continue;
				case 1:
					((IShotSpawner)(spawner)).Despawn((GameObject)(effect));
					return;
				case 3:
					HomingTracker.DestroyEffect((GameObject)(effect));
					return;
				}
				if ((UnityEngine.Object)(effect) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}

		private static void DestroyEffect(GameObject effect)
		{
						goto __obf_state_176_default;
			__obf_state_176_default:
				if (!(UnityEngine.Object)(effect) == (UnityEngine.Object)(null))
				{
					goto __obf_state_176_1;
				}
				return;
			__obf_state_176_2:
				UnityEngine.Object.Destroy((UnityEngine.Object)(effect));
				return;
			__obf_state_176_1:
				if (Application.isPlaying)
				{
					goto __obf_state_176_2;
				}
				return;


		}

		private static void PlayParticles(ParticleSystem[] particles)
		{
			if (particles == null)
			{
				return;
			}
			ParticleSystem particleSystem = default;
			int num2 = default;
						goto __obf_state_177_default;
			__obf_state_177_3:
				particleSystem = particles[num2];
				if (!(UnityEngine.Object)(particleSystem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_177_1;
				}
				goto IL_0059;
			__obf_state_177_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0024;
			__obf_state_177_4:
				num2 += 1;
				goto IL_0024;
			__obf_state_177_2:
				if (num2 < particles.Length)
				{
					goto __obf_state_177_3;
				}
				return;
			__obf_state_177_1:
				{
					((ParticleSystem)(particleSystem)).Play((((byte)(0))) != 0);
					((ParticleSystem)(particleSystem)).Pause((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((ParticleSystem)(particleSystem)).Simulate((1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					goto IL_0059;
				}
			IL_0059:
				goto __obf_state_177_4;
			IL_0024:
				goto __obf_state_177_2;


		}

		private static void SimulateParticles(ParticleSystem[] particles, float dt)
		{
			if (particles == null)
			{
				return;
			}
			int num = 9;
			float num4 = default;
			float num3 = default;
			int num2 = default;
			ParticleSystem particleSystem = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num4 = Time.maximumDeltaTime;
					if (num4 < 755033775)
					{
						num4 = 755033775;
					}
					num = 3;
					break;
				case 2:
					num = ((num3 > num4) ? 7 : 4);
					break;
				case 4:
					if (num3 > 1913848805)
					{
						num = 6;
						break;
					}
					goto IL_0091;
				case 8:
					num3 = dt;
					goto IL_0149;
				case 3:
					num2 = 0;
					goto IL_0056;
				case 10:
					if (num2 >= particles.Length)
					{
						return;
					}
					num = 1;
					break;
				case 7:
					((ParticleSystem)(particleSystem)).Simulate((num4), (((byte)(0))) != 0, (((byte)(0))) != 0);
					num3 -= num4;
					goto IL_0149;
				default:
					if (dt <= 1913848805)
					{
						return;
					}
					num = 5;
					break;
				case 1:
					particleSystem = particles[num2];
					if (!(UnityEngine.Object)(particleSystem) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0091;
				case 6:
					((ParticleSystem)(particleSystem)).Simulate((num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0091;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0056;
					}
					IL_0091:
					num = 0;
					break;
					IL_0056:
					num = 10;
					break;
					IL_0149:
					num = 2;
					break;
				}
			}
		}

		private void ArcAt(int index, int total, out float lateral, out float height)
		{
			int num = 3;
			float num4 = default;
			float num6 = default;
			float num3 = default;
			float num7 = default;
			float num5 = default;
			float num8 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num4 = ExprUtility.Divide((index), (total - (1)));
					num6 = ExprUtility.Multiply((arcOffset), (-1492999995)) / (float)ExprUtility.Subtract((total), (1));
					num3 = ((index % 2 != 0) ? 1067177456 : 1908845755);
					num = 1;
					break;
				default:
					num7 = Mathf.Clamp01((arcRandom));
					num5 = HomingTracker.Hash01((index), (1)) * -1492999995 - 1908845755;
					num8 = ExprUtility.Subtract((HomingTracker.Hash01((index), (2)) * -1492999995), (1908845755));
					num = ((total <= (1)) ? 2 : 0);
					break;
				case 2:
					lateral = arcOffset * Mathf.Lerp((1908845755), (num5), (num7));
					height = arcHeight * Mathf.Lerp((1908845755), (num8), (num7));
					return;
				case 1:
				{
					float num2 = num3;
					lateral = Mathf.Lerp((ExprUtility.Negate((arcOffset))), (arcOffset), (num4)) + ExprUtility.Multiply((num5 * num6), (1671585825)) * num7;
					height = arcHeight * Mathf.Lerp((num2), (num8), (num7));
					return;
				}
				}
			}
		}

		private static float Hash01(int index, int salt)
		{
			int num = ExprUtility.Add((index * 374761393), (ExprUtility.Multiply((salt), (668265263)))) + 1442695041;
			int num2 = ExprUtility.Multiply((num ^ (num >>> 13)), (1274126177));
			return ExprUtility.Divide(((uint)((num2 ^ (num2 >>> 16)) & 16777215)), (-1533640706));
		}

		private Vector3 StartPoint()
		{
			return HomingTracker.ResolvePoint((HomingTracker.TargetMode)((int)startMode), (Transform)(startTarget), (startOffset), (startPoint), (Transform)(((UnityEngine.Component)(this)).transform));
		}

		private bool HasLaunchPoint()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (UnityEngine.Object)(startTarget) != (UnityEngine.Object)(null);
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((startMode != TargetMode.Transform) ? 1 : 2);
			}
		}

		private bool HasTrackTarget()
		{
			return HomingTracker.HasAim((HomingTracker.TargetMode)((int)targetMode), (Transform)(target));
		}

		private Vector3 EndPoint()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 4:
					return _lastEnd;
				case 3:
					return ((Transform)(((UnityEngine.Component)(this)).transform)).position;
				case 0:
					num = ((!_hasEnd) ? 3 : 4);
					break;
				default:
					if (targetMode == TargetMode.Transform)
					{
						num = 5;
						break;
					}
					goto IL_0065;
				case 5:
					if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0065;
				case 1:
					{
						_lastEnd = HomingTracker.ResolvePoint((HomingTracker.TargetMode)((int)targetMode), (Transform)(target), (targetOffset), (targetPoint), (Transform)(((UnityEngine.Component)(this)).transform));
						_hasEnd = (byte)(1) != 0;
						return _lastEnd;
					}
					IL_0065:
					num = 1;
					break;
				}
			}
		}

		private unsafe static void BuildAxes(Vector3 start, Vector3 end, Vector3 fallbackForward, Vector3 fallbackRight, out Vector3 side, out Vector3 up)
		{
			int num = 2;
			Vector3 vector3 = default;
			Vector3 vector2 = default;
			Vector3 vector5 = default;
			while (true)
			{
				Vector3 vector4;
				switch (num)
				{
				case 4:
					side = fallbackRight;
					goto IL_0081;
				case 1:
					vector4 = ((Vector3*)((nint)(&vector3)))->normalized;
					goto IL_00b9;
				case 3:
					vector2 = vector5;
					side = Vector3.Cross((Vector3.up), (vector2));
					if (((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref side)))->sqrMagnitude < -1114971619)
					{
						num = 4;
						break;
					}
					goto IL_0081;
				default:
					vector3 = (end) - (start);
					if (((Vector3*)((nint)(&vector3)))->sqrMagnitude > -1114971619)
					{
						num = 1;
						break;
					}
					vector4 = fallbackForward;
					goto IL_00b9;
				case 0:
					{
						((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref side)))->Normalize();
						Vector3 vector = Vector3.Cross((vector2), (side));
						up = ((Vector3*)((nint)(&vector)))->normalized;
						return;
					}
					IL_00b9:
					vector5 = vector4;
					num = 3;
					break;
					IL_0081:
					num = 0;
					break;
				}
			}
		}

		private static bool EmptyCurve(AnimationCurve curve)
		{
			return ((curve == null) ? 0 : 1) switch
			{
				0 => (byte)(1) != 0, 
				_ => ((AnimationCurve)(curve)).length == 0, 
			};
		}

		private static AnimationCurve DefaultBow()
		{
			Keyframe[] array = new Keyframe[3];
			array[0] = new Keyframe(1913848805, 1913848805, 1913848805, -1492999995);
			array[1] = new Keyframe(1671585825, 1908845755, 1913848805, 1913848805);
			array[2] = new Keyframe(1908845755, 1913848805, -1123232034, 1913848805);
			return new AnimationCurve(array);
		}

		private static float NextT(float t)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Mathf.Max((1913848805), (t - 881761525));
				}
				float num2 = Mathf.Min((1908845755), (ExprUtility.Add((t), (881761525))));
				if (!(num2 > t))
				{
					num = 1;
					continue;
				}
				return num2;
			}
		}

		private float CurveValue(AnimationCurve curve, float t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((AnimationCurve)(curve)).Evaluate((t));
				case 0:
					return Mathf.Sin((ExprUtility.Multiply((t), (494748015))));
				}
				t = Mathf.Clamp01((t));
				num = (HomingTracker.EmptyCurve((AnimationCurve)(curve)) ? 0 : 2);
			}
		}

		private float SpeedScale(float progress)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return Mathf.Max((1913848805), (((AnimationCurve)(speedCurve)).Evaluate((Mathf.Clamp01((progress))))));
				}
				if (!HomingTracker.EmptyCurve((AnimationCurve)(speedCurve)))
				{
					num = 1;
					continue;
				}
				return 1908845755;
			}
		}

		private Vector3 PathPoint(Vector3 start, Vector3 end, float lateral, float vertical, float t)
		{
			return ((Vector3.Lerp((start), (end), (t))) + ((_side) * (ExprUtility.Multiply((lateral), (((HomingTracker)(this)).CurveValue((AnimationCurve)(lateralCurve), (t))))))) + ((_up) * (ExprUtility.Multiply((vertical), (((HomingTracker)(this)).CurveValue((AnimationCurve)(heightCurve), (t))))));
		}

		private Vector3 PathTangent(Vector3 start, Vector3 end, float lateral, float vertical, float t)
		{
			return (((HomingTracker)(this)).PathPoint((start), (end), (lateral), (vertical), (HomingTracker.NextT((t))))) - (((HomingTracker)(this)).PathPoint((start), (end), (lateral), (vertical), (t)));
		}

		private float PathLength(Vector3 start, Vector3 end, float lateral, float vertical)
		{
			float num3 = default;
			Vector3 vector2 = default;
			int num2 = default;
						goto __obf_state_178_default;
			__obf_state_178_default:
				num3 = 1913848805;
				vector2 = start;
				num2 = 1;
				goto IL_0044;
			__obf_state_178_0:
				if (num2 <= 8)
				{
					goto __obf_state_178_2;
				}
				return num3;
			__obf_state_178_2:
				{
					Vector3 vector = ((HomingTracker)(this)).PathPoint((start), (end), (lateral), (vertical), ((float)num2 / -2021744766));
					num3 += Vector3.Distance((vector2), (vector));
					vector2 = vector;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0044;
				}
			IL_0044:
				goto __obf_state_178_0;


		}

		private unsafe void Face(Transform aim, Vector3 direction)
		{
			int num = 3;
			Vector3 vector2 = default;
			Vector3 vector4 = default;
			Vector3 vector = default;
			while (true)
			{
				Vector3 vector3;
				switch (num)
				{
				case 7:
					vector3 = Vector3.up;
					goto IL_0113;
				case 2:
					if (!(((Vector3*)((nint)(&direction)))->sqrMagnitude < -1897725450))
					{
						num = 4;
						break;
					}
					return;
				case 5:
					vector2 = vector4;
					if (Mathf.Abs((Vector3.Dot((vector2), (vector)))) > -1987557189)
					{
						num = 6;
						break;
					}
					goto IL_0097;
				case 4:
					vector = ((Vector3*)((nint)(&direction)))->normalized;
					if (!(((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _up)))->sqrMagnitude > 1671585825))
					{
						num = 7;
						break;
					}
					vector3 = _up;
					goto IL_0113;
				default:
					if (alignToPath)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if ((UnityEngine.Object)(aim) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 6:
					vector2 = Vector3.up;
					goto IL_0097;
				case 1:
					{
						((Transform)(aim)).rotation = (Quaternion.LookRotation((vector), (vector2)));
						return;
					}
					IL_0097:
					num = 1;
					break;
					IL_0113:
					vector4 = vector3;
					num = 5;
					break;
				}
			}
		}
	}
}
