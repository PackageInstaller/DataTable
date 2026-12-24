namespace VGame.ModelView
{
	public sealed class CarrierEffectPlayer
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Load>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CarrierEffectPlayer <>4__this;

			private string <animationKey>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CarrierEffectPlayer carrierEffectPlayer = <>4__this;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 6 : 8);
							ETTask eTTask = default;
							GameObject gameObject2 = default;
							UnitView unitView2 = default;
							Transform[] array = default;
							int num3 = default;
							CharMaterialController charMaterialController = default;
							EffectCharCounter effectCharCounter2 = default;
							EffectCharCounter effectCharCounter4 = default;
							EffectCharCounter effectCharCounter7 = default;
							EffectCharCounter effectCharCounter5 = default;
							GameObject gameObject3 = default;
							int num5 = default;
							while (true)
							{
								GameObject gameObject;
								int num4;
								EffectCharCounter effectCharCounter;
								switch (num2)
								{
								case 1:
									((ALoader)(carrierEffectPlayer.lease.Loader)).AddLoadTask<AnimationClip>((string)(<animationKey>5__2));
									goto IL_0372;
								case 15:
									((ETTask)(eTTask)).GetResult();
									if (carrierEffectPlayer.stopped)
									{
										break;
									}
									num2 = 28;
									continue;
								case 27:
									((CarrierEffectPlayer)(carrierEffectPlayer)).AddPrefab((string)(carrierEffectPlayer.data.addressablePath));
									<animationKey>5__2 = carrierEffectPlayer.data.animationClipData.clipName;
									if (!string.IsNullOrEmpty(<animationKey>5__2))
									{
										num2 = 1;
										continue;
									}
									goto IL_0372;
								case 25:
									Log.Error((string)(ZString.Format((string)("载体资源加载器不可用: {0}"), (string)(carrierEffectPlayer.data.carrierName))));
									((CarrierEffectPlayer)(carrierEffectPlayer)).Stop();
									break;
								case 30:
									gameObject = gameObject2;
									num4 = (((UnitView)(unitView2)).ChangeColor ? 1 : 0);
									goto IL_083c;
								case 24:
									((CarrierEffectPlayer)(carrierEffectPlayer)).Stop();
									break;
								default:
									if (!string.IsNullOrEmpty(carrierEffectPlayer.data.addressablePath))
									{
										num2 = 0;
										continue;
									}
									goto IL_074b;
								case 20:
									carrierEffectPlayer.prefabScale = ((Transform)(((GameObject)(carrierEffectPlayer.instance)).transform)).localScale;
									carrierEffectPlayer.followRoot = new GameObject(carrierEffectPlayer.data.carrierName);
									((Transform)(((GameObject)(carrierEffectPlayer.followRoot)).transform)).SetParent((Transform)(((GlobalComponent)(GlobalComponent.Instance)).Global), (((byte)(0))) != 0);
									((Transform)(((GameObject)(carrierEffectPlayer.instance)).transform)).SetParent((Transform)(((GameObject)(carrierEffectPlayer.followRoot)).transform), (((byte)(0))) != 0);
									((Transform)(((GameObject)(carrierEffectPlayer.instance)).transform)).localPosition = (Vector3.zero);
									((Transform)(((GameObject)(carrierEffectPlayer.instance)).transform)).localRotation = (Quaternion.identity);
									GameObjectExt.SetLayerRecursively((GameObject)(carrierEffectPlayer.instance), (((GameObject)(((UnityEngine.Component)(carrierEffectPlayer.owner)).gameObject)).layer));
									array = ((GameObject)(carrierEffectPlayer.instance)).GetComponentsInChildren<Transform>((((byte)(1))) != 0);
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_039a;
								case 21:
									((CharMaterialController)(charMaterialController)).SwitchFaceLod((0));
									goto IL_04b7;
								case 16:
									((CarrierEffectPlayer)(carrierEffectPlayer)).Stop();
									break;
								case 5:
									carrierEffectPlayer.lease = AssetScopeBinder.AcquireLoader((string)("carrier_effect"));
									num2 = ((!((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref carrierEffectPlayer.lease)))->IsValid) ? 25 : 27);
									continue;
								case 0:
									if (carrierEffectPlayer.data.animationClipData == null)
									{
										goto IL_074b;
									}
									num2 = 5;
									continue;
								case 8:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0366;
								case 11:
									((CarrierEffectPlayer)(carrierEffectPlayer)).Stop();
									break;
								case 12:
									num2 = ((num3 >= array.Length) ? 22 : 13);
									continue;
								case 29:
									Log.Error((string)(ZString.Format((string)("载体配置不完整: carrier={0}, prefab={1}"), (string)(carrierEffectPlayer.data.carrierName), (string)(carrierEffectPlayer.data.addressablePath))));
									((CarrierEffectPlayer)(carrierEffectPlayer)).Stop();
									break;
								case 9:
									effectCharCounter = effectCharCounter2;
									((EffectCharCounter)(effectCharCounter4)).SetSortingLayerAndApply((carrierEffectPlayer.data.animationClipData.sortingLayerID));
									goto IL_086c;
								case 10:
								{
									EffectCharCounter effectCharCounter6 = effectCharCounter7;
									if ((object)effectCharCounter6 == null)
									{
										effectCharCounter5 = effectCharCounter6;
										num2 = 3;
									}
									else
									{
										effectCharCounter5 = effectCharCounter6;
										num2 = 32;
									}
									continue;
								}
								case 2:
									if (((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).IsLeaseActive((ALoader)(carrierEffectPlayer.lease.Loader), (carrierEffectPlayer.lease.LeaseId)))
									{
										num2 = 17;
										continue;
									}
									goto IL_04c3;
								case 17:
									carrierEffectPlayer.instance = ((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).SpawnFxInstance((string)(carrierEffectPlayer.data.addressablePath), (((CarrierEffectPlayer)(carrierEffectPlayer)).LogicId), (((byte)(0))) != 0);
									num2 = ((UnityEngine.Object)(carrierEffectPlayer.instance) == (UnityEngine.Object)(null) ? 11 : 20);
									continue;
								case 7:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 28:
									if (!(UnityEngine.Object)(carrierEffectPlayer.owner) == (UnityEngine.Object)(null))
									{
										num2 = 33;
										continue;
									}
									goto IL_04c3;
								case 4:
								{
									GameObject instance = carrierEffectPlayer.instance;
									UnitView unitView = UnitViewRegistry.ViewOf((((CarrierEffectPlayer)(carrierEffectPlayer)).LogicId));
									if (unitView == null)
									{
										unitView2 = unitView;
										gameObject2 = instance;
										num2 = 18;
									}
									else
									{
										unitView2 = unitView;
										gameObject2 = instance;
										num2 = 30;
									}
									continue;
								}
								case 33:
									if (((Behaviour)(carrierEffectPlayer.owner)).isActiveAndEnabled)
									{
										num2 = 26;
										continue;
									}
									goto IL_04c3;
								case 32:
									((EffectCharCounter)(effectCharCounter5)).SetOrderInLayerAndApply((carrierEffectPlayer.data.animationClipData.orderInLayer));
									goto case 3;
								case 3:
									num2 = 19;
									continue;
								case 31:
								{
									CharMateialTransfer.TryChangeObjectColor2P((GameObject)(gameObject3), (((byte)num5)) != 0);
									EffectCharCounter effectCharCounter3 = ((GameObject)(carrierEffectPlayer.instance)).GetComponent<EffectCharCounter>();
									if ((object)effectCharCounter3 == null)
									{
										effectCharCounter4 = effectCharCounter3;
										effectCharCounter2 = effectCharCounter3;
										num2 = 23;
									}
									else
									{
										effectCharCounter4 = effectCharCounter3;
										effectCharCounter2 = effectCharCounter3;
										num2 = 9;
									}
									continue;
								}
								case 14:
									EffectPlayback.CollectResources((ALoader)(carrierEffectPlayer.lease.Loader), (List<EffectClipData>)(carrierEffectPlayer.data.effectClipDatas), (List<MaterialClipData>)(carrierEffectPlayer.data.materialClipDatas));
									eTTask = ((ETTask)(((ALoader)(carrierEffectPlayer.lease.Loader)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 7;
										continue;
									}
									goto IL_0366;
								case 18:
									gameObject = gameObject2;
									num4 = 0;
									goto IL_083c;
								case 13:
								{
									Transform transform = array[num3];
									carrierEffectPlayer.joints.TryAdd(((UnityEngine.Object)(transform)).name, transform);
									num3 += 1;
									goto IL_039a;
								}
								case 26:
									if (UnitViewRegistry.ViewOf((((CarrierEffectPlayer)(carrierEffectPlayer)).LogicId)) != null)
									{
										num2 = 2;
										continue;
									}
									goto IL_04c3;
								case 23:
									effectCharCounter = effectCharCounter2;
									goto IL_086c;
								case 22:
									charMaterialController = ((GameObject)(carrierEffectPlayer.instance)).GetComponentInChildren<CharMaterialController>((((byte)(1))) != 0);
									carrierEffectPlayer.effectPlayback = new EffectPlayback(charMaterialController, (byte)(1) != 0);
									if (!((CarrierEffectPlayer)(carrierEffectPlayer)).InitAnimation((string)(<animationKey>5__2)))
									{
										num2 = 24;
										continue;
									}
									if ((object)charMaterialController != null)
									{
										num2 = 21;
										continue;
									}
									goto IL_04b7;
								case 19:
									{
										((CarrierEffectPlayer)(carrierEffectPlayer)).Update();
										<animationKey>5__2 = null;
										break;
									}
									IL_0366:
									num2 = 15;
									continue;
									IL_04b7:
									num2 = 4;
									continue;
									IL_039a:
									num2 = 12;
									continue;
									IL_0372:
									num2 = 14;
									continue;
									IL_04c3:
									num2 = 16;
									continue;
									IL_074b:
									num2 = 29;
									continue;
									IL_086c:
									effectCharCounter7 = effectCharCounter;
									num2 = 10;
									continue;
									IL_083c:
									num5 = num4;
									gameObject3 = gameObject;
									num2 = 31;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							int num2 = 1;
							Exception ex2 = default;
							while (true)
							{
								switch (num2)
								{
								default:
									ex2 = ex;
									if (!carrierEffectPlayer.stopped)
									{
										num2 = 2;
										continue;
									}
									goto IL_08e2;
								case 2:
									Log.Error((string)(ZString.Format((string)("载体播放失败: carrier={0}, prefab={1}, error={2}"), (string)(carrierEffectPlayer.data.carrierName), (string)(carrierEffectPlayer.data.addressablePath), (Exception)(ex2))));
									goto IL_08e2;
								case 0:
									{
										((CarrierEffectPlayer)(carrierEffectPlayer)).Stop();
										break;
									}
									IL_08e2:
									num2 = 0;
									continue;
								}
								break;
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private readonly CharacterEffect owner;

		private readonly CarrierEffectData data;

		private readonly FP startPlayTime;

		private readonly int cutFrame;

		private readonly Dictionary<string, Transform> joints = new Dictionary<string, Transform>();

		private EffectPlayback effectPlayback;

		private Transform cameraTransform;

		private AssetScopeBinder.LoaderLease lease;

		private GameObject followRoot;

		private GameObject instance;

		private CharacterAnimator animator;

		private AnimancerState state;

		private RuntimeAnimatorController originalController;

		private Avatar originalAvatar;

		private AnimatorCullingMode originalCulling;

		private DirectorUpdateMode originalUpdateMode;

		private bool originalRootMotion;

		private Vector3 prefabScale;

		private int previousFrame = -1;

		private bool stopped;

		public int LogicId { get; }

		public CarrierEffectPlayer(CharacterEffect owner, CarrierEffectData data, int logicId, FP startPlayTime, int cutFrame)
		{
			this.owner = owner;
			this.data = data;
			this.startPlayTime = startPlayTime;
			this.cutFrame = cutFrame;
			LogicId = logicId;
		}

		public void SetCameraTransform(Transform value)
		{
			cameraTransform = value;
		}

		public void Start()
		{
			((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).RegisterCarrier((CarrierEffectPlayer)(this));
			((ETTask)(((CarrierEffectPlayer)(this)).Load())).Coroutine();
		}

		[AsyncStateMachine(typeof(<Load>d__26))]
		private unsafe ETTask Load()
		{
			<Load>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CarrierEffectPlayer.<Load>d__26*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void AddPrefab(string path)
		{
						goto __obf_state_1034_default;
			__obf_state_1034_1:
				((ALoader)(lease.Loader)).AddLoadTask<GameObject>((string)(path));
				return;
			__obf_state_1034_default:
				if (!string.IsNullOrEmpty(path))
				{
					goto __obf_state_1034_0;
				}
				return;
			__obf_state_1034_0:
				if (PrefabSerializeManager.GetSerializeFileIndexByName((string)(path)) == -1)
				{
					goto __obf_state_1034_1;
				}
				return;


		}

		private bool InitAnimation(string animationKey)
		{
			int num = 13;
			AnimationClip animationClip = default;
			Animator animator = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					originalController = ((Animator)(((AnimancerComponent)(this.animator)).Animator)).runtimeAnimatorController;
					originalAvatar = ((Animator)(((AnimancerComponent)(this.animator)).Animator)).avatar;
					originalCulling = ((Animator)(((AnimancerComponent)(this.animator)).Animator)).cullingMode;
					originalRootMotion = ((Animator)(((AnimancerComponent)(this.animator)).Animator)).applyRootMotion;
					originalUpdateMode = ((AnimancerGraph)(((AnimancerComponent)(this.animator)).Graph)).UpdateMode;
					((Animator)(((AnimancerComponent)(this.animator)).Animator)).runtimeAnimatorController = (RuntimeAnimatorController)(null);
					((Animator)(((AnimancerComponent)(this.animator)).Animator)).applyRootMotion = (((byte)(0))) != 0;
					((Animator)(((AnimancerComponent)(this.animator)).Animator)).cullingMode = (AnimatorCullingMode)(0);
					((CharacterAnimator)(this.animator)).BindAnimContext();
					state = ((CharacterAnimator)(this.animator)).PlayBase((string)(animationKey), (AnimationClip)(animationClip), (1913848805), (FadeMode)(2), (BlendConfig)(null), (null), (null));
					num = ((state != null) ? 14 : 4);
					break;
				default:
					num = (string.IsNullOrEmpty(animationKey) ? 5 : 0);
					break;
				case 12:
					Log.Error((string)(ZString.Format((string)("载体Animator不存在: {0}"), (string)(data.carrierName))));
					return (byte)(0) != 0;
				case 15:
					this.animator = ((GameObject)(instance)).GetComponentInChildren<CharacterAnimator>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(this.animator) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0278;
				case 3:
					return (byte)(1) != 0;
				case 2:
					animator = ((GameObject)(instance)).AddComponent<Animator>();
					goto IL_0283;
				case 7:
					this.animator = ((GameObject)(((UnityEngine.Component)(animator)).gameObject)).AddComponent<CharacterAnimator>();
					((AnimancerComponent)(this.animator)).Animator = (Animator)(animator);
					goto IL_0278;
				case 1:
					Log.Error((string)(ZString.Format((string)("载体动画资源不存在: carrier={0}, animation={1}"), (string)(data.carrierName), (string)(animationKey))));
					return (byte)(0) != 0;
				case 9:
					Log.Error((string)(ZString.Format((string)("载体动画未配置: {0}"), (string)(data.carrierName))));
					return (byte)(0) != 0;
				case 4:
					Log.Error((string)(ZString.Format((string)("载体动画初始化失败: carrier={0}, animation={1}"), (string)(data.carrierName), (string)(animationKey))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((!(UnityEngine.Object)(((AnimancerComponent)(this.animator)).Animator) == (UnityEngine.Object)(null)) ? 6 : 12);
					break;
				case 5:
					if (data.animationClipData.actionType == (ActionType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 10;
						break;
					}
					goto IL_0243;
				case 0:
					animationClip = AssetCache.GetCachedAsset<AnimationClip>((string)(animationKey));
					num = ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null) ? 1 : 15);
					break;
				case 10:
					if (!string.IsNullOrEmpty(data.animationClipData.timelineName))
					{
						num = 3;
						break;
					}
					goto IL_0243;
				case 11:
					animator = ((GameObject)(instance)).GetComponentInChildren<Animator>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0283;
				case 14:
					{
						((AnimancerState)(state)).IsPlaying = (((byte)(0))) != 0;
						((AnimancerGraph)(((AnimancerComponent)(this.animator)).Graph)).UpdateMode = (DirectorUpdateMode)(3);
						return (byte)(1) != 0;
					}
					IL_0283:
					num = 7;
					break;
					IL_0278:
					num = 8;
					break;
					IL_0243:
					num = 9;
					break;
				}
			}
		}

		public unsafe void Update()
		{
			int num = 11;
			FP fP5 = default;
			int num17 = default;
			Transform transform6 = default;
			Vector3 vector2 = default;
			Vector3 vector = default;
			Transform transform5 = default;
			float num14 = default;
			float num13 = default;
			Transform transform10 = default;
			float num16 = default;
			Transform transform = default;
			float num2 = default;
			ref EffectPlaybackContext reference2 = default;
			int num5 = default;
			FP fP2 = default;
			FP fP4 = default;
			int num7 = default;
			ref EffectPlaybackContext reference3 = default;
			int logicId = default;
			FP currentTime = default;
			FP sampleTime = default;
			int frame = default;
			int effectFrameStart = default;
			UnitView unitView = default;
			EffectPlaybackContext effectPlaybackContext = default;
			AnimancerState animancerState2 = default;
			Transform transform11 = default;
			float x = default;
			float y = default;
			float z = default;
			Transform transform4 = default;
			float num10 = default;
			float num12 = default;
			while (true)
			{
				Transform transform2;
				float num3;
				Transform transform13;
				float num22;
				float num23;
				float num24;
				Transform transform12;
				float num18;
				float num19;
				ref EffectPlaybackContext reference;
				int num4;
				FP fP;
				FP fP3;
				int num6;
				int num8;
				switch (num)
				{
				case 22:
				{
					FP fP6 = (fP5) / (EngineTime.fixedDeltaTime_Orignal);
					num17 = ((FP*)((nint)(&fP6)))->AsInt();
					if (num17 < previousFrame)
					{
						num = 10;
						break;
					}
					goto IL_053a;
				}
				case 13:
					transform2 = transform6;
					num3 = ExprUtility.Divide((vector2.x), (vector.x));
					goto IL_05d0;
				case 6:
					transform13 = transform5;
					num22 = num14;
					num23 = num13;
					num24 = vector2.z / vector.z;
					goto IL_0636;
				case 4:
					transform13 = transform5;
					num22 = num14;
					num23 = num13;
					num24 = vector2.z;
					goto IL_0636;
				case 14:
					transform12 = transform10;
					num18 = num16;
					num19 = vector2.y;
					goto IL_0600;
				case 25:
				{
					Transform transform9 = transform;
					float num15 = num2;
					if (vector.y != 1913848805)
					{
						num16 = num15;
						transform10 = transform9;
						num = 8;
					}
					else
					{
						num16 = num15;
						transform10 = transform9;
						num = 14;
					}
					break;
				}
				case 3:
					reference = ref reference2;
					num4 = num5;
					fP = fP2;
					fP3 = fP4;
					num6 = num7;
					num8 = ExprUtility.Add((previousFrame), (1));
					goto IL_0692;
				case 20:
					if (state != null)
					{
						num = 1;
						break;
					}
					goto IL_02b5;
				case 16:
					reference3 = new EffectPlaybackContext(logicId, currentTime, sampleTime, frame, effectFrameStart, previousFrame < 0, cameraTransform, joints, ((UnitView)(unitView)).FixedTime);
					((EffectPlayback)(effectPlayback)).BeginFrame((string)(data.animationClipData.clipName), (num17));
					((EffectPlayback)(effectPlayback)).Tick((string)(data.animationClipData.clipName), (((UnitView)(unitView)).InterpolatedTime));
					if (effectPlaybackContext.Frame != previousFrame)
					{
						num = 17;
						break;
					}
					goto IL_00f9;
				case 0:
					((AnimancerState)(animancerState2)).MoveTime((((FP*)((nint)(&fP5)))->AsFloat()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 23;
				case 15:
					if ((UnityEngine.Object)(instance) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 19;
					break;
				case 5:
				{
					int num20 = ((CarrierEffectPlayer)(this)).LogicId;
					FP fP7 = ((UnitView)(unitView)).InterpolatedTime;
					FP fP8 = fP5;
					int num21 = num17;
					if (previousFrame >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num7 = num21;
						fP4 = fP8;
						fP2 = fP7;
						num5 = num20;
						reference2 = ref effectPlaybackContext;
						num = 3;
					}
					else
					{
						num7 = num21;
						fP4 = fP8;
						fP2 = fP7;
						num5 = num20;
						reference2 = ref effectPlaybackContext;
						num = 18;
					}
					break;
				}
				case 1:
					((AnimancerGraph)(((AnimancerNodeBase)(state)).Graph)).Evaluate((1913848805));
					goto IL_02b5;
				case 8:
					transform12 = transform10;
					num18 = num16;
					num19 = ExprUtility.Divide((vector2.y), (vector.y));
					goto IL_0600;
				case 24:
					if (((Behaviour)(owner)).isActiveAndEnabled && unitView != null)
					{
						num = 15;
						break;
					}
					goto IL_04fd;
				case 21:
				{
					((Transform)(transform11)).localScale = (new Vector3(x, y, z));
					fP5 = (TSMath.Max((FP.Zero), ((((UnitView)(unitView)).InterpolatedTime) - (startPlayTime)))) + (((FP)(cutFrame)) * (EngineTime.fixedDeltaTime_Orignal));
					AnimancerState animancerState = state;
					if (animancerState == null)
					{
						animancerState2 = animancerState;
						num = 23;
					}
					else
					{
						animancerState2 = animancerState;
						num = 0;
					}
					break;
				}
				case 17:
					((EffectPlayback)(effectPlayback)).PlayTimeline((EffectAnimationClipData)(data.animationClipData), in *(EffectPlaybackContext*)((UIntPtr)(&effectPlaybackContext)));
					((EffectPlayback)(effectPlayback)).PlayMaterials((string)(data.animationClipData.clipName), in *(EffectPlaybackContext*)((UIntPtr)(&effectPlaybackContext)), (List<MaterialClipData>)(data.materialClipDatas));
					((EffectPlayback)(effectPlayback)).PlayEffects(in *(EffectPlaybackContext*)((UIntPtr)(&effectPlaybackContext)), (List<EffectClipData>)(data.effectClipDatas));
					goto IL_00f9;
				case 23:
					num = 20;
					break;
				case 19:
				{
					Transform transform7 = ((UnityEngine.Component)(owner)).transform;
					((Transform)(((GameObject)(followRoot)).transform)).SetPositionAndRotation((((Transform)(transform7)).position), (((Transform)(transform7)).rotation));
					vector = ((Transform)(((Transform)(((GameObject)(followRoot)).transform)).parent)).lossyScale;
					vector2 = ((Transform)(transform7)).lossyScale;
					Transform transform8 = ((GameObject)(followRoot)).transform;
					if (vector.x != 1913848805)
					{
						transform6 = transform8;
						num = 13;
					}
					else
					{
						transform6 = transform8;
						num = 2;
					}
					break;
				}
				case 2:
					transform2 = transform6;
					num3 = vector2.x;
					goto IL_05d0;
				case 26:
				{
					Transform transform3 = transform4;
					float num9 = num10;
					float num11 = num12;
					if (vector.z != 1913848805)
					{
						num13 = num11;
						num14 = num9;
						transform5 = transform3;
						num = 6;
					}
					else
					{
						num13 = num11;
						num14 = num9;
						transform5 = transform3;
						num = 4;
					}
					break;
				}
				case 10:
					((EffectPlayback)(effectPlayback)).Clear();
					previousFrame = -1;
					goto IL_053a;
				case 18:
					reference = ref reference2;
					num4 = num5;
					fP = fP2;
					fP3 = fP4;
					num6 = num7;
					num8 = cutFrame;
					goto IL_0692;
				default:
					if (stopped)
					{
						return;
					}
					num = 9;
					break;
				case 9:
					unitView = UnitViewRegistry.ViewOf((((CarrierEffectPlayer)(this)).LogicId));
					if (!(UnityEngine.Object)(owner) == (UnityEngine.Object)(null))
					{
						num = 24;
						break;
					}
					goto IL_04fd;
				case 7:
					((CarrierEffectPlayer)(this)).Stop();
					return;
				case 12:
					{
						previousFrame = effectPlaybackContext.Frame;
						return;
					}
					IL_05d0:
					num2 = num3;
					transform = transform2;
					num = 25;
					break;
					IL_02b5:
					num = 22;
					break;
					IL_0692:
					effectFrameStart = num8;
					frame = num6;
					sampleTime = fP3;
					currentTime = fP;
					logicId = num4;
					reference3 = ref reference;
					num = 16;
					break;
					IL_053a:
					num = 5;
					break;
					IL_0600:
					num12 = num19;
					num10 = num18;
					transform4 = transform12;
					num = 26;
					break;
					IL_04fd:
					num = 7;
					break;
					IL_0636:
					z = num24;
					y = num23;
					x = num22;
					transform11 = transform13;
					num = 21;
					break;
					IL_00f9:
					num = 12;
					break;
				}
			}
		}

		public void Stop()
		{
			int num = 14;
			AnimancerState animancerState2 = default;
			EffectPlayback effectPlayback2 = default;
			IDisposable disposable = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					state = null;
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00b1;
				default:
					if (stopped)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					UnityEngine.Object.Destroy((UnityEngine.Object)(followRoot));
					goto IL_0283;
				case 11:
					((AnimancerState)(animancerState2)).Destroy();
					goto case 16;
				case 15:
					if ((UnityEngine.Object)(instance) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_02db;
				case 4:
					((EffectPlayback)(effectPlayback2)).Clear();
					goto case 1;
				case 5:
				{
					stopped = (byte)(1) != 0;
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).UnregisterCarrier((CarrierEffectPlayer)(this));
					EffectPlayback effectPlayback = this.effectPlayback;
					if (effectPlayback == null)
					{
						effectPlayback2 = effectPlayback;
						num = 1;
					}
					else
					{
						effectPlayback2 = effectPlayback;
						num = 4;
					}
					break;
				}
				case 2:
					((AnimancerGraph)(((AnimancerNodeBase)(state)).Graph)).Disposables.Remove(disposable);
					goto IL_0096;
				case 3:
					if ((UnityEngine.Object)(((AnimancerComponent)(animator)).Animator) != (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					goto IL_00b1;
				case 1:
					num = 6;
					break;
				case 13:
					if ((UnityEngine.Object)(followRoot) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0283;
				case 12:
					((AnimancerGraph)(((AnimancerComponent)(animator)).Graph)).UpdateMode = (DirectorUpdateMode)((int)originalUpdateMode);
					((Animator)(((AnimancerComponent)(animator)).Animator)).runtimeAnimatorController = (RuntimeAnimatorController)(originalController);
					((Animator)(((AnimancerComponent)(animator)).Animator)).avatar = (Avatar)(originalAvatar);
					((Animator)(((AnimancerComponent)(animator)).Animator)).cullingMode = (AnimatorCullingMode)((int)originalCulling);
					((Animator)(((AnimancerComponent)(animator)).Animator)).applyRootMotion = ((originalRootMotion ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00b1;
				case 6:
					disposable = state as IDisposable;
					if (disposable != null)
					{
						num = 2;
						break;
					}
					goto IL_0096;
				case 16:
					disposable?.Dispose();
					num = 10;
					break;
				case 0:
				{
					AnimancerState animancerState = state;
					if (animancerState == null)
					{
						animancerState2 = animancerState;
						num = 16;
					}
					else
					{
						animancerState2 = animancerState;
						num = 11;
					}
					break;
				}
				case 9:
					((Transform)(((GameObject)(instance)).transform)).localPosition = (Vector3.zero);
					((Transform)(((GameObject)(instance)).transform)).localRotation = (Quaternion.identity);
					((Transform)(((GameObject)(instance)).transform)).localScale = (prefabScale);
					CharMateialTransfer.TryChangeObjectColor2P((GameObject)(instance), (((byte)(0))) != 0);
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).DespawnFxInstance((string)(data.addressablePath), (GameObject)(instance));
					instance = null;
					goto IL_02db;
				case 8:
					{
						joints.Clear();
						AssetScopeBinder.Release((lease));
						lease = default;
						return;
					}
					IL_02db:
					num = 13;
					break;
					IL_00b1:
					num = 15;
					break;
					IL_0096:
					num = 0;
					break;
					IL_0283:
					num = 8;
					break;
				}
			}
		}
	}
}
