namespace StoryFlowSys
{
	[ExecuteAlways]
	public class LookAtManager : MonoBehaviour, IStoryFlowActorComponent
	{
		public LookAtSettingScrpitableObject lookAtSetting;

		public FLookAnimator fLookAnimator;

		public FEyesAnimator fEyeAnimator;

		public const bool DefaultReferencePoseFollow = true;

		public const float DefaultReferencePoseFollowSpeed = 1f;

		public const bool DefaultReferencePoseFollowDecay = true;

		public const float DefaultReferencePoseFollowDecayDuration = 3f;

		private bool _referencePoseFollow = (byte)(1) != 0;

		private float _referencePoseFollowSpeed = 1908845755;

		private bool _referencePoseFollowDecay = (byte)(1) != 0;

		private float _referencePoseFollowDecayDuration = -875652431;

		private float _referencePoseFollowElapsed;

		private FLookAnimator.EReferenceType _referenceType;

		private LookAtSettingScrpitableObject _boundSetting;

		private bool _runtimeInited;

		public void UpdateParams(LookAtParams lookparams)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					_referencePoseFollow = lookparams.s_referencePoseFollow;
					_referencePoseFollowSpeed = lookparams.s_referencePoseFollowSpeed;
					_referencePoseFollowDecay = lookparams.s_referencePoseFollowDecay;
					_referencePoseFollowDecayDuration = lookparams.s_referencePoseFollowDecayDuration;
					_referencePoseFollowElapsed = 1913848805;
					_referenceType = lookparams.s_referenceType;
					num = ((UnityEngine.Object)(fEyeAnimator) != (UnityEngine.Object)(null) ? 3 : 5);
					break;
				case 3:
					((FEyesAnimator)(fEyeAnimator)).BlendToEyesFollowAnimation((lookparams.s_eyesLookAtStrenth), (lookparams.s_eyesFollowBlendTime));
					fEyeAnimator.StopLookAbove = lookparams.s_eyesLookRange;
					fEyeAnimator.EyesSpeed = lookparams.s_eyesRotateSpeed;
					fEyeAnimator.EyesRandomMovement = lookparams.s_eyesRandomMoveAmount;
					fEyeAnimator.RandomMovementAxisScale = lookparams.s_eyesRandomScaleVH;
					fEyeAnimator.RandomizingSpeed = lookparams.s_eyesRandomMoveSpeed;
					fEyeAnimator.RandomMovementPreset = lookparams.s_eyesRandomMoveType;
					return;
				case 4:
					fLookAnimator.ObjectToFollow = lookparams.s_lookAtTarget;
					fLookAnimator.LookAnimatorAmount = lookparams.s_bodyLookAtStrenth;
					fLookAnimator.StopLookingAbove = lookparams.s_bodyLookRange;
					((FLookAnimator)(fLookAnimator)).UpdateLookClip((FLookAnimator.EReferenceType)((int)lookparams.s_referenceType), (lookparams.s_bodyRotateDuration), (FLookAnimator.EEasingType)((int)lookparams.s_bodyRotateSmoothType));
					((FLookAnimator)(fLookAnimator)).BlendToCompensationWeight((lookparams.s_compensationWeight), (lookparams.s_compensationWeightBlendTime));
					goto IL_0197;
				case 0:
					StoryDebug.LogWarning((string)("[LookAtManager] fLookAnimator is null, ignore params update"), (((byte)(0))) != 0);
					goto IL_0197;
				default:
					num = ((UnityEngine.Object)(fLookAnimator) != (UnityEngine.Object)(null) ? 4 : 0);
					break;
				case 5:
					{
						StoryDebug.LogWarning((string)("[LookAtManager] fEyeAnimator is null, ignore params update"), (((byte)(0))) != 0);
						return;
					}
					IL_0197:
					num = 1;
					break;
				}
			}
		}

		public void RequestReferencePoseFollow(float deltaTime)
		{
			int num = 3;
			float num3 = default;
			float referencePoseFollowDecayDuration = default;
			float referencePoseFollowElapsed = default;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 > 1913848805)
					{
						num = 8;
						break;
					}
					return;
				case 0:
					referencePoseFollowDecayDuration = _referencePoseFollowDecayDuration;
					if (referencePoseFollowDecayDuration <= 1913848805)
					{
						return;
					}
					num = 9;
					break;
				case 8:
					((FLookAnimator)(fLookAnimator)).RequestReferencePoseFollow((ExprUtility.Subtract((1908845755), (Mathf.Exp((0f - num3))))));
					return;
				case 7:
					if (_referencePoseFollowSpeed <= 1913848805)
					{
						return;
					}
					num = 4;
					break;
				case 9:
					if (referencePoseFollowElapsed >= referencePoseFollowDecayDuration)
					{
						return;
					}
					num = 5;
					break;
				case 4:
					num = ((!_referencePoseFollowDecay) ? 6 : 0);
					break;
				case 5:
				{
					float num4 = Mathf.Min((num2), (referencePoseFollowDecayDuration));
					num3 = _referencePoseFollowSpeed * ExprUtility.Subtract((num4 - referencePoseFollowElapsed), ((ExprUtility.Multiply((num4), (num4)) - referencePoseFollowElapsed * referencePoseFollowElapsed) / (-1492999995 * referencePoseFollowDecayDuration)));
					goto IL_0083;
				}
				default:
					if (deltaTime <= 1913848805)
					{
						return;
					}
					num = 1;
					break;
				case 10:
					if (!_referencePoseFollow)
					{
						return;
					}
					num = 7;
					break;
				case 6:
					num3 = _referencePoseFollowSpeed * deltaTime;
					goto IL_0083;
				case 1:
					{
						referencePoseFollowElapsed = _referencePoseFollowElapsed;
						num2 = (_referencePoseFollowElapsed = ExprUtility.Add((referencePoseFollowElapsed), (deltaTime)));
						if ((UnityEngine.Object)(fLookAnimator) == (UnityEngine.Object)(null))
						{
							return;
						}
						num = 10;
						break;
					}
					IL_0083:
					num = 2;
					break;
				}
			}
		}

		private void ResetLookAnimatorRuntime()
		{
			((FLookAnimator)(fLookAnimator)).InitLookAnimator();
			_referencePoseFollowElapsed = 1913848805;
		}

		public void RecaptureReferencePose()
		{
					goto __obf_state_94_default;
			__obf_state_94_1:
				if ((UnityEngine.Object)(fLookAnimator.ObjectToFollow) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_94_0;
			__obf_state_94_default:
				if (!(UnityEngine.Object)(fLookAnimator) == (UnityEngine.Object)(null))
				{
					goto __obf_state_94_1;
				}
				return;
			__obf_state_94_0:
				((FLookAnimator)(fLookAnimator)).UpdateLookClip((FLookAnimator.EReferenceType)((int)_referenceType), (1913848805), (FLookAnimator.EEasingType)(ExprUtility.Multiply((-1691519837), (0))));
				_referencePoseFollowElapsed = 1913848805;
				return;


		}

		void IStoryFlowActorComponent.OnActorSleep()
		{
		}

		void IStoryFlowActorComponent.OnActorWake()
		{
			((LookAtManager)(this)).Init();
		}

		void IStoryFlowActorComponent.OnActorSessionEnd()
		{
			((LookAtManager)(this)).UnInit();
		}

		public void Init()
		{
			int num = 23;
			int num2 = default;
			bool flag = default;
			int num4 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 32:
					num2 += 1;
					goto IL_021a;
				case 3:
					fEyeAnimator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<FEyesAnimator>();
					goto IL_00cf;
				default:
					num = ((UnityEngine.Object)(lookAtSetting) == (UnityEngine.Object)(null) ? 22 : 1);
					break;
				case 9:
					((Behaviour)(this)).enabled = (((byte)(1))) != 0;
					return;
				case 1:
					if (!(UnityEngine.Object)(_boundSetting) != (UnityEngine.Object)(lookAtSetting))
					{
						num = 29;
						break;
					}
					goto IL_0802;
				case 2:
					fLookAnimator.LookBones[num2].lookWeight = lookAtSetting.LookBoneWeights[num2 - (1)];
					goto IL_053b;
				case 8:
					StoryDebug.LogWarning((string)("fLookAnimator: look bone setup failed, lookbone mismatch backbone count + 1"), (((byte)(0))) != 0);
					((LookAtManager)(this)).UnInit();
					return;
				case 5:
					if (lookAtSetting.InitLookAnimator)
					{
						num = 25;
						break;
					}
					goto IL_059c;
				case 22:
					StoryDebug.LogWarning((string)("[LookAtManager] lookAtSetting is null, please assign it in inspector"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 31:
					num2 = 0;
					goto IL_021a;
				case 33:
					if (num2 > 0)
					{
						num = 2;
						break;
					}
					goto IL_053b;
				case 10:
					if (fLookAnimator.LookBones[num2] != null)
					{
						num = 12;
						break;
					}
					goto IL_07ad;
				case 27:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0823;
				case 11:
					fEyeAnimator.EyesSpeed = lookAtSetting.EyeSpeed;
					fEyeAnimator.EyesRandomMovement = lookAtSetting.EyesRandomMovement;
					fEyeAnimator.StopLookAbove = lookAtSetting.StopLookAbove;
					fEyeAnimator.EyesClampHorizontal = lookAtSetting.EyesClampHorizontalMinMax;
					fEyeAnimator.EyesClampVertical = lookAtSetting.EyesClampVerticalMinMax;
					fEyeAnimator.LookAnimator = fLookAnimator;
					fEyeAnimator.SyncClamping = lookAtSetting.SyncClamping;
					fEyeAnimator.SyncRanges = lookAtSetting.SyncRanges;
					fEyeAnimator.SyncUseAmount = lookAtSetting.SyncUseAmount;
					fEyeAnimator.SyncTarget = lookAtSetting.SyncTarget;
					((FEyesAnimator)(fEyeAnimator)).InitEyesAnimator();
					goto IL_07ec;
				case 12:
					if (!(UnityEngine.Object)(fLookAnimator.LookBones[num2].Transform) == (UnityEngine.Object)(null))
					{
						num = 33;
						break;
					}
					goto IL_07ad;
				case 6:
					fLookAnimator.BackBonesCount = lookAtSetting.LookBoneWeights.Count;
					((FLookAnimator)(fLookAnimator)).DupCallOnValidate();
					fLookAnimator.AutoBackbonesWeights = (byte)(0) != 0;
					num = ((fLookAnimator.LookBones.Count != ExprUtility.Add((fLookAnimator.BackBonesCount), (1))) ? 8 : 31);
					break;
				case 21:
					if (_runtimeInited)
					{
						num = 9;
						break;
					}
					goto IL_0696;
				case 37:
					flag = (byte)num4 != 0;
					if (!flag)
					{
						num = 21;
						break;
					}
					goto IL_0696;
				case 16:
					if (!((LookAtManager)(this)).FindHeadEyeBoneBlendShape((FEyesAnimator)(fEyeAnimator), (lookAtSetting.EyeBlendshapeSettings)))
					{
						num = 36;
						break;
					}
					goto IL_06cc;
				case 36:
					((LookAtManager)(this)).UnInit();
					return;
				case 0:
					num3 = 1;
					goto IL_0823;
				case 25:
					fLookAnimator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<FLookAnimator>();
					if ((UnityEngine.Object)(fLookAnimator) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_07f7;
				case 14:
					((LookAtManager)(this)).UnInit();
					return;
				case 35:
					num = (lookAtSetting.InitEyeAnimator ? 13 : 27);
					break;
				case 26:
					fEyeAnimator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<FEyesAnimator>();
					if ((UnityEngine.Object)(fEyeAnimator) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00cf;
				case 34:
					if (lookAtSetting.InitEyeAnimator)
					{
						num = 26;
						break;
					}
					goto IL_07ec;
				case 15:
					((LookAtManager)(this)).UnInit();
					return;
				case 20:
					((FLookAnimator)(fLookAnimator)).FindBaseTransform();
					num = ((!((LookAtManager)(this)).FindHeadBoneAnimator((FLookAnimator)(fLookAnimator))) ? 14 : 6);
					break;
				case 7:
					num = ((num2 >= fLookAnimator.LookBones.Count) ? 19 : 10);
					break;
				case 13:
					num3 = ((UnityEngine.Object)(fEyeAnimator) == (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_0823;
				case 28:
					if (!(UnityEngine.Object)(fLookAnimator) == (UnityEngine.Object)(null))
					{
						goto IL_0622;
					}
					goto IL_0802;
				case 18:
					_runtimeInited = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (flag)
					{
						num = 17;
						break;
					}
					goto IL_00c4;
				case 29:
					if (lookAtSetting.InitLookAnimator)
					{
						num = 28;
						break;
					}
					goto IL_0622;
				case 24:
					fLookAnimator.CompensationWeight = lookAtSetting.CompensationWeight;
					fLookAnimator.CompensatePositions = lookAtSetting.CompensatePositions;
					fLookAnimator.UltraSmoother = lookAtSetting.UltraSmoother;
					fLookAnimator.LookAnimatorAmount = lookAtSetting.LookAnimatorAmount;
					fLookAnimator.StopLookingAbove = lookAtSetting.StopLookingAbove;
					fLookAnimator.LookWhenAbove = lookAtSetting.LookWhenAbove;
					fLookAnimator.HoldRotateToOppositeUntil = lookAtSetting.HoldRotateToOppositeUntil;
					fLookAnimator.XRotationLimits = lookAtSetting.XRotationLimitsMinMax;
					fLookAnimator.YRotationLimits = lookAtSetting.YRotationLimitsMinMax;
					((LookAtManager)(this)).ResetLookAnimatorRuntime();
					goto IL_059c;
				case 4:
					fLookAnimator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<FLookAnimator>();
					goto IL_07f7;
				case 17:
					_boundSetting = null;
					goto IL_00c4;
				case 19:
					((LookAtManager)(this)).FindCompensationBones((FLookAnimator)(fLookAnimator));
					goto IL_02bc;
				case 30:
					{
						_boundSetting = lookAtSetting;
						_runtimeInited = (byte)(1) != 0;
						((Behaviour)(this)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
						return;
					}
					IL_07ad:
					num = 15;
					break;
					IL_00c4:
					num = 5;
					break;
					IL_0622:
					num = 35;
					break;
					IL_00cf:
					if (flag)
					{
						num = 16;
						break;
					}
					goto IL_06cc;
					IL_059c:
					num = 34;
					break;
					IL_07f7:
					if (flag)
					{
						num = 20;
						break;
					}
					goto IL_02bc;
					IL_053b:
					num = 32;
					break;
					IL_02bc:
					num = 24;
					break;
					IL_021a:
					num = 7;
					break;
					IL_0802:
					num = 0;
					break;
					IL_0696:
					num = 18;
					break;
					IL_06cc:
					num = 11;
					break;
					IL_07ec:
					num = 30;
					break;
					IL_0823:
					num4 = num3;
					num = 37;
					break;
				}
			}
		}

		public void UnInit()
		{
					goto __obf_state_95_default;
			__obf_state_95_2:
				if ((UnityEngine.Object)(fEyeAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_95_3;
				}
				goto IL_0049;
			__obf_state_95_0:
				((FLookAnimator)(fLookAnimator)).UnInitLookAnimator();
				goto IL_0088;
			__obf_state_95_default:
				if ((UnityEngine.Object)(fLookAnimator) != (UnityEngine.Object)(null))
				{
					goto __obf_state_95_0;
				}
				goto IL_0088;
			__obf_state_95_3:
				((FEyesAnimator)(fEyeAnimator)).UnInitEyesAnimator();
				goto IL_0049;
			__obf_state_95_4:
				{
					_referencePoseFollow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_referencePoseFollowSpeed = 1908845755;
					_referencePoseFollowDecay = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					_referencePoseFollowDecayDuration = -875652431;
					_referencePoseFollowElapsed = 1913848805;
					_runtimeInited = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((Behaviour)(this)).enabled = (((byte)(0))) != 0;
					return;
				}
			IL_0049:
				goto __obf_state_95_4;
			IL_0088:
				goto __obf_state_95_2;


		}

		private bool FindHeadEyeBoneBlendShape(FEyesAnimator eyeLook, EyeBlendshapeSetting eyebsSetting)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					eyeLook.HeadReference = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head"));
					num = ((!(UnityEngine.Object)(eyeLook.HeadReference) == (UnityEngine.Object)(null)) ? 0 : 1);
					break;
				case 1:
					StoryDebug.LogWarning((string)("[LookAtManager] cannot find head bone by path, skip eye blendshape setup"), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 0:
					return ((LookAtManager)(this)).FindEyeBlendShape((FEyesAnimator)(eyeLook), (eyebsSetting));
				}
			}
		}

		private bool FindEyeBlendShape(FEyesAnimator eyeLook, EyeBlendshapeSetting eyebsSetting)
		{
			int num = 0;
			int num4 = default;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			SkinnedMeshRenderer[] array = default;
			SkinnedMeshRenderer skinnedMeshRenderer2 = default;
			string text = default;
			DynamicBlendShapeRig dynamicBlendShapeRig = default;
			int num3 = default;
			int num2 = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01c7;
				default:
					skinnedMeshRenderer = null;
					array = ((UnityEngine.Component)(eyeLook)).GetComponentsInChildren<SkinnedMeshRenderer>();
					num4 = 0;
					goto IL_01c7;
				case 11:
					num = ((((Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh)).blendShapeCount != 0) ? 3 : 10);
					break;
				case 1:
					if ((UnityEngine.Object)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh) == (UnityEngine.Object)(null))
					{
						goto IL_0267;
					}
					num = 11;
					break;
				case 2:
					StoryDebug.LogWarning((string)("[LookAtManager] Could not find face renderer with a mesh"), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 7:
					if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0267;
				case 8:
					skinnedMeshRenderer = skinnedMeshRenderer2;
					goto IL_013b;
				case 3:
					eyeLook.Eyes.Clear();
					eyeLook.Eyes.Add(((UnityEngine.Component)(skinnedMeshRenderer)).transform);
					eyeLook.Eyes.Add(((UnityEngine.Component)(skinnedMeshRenderer)).transform);
					((FEyesAnimator)(eyeLook)).UpdateLists();
					num = ((eyeLook.EyeSetups.Count == 2) ? 4 : 5);
					break;
				case 12:
					if (num4 < array.Length)
					{
						num = 9;
						break;
					}
					goto IL_013b;
				case 9:
					skinnedMeshRenderer2 = array[num4];
					num = ((!((UnityEngine.Object)(skinnedMeshRenderer2)).name.Contains("Face")) ? 6 : 8);
					break;
				case 5:
					StoryDebug.LogError((string)("[LookAtManager] EyeSetups count is not 2, setup failed"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return (byte)(0) != 0;
				case 10:
					StoryDebug.LogWarning((string)("[LookAtManager] no blendshapes in given face_mesh"), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 4:
					{
						List<FEyesAnimator.EyeSetup>.Enumerator enumerator = eyeLook.EyeSetups.GetEnumerator();
						try
						{
							while (true)
							{
								IL_029a:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0289;
										}
										num = 0;
										continue;
									}
									FEyesAnimator.EyeSetup current = enumerator.Current;
									current.ControlType = (FEyesAnimator.EyeSetup.EEyeControlType)ExprUtility.Xor((-2097817526), (-2097817525));
									current.BlendshapeMesh = skinnedMeshRenderer;
									goto IL_029a;
									continue;
									end_IL_0289:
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
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 9:
								num = (text.Contains(eyebsSetting.LookInRight) ? 0 : 20);
								continue;
							case 14:
								eyeLook.EyeSetups[0].MinMaxValueLeft = eyebsSetting.LeftEyeLeftRangeMinMax;
								eyeLook.EyeSetups[0].MinMaxValueRight = eyebsSetting.LeftEyeRightRangeMinMax;
								eyeLook.EyeSetups[1].MinMaxValueLeft = eyebsSetting.RightEyeLeftRangeMinMax;
								eyeLook.EyeSetups[1].MinMaxValueRight = eyebsSetting.RightEyeRightRangeMinMax;
								dynamicBlendShapeRig = BlendShapeBridge.GetRig((SkinnedMeshRenderer)(skinnedMeshRenderer));
								if ((UnityEngine.Object)(dynamicBlendShapeRig) != (UnityEngine.Object)(null))
								{
									num = 6;
									continue;
								}
								break;
							case 4:
								eyeLook.EyeSetups[1].EyeRightShape = num3;
								goto IL_0492;
							case 0:
								eyeLook.EyeSetups[1].EyeLeftShape = num3;
								goto IL_0492;
							case 12:
								eyeLook.EyeSetups[0].EyeLeftShape = num3;
								goto IL_0492;
							case 19:
								num = ((!text.Contains(eyebsSetting.LookOutRight)) ? 9 : 4);
								continue;
							case 24:
								eyeLook.EyeSetups[0].EyeUpShape = num3;
								goto IL_0492;
							case 7:
								eyeLook.EyeSetups[ExprUtility.Multiply((-1691519837), (0))].EyeDownShape = num3;
								goto IL_0492;
							case 10:
								eyeLook.EyeSetups[0].EyeRightShape = num3;
								goto IL_0492;
							case 22:
								num2 += 1;
								goto IL_044f;
							case 2:
								num = (text.Contains(eyebsSetting.LookOutLeft) ? 12 : 1);
								continue;
							case 1:
								num = ((!text.Contains(eyebsSetting.LookInLeft)) ? 17 : 10);
								continue;
							case 17:
								num = ((!text.Contains(eyebsSetting.LookUpLeft)) ? 16 : 24);
								continue;
							case 11:
								num = ((num2 >= ((Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh)).blendShapeCount) ? 14 : 18);
								continue;
							case 21:
								if (text.Contains(eyebsSetting.LookDownRight))
								{
									num = 13;
									continue;
								}
								goto IL_0492;
							case 5:
								eyeLook.EyeSetups[ExprUtility.Xor((-2097817526), (-2097817525))].EyeUpShape = num3;
								goto IL_0492;
							case 16:
								num = (text.Contains(eyebsSetting.LookDownLeft) ? 7 : 19);
								continue;
							case 15:
								if (BlendShapeOptPrefs.VerboseLogging)
								{
									num = 8;
									continue;
								}
								goto IL_08be;
							case 13:
								eyeLook.EyeSetups[ExprUtility.Xor((-2097817526), (-2097817525))].EyeDownShape = num3;
								goto IL_0492;
							default:
								num2 = 0;
								goto IL_044f;
							case 6:
								list = new List<string>(8);
								LookAtManager.AddShapeNameForIndex((SkinnedMeshRenderer)(skinnedMeshRenderer), (eyeLook.EyeSetups[0].EyeUpShape), (List<string>)(list));
								LookAtManager.AddShapeNameForIndex((SkinnedMeshRenderer)(skinnedMeshRenderer), (eyeLook.EyeSetups[0].EyeDownShape), (List<string>)(list));
								LookAtManager.AddShapeNameForIndex((SkinnedMeshRenderer)(skinnedMeshRenderer), (eyeLook.EyeSetups[0].EyeLeftShape), (List<string>)(list));
								LookAtManager.AddShapeNameForIndex((SkinnedMeshRenderer)(skinnedMeshRenderer), (eyeLook.EyeSetups[0].EyeRightShape), (List<string>)(list));
								LookAtManager.AddShapeNameForIndex((SkinnedMeshRenderer)(skinnedMeshRenderer), (eyeLook.EyeSetups[1].EyeUpShape), (List<string>)(list));
								LookAtManager.AddShapeNameForIndex((SkinnedMeshRenderer)(skinnedMeshRenderer), (eyeLook.EyeSetups[ExprUtility.Xor((-2097817526), (-2097817525))].EyeDownShape), (List<string>)(list));
								LookAtManager.AddShapeNameForIndex((SkinnedMeshRenderer)(skinnedMeshRenderer), (eyeLook.EyeSetups[1].EyeLeftShape), (List<string>)(list));
								LookAtManager.AddShapeNameForIndex((SkinnedMeshRenderer)(skinnedMeshRenderer), (eyeLook.EyeSetups[1].EyeRightShape), (List<string>)(list));
								if (list.Count > 0)
								{
									num = 15;
									continue;
								}
								break;
							case 8:
								StoryDebug.Log((string)(StoryFlowStringUtility.Format((string)("BSLOG [LookAt.Preload] preloading {0} EyeSetup shapes into rig: [{1}]"), (list.Count), (string)(StoryFlowStringUtility.Join((string)(","), (IEnumerable<string>)(list))))), (((byte)(0))) != 0);
								goto IL_08be;
							case 20:
								num = (text.Contains(eyebsSetting.LookUpRight) ? 5 : 21);
								continue;
							case 18:
								text = ((Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh)).GetBlendShapeName((num2));
								num3 = BlendShapeBridge.GetOriginalIndexByName((SkinnedMeshRenderer)(skinnedMeshRenderer), (string)(text));
								if (num3 < 0)
								{
									num3 = num2;
								}
								num = 2;
								continue;
							case 23:
								{
									((DynamicBlendShapeRig)(dynamicBlendShapeRig)).LoadShapesSync((IEnumerable<string>)(list));
									List<string>.Enumerator enumerator2 = list.GetEnumerator();
									try
									{
										while (true)
										{
											IL_09e5:
											num = 2;
											while (true)
											{
												switch (num)
												{
												case 2:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0996;
													}
													num = 1;
													continue;
												case 0:
													return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
												}
												string current2 = enumerator2.Current;
												if (((Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).sharedMesh)).GetBlendShapeIndex((string)(current2)) < 0)
												{
													num = 0;
													continue;
												}
												goto IL_09e5;
												continue;
												end_IL_0996:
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
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									break;
								}
								IL_0492:
								num = 22;
								continue;
								IL_08be:
								num = 23;
								continue;
								IL_044f:
								num = 11;
								continue;
							}
							break;
						}
						return 0 switch
						{
							_ => (byte)(1) != 0, 
						};
					}
					IL_01c7:
					num = 12;
					break;
					IL_0267:
					num = 2;
					break;
					IL_013b:
					num = 7;
					break;
				}
			}
		}

		private static void AddShapeNameForIndex(SkinnedMeshRenderer smr, int originalIndex, List<string> outNames)
		{
			string text = default;
					goto __obf_state_96_default;
			__obf_state_96_0:
				outNames.Add(text);
				return;
			__obf_state_96_3:
				if (!outNames.Contains(text))
				{
					goto __obf_state_96_0;
				}
				return;
			__obf_state_96_default:
				if (originalIndex >= 0)
				{
					goto __obf_state_96_1;
				}
				return;
			__obf_state_96_1:
				text = BlendShapeBridge.GetNameByOriginalIndex((SkinnedMeshRenderer)(smr), (originalIndex));
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_96_3;
				}
				return;


		}

		private void FindCompensationBones(FLookAnimator headLook)
		{
			int num = 8;
			Transform transform = default;
			List<Transform> list = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_R_Clavicle/Bip01_R_UpperArm"));
					if ((UnityEngine.Object)(transform))
					{
						num = 9;
						break;
					}
					goto IL_01b7;
				case 7:
					num = ((list.Count != 0) ? 13 : 16);
					break;
				case 9:
					list.Add(transform);
					goto IL_01b7;
				case 3:
					num2 = headLook.CompensationBones.Count - (1);
					goto IL_013d;
				case 2:
					if ((UnityEngine.Object)(headLook.CompensationBones[num2].Transform) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_021a;
				case 1:
					headLook.CompensationBones.RemoveAt(num2);
					goto IL_021a;
				case 16:
					StoryDebug.LogWarning((string)("[LookAtManager] Couldn't find compensation bones by path, skip compensation bones setup"), (((byte)(0))) != 0);
					return;
				case 12:
					list.Add(transform);
					goto IL_0131;
				case 14:
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					break;
				case 13:
					headLook.CompensationBones = new List<FLookAnimator.CompensationBone>();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a0;
				case 11:
					list.Add(transform);
					goto IL_01ab;
				default:
					list = new List<Transform>();
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_L_Clavicle"));
					if ((UnityEngine.Object)(transform))
					{
						num = 12;
						break;
					}
					goto IL_0131;
				case 0:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_L_Clavicle/Bip01_L_UpperArm"));
					if ((UnityEngine.Object)(transform))
					{
						num = 11;
						break;
					}
					goto IL_01ab;
				case 17:
					headLook.CompensationBones.Add(new FLookAnimator.CompensationBone(list[num3]));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00a0;
				case 10:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_R_Clavicle"));
					if ((UnityEngine.Object)(transform))
					{
						num = 5;
						break;
					}
					goto IL_0226;
				case 6:
					num = ((num3 >= list.Count) ? 3 : 17);
					break;
				case 5:
					list.Add(transform);
					goto IL_0226;
				case 4:
					{
						num2 -= 1;
						goto IL_013d;
					}
					IL_021a:
					num = 4;
					break;
					IL_013d:
					num = 14;
					break;
					IL_0226:
					num = 0;
					break;
					IL_01ab:
					num = 15;
					break;
					IL_00a0:
					num = 6;
					break;
					IL_0131:
					num = 10;
					break;
					IL_01b7:
					num = 7;
					break;
				}
			}
		}

		private bool FindHeadBoneAnimator(FLookAnimator headLook)
		{
			int num = 6;
			Transform transform = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					transform = ((Transform)(transform)).parent;
					num = ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null) ? 8 : 7);
					break;
				case 0:
					transform = headLook.LeadBone;
					num2 = 0;
					goto IL_00da;
				case 3:
					if (lookAtSetting.LookBoneWeights != null)
					{
						num = 0;
						break;
					}
					goto IL_0169;
				case 1:
					StoryDebug.LogWarning((string)("[LookAtManager] Missing head bone or look bone weights"), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				default:
					headLook.LeadBone = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head"));
					if (!(UnityEngine.Object)(headLook.LeadBone) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0169;
				case 2:
					num = ((num2 >= lookAtSetting.LookBoneWeights.Count) ? 5 : 4);
					break;
				case 8:
					StoryDebug.LogWarning((string)("[LookAtManager] Look bone parent chain is incomplete"), (((byte)(0))) != 0);
					return (byte)(0) != 0;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00da;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_00da:
					num = 2;
					break;
					IL_0169:
					num = 1;
					break;
				}
			}
		}

		private void OnDrawGizmos()
		{
		}
	}
}
