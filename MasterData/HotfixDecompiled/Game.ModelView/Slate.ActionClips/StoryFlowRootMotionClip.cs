namespace Slate.ActionClips
{
	[Name("StoryFlow 根运动Clip")]
	[Description("RootMotion 数据 Clip，采样累计 delta 后由根运动层轨道提交角色 Transform 意图。")]
	[Attachable(new System.Type[] { typeof(StoryFlowRootMotionTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowRootMotionClip : StoryFlowSourceSampledActorActionClip, IStoryFlowPolymorphicActorActionClip<StoryFlowRootMotionClipParams>, ICutscenePreload
	{
		[SerializeField]
		public StoryFlowActorPolymorphicConfig<StoryFlowRootMotionClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowRootMotionClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowRootMotionClipParams> polymorphicConfig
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

		public StoryFlowRootMotionAsset rootMotionAsset => ((StoryFlowConfigurableAssetRef<StoryFlowRootMotionAsset>)(((IStoryFlowPolymorphicActorActionClip<StoryFlowRootMotionClipParams>)(this)).GetCfg().rootMotionAssetRef)).ResolveAsset();

		public bool mirror => ((IStoryFlowPolymorphicActorActionClip<StoryFlowRootMotionClipParams>)(this)).GetCfg().mirror;

		public bool useStartTransform => ((IStoryFlowPolymorphicActorActionClip<StoryFlowRootMotionClipParams>)(this)).GetCfg().useStartTransform;

		public override string info
		{
			get
			{
				StoryFlowRootMotionAssetRef rootMotionAssetRef = default;
								goto __obf_state_695_default;
				__obf_state_695_0:
					return ((Slate.ActionClip)(this)).info;
				__obf_state_695_default:
					rootMotionAssetRef = ((IStoryFlowPolymorphicActorActionClip<StoryFlowRootMotionClipParams>)(this)).GetCfg().rootMotionAssetRef;
					if (rootMotionAssetRef != null)
					{
						goto __obf_state_695_1;
					}
					goto IL_003a;
				__obf_state_695_1:
					if (((StoryFlowConfigurableAssetRef<StoryFlowRootMotionAsset>)(rootMotionAssetRef)).isConfigured)
					{
						goto __obf_state_695_2;
					}
					goto IL_003a;
				__obf_state_695_2:
					{
						return ((StoryFlowConfigurableAssetRef<StoryFlowRootMotionAsset>)(rootMotionAssetRef)).displaySummary;
					}
				IL_003a:
					goto __obf_state_695_0;


			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_696_default;
				__obf_state_696_2:
					if (((IStoryFlowPolymorphicActorActionClip<StoryFlowRootMotionClipParams>)(this)).GetCfg().rootMotionAssetRef != null)
					{
						goto __obf_state_696_3;
					}
					goto IL_0050;
				__obf_state_696_4:
					if ((UnityEngine.Object)(((StoryFlowRootMotionClip)(this)).Track) != (UnityEngine.Object)(null))
					{
						goto __obf_state_696_2;
					}
					goto IL_0050;
				__obf_state_696_default:
					if (((Slate.ActionClip)(this)).isValid)
					{
						goto __obf_state_696_4;
					}
					goto IL_0050;
				__obf_state_696_3:
					return ((StoryFlowConfigurableAssetRef<StoryFlowRootMotionAsset>)(((IStoryFlowPolymorphicActorActionClip<StoryFlowRootMotionClipParams>)(this)).GetCfg().rootMotionAssetRef)).isConfigured;
				__obf_state_696_0:
					{
						return (byte)(0) != 0;
					}
				IL_0050:
					goto __obf_state_696_0;


			}
		}

		protected override UnityEngine.Object sourceAsset => ((StoryFlowRootMotionClip)(this)).rootMotionAsset;

		protected override float sourceAssetLength
		{
			get
			{
				int num = 0;
				StoryFlowRootMotionAsset storyFlowRootMotionAsset = default;
				while (true)
				{
					switch (num)
					{
					default:
						storyFlowRootMotionAsset = ((StoryFlowRootMotionClip)(this)).rootMotionAsset;
						if (!(UnityEngine.Object)(storyFlowRootMotionAsset) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 1:
						return ((StoryFlowRootMotionAsset)(storyFlowRootMotionAsset)).curveDuration;
					}
					num = 1;
				}
			}
		}

		private StoryFlowRootMotionTrack Track => ((Slate.ActionClip)(this)).parent as StoryFlowRootMotionTrack;

		public unsafe bool TrySampleRootMotion(float localTime, out StoryFlowRootMotionSample sample)
		{
			return ((StoryFlowRootMotionClip)(this)).TrySampleAccumulated((ExprUtility.Add((sourceStartTime), (Mathf.Max((1913848805), (localTime))))), out sample);
		}

		public unsafe bool TrySampleRootMotionAnchor(out StoryFlowRootMotionSample sample)
		{
			return ((StoryFlowRootMotionClip)(this)).TrySampleAccumulated((sourceStartTime), out sample);
		}

		private unsafe bool TrySampleAccumulated(float sourceTime, out StoryFlowRootMotionSample sample)
		{
			int num = 1;
			StoryFlowRootMotionAsset storyFlowRootMotionAsset3 = default;
			float num7 = default;
			int num9 = default;
			int num11 = default;
			StoryFlowRootMotionAsset storyFlowRootMotionAsset = default;
			float num2 = default;
			int num3 = default;
			int num4 = default;
			int num5 = default;
			while (true)
			{
				StoryFlowRootMotionAsset storyFlowRootMotionAsset2;
				float num6;
				int num8;
				int num10;
				int num12;
				switch (num)
				{
				case 0:
					storyFlowRootMotionAsset2 = storyFlowRootMotionAsset3;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					num12 = (int)StoryFlowRootMotionClip.ResolveMirrorFlipAxis();
					goto IL_00a0;
				case 3:
					storyFlowRootMotionAsset2 = storyFlowRootMotionAsset3;
					num6 = num7;
					num8 = num9;
					num10 = num11;
					num12 = 0;
					goto IL_00a0;
				case 2:
					{
						return StoryFlowRootMotionSampleResolver.TrySampleAccumulated((StoryFlowRootMotionAsset)(storyFlowRootMotionAsset), (num2), (StoryFlowSourcePlaybackMode)(num3), (((byte)num4)) != 0, (StoryFlowMirrorFlipAxis)(num5), out sample);
					}
					IL_00a0:
					num5 = num12;
					num4 = num10;
					num3 = num8;
					num2 = num6;
					storyFlowRootMotionAsset = storyFlowRootMotionAsset2;
					num = 2;
					continue;
				}
				StoryFlowRootMotionClipParams storyFlowRootMotionClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowRootMotionClipParams>)(this)).GetCfg();
				StoryFlowRootMotionAsset storyFlowRootMotionAsset4 = ((StoryFlowRootMotionClip)(this)).rootMotionAsset;
				StoryFlowSourcePlaybackMode storyFlowSourcePlaybackMode = ((StoryFlowSourceSampledActorActionClip)(this)).sourcePlaybackMode;
				bool flag = storyFlowRootMotionClipParams.mirror;
				if (!storyFlowRootMotionClipParams.mirror)
				{
					num11 = (flag ? 1 : 0);
					num9 = (int)storyFlowSourcePlaybackMode;
					num7 = sourceTime;
					storyFlowRootMotionAsset3 = storyFlowRootMotionAsset4;
					num = 3;
				}
				else
				{
					num11 = (flag ? 1 : 0);
					num9 = (int)storyFlowSourcePlaybackMode;
					num7 = sourceTime;
					storyFlowRootMotionAsset3 = storyFlowRootMotionAsset4;
					num = 0;
				}
			}
		}

		private static StoryFlowMirrorFlipAxis ResolveMirrorFlipAxis()
		{
			int num = 2;
			StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig = default;
			StoryFlowMirrorTable storyFlowMirrorTable = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					return (StoryFlowMirrorFlipAxis)(0);
				case 1:
					obj2 = null;
					goto IL_008d;
				case 5:
					obj2 = storyFlowCharacterPerformConfig.mirrorTable;
					goto IL_008d;
				case 0:
					storyFlowMirrorTable = (StoryFlowMirrorTable)obj;
					num = ((UnityEngine.Object)(storyFlowMirrorTable) != (UnityEngine.Object)(null) ? 4 : 3);
					continue;
				case 4:
					{
						return storyFlowMirrorTable.rootMotionFlipAxis;
					}
					IL_008d:
					obj = obj2;
					num = 0;
					continue;
				}
				StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig2 = StoryFlowCharacterPerformConfigProvider.GetPerformConfig();
				if ((object)storyFlowCharacterPerformConfig2 == null)
				{
					storyFlowCharacterPerformConfig = storyFlowCharacterPerformConfig2;
					num = 1;
				}
				else
				{
					storyFlowCharacterPerformConfig = storyFlowCharacterPerformConfig2;
					num = 5;
				}
			}
		}

		protected override bool OnInitialize()
		{
			return ((Slate.ActionClip)(this)).isValid;
		}

		protected override void OnEnter()
		{
			((StoryFlowRootMotionTrack)(((StoryFlowRootMotionClip)(this)).Track)).RefreshRootMotionForClipLifecycle();
		}

		protected override void OnReverseEnter()
		{
			((StoryFlowRootMotionTrack)(((StoryFlowRootMotionClip)(this)).Track)).RefreshRootMotionForClipLifecycle();
		}

		protected override void OnUpdate(float time, float previousTime)
		{
		}

		protected override void OnExit()
		{
			((StoryFlowRootMotionTrack)(((StoryFlowRootMotionClip)(this)).Track)).RefreshRootMotionForClipLifecycle();
		}

		protected override void OnReverse()
		{
			((StoryFlowRootMotionTrack)(((StoryFlowRootMotionClip)(this)).Track)).RefreshRootMotionForClipLifecycle();
		}

		public void GetDependencies(List<string> lstRes)
		{
			((StoryFlowActorPolymorphicConfig<StoryFlowRootMotionClipParams>)(config)).CollectPreloadDependencies((Transform)(((UnityEngine.Component)(this)).transform), (List<string>)(lstRes), (Action<bool, StoryFlowRootMotionClipParams>)((Action<bool, StoryFlowRootMotionClipParams>)((bool isOwningActorLayer, StoryFlowRootMotionClipParams parameters) =>
			{
				int num = 1;
				StoryFlowRootMotionAssetRef storyFlowRootMotionAssetRef = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return;
					default:
					{
						StoryFlowRootMotionAssetRef rootMotionAssetRef = parameters.rootMotionAssetRef;
						if (rootMotionAssetRef == null)
						{
							storyFlowRootMotionAssetRef = rootMotionAssetRef;
							num = 0;
						}
						else
						{
							storyFlowRootMotionAssetRef = rootMotionAssetRef;
							num = 2;
						}
						break;
					}
					case 2:
						((StoryFlowConfigurableAssetRef<StoryFlowRootMotionAsset>)(storyFlowRootMotionAssetRef)).AppendDependencyKey((List<string>)(lstRes));
						return;
					}
				}
			})));
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowRootMotionClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
