namespace Slate.ActionClips
{
	[Name("StoryFlow 站位Clip")]
	[Description("在 DIRECTOR 组上引用一个站位预设（= 一套站位组合），并声明该段站位在场景中的摆放基准（场景挂点）。相邻站位 Clip 可 overlap 实现站位组合过渡。")]
	[Attachable(new System.Type[] { typeof(StoryFlowPlacementTrack) })]
	[Category("StoryFlow 序列器")]
	public sealed class StoryFlowPlacementClip : StoryFlowBlendableDirectorActionClip, ICutscenePreload
	{
		[UnityEngine.Header("站位")]
		[Tooltip("一套站位组合：每个 Slot 按站位号路由对应 Actor；不同 Clip 引用不同预设 overlap 过渡即编排组合变换。")]
		public StoryFlowPlacementPresetRef placementPresetRef = new StoryFlowPlacementPresetRef();

		[Tooltip("该段站位的摆放基准（场景中挂点对象名；空 = 站位坐标即世界坐标）。镜头侧挂点空间数据按此基准换算。")]
		public string sceneAnchorName;

		public StoryFlowSequencer.StoryFlowPlacementPreset placementPreset
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (placementPresetRef == null)
						{
							return null;
						}
						break;
					case 1:
						return ((StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>)(placementPresetRef)).ResolveAsset();
					}
					num = 1;
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 2;
				string text = default;
				object obj = default;
				while (true)
				{
					string text2;
					switch (num)
					{
					case 0:
						text = (string)obj;
						if (!string.IsNullOrEmpty(sceneAnchorName))
						{
							num = 3;
							continue;
						}
						return text;
					default:
						if (placementPresetRef != null)
						{
							num = 1;
							continue;
						}
						text2 = "未配置预设";
						break;
					case 1:
						text2 = StoryFlowPlacementClip.DescribePreset((StoryFlowPlacementPresetRef)(placementPresetRef));
						break;
					case 3:
						return StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(text), (string)("（挂点 "), (string)(sceneAnchorName), (string)("）"));
					}
					obj = text2;
					num = 0;
				}
			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_686_default;
				__obf_state_686_default:
					if (((Slate.ActionClip)(this)).isValid)
					{
						goto __obf_state_686_1;
					}
					goto IL_001e;
				__obf_state_686_1:
					if (placementPresetRef != null)
					{
						goto __obf_state_686_2;
					}
					goto IL_001e;
				__obf_state_686_2:
					return ((StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>)(placementPresetRef)).isConfigured;
				__obf_state_686_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_001e:
					goto __obf_state_686_0;


			}
		}

		private StoryFlowPlacementTrack Track => ((Slate.ActionClip)(this)).parent as StoryFlowPlacementTrack;

		private static string DescribePreset(StoryFlowPlacementPresetRef presetRef)
		{
						goto __obf_state_687_default;
			__obf_state_687_2:
				if (presetRef.configId != 0)
				{
					goto __obf_state_687_0;
				}
				goto IL_006c;
			__obf_state_687_default:
				if (((StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>)(presetRef)).isConfigDriven)
				{
					goto __obf_state_687_2;
				}
				goto IL_006c;
			__obf_state_687_0:
				{
					string text = StoryFlowSequencerConfigManager.GetPlacementPresetDisplayName((presetRef.configId));
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
					goto IL_006c;
				}
			__obf_state_687_1:
				{
					return ((StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>)(presetRef)).displaySummary;
				}
			IL_006c:
				goto __obf_state_687_1;


		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 0;
			StoryFlowPlacementPresetRef storyFlowPlacementPresetRef = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>)(storyFlowPlacementPresetRef)).AppendDependencyKey((List<string>)(lstRes));
					return;
				}
				StoryFlowPlacementPresetRef storyFlowPlacementPresetRef2 = placementPresetRef;
				if (storyFlowPlacementPresetRef2 == null)
				{
					storyFlowPlacementPresetRef = storyFlowPlacementPresetRef2;
					num = 2;
				}
				else
				{
					storyFlowPlacementPresetRef = storyFlowPlacementPresetRef2;
					num = 1;
				}
			}
		}

		public unsafe void CollectBranchAnchors(float rootTime, float localTime, float weight, float blendDuration, int placementSourceId, List<StoryFlowPlacementBranchAnchor> results)
		{
			if (results == null)
			{
				return;
			}
			int num2 = default;
			StoryFlowPlacementPresetSlot storyFlowPlacementPresetSlot = default;
			StoryFlowSequencer.StoryFlowPlacementPreset storyFlowPlacementPreset = default;
			StoryFlowTransformState anchorState = default;
			Vector3 vector = default;
			Quaternion quaternion = default;
						goto __obf_state_688_default;
			__obf_state_688_0:
				num2 = 0;
				goto IL_003c;
			__obf_state_688_5:
				storyFlowPlacementPresetSlot = storyFlowPlacementPreset.slots[num2];
				if (storyFlowPlacementPresetSlot != null)
				{
					goto __obf_state_688_7;
				}
				goto IL_0071;
			__obf_state_688_2:
				{
					StoryFlowSceneManager.TryTransformBySceneAnchor((string)(sceneAnchorName), (anchorState.position), (anchorState.rotation), out *(Vector3*)((UIntPtr)(&vector)), out *(Quaternion*)((UIntPtr)(&quaternion)));
					anchorState = StoryFlowTransformState.PositionRotation((vector), (quaternion));
					StoryFlowPlacementBranchKey branchKey = StoryFlowMotionWarpKeyFactory.CreatePlacementBranchKey((storyFlowPlacementPresetSlot.slotId), (StoryFlowSequencer.StoryFlowPlacementPreset)(storyFlowPlacementPreset), (placementSourceId), (num2));
					StoryFlowTransformSourceKey sourceKey = StoryFlowMotionWarpKeyFactory.CreateTransformSourceKey((StoryFlowTransformSourceCategory)(ExprUtility.Xor((-2097817526), (-2097817525))), (storyFlowPlacementPresetSlot.slotId), (placementSourceId));
					results.Add(new StoryFlowPlacementBranchAnchor(sourceInfo: new StoryFlowTransformSourceInfo((StoryFlowTransformSourceCategory)(1), ((UnityEngine.Object)(this)).name, null, sourceKey), branchKey: branchKey, anchorState: anchorState, rootTime: rootTime, localTime: localTime, weight: weight, blendDuration: blendDuration));
					goto IL_0071;
				}
			__obf_state_688_6:
				anchorState = ((StoryFlowPlacementPresetSlot)(storyFlowPlacementPresetSlot)).ToAnchorState();
				if (anchorState.isValid)
				{
					goto __obf_state_688_2;
				}
				goto IL_0071;
			__obf_state_688_3:
				if (num2 < storyFlowPlacementPreset.slots.Count)
				{
					goto __obf_state_688_5;
				}
				return;
			__obf_state_688_default:
				storyFlowPlacementPreset = ((StoryFlowPlacementClip)(this)).placementPreset;
				if ((UnityEngine.Object)(storyFlowPlacementPreset) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_688_4;
			__obf_state_688_7:
				if (storyFlowPlacementPresetSlot.slotId > 0)
				{
					goto __obf_state_688_6;
				}
				goto IL_0071;
			__obf_state_688_8:
				num2 += 1;
				goto IL_003c;
			__obf_state_688_4:
				{
					if (storyFlowPlacementPreset.slots == null)
					{
						return;
					}
					goto __obf_state_688_0;
				}
			IL_003c:
				goto __obf_state_688_3;
			IL_0071:
				goto __obf_state_688_8;


		}

		protected override void OnBlendableClipTick()
		{
			int num = 0;
			StoryFlowPlacementTrack storyFlowPlacementTrack = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((StoryFlowPlacementTrack)(storyFlowPlacementTrack)).RefreshPlacementForClipLifecycle((((Slate.IDirector)(((Slate.ActionClip)(this)).root)).currentTime));
					return;
				}
				StoryFlowPlacementTrack storyFlowPlacementTrack2 = ((StoryFlowPlacementClip)(this)).Track;
				if ((object)storyFlowPlacementTrack2 == null)
				{
					storyFlowPlacementTrack = storyFlowPlacementTrack2;
					num = 2;
				}
				else
				{
					storyFlowPlacementTrack = storyFlowPlacementTrack2;
					num = 1;
				}
			}
		}
	}
}
