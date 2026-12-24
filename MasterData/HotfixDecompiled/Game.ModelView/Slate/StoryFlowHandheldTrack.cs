namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 手持物轨道")]
	[Description("StoryFlow 手持物轨道：在角色挂点上挂载 / 卸载手持物并驱动其自身动画。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/手持物")]
	public sealed class StoryFlowHandheldTrack : StoryFlowTransitionDrivenTrackBase
	{
		private struct ActiveHandheldClipInfo
		{
			public StoryFlowHandheldClip clip;

			public float localTime;

			public float overlapWeight;

			public StoryFlowClipIdentity clipIdentity;

			public StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset asset;

			public StoryFlowHandheldInstanceKey instanceKey;

			public bool hasOverrideClaim;
		}

		private const float DefaultHandheldJumpTransitionDuration = 1f;

		[Tooltip("该轨道对应的手持槽位；右手 / 左手为保留槽位，自定义槽位从 2 起")]
		public StoryFlowHandheldSlotKind slotKind;

		[Tooltip("自定义槽位号；0 / 1 被右手左手默认占用，最小为 2")]
		public int customSlotId = 2;

		private readonly List<StoryFlowAnimationClipState> _clipStates = new List<StoryFlowAnimationClipState>();

		private readonly List<StoryFlowHandheldClip> _orderedClips = new List<StoryFlowHandheldClip>();

		private readonly List<StoryFlowClipIdentity> _lastClipKeys = new List<StoryFlowClipIdentity>();

		private readonly List<StoryFlowHandheldSlotState> _slotStates = new List<StoryFlowHandheldSlotState>();

		private static string _nameAttributeDisplayName;

		private StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset _currentClipAsset;

		private readonly List<ActiveHandheldClipInfo> _activeClips = new List<ActiveHandheldClipInfo>();

		private readonly List<StoryFlowAnimationClipState> _overrideStates = new List<StoryFlowAnimationClipState>();

		private bool isCustomSlot => slotKind == (StoryFlowHandheldSlotKind)2;

		public int resolvedSlotId
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (int)slotKind;
					case 0:
						return Mathf.Max((2), (customSlotId));
					}
					num = ((slotKind == (StoryFlowHandheldSlotKind)2) ? 0 : 2);
				}
			}
		}

		protected override float defaultJumpTransitionDuration => 1908845755;

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;

		protected override bool releaseOwnerFullyOnExit => (byte)(0) != 0;

		public override string info => "手持物 Clip";

		public override string trackDisplayName => ((StoryFlowHandheldTrack)(this)).ResolveSlotDisplayName();

		private static string nameAttributeDisplayName
		{
			get
			{
				if (_nameAttributeDisplayName == null)
				{
					int num = 2;
					int num2 = default;
					object[] customAttributes = default;
					NameAttribute nameAttribute2 = default;
					NameAttribute nameAttribute = default;
					object obj = default;
					while (true)
					{
						switch (num)
						{
						case 5:
							if (num2 >= customAttributes.Length)
							{
								goto IL_005d;
							}
							num = 1;
							continue;
						case 0:
							num2 = ExprUtility.Add((num2), (1));
							goto IL_0032;
						case 3:
							nameAttribute2 = nameAttribute;
							goto IL_005d;
						case 4:
							break;
						default:
							customAttributes = typeof(StoryFlowHandheldTrack).GetCustomAttributes(typeof(NameAttribute), (byte)(1) != 0);
							nameAttribute2 = null;
							num2 = 0;
							goto IL_0032;
						case 1:
							{
								nameAttribute = customAttributes[num2] as NameAttribute;
								num = ((nameAttribute == null) ? 0 : 3);
								continue;
							}
							IL_005d:
							obj = ((nameAttribute2 == null) ? string.Empty : nameAttribute2.name);
							num = 4;
							continue;
							IL_0032:
							num = 5;
							continue;
						}
						break;
					}
					_nameAttributeDisplayName = (string)obj;
				}
				return _nameAttributeDisplayName;
			}
		}

		private string ResolveSlotDisplayName()
		{
			return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(StoryFlowHandheldTrack.nameAttributeDisplayName), (string)(" ["), (string)(((StoryFlowHandheldTrack)(this)).ResolveSlotName()), (string)("]"));
		}

		private string ResolveSlotName()
		{
			int num = 2;
			StoryFlowHandheldSlotKind storyFlowHandheldSlotKind = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (storyFlowHandheldSlotKind == (StoryFlowHandheldSlotKind)(1))
					{
						return "左手";
					}
					num = 0;
					continue;
				case 0:
					return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("槽位 "), (string)(((StoryFlowHandheldTrack)(this)).resolvedSlotId.ToString()));
				}
				storyFlowHandheldSlotKind = slotKind;
				if (storyFlowHandheldSlotKind != StoryFlowHandheldSlotKind.RightHand)
				{
					num = 1;
					continue;
				}
				return "右手";
			}
		}

		private void RefreshSlotDisplayName()
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CutsceneTrack)(this)).name = (string)(text);
					return;
				case 0:
					if (((StoryFlowHandheldTrack)(this)).IsSystemSlotDisplayName((string)(((CutsceneTrack)(this)).name)))
					{
						num = 1;
						continue;
					}
					return;
				}
				text = ((StoryFlowHandheldTrack)(this)).ResolveSlotDisplayName();
				if (!string.Equals(((CutsceneTrack)(this)).name, text))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private bool IsSystemSlotDisplayName(string currentName)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (string.Equals(currentName, GetType().Name))
					{
						goto IL_011a;
					}
					num = 2;
					break;
				case 0:
					return (byte)(1) != 0;
				case 2:
					if (!(currentName == "右手"))
					{
						num = 6;
						break;
					}
					goto IL_010f;
				case 8:
					num = (string.IsNullOrEmpty(StoryFlowHandheldTrack.nameAttributeDisplayName) ? 9 : 7);
					break;
				case 5:
					if (currentName.StartsWith("槽位 ", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))))
					{
						num = 10;
						break;
					}
					goto IL_00d8;
				case 1:
					return (byte)(1) != 0;
				default:
					if (!string.IsNullOrEmpty(currentName))
					{
						num = 11;
						break;
					}
					goto IL_011a;
				case 4:
					return (byte)(1) != 0;
				case 6:
					if (!(currentName == "左手"))
					{
						num = 5;
						break;
					}
					goto IL_010f;
				case 7:
					return currentName.StartsWith(StoryFlowHandheldTrack.nameAttributeDisplayName, (StringComparison)(4));
				case 10:
				{
					if (int.TryParse(currentName.Substring(3), out var _))
					{
						num = 4;
						break;
					}
					goto IL_00d8;
				}
				case 9:
					{
						return (byte)(0) != 0;
					}
					IL_011a:
					num = 0;
					break;
					IL_010f:
					num = 1;
					break;
					IL_00d8:
					num = 8;
					break;
				}
			}
		}

		protected override bool OnInitializeTrack()
		{
			((StoryFlowHandheldTrack)(this)).RefreshSlotDisplayName();
			return ((CutsceneTrack)(this)).root != null;
		}

		protected override bool TryBeginTrackEvaluation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null);
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((((CutsceneTrack)(this)).root == null) ? 2 : 1);
			}
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseCharacterRuntimeOwnerAndBuffers(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void ClearTrackFrameBuffers()
		{
			_clipStates.Clear();
			_orderedClips.Clear();
			_lastClipKeys.Clear();
			_slotStates.Clear();
			_activeClips.Clear();
			_overrideStates.Clear();
		}

		protected unsafe override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			int num = 9;
			List<StoryFlowHandheldSlotState> list3 = default;
			StoryFlowHandheldSlotState item = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = default;
			StoryFlowTransitionResolution storyFlowTransitionResolution = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			List<StoryFlowHandheldSlotState> list2 = default;
			StoryFlowHandheldHandOverrideConfig storyFlowHandheldHandOverrideConfig = default;
			bool flag2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				List<StoryFlowHandheldSlotState> list;
				StoryFlowHandheldSlotState storyFlowHandheldSlotState;
				switch (num)
				{
				case 0:
				{
					list3.Add(item);
					StoryFlowHandheldSubmission storyFlowHandheldSubmission = new StoryFlowHandheldSubmission(((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0)), rootTime, storyFlowTrackEvaluationSignals.effectivePreviousTime, ((CutsceneTrack)(this)).name, (StoryFlowHandheldSourceKind)(0), _slotStates, _clipStates, _overrideStates, storyFlowTransitionResolution.mode, storyFlowTransitionResolution.transitionDuration, ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve);
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitHandheld((storyFlowHandheldSubmission), (this));
					goto IL_00f5;
				}
				case 4:
					StoryFlowTimelineStateKeyUtility.CopyClipKeys((IList<StoryFlowAnimationClipState>)(_clipStates), (List<StoryFlowClipIdentity>)(_lastClipKeys));
					return;
				case 8:
					num3 = (((StoryFlowHandheldTrack)(this)).HasSharedIdentityWithLastFrame() ? 1 : 0);
					goto IL_0243;
				case 1:
					list = list2;
					storyFlowHandheldSlotState = StoryFlowHandheldSubmissionBuilder.BuildEmptySlotState((((StoryFlowHandheldTrack)(this)).resolvedSlotId));
					goto IL_026d;
				default:
					storyFlowHandheldHandOverrideConfig = ((StoryFlowHandheldTrack)(this)).CollectClipStates((rootTime), (List<StoryFlowAnimationClipState>)(_clipStates));
					flag2 = _clipStates.Count > 0;
					storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
					num = (flag2 ? 8 : 5);
					break;
				case 2:
				{
					_slotStates.Clear();
					List<StoryFlowHandheldSlotState> slotStates = _slotStates;
					if (!flag2)
					{
						list2 = slotStates;
						num = 1;
					}
					else
					{
						list2 = slotStates;
						num = 3;
					}
					break;
				}
				case 3:
					list = list2;
					storyFlowHandheldSlotState = StoryFlowHandheldSubmissionBuilder.BuildSlotState((((StoryFlowHandheldTrack)(this)).resolvedSlotId), in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _currentClipAsset)), (0), (_clipStates.Count), in *(StoryFlowHandheldHandOverrideConfig*)((UIntPtr)(&storyFlowHandheldHandOverrideConfig)));
					goto IL_026d;
				case 5:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0243;
				case 7:
				{
					bool flag = (byte)num2 != 0;
					storyFlowTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTransition((storyFlowTrackEvaluationSignals), (rootTime), ((flag ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
					if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00f5;
				}
				case 6:
					{
						_lastClipKeys.Clear();
						return;
					}
					IL_0243:
					num2 = num3;
					num = 7;
					break;
					IL_00f5:
					num = ((!flag2) ? 6 : 4);
					break;
					IL_026d:
					item = storyFlowHandheldSlotState;
					list3 = list;
					num = 0;
					break;
				}
			}
		}

		private unsafe StoryFlowHandheldHandOverrideConfig CollectClipStates(float rootTime, List<StoryFlowAnimationClipState> results)
		{
			int num = 4;
			int num6 = default;
			ActiveHandheldClipInfo activeHandheldClipInfo3 = default;
			ActiveHandheldClipInfo activeHandheldClipInfo = default;
			float num3 = default;
			StoryFlowAnimationClipState item = default;
			float num4 = default;
			bool flag = default;
			ActiveHandheldClipInfo activeHandheldClipInfo2 = default;
			int num2 = default;
			int num5 = default;
			bool flag2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0060;
				case 14:
					activeHandheldClipInfo3 = _activeClips[num6];
					if (((StoryFlowHandheldInstanceKey*)((nint)(&activeHandheldClipInfo3.instanceKey)))->Equals((activeHandheldClipInfo.instanceKey)))
					{
						num = 9;
						break;
					}
					goto IL_00db;
				case 9:
					results.Add(((StoryFlowHandheldClip)(activeHandheldClipInfo3.clip)).SampleObjectAnimationState((activeHandheldClipInfo3.clipIdentity), (activeHandheldClipInfo3.asset), (activeHandheldClipInfo3.localTime), (StoryFlowTimelineClipBlendUtility.EvaluateGroupBlendWeight((activeHandheldClipInfo3.overlapWeight), (num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (1908845755)))));
					item = ((StoryFlowHandheldClip)(activeHandheldClipInfo3.clip)).SampleHandOverrideState((activeHandheldClipInfo3.clipIdentity), (activeHandheldClipInfo3.asset), (activeHandheldClipInfo3.localTime), (StoryFlowTimelineClipBlendUtility.EvaluateGroupBlendWeight((activeHandheldClipInfo3.overlapWeight), (num4), ((flag ? ((byte)1) : ((byte)0))) != 0, (((StoryFlowActorActionClipBase)(activeHandheldClipInfo3.clip)).EvaluateExplicitFadeWeight((activeHandheldClipInfo3.localTime))))));
					if ((UnityEngine.Object)(item.clip) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00db;
				case 11:
					flag = (byte)(1) != 0;
					goto IL_01f9;
				case 1:
					num = ((num6 < _activeClips.Count) ? 14 : 16);
					break;
				case 5:
					num3 += activeHandheldClipInfo2.overlapWeight;
					goto IL_0264;
				default:
					results.Clear();
					_overrideStates.Clear();
					((StoryFlowHandheldTrack)(this)).CollectActiveClips((rootTime));
					num2 = ((StoryFlowHandheldTrack)(this)).FindWinnerIndex();
					num = ((num2 < 0) ? 12 : 13);
					break;
				case 15:
					num5 += 1;
					goto IL_0057;
				case 10:
					num4 += activeHandheldClipInfo2.overlapWeight;
					goto IL_01f9;
				case 7:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0060;
				case 3:
					num = ((num5 < _activeClips.Count) ? 2 : 7);
					break;
				case 6:
					if (!activeHandheldClipInfo2.hasOverrideClaim)
					{
						num = 11;
						break;
					}
					if (flag2)
					{
						num = 10;
						break;
					}
					goto IL_01f9;
				case 2:
					activeHandheldClipInfo2 = _activeClips[num5];
					flag2 = ((StoryFlowHandheldInstanceKey*)((nint)(&activeHandheldClipInfo2.instanceKey)))->Equals((activeHandheldClipInfo.instanceKey));
					if (flag2)
					{
						num = 5;
						break;
					}
					goto IL_0264;
				case 12:
					_currentClipAsset = default;
					return default;
				case 13:
					activeHandheldClipInfo = _activeClips[num2];
					_currentClipAsset = activeHandheldClipInfo.asset;
					num3 = 1913848805;
					num4 = 1913848805;
					flag = (byte)(0) != 0;
					num5 = 0;
					goto IL_0057;
				case 0:
					_overrideStates.Add(item);
					goto IL_00db;
				case 16:
					{
						return StoryFlowHandheldSubmissionBuilder.BuildHandOverride(in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)(&activeHandheldClipInfo.asset)), (ExprUtility.Multiply((-1691519837), (0))), (_overrideStates.Count));
					}
					IL_0060:
					num = 1;
					break;
					IL_00db:
					num = 8;
					break;
					IL_01f9:
					num = 15;
					break;
					IL_0057:
					num = 3;
					break;
					IL_0264:
					num = 6;
					break;
				}
			}
		}

		private unsafe void CollectActiveClips(float rootTime)
		{
			int num = 7;
			StoryFlowHandheldClip storyFlowHandheldClip = default;
			int num2 = default;
			List<ActiveHandheldClipInfo> list5 = default;
			ref ActiveHandheldClipInfo reference4 = default;
			int hasOverrideClaim = default;
			ActiveHandheldClipInfo item = default;
			float num4 = default;
			float num5 = default;
			List<ActiveHandheldClipInfo> list2 = default;
			ref ActiveHandheldClipInfo reference2 = default;
			StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset asset = default;
			StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset resolvedHandheldAsset = default;
			while (true)
			{
				List<ActiveHandheldClipInfo> list3;
				ref ActiveHandheldClipInfo reference3;
				List<ActiveHandheldClipInfo> list;
				ref ActiveHandheldClipInfo reference;
				int num3;
				switch (num)
				{
				case 8:
					storyFlowHandheldClip = _orderedClips[num2];
					if (!(rootTime < ((Slate.ActionClip)(storyFlowHandheldClip)).startTime))
					{
						num = 1;
						continue;
					}
					goto IL_003f;
				case 5:
				{
					List<ActiveHandheldClipInfo> list4 = list5;
					reference4.hasOverrideClaim = (byte)hasOverrideClaim != 0;
					list4.Add(item);
					goto IL_003f;
				}
				case 3:
					num4 = Mathf.Clamp((ExprUtility.Subtract((rootTime), (((Slate.ActionClip)(storyFlowHandheldClip)).startTime))), (1913848805), (((Slate.ActionClip)(storyFlowHandheldClip)).length));
					num5 = ((StoryFlowActorActionClipBase)(storyFlowHandheldClip)).EvaluateOverlapWeight((num4));
					if (!(num5 <= 1913848805))
					{
						num = 6;
						continue;
					}
					goto IL_003f;
				case 0:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00f5;
				case 2:
					list3 = list2;
					reference3 = ref reference2;
					if (asset.overrideTargets != StoryFlowHandOverrideTargets.None)
					{
						reference2 = ref reference3;
						list2 = list3;
						num = 4;
						continue;
					}
					goto IL_025c;
				case 10:
					if (num2 < _orderedClips.Count)
					{
						num = 8;
						continue;
					}
					return;
				case 9:
					list = list2;
					reference = ref reference2;
					num3 = 0;
					break;
				case 6:
					asset = ((StoryFlowHandheldClip)(storyFlowHandheldClip)).ResolveAsset(out *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)(&resolvedHandheldAsset)));
					list3 = _activeClips;
					item = new ActiveHandheldClipInfo
					{
						clip = storyFlowHandheldClip,
						localTime = num4,
						overlapWeight = num5,
						clipIdentity = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this), (Slate.IDirectable)(storyFlowHandheldClip)),
						asset = asset,
						instanceKey = StoryFlowHandheldSubmissionBuilder.ResolveInstanceKey(in *(StoryFlowHandheldSubmissionBuilder.ResolvedHandheldAsset*)((UIntPtr)(&resolvedHandheldAsset)))
					};
					reference3 = ref item;
					if (asset.isValid)
					{
						reference2 = ref reference3;
						list2 = list3;
						num = 2;
						continue;
					}
					goto IL_025c;
				case 1:
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowHandheldClip)).endTime))
					{
						num = 3;
						continue;
					}
					goto IL_003f;
				case 4:
					list = list2;
					reference = ref reference2;
					num3 = ((UnityEngine.Object)(asset.handOverrideAnimation) != (UnityEngine.Object)(null) ? 1 : 0);
					break;
				default:
					{
						_activeClips.Clear();
						((StoryFlowSequencerTrackBase)(this)).CollectBlendedClips<StoryFlowHandheldClip>((List<StoryFlowHandheldClip>)(_orderedClips), (Func<StoryFlowHandheldClip, bool>)(null));
						num2 = 0;
						goto IL_00f5;
					}
					IL_003f:
					num = 0;
					continue;
					IL_025c:
					reference2 = ref reference3;
					list2 = list3;
					num = 9;
					continue;
					IL_00f5:
					num = 10;
					continue;
				}
				hasOverrideClaim = num3;
				reference4 = ref reference;
				list5 = list;
				num = 5;
			}
		}

		private int FindWinnerIndex()
		{
			int result = default;
			float num2 = default;
			int num3 = default;
			ActiveHandheldClipInfo activeHandheldClipInfo = default;
						goto __obf_state_390_default;
			__obf_state_390_default:
				result = -1;
				num2 = 943836882;
				num3 = 0;
				goto IL_005e;
			__obf_state_390_5:
				if (num3 < _activeClips.Count)
				{
					goto __obf_state_390_0;
				}
				return result;
			__obf_state_390_2:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_005e;
			__obf_state_390_4:
				num2 = activeHandheldClipInfo.overlapWeight;
				result = num3;
				goto IL_0055;
			__obf_state_390_0:
				activeHandheldClipInfo = _activeClips[num3];
				if (activeHandheldClipInfo.asset.isValid)
				{
					goto __obf_state_390_1;
				}
				goto IL_0055;
			__obf_state_390_1:
				{
					if (!(activeHandheldClipInfo.overlapWeight <= num2))
					{
						goto __obf_state_390_4;
					}
					goto IL_0055;
				}
			IL_005e:
				goto __obf_state_390_5;
			IL_0055:
				goto __obf_state_390_2;


		}

		private bool HasSharedIdentityWithLastFrame()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					return StoryFlowTimelineStateKeyUtility.HasSharedClipIdentity((IList<StoryFlowClipIdentity>)(_lastClipKeys), (IList<StoryFlowAnimationClipState>)(_clipStates));
				}
				num = ((_lastClipKeys.Count != 0) ? 1 : 0);
			}
		}
	}
}
