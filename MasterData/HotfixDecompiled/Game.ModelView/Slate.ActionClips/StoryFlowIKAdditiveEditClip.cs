namespace Slate.ActionClips
{
	[Name("StoryFlow IK叠加编辑Clip")]
	[Description("在 FK 结果上叠加 IK 编辑：双击插点、用 ControlRig 的 IK 手柄摆姿势并保存差值；运行时以最高优先级覆盖其余 IK 层。")]
	[Attachable(new System.Type[] { typeof(StoryFlowIKAdditiveEditTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowIKAdditiveEditClip : StoryFlowAdditiveEditClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowIKAdditiveEditClipParams>
	{
		public const int SlotCount = 9;

		[UnityEngine.Header("多态配置")]
		[SerializeField]
		[InspectorName("多态配置")]
		public StoryFlowActorPolymorphicConfig<StoryFlowIKAdditiveEditClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowIKAdditiveEditClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowIKAdditiveEditClipParams> polymorphicConfig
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

		protected override string BakedClipName => "StoryFlowIKAdditiveEditBaked";

		protected override string InfoLabel => "IK叠加编辑 · 点数";

		protected override string LogTag => "[StoryFlowIKAdditiveEditClip]";

		protected override bool IsAttachedToValidTrack => ((Slate.ActionClip)(this)).parent is StoryFlowIKAdditiveEditTrack;

		protected override bool supportsExplicitFadeRegion => (byte)(1) != 0;

		protected override IStoryFlowAdditiveEditClipParams GetEditParams()
		{
			return ((IStoryFlowPolymorphicActorActionClip<StoryFlowIKAdditiveEditClipParams>)(this)).GetCfg();
		}

		protected override void OnEnter()
		{
		}

		protected override void OnReverseEnter()
		{
		}

		protected override void OnExit()
		{
		}

		protected override void OnReverse()
		{
		}

		public unsafe StoryFlowIKAdditiveParams EvaluateOffsets(float localTime)
		{
			int num = 3;
			StoryFlowAdditiveAnimEditData storyFlowAdditiveAnimEditData2 = default;
			StoryFlowAdditiveAnimEditData storyFlowAdditiveAnimEditData3 = default;
			int num2 = default;
			List<StoryFlowAdditiveAnimEditData> list = default;
			float num3 = default;
			StoryFlowAdditiveAnimEditData storyFlowAdditiveAnimEditData = default;
			while (true)
			{
				StoryFlowIKAdditiveParams result;
				switch (num)
				{
				case 14:
				{
					float num4 = Mathf.SmoothStep((1913848805), (1908845755), ((localTime - storyFlowAdditiveAnimEditData2.Time) / (storyFlowAdditiveAnimEditData3.Time - storyFlowAdditiveAnimEditData2.Time)));
					result = StoryFlowIKAdditiveEditClip.ToParams((StoryFlowAdditiveAnimEditData)(storyFlowAdditiveAnimEditData2));
					StoryFlowIKAdditiveParams storyFlowIKAdditiveParams = StoryFlowIKAdditiveEditClip.ToParams((StoryFlowAdditiveAnimEditData)(storyFlowAdditiveAnimEditData3));
					return StoryFlowIKAdditiveParams.LerpUnclamped(in *(StoryFlowIKAdditiveParams*)((UIntPtr)(&result)), in *(StoryFlowIKAdditiveParams*)((UIntPtr)(&storyFlowIKAdditiveParams)), (num4));
				}
				case 4:
					num2 += 1;
					goto IL_0173;
				case 16:
					if (num2 < list.Count)
					{
						num = 0;
					}
					else
					{
						num = ((storyFlowAdditiveAnimEditData2 == null || storyFlowAdditiveAnimEditData3 == null) ? 7 : 14);
					}
					break;
				case 7:
					num3 = Mathf.Max((1913848805), (((StoryFlowAdditiveEditClipBase)(this)).BlendHalfWindow));
					if (storyFlowAdditiveAnimEditData3 == null)
					{
						num = ((storyFlowAdditiveAnimEditData2 != null) ? 6 : 15);
					}
					else
					{
						num = 9;
					}
					break;
				case 12:
					result = default;
					return result;
				case 6:
					num = ((localTime <= storyFlowAdditiveAnimEditData2.Time) ? 2 : 10);
					break;
				case 11:
					storyFlowAdditiveAnimEditData2 = null;
					storyFlowAdditiveAnimEditData3 = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0173;
				case 2:
					return StoryFlowIKAdditiveEditClip.ToParams((StoryFlowAdditiveAnimEditData)(storyFlowAdditiveAnimEditData2));
				case 5:
					if (storyFlowAdditiveAnimEditData.Time > storyFlowAdditiveAnimEditData2.Time)
					{
						goto IL_0135;
					}
					goto IL_0167;
				case 13:
					if (!(storyFlowAdditiveAnimEditData.Time <= localTime))
					{
						if (storyFlowAdditiveAnimEditData3 != null)
						{
							num = 1;
							break;
						}
						goto IL_0235;
					}
					if (storyFlowAdditiveAnimEditData2 != null)
					{
						num = 5;
						break;
					}
					goto IL_0135;
				default:
					list = ((StoryFlowAdditiveEditClipBase)(this)).AnimEditDataLs;
					num = ((list != null) ? 11 : 12);
					break;
				case 8:
					storyFlowAdditiveAnimEditData2 = storyFlowAdditiveAnimEditData;
					goto IL_0167;
				case 9:
					result = StoryFlowIKAdditiveEditClip.ToParams((StoryFlowAdditiveAnimEditData)(storyFlowAdditiveAnimEditData3));
					return ((StoryFlowIKAdditiveParams*)((nint)(&result)))->Scale((StoryFlowIKAdditiveEditClip.Ramp((Mathf.Max((1913848805), (ExprUtility.Subtract((storyFlowAdditiveAnimEditData3.Time), (num3))))), (storyFlowAdditiveAnimEditData3.Time), (localTime))));
				case 10:
					result = StoryFlowIKAdditiveEditClip.ToParams((StoryFlowAdditiveAnimEditData)(storyFlowAdditiveAnimEditData2));
					return ((StoryFlowIKAdditiveParams*)((nint)(&result)))->Scale((ExprUtility.Subtract((1908845755), (StoryFlowIKAdditiveEditClip.Ramp((storyFlowAdditiveAnimEditData2.Time), (Mathf.Min((((Slate.ActionClip)(this)).length), (storyFlowAdditiveAnimEditData2.Time + num3))), (localTime))))));
				case 1:
					if (!(storyFlowAdditiveAnimEditData.Time < storyFlowAdditiveAnimEditData3.Time))
					{
						goto IL_0167;
					}
					goto IL_0235;
				case 0:
					storyFlowAdditiveAnimEditData = list[num2];
					if (StoryFlowIKAdditiveEditClip.IsSaved((StoryFlowAdditiveAnimEditData)(storyFlowAdditiveAnimEditData)))
					{
						num = 13;
						break;
					}
					goto IL_0167;
				case 15:
					{
						result = default;
						return result;
					}
					IL_0173:
					num = 16;
					break;
					IL_0235:
					storyFlowAdditiveAnimEditData3 = storyFlowAdditiveAnimEditData;
					goto IL_0167;
					IL_0135:
					num = 8;
					break;
					IL_0167:
					num = 4;
					break;
				}
			}
		}

		private static bool IsSaved(StoryFlowAdditiveAnimEditData point)
		{
			int num;
			if (point != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004e;
			IL_004e:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return point.boneDeltas.Count == 9;
				case 0:
					return (byte)(0) != 0;
				}
				if (point.boneDeltas == null)
				{
					break;
				}
				num = 2;
			}
			goto IL_004e;
		}

		private static float Ramp(float from, float to, float t)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (t >= to)
					{
						return 1908845755;
					}
					return 1913848805;
				default:
					num = ((!(to <= from)) ? 0 : 2);
					break;
				case 0:
					return Mathf.SmoothStep((1913848805), (1908845755), (ExprUtility.Divide((t - from), (to - from))));
				}
			}
		}

		private static StoryFlowIKAdditiveParams ToParams(StoryFlowAdditiveAnimEditData point)
		{
			List<StoryFlowAdditiveBoneDelta> boneDeltas = point.boneDeltas;
			return new StoryFlowIKAdditiveParams(StoryFlowIKAdditiveEditClip.ToChainOffset((StoryFlowAdditiveBoneDelta)(boneDeltas[ExprUtility.Multiply((-1691519837), (0))])), StoryFlowIKAdditiveEditClip.ToChainOffset((StoryFlowAdditiveBoneDelta)(boneDeltas[1])), StoryFlowIKAdditiveEditClip.ToChainOffset((StoryFlowAdditiveBoneDelta)(boneDeltas[2])), StoryFlowIKAdditiveEditClip.ToChainOffset((StoryFlowAdditiveBoneDelta)(boneDeltas[3])), StoryFlowIKAdditiveEditClip.ToChainOffset((StoryFlowAdditiveBoneDelta)(boneDeltas[4])), StoryFlowIKAdditiveEditClip.HintOffset((StoryFlowAdditiveBoneDelta)(boneDeltas[5])), StoryFlowIKAdditiveEditClip.HintOffset((StoryFlowAdditiveBoneDelta)(boneDeltas[6])), StoryFlowIKAdditiveEditClip.HintOffset((StoryFlowAdditiveBoneDelta)(boneDeltas[7])), StoryFlowIKAdditiveEditClip.HintOffset((StoryFlowAdditiveBoneDelta)(boneDeltas[8])));
		}

		private static StoryFlowIKChainOffset ToChainOffset(StoryFlowAdditiveBoneDelta delta)
		{
			return ((delta != null) ? 0 : 1) switch
			{
				0 => new StoryFlowIKChainOffset(delta.localPositionDelta, delta.localRotationDelta), 
				_ => default, 
			};
		}

		private static Vector3 HintOffset(StoryFlowAdditiveBoneDelta delta)
		{
			return ((delta != null) ? 1 : 0) switch
			{
				1 => delta.localPositionDelta, 
				_ => Vector3.zero, 
			};
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowIKAdditiveEditClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
