namespace Slate
{
	[Description("The Animator Track works with an 'Animator' Component attached on the actor, but does not require or use the Controller assigned. Instead animation clips can be played directly.\n\nMultiple Animator Tracks can also be added each representing a different animation layer. Root Motion will only be used in Animator Track of Layer 0 (if enabled), which is always the first (bottom) Track.")]
	[Icon(typeof(Animator))]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	public class AnimatorTrack : CutsceneTrack
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<AnimatorTrack, bool> <>9__34_0;

			internal bool <OnInitialize>b__34_0(AnimatorTrack t)
			{
				return ((CutsceneTrack)(t)).isActive;
			}
		}

		private const int ROOTMOTION_FRAMERATE = 30;

		public AvatarMask mask;

		public AnimationBlendMode blendMode;

		[Range(0f, 1f)]
		public float weight = 1908845755;

		[ShowIf("isMasterTrack", 1, false)]
		public bool useRootMotion = (byte)(1) != 0;

		[ShowIf("isMasterTrack", 1, false)]
		public bool applyFootIK;

		[SerializeField]
		[HideInInspector]
		public bool isRootMotionPreBaked;

		[SerializeField]
		[HideInInspector]
		private List<Vector3> rmPositions;

		[SerializeField]
		[HideInInspector]
		private List<Quaternion> rmRotations;

		private int activeClips;

		private float compountClipsWeight;

		private Dictionary<PlayAnimatorClip, int> ports;

		private PlayableGraph graph;

		private AnimationPlayableOutput animationOutput;

		private AnimationLayerMixerPlayable masterLayerMixer;

		private AnimationMixerPlayable clipsMixer;

		private AnimatorControllerPlayable animatorPlayable;

		private List<AnimatorTrack> siblingTracks;

		private bool wasRootMotion;

		private AnimatorCullingMode wasCullingMode;

		private bool useBakedRootMotion;

		private Animator _animator;

		public Animator animator
		{
			get
			{
								goto __obf_state_308_default;
				__obf_state_308_3:
					if ((UnityEngine.Object)(((UnityEngine.Component)(_animator)).gameObject) != (UnityEngine.Object)(((GameObject)(((CutsceneTrack)(this)).actor)).gameObject))
					{
						goto IL_001e;
					}
					goto IL_0026;
				__obf_state_308_2:
					_animator = ((GameObject)(((CutsceneTrack)(this)).actor)).GetComponentInChildren<Animator>();
					goto IL_0026;
				__obf_state_308_default:
					if (!(UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
					{
						goto __obf_state_308_3;
					}
					goto IL_001e;
				__obf_state_308_0:
					{
						return _animator;
					}
				IL_0026:
					goto __obf_state_308_0;
				IL_001e:
					goto __obf_state_308_2;


			}
		}

		public override string info
		{
			get
			{
				int num = 2;
				string text3 = default;
				object obj4 = default;
				object obj2 = default;
				object obj = default;
				object obj6 = default;
				object obj5 = default;
				object format = default;
				object arg = default;
				object arg2 = default;
				while (true)
				{
					object obj3;
					string text2;
					object obj7;
					object obj8;
					string text5;
					switch (num)
					{
					case 0:
					{
						string text4 = text3;
						if (!useRootMotion)
						{
							obj4 = text4;
							num = 6;
						}
						else
						{
							obj4 = text4;
							num = 4;
						}
						continue;
					}
					case 4:
						obj3 = obj4;
						text2 = " | Use RM";
						goto IL_0138;
					case 5:
						obj7 = obj2;
						obj8 = obj;
						text5 = "None";
						goto IL_010d;
					case 3:
						text3 = (string)obj6 + (string)obj5;
						break;
					case 7:
						obj7 = obj2;
						obj8 = obj;
						text5 = ((UnityEngine.Object)(mask)).name;
						goto IL_010d;
					case 6:
						obj3 = obj4;
						text2 = " | No RM";
						goto IL_0138;
					case 1:
						text3 = string.Format((string)format, arg, arg2, blendMode);
						if (((AnimatorTrack)(this)).isMasterTrack)
						{
							num = 0;
							continue;
						}
						break;
					default:
						{
							string text = ((CutsceneTrack)(this)).layerOrder.ToString();
							if (!(UnityEngine.Object)(mask) != (UnityEngine.Object)(null))
							{
								obj = text;
								obj2 = "Layer: {0} | Mask: {1} | {2}";
								num = 5;
							}
							else
							{
								obj = text;
								obj2 = "Layer: {0} | Mask: {1} | {2}";
								num = 7;
							}
							continue;
						}
						IL_0138:
						obj5 = text2;
						obj6 = obj3;
						num = 3;
						continue;
						IL_010d:
						arg2 = text5;
						arg = obj8;
						format = obj7;
						num = 1;
						continue;
					}
					break;
				}
				return text3;
			}
		}

		public override bool isLocked
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(0) != 0;
					default:
						num = ((!((CutsceneTrack)(this)).isLocked) ? 3 : 2);
						break;
					case 4:
						return ((AnimatorTrack)(this)).isMasterTrack;
					case 3:
						num = ((!isRootMotionPreBaked) ? 0 : 4);
						break;
					case 2:
						return (byte)(1) != 0;
					}
				}
			}
		}

		public bool isMasterTrack => ((CutsceneTrack)(this)).layerOrder == ExprUtility.Multiply((-1691519837), (0));

		public bool isLastTrack => ((CutsceneTrack)(this)).layerOrder == siblingTracks.Count - ExprUtility.Xor((-2097817526), (-2097817525));

		private AnimatorTrack masterTrack => siblingTracks[ExprUtility.Multiply((-1691519837), (0))];

		protected override bool OnInitialize()
		{
			int num = 0;
			AnimatorTrack animatorTrack = default;
			IEnumerable<AnimatorTrack> enumerable = default;
			Func<AnimatorTrack, bool> func = default;
			while (true)
			{
				AnimatorTrack animatorTrack2;
				IEnumerable<AnimatorTrack> enumerable2;
				Func<AnimatorTrack, bool> func2;
				switch (num)
				{
				case 4:
					animatorTrack2 = animatorTrack;
					enumerable2 = enumerable;
					func2 = (<>c.<>9__34_0 = (AnimatorTrack t) => ((CutsceneTrack)(t)).isActive);
					goto IL_00d4;
				case 1:
					animatorTrack2 = this;
					enumerable2 = ((IEnumerable)(((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).children)).OfType<AnimatorTrack>();
					func2 = <>c.<>9__34_0;
					if (func2 == null)
					{
						func = func2;
						enumerable = enumerable2;
						animatorTrack = animatorTrack2;
						num = 4;
						break;
					}
					goto IL_00d4;
				default:
					num = ((!(UnityEngine.Object)(((AnimatorTrack)(this)).animator) == (UnityEngine.Object)(null)) ? 1 : 2);
					break;
				case 2:
					UnityEngine.Debug.LogError(("Animator Track requires that the actor has the Animator Component attached."), (UnityEngine.Object)(((CutsceneTrack)(this)).actor));
					return (byte)(0) != 0;
				case 3:
					{
						animatorTrack.siblingTracks = ((IEnumerable<AnimatorTrack>)(((IEnumerable<AnimatorTrack>)(((IEnumerable<AnimatorTrack>)(enumerable)).Where((Func<AnimatorTrack, bool>)(func)))).Reverse())).ToList();
						return (byte)(1) != 0;
					}
					IL_00d4:
					func = func2;
					enumerable = enumerable2;
					animatorTrack = animatorTrack2;
					num = 3;
					break;
				}
			}
		}

		protected override void OnEnter()
		{
			bool flag = default;
						goto __obf_state_309_default;
			__obf_state_309_2:
				((AnimatorTrack)(this)).BakeRootMotion();
				goto IL_002f;
			__obf_state_309_default:
				activeClips = 0;
				if (((AnimatorTrack)(this)).isMasterTrack)
				{
					goto __obf_state_309_0;
				}
				goto IL_0089;
			__obf_state_309_3:
				((GameObject)(((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0089;
			__obf_state_309_0:
				wasCullingMode = ((Animator)(((AnimatorTrack)(this)).animator)).cullingMode;
				((Animator)(((AnimatorTrack)(this)).animator)).cullingMode = (AnimatorCullingMode)(0);
				wasRootMotion = ((Animator)(((AnimatorTrack)(this)).animator)).applyRootMotion;
				((Animator)(((AnimatorTrack)(this)).animator)).applyRootMotion = (((byte)(0))) != 0;
				flag = ((GameObject)(((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).gameObject)).activeSelf;
				((GameObject)(((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((AnimatorTrack)(this)).CreateAndPlayTree();
				if (useRootMotion)
				{
					goto __obf_state_309_2;
				}
				goto IL_002f;
			__obf_state_309_1:
				{
					activeClips = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
			IL_002f:
				goto __obf_state_309_3;
			IL_0089:
				goto __obf_state_309_1;


		}

		protected unsafe override void OnUpdate(float time, float previousTime)
		{
						goto __obf_state_310_default;
			__obf_state_310_3:
				if (!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((AnimatorTrack)(this)).masterTrack.graph)))->IsValid())
				{
					return;
				}
				goto __obf_state_310_2;
			__obf_state_310_2:
				if (((AnimatorTrack)(this)).isLastTrack)
				{
					goto __obf_state_310_0;
				}
				return;
			__obf_state_310_0:
				((AnimatorTrack)(((AnimatorTrack)(this)).masterTrack)).PostUpdateMasterTrack((time), (previousTime));
				return;
			__obf_state_310_1:
				if (!((GameObject)(((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).gameObject)).activeInHierarchy)
				{
					return;
				}
				goto __obf_state_310_3;
			__obf_state_310_default:
				if ((UnityEngine.Object)(((AnimatorTrack)(this)).animator) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_310_1;


		}

		private unsafe void PostUpdateMasterTrack(float time, float previousTime)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (useBakedRootMotion)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					num = ((num2 >= siblingTracks.Count) ? 1 : 3);
					break;
				case 1:
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->Evaluate((time - previousTime));
					if (useRootMotion)
					{
						num = 5;
						break;
					}
					return;
				case 3:
				{
					float num3 = ExprUtility.Multiply((siblingTracks[num2].compountClipsWeight), (siblingTracks[num2].weight));
					(masterLayerMixer).SetInputWeight((ExprUtility.Add((num2), (1))), (num3));
					num2 += 1;
					goto IL_004c;
				}
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004c;
				case 0:
					{
						((AnimatorTrack)(this)).ApplyBakedRootMotion((time));
						return;
					}
					IL_004c:
					num = 2;
					break;
				}
			}
		}

		protected override void OnReverseEnter()
		{
						goto __obf_state_311_default;
			__obf_state_311_0:
				wasCullingMode = ((Animator)(((AnimatorTrack)(this)).animator)).cullingMode;
				((Animator)(((AnimatorTrack)(this)).animator)).cullingMode = (AnimatorCullingMode)(ExprUtility.Multiply((-1691519837), (0)));
				wasRootMotion = ((Animator)(((AnimatorTrack)(this)).animator)).applyRootMotion;
				((Animator)(((AnimatorTrack)(this)).animator)).applyRootMotion = (((byte)(0))) != 0;
				((AnimatorTrack)(this)).CreateAndPlayTree();
				return;
			__obf_state_311_default:
				activeClips = 0;
				if (((AnimatorTrack)(this)).isMasterTrack)
				{
					goto __obf_state_311_0;
				}
				return;


		}

		protected override void OnExit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((AnimatorTrack)(this)).isLastTrack)
					{
						break;
					}
					return;
				case 0:
					((AnimatorTrack)(((AnimatorTrack)(this)).masterTrack)).PostExitMasterTrack();
					return;
				}
				num = 0;
			}
		}

		private unsafe void PostExitMasterTrack()
		{
						goto __obf_state_312_default;
			__obf_state_312_default:
				((Animator)(((AnimatorTrack)(this)).animator)).applyRootMotion = ((wasRootMotion ? ((byte)1) : ((byte)0))) != 0;
				((Animator)(((AnimatorTrack)(this)).animator)).cullingMode = (AnimatorCullingMode)((int)wasCullingMode);
				if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->IsValid())
				{
					goto __obf_state_312_1;
				}
				goto IL_00b1;
			__obf_state_312_3:
				((AnimatorTrack)(this)).ApplyBakedRootMotion((((CutsceneTrack)(this)).endTime - ((CutsceneTrack)(this)).startTime));
				return;
			__obf_state_312_1:
				((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->Destroy();
				goto IL_00b1;
			__obf_state_312_2:
				{
					if (useRootMotion)
					{
						goto __obf_state_312_3;
					}
					return;
				}
			IL_00b1:
				goto __obf_state_312_2;


		}

		protected unsafe override void OnReverse()
		{
						goto __obf_state_313_default;
			__obf_state_313_1:
				((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->Destroy();
				goto IL_0032;
			__obf_state_313_2:
				if (useRootMotion)
				{
					goto __obf_state_313_0;
				}
				return;
			__obf_state_313_default:
				if (((AnimatorTrack)(this)).isMasterTrack)
				{
					goto __obf_state_313_3;
				}
				return;
			__obf_state_313_0:
				((AnimatorTrack)(this)).ApplyBakedRootMotion((1913848805));
				return;
			__obf_state_313_3:
				{
					((Animator)(((AnimatorTrack)(this)).animator)).applyRootMotion = ((wasRootMotion ? ((byte)1) : ((byte)0))) != 0;
					((Animator)(((AnimatorTrack)(this)).animator)).cullingMode = (AnimatorCullingMode)((int)wasCullingMode);
					if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->IsValid())
					{
						goto __obf_state_313_1;
					}
					goto IL_0032;
				}
			IL_0032:
				goto __obf_state_313_2;


		}

		public void EnableClip(PlayAnimatorClip playAnimClip, float clipWeight)
		{
			int num = 2;
			AnimationMixerPlayable animationMixerPlayable3 = default;
			int num6 = default;
			AnimationMixerPlayable animationMixerPlayable = default;
			int num4 = default;
			float num2 = default;
			while (true)
			{
				AnimationMixerPlayable animationMixerPlayable2;
				int num5;
				float num3;
				switch (num)
				{
				case 1:
					animationMixerPlayable2 = animationMixerPlayable3;
					num5 = num6;
					num3 = clipWeight;
					goto IL_010c;
				case 3:
					(animationMixerPlayable).SetInputWeight((num4), (num2));
					if (activeClips == (1))
					{
						num = 6;
						continue;
					}
					goto IL_00c8;
				case 0:
					animationMixerPlayable2 = animationMixerPlayable3;
					num5 = num6;
					num3 = 1908845755;
					goto IL_010c;
				case 6:
					compountClipsWeight = clipWeight;
					goto IL_00c8;
				case 4:
					if (activeClips >= 2)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					{
						compountClipsWeight = 1908845755;
						return;
					}
					IL_010c:
					num2 = num3;
					num4 = num5;
					animationMixerPlayable = animationMixerPlayable2;
					num = 3;
					continue;
					IL_00c8:
					num = 4;
					continue;
				}
				activeClips += 1;
				int num7 = ports[playAnimClip];
				AnimationMixerPlayable animationMixerPlayable4 = clipsMixer;
				if (activeClips != (1))
				{
					num6 = num7;
					animationMixerPlayable3 = animationMixerPlayable4;
					num = 1;
				}
				else
				{
					num6 = num7;
					animationMixerPlayable3 = animationMixerPlayable4;
					num = 0;
				}
			}
		}

		public void UpdateClip(PlayAnimatorClip playAnimClip, float clipTime, float clipPrevious, float clipWeight)
		{
			int num = 8;
			AnimationMixerPlayable animationMixerPlayable3 = default;
			int num5 = default;
			float num6 = default;
			AnimationMixerPlayable animationMixerPlayable2 = default;
			int num3 = default;
			while (true)
			{
				AnimationMixerPlayable animationMixerPlayable;
				int num2;
				float num4;
				switch (num)
				{
				case 4:
					(animationMixerPlayable3).SetInputWeight((num5), (num6));
					if (activeClips == 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a3;
				case 0:
					compountClipsWeight = 1908845755;
					return;
				case 2:
					if (activeClips == ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						continue;
					}
					goto IL_0032;
				case 1:
					animationMixerPlayable = animationMixerPlayable2;
					num2 = num3;
					num4 = 1908845755;
					goto IL_0151;
				case 5:
					compountClipsWeight = 1913848805;
					goto IL_00a3;
				case 6:
					compountClipsWeight = clipWeight;
					goto IL_0032;
				case 3:
					if (activeClips >= 2)
					{
						num = 0;
						continue;
					}
					return;
				case 7:
					{
						animationMixerPlayable = animationMixerPlayable2;
						num2 = num3;
						num4 = clipWeight;
						goto IL_0151;
					}
					IL_0032:
					num = 3;
					continue;
					IL_0151:
					num6 = num4;
					num5 = num2;
					animationMixerPlayable3 = animationMixerPlayable;
					num = 4;
					continue;
					IL_00a3:
					num = 2;
					continue;
				}
				int num7 = ports[playAnimClip];
				((clipsMixer).GetInput((num7))).SetTime((clipTime));
				AnimationMixerPlayable animationMixerPlayable4 = clipsMixer;
				if (activeClips != (1))
				{
					num3 = num7;
					animationMixerPlayable2 = animationMixerPlayable4;
					num = 7;
				}
				else
				{
					num3 = num7;
					animationMixerPlayable2 = animationMixerPlayable4;
					num = 1;
				}
			}
		}

		public void DisableClip(PlayAnimatorClip playAnimClip, float clipWeight)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					compountClipsWeight = 1913848805;
					return;
				}
				activeClips -= 1;
				int num2 = ports[playAnimClip];
				(clipsMixer).SetInputWeight((num2), (1913848805));
				if (activeClips == 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void CreateAndPlayTree()
		{
			int num = 2;
			int num3 = default;
			AnimatorTrack animatorTrack = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((AnimationLayerMixerPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref masterLayerMixer)))->SetLayerAdditive(((uint)num3), (((animatorTrack.blendMode == (AnimationBlendMode)(1)) ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0102;
				case 1:
				{
					animatorTrack = siblingTracks[num2];
					Playable playable = ((AnimatorTrack)(animatorTrack)).CreateClipsMixer((graph));
					num3 = num2 + (1);
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->Connect((playable), (ExprUtility.Multiply((-1691519837), (0))), (masterLayerMixer), (num3));
					(masterLayerMixer).SetInputWeight((num3), (1908845755));
					if ((UnityEngine.Object)(animatorTrack.mask) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_024f;
				}
				default:
					graph = PlayableGraph.Create();
					animationOutput = AnimationPlayableOutput.Create((graph), (string)("Animation"), (Animator)(((AnimatorTrack)(this)).animator));
					masterLayerMixer = AnimationLayerMixerPlayable.Create((graph), (ExprUtility.Add((siblingTracks.Count), (1))));
					animatorPlayable = AnimatorControllerPlayable.Create((graph), (RuntimeAnimatorController)(((Animator)(((AnimatorTrack)(this)).animator)).runtimeAnimatorController));
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->Connect((animatorPlayable), (0), (masterLayerMixer), (ExprUtility.Multiply((-1691519837), (0))));
					(masterLayerMixer).SetInputWeight((0), (1908845755));
					num2 = 0;
					goto IL_0102;
				case 0:
					((AnimationLayerMixerPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref masterLayerMixer)))->SetLayerMaskFromAvatarMask(((uint)num3), (AvatarMask)(animatorTrack.mask));
					goto IL_024f;
				case 4:
					num = ((num2 >= siblingTracks.Count) ? 5 : 1);
					break;
				case 5:
					{
						(animationOutput).SetSourcePlayable((masterLayerMixer));
						return;
					}
					IL_024f:
					num = 3;
					break;
					IL_0102:
					num = 4;
					break;
				}
			}
		}

		private unsafe Playable CreateClipsMixer(PlayableGraph graph)
		{
			int num = 3;
			List<PlayAnimatorClip> list = default;
			int num2 = default;
			ref AnimationClipPlayable reference2 = default;
			int num3 = default;
			AnimationClipPlayable animationClipPlayable = default;
			PlayAnimatorClip playAnimatorClip = default;
			ref AnimationClipPlayable reference = default;
			while (true)
			{
				ref AnimationClipPlayable reference3;
				int num4;
				switch (num)
				{
				default:
					list = ((IEnumerable<PlayAnimatorClip>)(((IEnumerable)(((CutsceneTrack)(this)).clips)).OfType<PlayAnimatorClip>())).ToList();
					ports = new Dictionary<PlayAnimatorClip, int>();
					clipsMixer = AnimationMixerPlayable.Create((graph), (list.Count), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0179;
				case 2:
					((AnimationClipPlayable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)))->SetApplyFootIK((((byte)num3)) != 0);
					((PlayableGraph*)((nint)(&graph)))->Connect((animationClipPlayable), (ExprUtility.Multiply((-1691519837), (0))), (clipsMixer), (num2));
					(clipsMixer).SetInputWeight((num2), (1913848805));
					ports[playAnimatorClip] = num2;
					num2 += 1;
					goto IL_0179;
				case 1:
					reference3 = ref reference;
					num4 = 0;
					goto IL_01a1;
				case 4:
					num = ((num2 >= list.Count) ? 5 : 0);
					break;
				case 6:
					reference3 = ref reference;
					num4 = (((AnimatorTrack)(this)).isMasterTrack ? 1 : 0);
					goto IL_01a1;
				case 0:
					playAnimatorClip = list[num2];
					animationClipPlayable = AnimationClipPlayable.Create((graph), (AnimationClip)(playAnimatorClip.animationClip));
					if (applyFootIK)
					{
						reference = ref animationClipPlayable;
						num = 6;
					}
					else
					{
						reference = ref animationClipPlayable;
						num = 1;
					}
					break;
				case 5:
					{
						PlayableExtensions.Pause((clipsMixer));
						return (Playable)(clipsMixer);
					}
					IL_01a1:
					num3 = num4;
					reference2 = ref reference3;
					num = 2;
					break;
					IL_0179:
					num = 4;
					break;
				}
			}
		}

		public void PreBakeRootMotion()
		{
			((Slate.IDirector)(((CutsceneTrack)(this)).root)).Sample((-787880427));
			((Slate.IDirector)(((CutsceneTrack)(this)).root)).Sample((1913848805));
			isRootMotionPreBaked = (byte)(1) != 0;
		}

		public void ClearPreBakeRootMotion()
		{
			((Slate.IDirector)(((CutsceneTrack)(this)).root)).Sample((1913848805));
			rmPositions = new List<Vector3>();
			rmRotations = new List<Quaternion>();
			isRootMotionPreBaked = (byte)(0) != 0;
		}

		private unsafe void BakeRootMotion()
		{
			int num = 2;
			int num5 = default;
			Rigidbody rigidbody = default;
			float num3 = default;
			float num2 = default;
			Quaternion quaternion = default;
			Vector3 item = default;
			Vector3 vector = default;
			while (true)
			{
				Quaternion quaternion2;
				Vector3 vector2;
				switch (num)
				{
				case 7:
					quaternion2 = ((Transform)(((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).transform)).localRotation;
					goto IL_0418;
				case 13:
				{
					float num4 = ExprUtility.Multiply((siblingTracks[num5].compountClipsWeight), (siblingTracks[num5].weight));
					(masterLayerMixer).SetInputWeight((num5 + (1)), (num4));
					num5 += 1;
					goto IL_03cd;
				}
				case 18:
					((Animator)(((AnimatorTrack)(this)).animator)).applyRootMotion = (((byte)(0))) != 0;
					useBakedRootMotion = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 16:
					vector2 = ((Rigidbody)(rigidbody)).position;
					goto IL_040a;
				case 9:
					((Rigidbody)(rigidbody)).MovePosition((((Transform)(((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).transform)).localPosition));
					((Rigidbody)(rigidbody)).MoveRotation((((Transform)(((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).transform)).localRotation));
					goto IL_0083;
				case 8:
					if (activeClips > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 12;
						break;
					}
					goto IL_03fe;
				case 14:
					useBakedRootMotion = (byte)(0) != 0;
					((Animator)(((AnimatorTrack)(this)).animator)).applyRootMotion = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					rmPositions = new List<Vector3>();
					rmRotations = new List<Quaternion>();
					num3 = -311718313;
					num2 = ((CutsceneTrack)(this)).startTime - num3;
					goto IL_02d1;
				case 4:
				{
					Quaternion item2 = quaternion;
					rmPositions.Add(item);
					rmRotations.Add(item2);
					num2 += num3;
					goto IL_02d1;
				}
				case 6:
					num = ((num5 < siblingTracks.Count) ? 13 : 8);
					break;
				case 5:
					((AnimatorTrack)(this)).EvaluateTrackClips((num2), (num2 - num3));
					num5 = 0;
					goto IL_03cd;
				case 12:
					((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref graph)))->Evaluate((num3));
					goto IL_03fe;
				case 10:
					num = ((!(num2 <= ExprUtility.Add((((CutsceneTrack)(this)).endTime), (num3)))) ? 11 : 5);
					break;
				case 17:
					vector2 = ((Transform)(((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).transform)).localPosition;
					goto IL_040a;
				case 15:
					num = ((UnityEngine.Object)(rigidbody) != (UnityEngine.Object)(null) ? 16 : 17);
					break;
				case 3:
					rigidbody = ((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).GetComponent<Rigidbody>();
					if ((UnityEngine.Object)(rigidbody) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0083;
				case 1:
					quaternion2 = ((Rigidbody)(rigidbody)).rotation;
					goto IL_0418;
				default:
					num = (isRootMotionPreBaked ? 18 : 3);
					break;
				case 0:
					item = vector;
					num = ((!(UnityEngine.Object)(rigidbody) != (UnityEngine.Object)(null)) ? 7 : 1);
					break;
				case 11:
					{
						((Animator)(((AnimatorTrack)(this)).animator)).applyRootMotion = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
						useBakedRootMotion = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						return;
					}
					IL_0418:
					quaternion = quaternion2;
					num = 4;
					break;
					IL_03fe:
					num = 15;
					break;
					IL_0083:
					num = 14;
					break;
					IL_040a:
					vector = vector2;
					num = 0;
					break;
					IL_03cd:
					num = 6;
					break;
					IL_02d1:
					num = 10;
					break;
				}
			}
		}

		private void EvaluateTrackClips(float time, float previousTime)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<IDirectable> enumerator = ((Slate.IDirectable)(this)).children.GetEnumerator();
				IDirectable current = default;
				while (true)
				{
					int num = 8;
					while (true)
					{
						switch (num)
						{
						case 0:
							((Slate.IDirectable)(current)).Update((time - ((Slate.IDirectable)(current)).startTime), (previousTime - ((Slate.IDirectable)(current)).startTime));
							goto IL_0107;
						case 9:
							((Slate.IDirectable)(current)).Exit();
							break;
						case 4:
							if (time >= ((Slate.IDirectable)(current)).endTime)
							{
								num = 5;
								continue;
							}
							break;
						case 3:
							if (time >= ((Slate.IDirectable)(current)).startTime)
							{
								num = 2;
								continue;
							}
							goto IL_0107;
						case 8:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							return;
						case 6:
							((Slate.IDirectable)(current)).Enter();
							goto IL_00a0;
						default:
							current = enumerator.Current;
							if (time >= ((Slate.IDirectable)(current)).startTime)
							{
								num = 7;
								continue;
							}
							goto IL_00a0;
						case 7:
							if (previousTime < ((Slate.IDirectable)(current)).startTime)
							{
								num = 6;
								continue;
							}
							goto IL_00a0;
						case 2:
							if (time <= ((Slate.IDirectable)(current)).endTime)
							{
								num = 0;
								continue;
							}
							goto IL_0107;
						case 5:
							{
								if (previousTime < ((Slate.IDirectable)(current)).endTime)
								{
									num = 9;
									continue;
								}
								break;
							}
							IL_0107:
							num = 4;
							continue;
							IL_00a0:
							num = 3;
							continue;
						}
						break;
					}
				}
			}
			}
		}

		private void ApplyBakedRootMotion(float time)
		{
			int num = 3;
			Transform transform6 = default;
			Vector3 vector3 = default;
			Vector3 vector2 = default;
			float num5 = default;
			float num6 = default;
			int num3 = default;
			int num4 = default;
			int num2 = default;
			bool flag = default;
			Transform transform4 = default;
			Quaternion quaternion3 = default;
			Quaternion quaternion2 = default;
			Transform transform2 = default;
			Vector3 vector = default;
			Transform transform = default;
			Quaternion quaternion = default;
			while (true)
			{
				Transform transform7;
				Vector3 vector4;
				Transform transform8;
				Quaternion quaternion4;
				int num7;
				switch (num)
				{
				case 2:
					transform7 = transform6;
					vector4 = vector3;
					goto IL_01f0;
				case 7:
					transform7 = transform6;
					vector4 = Vector3.Lerp((vector2), (vector3), (Mathf.InverseLerp((num5), (num6), (time))));
					goto IL_01f0;
				case 5:
				{
					num3 = num4;
					num5 = ExprUtility.Multiply((num2), (-311718313));
					num6 = (float)num3 * -311718313;
					vector2 = rmPositions[num2];
					vector3 = rmPositions[num3];
					flag = Vector3.Distance((vector2), (vector3)) > 1908845755;
					Transform transform5 = ((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).transform;
					if (!flag)
					{
						transform6 = transform5;
						num = 7;
					}
					else
					{
						transform6 = transform5;
						num = 2;
					}
					break;
				}
				case 8:
					transform8 = transform4;
					quaternion4 = quaternion3;
					goto IL_021c;
				case 4:
					num7 = ExprUtility.Subtract((rmPositions.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01c6;
				case 1:
					transform8 = transform4;
					quaternion4 = Quaternion.Lerp((quaternion2), (quaternion3), (Mathf.InverseLerp((num5), (num6), (time))));
					goto IL_021c;
				default:
					num2 = Mathf.FloorToInt((time * 479382049));
					num3 = num2 + (1);
					if (num3 >= rmPositions.Count)
					{
						num = 4;
						break;
					}
					num7 = num3;
					goto IL_01c6;
				case 6:
				{
					((Transform)(transform2)).localPosition = (vector);
					quaternion2 = rmRotations[num2];
					quaternion3 = rmRotations[num3];
					Transform transform3 = ((UnityEngine.Component)(((AnimatorTrack)(this)).animator)).transform;
					if (!flag)
					{
						transform4 = transform3;
						num = 1;
					}
					else
					{
						transform4 = transform3;
						num = 8;
					}
					break;
				}
				case 0:
					{
						((Transform)(transform)).localRotation = (quaternion);
						return;
					}
					IL_01f0:
					vector = vector4;
					transform2 = transform7;
					num = 6;
					break;
					IL_01c6:
					num4 = num7;
					num = 5;
					break;
					IL_021c:
					quaternion = quaternion4;
					transform = transform8;
					num = 0;
					break;
				}
			}
		}
	}
}
