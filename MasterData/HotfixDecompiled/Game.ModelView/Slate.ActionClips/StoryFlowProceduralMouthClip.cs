namespace Slate.ActionClips
{
	[Name("StoryFlow 程序化口型Clip")]
	[Description("程序化口型：配对话 ID，按 Clip 局部时间采样口型烘焙数据，支持重叠交叉与显式淡入淡出。")]
	[Category("StoryFlow 序列器")]
	[Attachable(new System.Type[] { typeof(StoryFlowProceduralMouthTrack) })]
	public class StoryFlowProceduralMouthClip : StoryFlowActorActionClipBase, IStoryFlowSourceRangeTimelineClip, IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralMouthClipParams>
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowProceduralMouthClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowProceduralMouthClipParams>();

		[SerializeField]
		[HideInInspector]
		private float _sourceStartTime;

		[SerializeField]
		[HideInInspector]
		private float _sourceEndTime;

		private BakedData _bakedData;

		private int _bakedDataDialogueId;

		private bool _bakedDataResolveFailed;

		[NonSerialized]
		private int _cachedInfoDialogueId;

		[NonSerialized]
		private StoryFlowProceduralMouthDialogueInfo _cachedInfo;

		[NonSerialized]
		private bool _hasCachedInfo;

		private const float DefaultFadeInTime = 0.3f;

		private const float DefaultFadeOutTime = 0.3f;

		public StoryFlowActorPolymorphicConfig<StoryFlowProceduralMouthClipParams> polymorphicConfig
		{
			get
			{
				return config;
			}
			set
			{
				config = value;
			}
		}

		public override bool canCrossBlend => (byte)(1) != 0;

		protected override bool supportsExplicitFadeRegion => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override bool isValid => ((IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralMouthClipParams>)(this)).GetCfg().dialogueId > 0;

		float IStoryFlowSourceRangeTimelineClip.sourceStartTime
		{
			get
			{
				return _sourceStartTime;
			}
			set
			{
				_sourceStartTime = value;
			}
		}

		float IStoryFlowSourceRangeTimelineClip.sourceEndTime
		{
			get
			{
				return _sourceEndTime;
			}
			set
			{
				_sourceEndTime = value;
			}
		}

		unsafe UnityEngine.Object IStoryFlowSourceRangeTimelineClip.storyFlowSourceAsset
		{
			get
			{
				switch (0)
				{
				default:
				{
					BakedData result = default;
					if (!((StoryFlowProceduralMouthClip)(this)).TryGetBakedData(out *(BakedData*)((UIntPtr)(&result))))
					{
						return null;
					}
					return result;
				}
				}
			}
		}

		unsafe float IStoryFlowSourceRangeTimelineClip.storyFlowSourceAssetLength
		{
			get
			{
				int num = 0;
				BakedData bakedData = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((StoryFlowProceduralMouthClip)(this)).TryGetBakedData(out *(BakedData*)((UIntPtr)(&bakedData))))
						{
							return 1913848805;
						}
						break;
					case 1:
						return bakedData.duration;
					}
					num = 1;
				}
			}
		}

		unsafe bool IStoryFlowSourceRangeTimelineClip.hasStoryFlowSourceAsset
		{
			get
			{
				BakedData bakedData = default;
				return ((StoryFlowProceduralMouthClip)(this)).TryGetBakedData(out *(BakedData*)((UIntPtr)(&bakedData)));
			}
		}

		public unsafe override string info
		{
			get
			{
				StoryFlowProceduralMouthDialogueInfo storyFlowProceduralMouthDialogueInfo = default;
				int dialogueId = default;
								goto __obf_state_693_default;
				__obf_state_693_default:
					if (((StoryFlowProceduralMouthClip)(this)).TryGetDialogueInfo(out *(StoryFlowProceduralMouthDialogueInfo*)((UIntPtr)(&storyFlowProceduralMouthDialogueInfo))))
					{
						goto __obf_state_693_0;
					}
					goto IL_0022;
				__obf_state_693_2:
					dialogueId = ((IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralMouthClipParams>)(this)).GetCfg().dialogueId;
					if (dialogueId > 0)
					{
						goto __obf_state_693_1;
					}
					return "口型 未配置";
				__obf_state_693_0:
					if (!string.IsNullOrEmpty(storyFlowProceduralMouthDialogueInfo.dialogueText))
					{
						goto __obf_state_693_3;
					}
					goto IL_0022;
				__obf_state_693_3:
					return storyFlowProceduralMouthDialogueInfo.dialogueText;
				__obf_state_693_1:
					{
						return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("口型 对话"), (dialogueId));
					}
				IL_0022:
					goto __obf_state_693_2;


			}
		}

		protected override void OnCreate()
		{
			((Slate.ActionClip)(this)).OnCreate();
			fadeInTime = -1530698754;
			fadeOutTime = -1530698754;
		}

		private unsafe bool TryGetDialogueInfo(out StoryFlowProceduralMouthDialogueInfo info)
		{
			int num = 0;
			int dialogueId = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_cachedInfo = default;
					return (byte)(0) != 0;
				case 4:
					if (_cachedInfoDialogueId == dialogueId)
					{
						num = 2;
						break;
					}
					goto IL_0046;
				case 2:
					info = _cachedInfo;
					return info.groupId > ExprUtility.Multiply((-1691519837), (0));
				default:
					dialogueId = ((IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralMouthClipParams>)(this)).GetCfg().dialogueId;
					if (_hasCachedInfo)
					{
						num = 4;
						break;
					}
					goto IL_0046;
				case 5:
					_cachedInfoDialogueId = dialogueId;
					_hasCachedInfo = (byte)(1) != 0;
					num = (StoryFlowProceduralMouthBakedDataResolver.TryGetDialogueInfo((Transform)(((UnityEngine.Component)(this)).transform), (dialogueId), out info) ? 1 : 3);
					break;
				case 1:
					{
						_cachedInfo = info;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0046:
					num = 5;
					break;
				}
			}
		}

		private unsafe bool TryGetBakedData(out BakedData bakedData)
		{
			int num = 4;
			int dialogueId = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					_bakedDataDialogueId = dialogueId;
					_bakedDataResolveFailed = (byte)(1) != 0;
					num = (StoryFlowProceduralMouthBakedDataResolver.TryResolve((Transform)(((UnityEngine.Component)(this)).transform), (dialogueId), out bakedData) ? 5 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					if (_bakedDataDialogueId == dialogueId)
					{
						num = 6;
						break;
					}
					goto IL_0098;
				default:
					bakedData = _bakedData;
					num = ((UnityEngine.Object)(bakedData) != (UnityEngine.Object)(null) ? 1 : 3);
					break;
				case 3:
					dialogueId = ((IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralMouthClipParams>)(this)).GetCfg().dialogueId;
					if (_bakedDataResolveFailed)
					{
						num = 7;
						break;
					}
					goto IL_0098;
				case 5:
					{
						_bakedData = bakedData;
						_bakedDataResolveFailed = (byte)(0) != 0;
						return (byte)(1) != 0;
					}
					IL_0098:
					num = 0;
					break;
				}
			}
		}

		internal unsafe bool TrySampleMouthState(StoryFlowProceduralMouthTrack track, float localTime, float weight, out StoryFlowProceduralMouthClipState state)
		{
			int num = 9;
			ref StoryFlowProceduralMouthClipState reference15 = default;
			StoryFlowClipIdentity storyFlowClipIdentity15 = default;
			int num43 = default;
			float num45 = default;
			float num47 = default;
			float num49 = default;
			ref StoryFlowProceduralMouthClipState reference18 = default;
			StoryFlowClipIdentity storyFlowClipIdentity18 = default;
			int num61 = default;
			float num60 = default;
			float num59 = default;
			string text = default;
			float num31 = default;
			float num29 = default;
			int num27 = default;
			StoryFlowClipIdentity storyFlowClipIdentity8 = default;
			ref StoryFlowProceduralMouthClipState reference9 = default;
			ref StoryFlowProceduralMouthClipState reference12 = default;
			StoryFlowClipIdentity storyFlowClipIdentity11 = default;
			int num36 = default;
			float num38 = default;
			BakedFrame bakedFrame = default;
			BakedData bakedData = default;
			int num3 = default;
			StoryFlowClipIdentity storyFlowClipIdentity2 = default;
			ref StoryFlowProceduralMouthClipState reference3 = default;
			ref StoryFlowProceduralMouthClipState reference6 = default;
			StoryFlowClipIdentity storyFlowClipIdentity5 = default;
			int num19 = default;
			float num18 = default;
			float num17 = default;
			float num16 = default;
			float num15 = default;
			ref StoryFlowProceduralMouthClipState reference17 = default;
			StoryFlowClipIdentity storyFlowClipIdentity17 = default;
			int num52 = default;
			float num54 = default;
			float num56 = default;
			float num58 = default;
			ref StoryFlowProceduralMouthClipState reference10 = default;
			StoryFlowClipIdentity storyFlowClipIdentity9 = default;
			int num34 = default;
			float num33 = default;
			ref StoryFlowProceduralMouthClipState reference5 = default;
			StoryFlowClipIdentity storyFlowClipIdentity4 = default;
			int num6 = default;
			float num8 = default;
			float num10 = default;
			float num12 = default;
			float num14 = default;
			ref StoryFlowProceduralMouthClipState reference = default;
			StoryFlowClipIdentity clipKey = default;
			int dialogueId = default;
			float vowelRatioA = default;
			float vowelRatioI = default;
			float vowelRatioU = default;
			float vowelRatioE = default;
			float vowelRatioO = default;
			while (true)
			{
				ref StoryFlowProceduralMouthClipState reference14;
				StoryFlowClipIdentity storyFlowClipIdentity14;
				int num42;
				float num44;
				float num46;
				float num48;
				float num50;
				ref StoryFlowProceduralMouthClipState reference11;
				StoryFlowClipIdentity storyFlowClipIdentity10;
				int num35;
				float num37;
				float num39;
				ref StoryFlowProceduralMouthClipState reference7;
				StoryFlowClipIdentity storyFlowClipIdentity6;
				int num20;
				float num21;
				float num22;
				float num23;
				float num24;
				float num25;
				ref StoryFlowProceduralMouthClipState reference8;
				StoryFlowClipIdentity storyFlowClipIdentity7;
				int num26;
				float num28;
				float num30;
				float num32;
				ref StoryFlowProceduralMouthClipState reference2;
				StoryFlowClipIdentity storyFlowClipIdentity;
				int num2;
				float num4;
				switch (num)
				{
				case 11:
					reference14 = ref reference15;
					storyFlowClipIdentity14 = storyFlowClipIdentity15;
					num42 = num43;
					num44 = num45;
					num46 = num47;
					num48 = num49;
					num50 = 1908845755;
					goto IL_034d;
				case 17:
				{
					ref StoryFlowProceduralMouthClipState reference19 = ref reference18;
					StoryFlowClipIdentity storyFlowClipIdentity19 = storyFlowClipIdentity18;
					int num62 = num61;
					float num63 = num60;
					float num64 = num59;
					if (!(text == "U"))
					{
						num31 = num64;
						num29 = num63;
						num27 = num62;
						storyFlowClipIdentity8 = storyFlowClipIdentity19;
						reference9 = ref reference19;
						num = 13;
					}
					else
					{
						num31 = num64;
						num29 = num63;
						num27 = num62;
						storyFlowClipIdentity8 = storyFlowClipIdentity19;
						reference9 = ref reference19;
						num = 8;
					}
					break;
				}
				case 10:
					reference11 = ref reference12;
					storyFlowClipIdentity10 = storyFlowClipIdentity11;
					num35 = num36;
					num37 = num38;
					num39 = 1913848805;
					goto IL_02c3;
				case 14:
				{
					StoryFlowProceduralMouthClipParams storyFlowProceduralMouthClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralMouthClipParams>)(this)).GetCfg();
					bakedFrame = ((BakedData)(bakedData)).GetFrame((ExprUtility.Add((localTime), (storyFlowProceduralMouthClipParams.timeOffset))));
					text = StoryFlowProceduralMouthClip.ResolveDominantPhoneme((List<BakedPhonemeRatio>)(bakedFrame.phonemes));
					StoryFlowClipIdentity storyFlowClipIdentity13 = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(track)).root), (Slate.IDirectable)(track), (Slate.IDirectable)(this));
					int dialogueId2 = storyFlowProceduralMouthClipParams.dialogueId;
					if (!(text == "A"))
					{
						num3 = dialogueId2;
						storyFlowClipIdentity2 = storyFlowClipIdentity13;
						reference3 = ref state;
						num = 6;
					}
					else
					{
						num3 = dialogueId2;
						storyFlowClipIdentity2 = storyFlowClipIdentity13;
						reference3 = ref state;
						num = 15;
					}
					break;
				}
				case 12:
					reference7 = ref reference6;
					storyFlowClipIdentity6 = storyFlowClipIdentity5;
					num20 = num19;
					num21 = num18;
					num22 = num17;
					num23 = num16;
					num24 = num15;
					num25 = 1908845755;
					goto IL_039b;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					reference8 = ref reference9;
					storyFlowClipIdentity7 = storyFlowClipIdentity8;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					num32 = 1913848805;
					goto IL_0305;
				case 3:
				{
					ref StoryFlowProceduralMouthClipState reference16 = ref reference17;
					StoryFlowClipIdentity storyFlowClipIdentity16 = storyFlowClipIdentity17;
					int num51 = num52;
					float num53 = num54;
					float num55 = num56;
					float num57 = num58;
					if (!(text == "E"))
					{
						num49 = num57;
						num47 = num55;
						num45 = num53;
						num43 = num51;
						storyFlowClipIdentity15 = storyFlowClipIdentity16;
						reference15 = ref reference16;
						num = 0;
					}
					else
					{
						num49 = num57;
						num47 = num55;
						num45 = num53;
						num43 = num51;
						storyFlowClipIdentity15 = storyFlowClipIdentity16;
						reference15 = ref reference16;
						num = 11;
					}
					break;
				}
				case 0:
					reference14 = ref reference15;
					storyFlowClipIdentity14 = storyFlowClipIdentity15;
					num42 = num43;
					num44 = num45;
					num46 = num47;
					num48 = num49;
					num50 = 1913848805;
					goto IL_034d;
				default:
					state = default;
					num = (((StoryFlowProceduralMouthClip)(this)).TryGetBakedData(out *(BakedData*)((UIntPtr)(&bakedData))) ? 14 : 5);
					break;
				case 16:
				{
					ref StoryFlowProceduralMouthClipState reference13 = ref reference10;
					StoryFlowClipIdentity storyFlowClipIdentity12 = storyFlowClipIdentity9;
					int num40 = num34;
					float num41 = num33;
					if (!(text == "I"))
					{
						num38 = num41;
						num36 = num40;
						storyFlowClipIdentity11 = storyFlowClipIdentity12;
						reference12 = ref reference13;
						num = 10;
					}
					else
					{
						num38 = num41;
						num36 = num40;
						storyFlowClipIdentity11 = storyFlowClipIdentity12;
						reference12 = ref reference13;
						num = 4;
					}
					break;
				}
				case 4:
					reference11 = ref reference12;
					storyFlowClipIdentity10 = storyFlowClipIdentity11;
					num35 = num36;
					num37 = num38;
					num39 = 1908845755;
					goto IL_02c3;
				case 6:
					reference2 = ref reference3;
					storyFlowClipIdentity = storyFlowClipIdentity2;
					num2 = num3;
					num4 = 1913848805;
					goto IL_0287;
				case 7:
					reference7 = ref reference6;
					storyFlowClipIdentity6 = storyFlowClipIdentity5;
					num20 = num19;
					num21 = num18;
					num22 = num17;
					num23 = num16;
					num24 = num15;
					num25 = 1913848805;
					goto IL_039b;
				case 8:
					reference8 = ref reference9;
					storyFlowClipIdentity7 = storyFlowClipIdentity8;
					num26 = num27;
					num28 = num29;
					num30 = num31;
					num32 = 1908845755;
					goto IL_0305;
				case 1:
				{
					ref StoryFlowProceduralMouthClipState reference4 = ref reference5;
					StoryFlowClipIdentity storyFlowClipIdentity3 = storyFlowClipIdentity4;
					int num5 = num6;
					float num7 = num8;
					float num9 = num10;
					float num11 = num12;
					float num13 = num14;
					if (!(text == "O"))
					{
						num15 = num13;
						num16 = num11;
						num17 = num9;
						num18 = num7;
						num19 = num5;
						storyFlowClipIdentity5 = storyFlowClipIdentity3;
						reference6 = ref reference4;
						num = 7;
					}
					else
					{
						num15 = num13;
						num16 = num11;
						num17 = num9;
						num18 = num7;
						num19 = num5;
						storyFlowClipIdentity5 = storyFlowClipIdentity3;
						reference6 = ref reference4;
						num = 12;
					}
					break;
				}
				case 15:
					reference2 = ref reference3;
					storyFlowClipIdentity = storyFlowClipIdentity2;
					num2 = num3;
					num4 = 1908845755;
					goto IL_0287;
				case 2:
					{
						reference = new StoryFlowProceduralMouthClipState(clipKey, dialogueId, vowelRatioA, vowelRatioI, vowelRatioU, vowelRatioE, vowelRatioO, bakedFrame.volume, weight);
						return (byte)(1) != 0;
					}
					IL_039b:
					vowelRatioO = num25;
					vowelRatioE = num24;
					vowelRatioU = num23;
					vowelRatioI = num22;
					vowelRatioA = num21;
					dialogueId = num20;
					clipKey = storyFlowClipIdentity6;
					reference = ref reference7;
					num = 2;
					break;
					IL_0287:
					num33 = num4;
					num34 = num2;
					storyFlowClipIdentity9 = storyFlowClipIdentity;
					reference10 = ref reference2;
					num = 16;
					break;
					IL_034d:
					num14 = num50;
					num12 = num48;
					num10 = num46;
					num8 = num44;
					num6 = num42;
					storyFlowClipIdentity4 = storyFlowClipIdentity14;
					reference5 = ref reference14;
					num = 1;
					break;
					IL_02c3:
					num59 = num39;
					num60 = num37;
					num61 = num35;
					storyFlowClipIdentity18 = storyFlowClipIdentity10;
					reference18 = ref reference11;
					num = 17;
					break;
					IL_0305:
					num58 = num32;
					num56 = num30;
					num54 = num28;
					num52 = num26;
					storyFlowClipIdentity17 = storyFlowClipIdentity7;
					reference17 = ref reference8;
					num = 3;
					break;
				}
			}
		}

		private static string ResolveDominantPhoneme(List<BakedPhonemeRatio> phonemes)
		{
			if (phonemes == null)
			{
				return null;
			}
			int num2 = default;
			string result = default;
			float num3 = default;
						goto __obf_state_694_default;
			__obf_state_694_1:
				num2 += 1;
				goto IL_0034;
			__obf_state_694_default:
				result = null;
				num3 = 1913848805;
				num2 = 0;
				goto IL_0034;
			__obf_state_694_2:
				num3 = phonemes[num2].ratio;
				result = phonemes[num2].phoneme;
				goto IL_005f;
			__obf_state_694_4:
				if (num2 < phonemes.Count)
				{
					goto __obf_state_694_3;
				}
				return result;
			__obf_state_694_3:
				{
					if (phonemes[num2].ratio > num3)
					{
						goto __obf_state_694_2;
					}
					goto IL_005f;
				}
			IL_0034:
				goto __obf_state_694_4;
			IL_005f:
				goto __obf_state_694_1;


		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralMouthClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
