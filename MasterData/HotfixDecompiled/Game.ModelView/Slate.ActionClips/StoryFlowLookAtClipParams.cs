namespace Slate.ActionClips
{
	[Serializable]
	public class StoryFlowLookAtClipParams
	{
		[UnityEngine.Header("目标设置")]
		[Tooltip("看向的目标类型：相机 / 角色身体 / 场景物体")]
		public StoryFlowLookAtTargetKind targetKind;

		[Tooltip("看向的角色站位（目标类型为角色身体时生效）")]
		public int targetSlotId;

		[Tooltip("看向的身体部位（目标类型为角色身体时生效）")]
		public StoryFlowLookAtBodyTarget bodyTarget;

		[Tooltip("与场景中 StoryFlowLookAtGameObjectMessage 上的标记匹配")]
		public string targetTag = "";

		[UnityEngine.Header("参考姿态跟随")]
		[Tooltip("看向触发（Clip 或目标切换）时立即捕获参考姿态（头部局部朝向、看向起点），开启后逐帧缓慢跟随当前动画，修正动作切换后残留的参考偏差；关闭则保持触发时的参考")]
		public bool referencePoseFollow = (byte)(1) != 0;

		[Tooltip("向当前动画姿态靠拢的速率(1/秒，帧率无关)；越小越接近固定参考、保留的头部动画越多")]
		[Range(0.05f, 2f)]
		public float referencePoseFollowSpeed = 1908845755;

		[Tooltip("跟随速度自触发起按衰减时长线性降到 0，此后参考固定；每次触发重新计时。关闭则全程恒速跟随")]
		public bool referencePoseFollowDecay = (byte)(1) != 0;

		[Tooltip("跟随速度从设定值线性降到 0 所需时间(秒)")]
		[Range(0.1f, 10f)]
		public float referencePoseFollowDecayDuration = -875652431;

		[UnityEngine.Header("看向参数")]
		[Tooltip("1为完全扭转朝向目标，0为不扭转保持原动画")]
		[Range(0f, 1f)]
		public float bodyLookAtStrength = 1671585825;

		[Tooltip("当目标在角色身体正前方多少度以内才看向")]
		[Range(0f, 180f)]
		public float bodyStopLookingAbove = 300592973;

		[Tooltip("脊柱旋转时肩臂骨骼的反向补偿权重，0=不补偿，1=完全补偿")]
		[Range(0f, 1f)]
		public float compensationWeight;

		[Tooltip("切换补偿权重的平滑过渡时间（秒）")]
		[Range(0f, 3f)]
		public float compensationWeightBlendTime = 1908845755;

		[Tooltip("目标切换时头部转向的平滑过渡时长（秒），0 = 按角度自适应（0.6~2秒）")]
		[Range(0f, 3f)]
		public float bodyRotateDuration;

		[Tooltip("0为保持原动画，1为完全朝向目标")]
		[Range(0f, 1f)]
		public float eyesLookAtStrength = 1852678144;

		[Tooltip("眼睛跟随目标的旋转速度")]
		[Range(0f, 1f)]
		public float eyesRotationSpeed = 1908845755;

		[Tooltip("眼睛看向目标的角度上限（度）")]
		[Range(0f, 180f)]
		public float eyesStopLookingAbove = 599129652;

		[Tooltip("随机眼动功能开启量")]
		[Range(0f, 1f)]
		public float eyesRandomMoveAmount = 1671585825;

		[Tooltip("触发眼部随机闪动的频率")]
		[Range(0f, 1f)]
		public float eyesRandomMoveSpeed = 1908845755;

		[Tooltip("不明确时选择Default")]
		public StoryFlowLookAtRandomMoveType eyesRandomMoveType;

		private IEnumerable SlotIdOptions()
		{
			int num = 3;
			IReadOnlyList<StoryFlowPlacementSlotOption> readOnlyList = default;
			int num2 = default;
			List<ValueDropdownItem<int>> list = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					StoryFlowPlacementSlotOption storyFlowPlacementSlotOption = readOnlyList[num2];
					list.Add(new ValueDropdownItem<int>(storyFlowPlacementSlotOption.displayName, storyFlowPlacementSlotOption.slotId));
					num2 += 1;
					goto IL_0090;
				}
				case 1:
					num2 = 0;
					goto IL_0090;
				case 2:
					{
						if (num2 < readOnlyList.Count)
						{
							num = 0;
							continue;
						}
						return list;
					}
					IL_0090:
					num = 2;
					continue;
				}
				list = new List<ValueDropdownItem<int>>();
				readOnlyList = StoryFlowSequencerConfigManager.GetPlacementSlotOptions();
				if (readOnlyList != null)
				{
					num = 1;
					continue;
				}
				return list;
			}
		}

		public StoryFlowLookAtReferencePoseFollowParams BuildReferencePoseFollowParams()
		{
			return new StoryFlowLookAtReferencePoseFollowParams(referencePoseFollow, referencePoseFollowSpeed, referencePoseFollowDecay, referencePoseFollowDecayDuration);
		}
	}
}
