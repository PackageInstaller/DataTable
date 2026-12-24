namespace StoryFlowSequencer
{
	internal sealed class StoryFlowFImpossibleLookAtBackend : IStoryFlowLookAtBackend
	{
		private readonly GameObject _host;

		private FLookAnimator _fLookAnimator;

		private FEyesAnimator _fEyeAnimator;

		private bool _initialized;

		private Transform _lastAppliedTarget;

		private StoryFlowClipIdentity _lastAppliedClipKey;

		private StoryFlowLookAtReferencePoseFollowParams _referencePoseFollow;

		private float _referencePoseFollowElapsed;

		private const float LookAtStrengthBlendDuration = 0.25f;

		public bool isInitialized => _initialized;

		public Transform currentTarget
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(_fLookAnimator) != (UnityEngine.Object)(null))
						{
							return null;
						}
						break;
					case 1:
						return _fLookAnimator.ObjectToFollow;
					}
					num = 1;
				}
			}
		}

		public float currentBodyLookAtStrength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(_fLookAnimator) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 1:
						return _fLookAnimator.LookAnimatorAmount;
					}
					num = 1;
				}
			}
		}

		public float currentEyesLookAtStrength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(_fEyeAnimator) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 1:
						return _fEyeAnimator.FollowTargetAmount;
					}
					num = 1;
				}
			}
		}

		public bool hasLookAnimator => (UnityEngine.Object)(_fLookAnimator) != (UnityEngine.Object)(null);

		public bool hasEyeAnimator => (UnityEngine.Object)(_fEyeAnimator) != (UnityEngine.Object)(null);

		public StoryFlowFImpossibleLookAtBackend(GameObject host)
		{
			_host = host;
		}

		public bool InitBackend(StoryFlowLookAtSetting setting, Animator animator)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 10:
					((StoryFlowFImpossibleLookAtBackend)(this)).InitEyeAnimator((StoryFlowLookAtSetting)(setting), (Animator)(animator));
					goto IL_0153;
				case 1:
					StoryFlowSequencerDebug.LogWarning((string)("[StoryFlowFImpossibleLookAtBackend] host is null, skip init"), (UnityEngine.Object)(null));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null) ? 8 : 2);
					break;
				case 6:
					((StoryFlowFImpossibleLookAtBackend)(this)).InitLookAnimator((StoryFlowLookAtSetting)(setting));
					goto IL_0117;
				case 0:
					if (setting.initEyeAnimator)
					{
						num = 10;
						break;
					}
					goto IL_0153;
				default:
					num = ((UnityEngine.Object)(setting) == (UnityEngine.Object)(null) ? 9 : 4);
					break;
				case 8:
					StoryFlowSequencerDebug.LogWarning((string)("[StoryFlowFImpossibleLookAtBackend] animator is null, skip init"), (UnityEngine.Object)(null));
					return (byte)(0) != 0;
				case 2:
					if (setting.initLookAnimator)
					{
						num = 6;
						break;
					}
					goto IL_0117;
				case 9:
					StoryFlowSequencerDebug.LogWarning((string)("[StoryFlowFImpossibleLookAtBackend] setting is null, skip init"), (UnityEngine.Object)(null));
					return (byte)(0) != 0;
				case 4:
					num = ((UnityEngine.Object)(_host) == (UnityEngine.Object)(null) ? 1 : 5);
					break;
				case 3:
					{
						_initialized = (UnityEngine.Object)(_fLookAnimator) != (UnityEngine.Object)(null);
						return _initialized;
					}
					IL_0117:
					num = 0;
					break;
					IL_0153:
					num = 3;
					break;
				}
			}
		}

		public void DestroyBackend()
		{
						goto __obf_state_106_default;
			__obf_state_106_default:
				if ((UnityEngine.Object)(_fEyeAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_106_3;
				}
				goto IL_00a1;
			__obf_state_106_3:
				((FEyesAnimator)(_fEyeAnimator)).UnInitEyesAnimator();
				StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(_fEyeAnimator));
				_fEyeAnimator = null;
				goto IL_00a1;
			__obf_state_106_4:
				((FLookAnimator)(_fLookAnimator)).UnInitLookAnimator();
				StoryFlowRuntimeObjectUtility.DestroyObject((UnityEngine.Object)(_fLookAnimator));
				_fLookAnimator = null;
				goto IL_0070;
			__obf_state_106_0:
				if ((UnityEngine.Object)(_fLookAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_106_4;
				}
				goto IL_0070;
			__obf_state_106_2:
				{
					_initialized = (byte)(0) != 0;
					((StoryFlowFImpossibleLookAtBackend)(this)).ClearAppliedState();
					return;
				}
			IL_00a1:
				goto __obf_state_106_0;
			IL_0070:
				goto __obf_state_106_2;


		}

		public void ApplyLookAtState(in StoryFlowResolvedLookAtFrame frame)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!frame.isValid)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowFImpossibleLookAtBackend)(this)).ApplySingleState((Transform)(frame.singleTarget), (frame.singleClipKey), (frame.singleParams), ((frame.singleRecaptureReferencePose ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void ResetLookAtState()
		{
						goto __obf_state_107_default;
			__obf_state_107_default:
				if ((UnityEngine.Object)(_fLookAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_107_2;
				}
				goto IL_003b;
			__obf_state_107_2:
				_fLookAnimator.ObjectToFollow = null;
				((FLookAnimator)(_fLookAnimator)).BlendToLookAnimatorAmount((1913848805), (645235676));
				goto IL_003b;
			__obf_state_107_1:
				((StoryFlowFImpossibleLookAtBackend)(this)).ClearAppliedState();
				if ((UnityEngine.Object)(_fEyeAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_107_3;
				}
				return;
			__obf_state_107_3:
				{
					((FEyesAnimator)(_fEyeAnimator)).BlendToEyesFollowAnimation((1913848805), (645235676));
					return;
				}
			IL_003b:
				goto __obf_state_107_1;


		}

		public void ExecuteManualUpdate()
		{
						goto __obf_state_108_default;
			__obf_state_108_2:
				((StoryFlowFImpossibleLookAtBackend)(this)).RequestReferencePoseFollow();
				((FLookAnimator)(_fLookAnimator)).ExecuteLookAnimatorUpdate();
				goto IL_005b;
			__obf_state_108_3:
				if ((UnityEngine.Object)(_fEyeAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_108_5;
				}
				return;
			__obf_state_108_5:
				if (((Behaviour)(_fEyeAnimator)).enabled)
				{
					goto __obf_state_108_1;
				}
				return;
			__obf_state_108_4:
				if (((Behaviour)(_fLookAnimator)).enabled)
				{
					goto __obf_state_108_2;
				}
				goto IL_005b;
			__obf_state_108_1:
				((FEyesAnimator)(_fEyeAnimator)).ExecuteEyesAnimatorUpdate();
				return;
			__obf_state_108_default:
				{
					if ((UnityEngine.Object)(_fLookAnimator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_108_4;
					}
					goto IL_005b;
				}
			IL_005b:
				goto __obf_state_108_3;


		}

		private unsafe void RequestReferencePoseFollow()
		{
			float num3 = default;
			float num2 = default;
						goto __obf_state_109_default;
			__obf_state_109_3:
				((FLookAnimator)(_fLookAnimator)).RequestReferencePoseFollow((num3));
				return;
			__obf_state_109_1:
				_referencePoseFollowElapsed = ExprUtility.Add((_referencePoseFollowElapsed), (num2));
				goto IL_0064;
			__obf_state_109_0:
				if (num3 > 1913848805)
				{
					goto __obf_state_109_3;
				}
				return;
			__obf_state_109_default:
				{
					num2 = StoryFlowRuntimeClock.deltaTime;
					num3 = ((StoryFlowLookAtReferencePoseFollowParams*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _referencePoseFollow)))->EvaluateFrameWeight((_referencePoseFollowElapsed), (num2));
					if (num2 > 1913848805)
					{
						goto __obf_state_109_1;
					}
					goto IL_0064;
				}
			IL_0064:
				goto __obf_state_109_0;


		}

		private void ClearAppliedState()
		{
			_lastAppliedTarget = null;
			_lastAppliedClipKey = default;
			_referencePoseFollow = default;
			_referencePoseFollowElapsed = 1913848805;
		}

		private void InitLookAnimator(StoryFlowLookAtSetting setting)
		{
			int num = 11;
			FLookAnimator fLookAnimator2 = default;
			int num2 = default;
			FLookAnimator fLookAnimator3 = default;
			int backBonesCount = default;
			while (true)
			{
				FLookAnimator fLookAnimator4;
				int num3;
				switch (num)
				{
				case 12:
					fLookAnimator4 = fLookAnimator2;
					num3 = 0;
					goto IL_0276;
				case 8:
					_fLookAnimator.LookBones[num2].lookWeight = setting.lookBoneWeights[num2 - (1)];
					goto IL_01a3;
				case 2:
					if (num2 < _fLookAnimator.LookBones.Count)
					{
						num = 10;
						break;
					}
					goto IL_00b6;
				case 5:
					fLookAnimator3.BackBonesCount = backBonesCount;
					((FLookAnimator)(_fLookAnimator)).DupCallOnValidate();
					_fLookAnimator.AutoBackbonesWeights = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (_fLookAnimator.LookBones.Count == ExprUtility.Add((_fLookAnimator.BackBonesCount), (1)))
					{
						num = 7;
						break;
					}
					goto IL_00b6;
				case 3:
					_fLookAnimator = ((GameObject)(_host)).AddComponent<FLookAnimator>();
					goto IL_005e;
				case 10:
					if (ExprUtility.Subtract((num2), (1)) < setting.lookBoneWeights.Count)
					{
						num = 8;
						break;
					}
					goto IL_01a3;
				case 9:
					fLookAnimator4 = fLookAnimator2;
					num3 = setting.lookBoneWeights.Count;
					goto IL_0276;
				case 7:
					if (setting.lookBoneWeights != null)
					{
						num = 0;
						break;
					}
					goto IL_00b6;
				default:
					_fLookAnimator = ((GameObject)(_host)).GetComponent<FLookAnimator>();
					if ((UnityEngine.Object)(_fLookAnimator) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_005e;
				case 1:
				{
					((FLookAnimator)(_fLookAnimator)).FindBaseTransform();
					((StoryFlowFImpossibleLookAtBackend)(this)).FindHeadBoneAnimator((FLookAnimator)(_fLookAnimator));
					FLookAnimator fLookAnimator = _fLookAnimator;
					if (setting.lookBoneWeights == null)
					{
						fLookAnimator2 = fLookAnimator;
						num = 12;
					}
					else
					{
						fLookAnimator2 = fLookAnimator;
						num = 9;
					}
					break;
				}
				case 0:
					num2 = 1;
					goto IL_00c1;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c1;
				case 6:
					{
						((StoryFlowFImpossibleLookAtBackend)(this)).FindCompensationBones((FLookAnimator)(_fLookAnimator));
						_fLookAnimator.CompensationWeight = setting.compensationWeight;
						_fLookAnimator.CompensatePositions = setting.compensatePositions;
						_fLookAnimator.UltraSmoother = setting.ultraSmoother;
						_fLookAnimator.LookAnimatorAmount = setting.lookAnimatorAmount;
						_fLookAnimator.StopLookingAbove = setting.stopLookingAbove;
						_fLookAnimator.LookWhenAbove = setting.lookWhenAbove;
						_fLookAnimator.HoldRotateToOppositeUntil = setting.holdRotateToOppositeUntil;
						_fLookAnimator.XRotationLimits = setting.xRotationLimitsMinMax;
						_fLookAnimator.YRotationLimits = setting.yRotationLimitsMinMax;
						((FLookAnimator)(_fLookAnimator)).UpdateManual = (((byte)(1))) != 0;
						((FLookAnimator)(_fLookAnimator)).InitLookAnimator();
						return;
					}
					IL_00c1:
					num = 2;
					break;
					IL_00b6:
					num = 6;
					break;
					IL_0276:
					backBonesCount = num3;
					fLookAnimator3 = fLookAnimator4;
					num = 5;
					break;
					IL_01a3:
					num = 4;
					break;
					IL_005e:
					num = 1;
					break;
				}
			}
		}

		private void InitEyeAnimator(StoryFlowLookAtSetting setting, Animator animator)
		{
						goto __obf_state_110_default;
			__obf_state_110_default:
				_fEyeAnimator = ((GameObject)(_host)).GetComponent<FEyesAnimator>();
				if ((UnityEngine.Object)(_fEyeAnimator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_110_1;
				}
				goto IL_0045;
			__obf_state_110_1:
				_fEyeAnimator = ((GameObject)(_host)).AddComponent<FEyesAnimator>();
				goto IL_0045;
			__obf_state_110_0:
				{
					((StoryFlowFImpossibleLookAtBackend)(this)).FindHeadEyeBoneBlendShape((FEyesAnimator)(_fEyeAnimator), (StoryFlowLookAtSetting)(setting), (Animator)(animator));
					_fEyeAnimator.EyesSpeed = setting.eyeSpeed;
					_fEyeAnimator.EyesRandomMovement = setting.eyesRandomMovement;
					_fEyeAnimator.StopLookAbove = setting.stopLookAbove;
					_fEyeAnimator.EyesClampHorizontal = setting.eyesClampHorizontalMinMax;
					_fEyeAnimator.EyesClampVertical = setting.eyesClampVerticalMinMax;
					_fEyeAnimator.LookAnimator = _fLookAnimator;
					_fEyeAnimator.SyncClamping = setting.syncClamping;
					_fEyeAnimator.SyncRanges = setting.syncRanges;
					_fEyeAnimator.SyncUseAmount = setting.syncUseAmount;
					_fEyeAnimator.SyncTarget = setting.syncTarget;
					((FEyesAnimator)(_fEyeAnimator)).UpdateManual = (((byte)(1))) != 0;
					((FEyesAnimator)(_fEyeAnimator)).InitEyesAnimator();
					return;
				}
			IL_0045:
				goto __obf_state_110_0;


		}

		private void FindHeadBoneAnimator(FLookAnimator headLook)
		{
			int num = 2;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					transform = ((StoryFlowFImpossibleLookAtBackend)(this)).FindBone((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head"));
					num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				case 0:
					StoryFlowSequencerDebug.LogWarning((string)("[StoryFlowFImpossibleLookAtBackend] Couldn't find head bone by path, skip lead bone setup"), (UnityEngine.Object)(null));
					return;
				case 1:
					headLook.LeadBone = transform;
					return;
				}
			}
		}

		private void FindCompensationBones(FLookAnimator headLook)
		{
			int num = 0;
			List<Transform> list = default;
			Transform transform = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					list.Add(transform);
					goto IL_00fd;
				case 5:
					headLook.CompensationBones.Add(new FLookAnimator.CompensationBone(list[num2]));
					num2 += 1;
					break;
				case 9:
					headLook.CompensationBones = new List<FLookAnimator.CompensationBone>();
					num2 = 0;
					break;
				case 1:
					transform = ((StoryFlowFImpossibleLookAtBackend)(this)).FindBone((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_R_Clavicle"));
					if ((UnityEngine.Object)(transform))
					{
						num = 2;
						continue;
					}
					goto IL_00fd;
				case 7:
					num = ((list.Count == 0) ? 8 : 9);
					continue;
				case 10:
					transform = ((StoryFlowFImpossibleLookAtBackend)(this)).FindBone((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_R_Clavicle/Bip01_R_UpperArm"));
					if ((UnityEngine.Object)(transform))
					{
						num = 3;
						continue;
					}
					goto IL_00af;
				case 4:
					transform = ((StoryFlowFImpossibleLookAtBackend)(this)).FindBone((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_L_Clavicle/Bip01_L_UpperArm"));
					if ((UnityEngine.Object)(transform))
					{
						num = 12;
						continue;
					}
					goto IL_0161;
				default:
					list = new List<Transform>();
					transform = ((StoryFlowFImpossibleLookAtBackend)(this)).FindBone((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_L_Clavicle"));
					if ((UnityEngine.Object)(transform))
					{
						num = 6;
						continue;
					}
					goto IL_0061;
				case 3:
					list.Add(transform);
					goto IL_00af;
				case 11:
					if (num2 < list.Count)
					{
						num = 5;
						continue;
					}
					return;
				case 8:
					StoryFlowSequencerDebug.LogWarning((string)("[StoryFlowFImpossibleLookAtBackend] Couldn't find compensation bones by path, skip compensation setup"), (UnityEngine.Object)(null));
					return;
				case 6:
					list.Add(transform);
					goto IL_0061;
				case 12:
					{
						list.Add(transform);
						goto IL_0161;
					}
					IL_0061:
					num = 1;
					continue;
					IL_00fd:
					num = 4;
					continue;
					IL_0161:
					num = 10;
					continue;
					IL_00af:
					num = 7;
					continue;
				}
				num = 11;
			}
		}

		private Transform FindBone(string bonePath)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(_host) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return ((Transform)(((GameObject)(_host)).transform)).Find((string)(bonePath));
				}
				num = 1;
			}
		}

		private void FindHeadEyeBoneBlendShape(FEyesAnimator eyeLook, StoryFlowLookAtSetting setting, Animator animator)
		{
			int num = 0;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					transform = ((StoryFlowFImpossibleLookAtBackend)(this)).FindBone((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head"));
					num = ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null) ? 1 : 2);
					break;
				case 1:
					StoryFlowSequencerDebug.LogWarning((string)("[StoryFlowFImpossibleLookAtBackend] cannot find head bone by path, skip eye blendshape setup"), (UnityEngine.Object)(null));
					return;
				case 2:
					eyeLook.HeadReference = transform;
					((StoryFlowFImpossibleLookAtBackend)(this)).FindEyeBlendShape((FEyesAnimator)(eyeLook), (setting.eyeBlendshapeSettings), (Animator)(animator));
					return;
				}
			}
		}

		private void FindEyeBlendShape(FEyesAnimator eyeLook, StoryFlowEyeBlendshapeSetting eyebsSetting, Animator animator)
		{
			int num = 4;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			SkinnedMeshRenderer[] array = default;
			int num3 = default;
			SkinnedMeshRenderer skinnedMeshRenderer2 = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					skinnedMeshRenderer = null;
					array = ((UnityEngine.Component)(animator)).GetComponentsInChildren<SkinnedMeshRenderer>();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0044;
				case 8:
					num = ((UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null) ? 2 : 12);
					break;
				case 0:
					if (((Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh)).blendShapeCount != 0)
					{
						num = 5;
						break;
					}
					goto IL_014d;
				case 7:
					if (num3 >= array.Length)
					{
						goto IL_0120;
					}
					num = 10;
					break;
				case 6:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0044;
				case 12:
					if (!(UnityEngine.Object)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_014d;
				case 11:
					StoryFlowSequencerDebug.LogWarning((string)("[StoryFlowFImpossibleLookAtBackend] no blendshapes in face mesh"), (UnityEngine.Object)(null));
					return;
				case 9:
					skinnedMeshRenderer = skinnedMeshRenderer2;
					goto IL_0120;
				case 1:
					StoryFlowSequencerDebug.LogError((string)("[StoryFlowFImpossibleLookAtBackend] EyeSetups count is not 2"), (UnityEngine.Object)(null));
					return;
				case 10:
					skinnedMeshRenderer2 = array[num3];
					num = ((!((UnityEngine.Object)(skinnedMeshRenderer2)).name.Contains("Face")) ? 6 : 9);
					break;
				case 5:
					eyeLook.Eyes.Clear();
					eyeLook.Eyes.Add(((UnityEngine.Component)(skinnedMeshRenderer)).transform);
					eyeLook.Eyes.Add(((UnityEngine.Component)(skinnedMeshRenderer)).transform);
					((FEyesAnimator)(eyeLook)).UpdateLists();
					num = ((eyeLook.EyeSetups.Count == 2) ? 3 : 1);
					break;
				case 2:
					StoryFlowSequencerDebug.LogWarning((string)("[StoryFlowFImpossibleLookAtBackend] Could not find face renderer"), (UnityEngine.Object)(null));
					return;
				case 3:
					{
						List<FEyesAnimator.EyeSetup>.Enumerator enumerator = eyeLook.EyeSetups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_025f:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0238;
										}
										num = 1;
										continue;
									}
									FEyesAnimator.EyeSetup current = enumerator.Current;
									current.ControlType = (FEyesAnimator.EyeSetup.EEyeControlType)(1);
									current.BlendshapeMesh = skinnedMeshRenderer;
									goto IL_025f;
									continue;
									end_IL_0238:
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
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 9:
								eyeLook.EyeSetups[0].EyeLeftShape = num2;
								goto IL_05a1;
							case 13:
								eyeLook.EyeSetups[1].EyeUpShape = num2;
								goto IL_05a1;
							case 5:
								num = (text.Contains(eyebsSetting.lookUpLeft) ? 7 : 12);
								break;
							case 8:
								eyeLook.EyeSetups[1].EyeLeftShape = num2;
								goto IL_05a1;
							case 17:
								num2 += 1;
								goto IL_03e3;
							case 14:
								num = ((!text.Contains(eyebsSetting.lookOutRight)) ? 11 : 3);
								break;
							case 0:
								eyeLook.EyeSetups[1].EyeDownShape = num2;
								goto IL_05a1;
							case 15:
								num = ((!text.Contains(eyebsSetting.lookInLeft)) ? 5 : 6);
								break;
							case 3:
								eyeLook.EyeSetups[ExprUtility.Xor((-2097817526), (-2097817525))].EyeRightShape = num2;
								goto IL_05a1;
							case 6:
								eyeLook.EyeSetups[ExprUtility.Multiply((-1691519837), (0))].EyeRightShape = num2;
								goto IL_05a1;
							case 7:
								eyeLook.EyeSetups[0].EyeUpShape = num2;
								goto IL_05a1;
							case 11:
								num = ((!text.Contains(eyebsSetting.lookInRight)) ? 16 : 8);
								break;
							case 10:
								if (text.Contains(eyebsSetting.lookDownRight))
								{
									num = 0;
									break;
								}
								goto IL_05a1;
							case 18:
								text = ((Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh)).GetBlendShapeName((num2));
								num = (text.Contains(eyebsSetting.lookOutLeft) ? 9 : 15);
								break;
							case 16:
								num = (text.Contains(eyebsSetting.lookUpRight) ? 13 : 10);
								break;
							default:
								num2 = 0;
								goto IL_03e3;
							case 1:
								num = ((num2 < ((Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh)).blendShapeCount) ? 18 : 19);
								break;
							case 12:
								num = ((!text.Contains(eyebsSetting.lookDownLeft)) ? 14 : 4);
								break;
							case 4:
								eyeLook.EyeSetups[0].EyeDownShape = num2;
								goto IL_05a1;
							case 19:
								{
									eyeLook.EyeSetups[0].MinMaxValueLeft = eyebsSetting.leftEyeHorizontalRange;
									eyeLook.EyeSetups[0].MinMaxValueRight = eyebsSetting.leftEyeVerticalRange;
									eyeLook.EyeSetups[1].MinMaxValueLeft = eyebsSetting.rightEyeHorizontalRange;
									eyeLook.EyeSetups[1].MinMaxValueRight = eyebsSetting.rightEyeVerticalRange;
									return;
								}
								IL_05a1:
								num = 17;
								break;
								IL_03e3:
								num = 1;
								break;
							}
						}
					}
					IL_0120:
					num = 8;
					break;
					IL_014d:
					num = 11;
					break;
					IL_0044:
					num = 7;
					break;
				}
			}
		}

		private void ApplySingleState(Transform target, StoryFlowClipIdentity clipKey, StoryFlowLookAtParams parameters, bool recaptureReferencePose)
		{
						goto __obf_state_111_default;
			__obf_state_111_default:
				if (!(UnityEngine.Object)(_fLookAnimator) != (UnityEngine.Object)(null))
				{
					goto IL_0032;
				}
				if (!recaptureReferencePose)
				{
					goto __obf_state_111_1;
				}
				goto IL_0060;
			__obf_state_111_5:
				if ((UnityEngine.Object)(_fEyeAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_111_3;
				}
				return;
			__obf_state_111_2:
				if ((clipKey) != (_lastAppliedClipKey))
				{
					goto IL_0060;
				}
				goto IL_009d;
			__obf_state_111_1:
				if (!(UnityEngine.Object)(target) != (UnityEngine.Object)(_lastAppliedTarget))
				{
					goto __obf_state_111_2;
				}
				goto IL_0060;
			__obf_state_111_3:
				((FEyesAnimator)(_fEyeAnimator)).BlendToEyesFollowAnimation((parameters.eyesLookAtStrength), (645235676));
				_fEyeAnimator.StopLookAbove = parameters.eyesStopLookingAbove;
				_fEyeAnimator.EyesSpeed = parameters.eyesRotationSpeed;
				_fEyeAnimator.EyesRandomMovement = parameters.eyesRandomMoveAmount;
				_fEyeAnimator.RandomizingSpeed = parameters.eyesRandomMoveSpeed;
				return;
			__obf_state_111_4:
				_referencePoseFollow = parameters.referencePoseFollow;
				_fLookAnimator.ObjectToFollow = target;
				((FLookAnimator)(_fLookAnimator)).BlendToLookAnimatorAmount((parameters.bodyLookAtStrength), (645235676));
				_fLookAnimator.StopLookingAbove = parameters.bodyStopLookingAbove;
				((FLookAnimator)(_fLookAnimator)).BlendToCompensationWeight((parameters.compensationWeight), (parameters.compensationWeightBlendTime));
				goto IL_0032;
			__obf_state_111_0:
				{
					((FLookAnimator)(_fLookAnimator)).UpdateLookClip((FLookAnimator.EReferenceType)(0), (parameters.bodyRotateDuration), (FLookAnimator.EEasingType)(0));
					_lastAppliedTarget = target;
					_lastAppliedClipKey = clipKey;
					_referencePoseFollowElapsed = 1913848805;
					goto IL_009d;
				}
			IL_0060:
				goto __obf_state_111_0;
			IL_009d:
				goto __obf_state_111_4;
			IL_0032:
				goto __obf_state_111_5;


		}

		unsafe void IStoryFlowLookAtBackend.ApplyLookAtState(in StoryFlowResolvedLookAtFrame frame)
		{
			((StoryFlowFImpossibleLookAtBackend)(this)).ApplyLookAtState(in *(StoryFlowResolvedLookAtFrame*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref frame)));
		}
	}
}
