namespace StoryFlowSequencer
{
	[CreateAssetMenu(menuName = "StoryFlowSequencer/动画镜像表", fileName = "StoryFlowMirrorTable")]
	public sealed class StoryFlowMirrorTable : ScriptableObject
	{
		[UnityEngine.Header("骨骼坐标约定")]
		[InspectorName("骨局部反射轴")]
		[Tooltip("角色空间始终关于 YZ 平面镜像；此轴指定旋转右侧的骨局部反射，不能当作角色镜像面。Bip01 骨架使用 Z，不保存逐角色骨长或绑定姿态")]
		public StoryFlowMirrorFlipAxis boneReflectionAxis = (StoryFlowMirrorFlipAxis)2;

		[UnityEngine.Header("Root Motion")]
		[InspectorName("RootMotion翻转轴")]
		[Tooltip("仅供 RootMotion 模块按其采样坐标系消费；与骨局部反射轴独立，不参与骨骼姿态的轴基转换")]
		public StoryFlowMirrorFlipAxis rootMotionFlipAxis;

		[UnityEngine.Header("镜像条目")]
		[InspectorName("骨骼映射列表")]
		[Tooltip("左右对逐行单向（L→R 与 R→L 各一条），中轴骨 source 与 target 同名")]
		public List<StoryFlowMirrorEntry> entries = new List<StoryFlowMirrorEntry>();

		public List<string> Validate(Transform characterRoot)
		{
			int num = 15;
			StoryFlowMirrorEntry storyFlowMirrorEntry = default;
			int num2 = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (storyFlowMirrorEntry.sourceBonePath != storyFlowMirrorEntry.targetBonePath)
					{
						num = 9;
						break;
					}
					goto IL_0148;
				case 8:
					if ((UnityEngine.Object)(((Transform)(characterRoot)).Find((string)(storyFlowMirrorEntry.sourceBonePath))) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_00ff;
				case 17:
					if (num2 < entries.Count)
					{
						num = 13;
						break;
					}
					return list;
				case 7:
					if (entries.Count != 0)
					{
						num = 18;
						break;
					}
					goto IL_02ca;
				case 14:
					list.Add(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("条目 "), (num2), (string)("（"), (string)(storyFlowMirrorEntry.sourceBonePath), (string)(" → "), (string)(storyFlowMirrorEntry.targetBonePath), (string)("）：缺少回程条目")));
					goto IL_0148;
				case 2:
					if (!(UnityEngine.Object)(characterRoot) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_00f4;
				case 13:
					storyFlowMirrorEntry = entries[num2];
					num = ((storyFlowMirrorEntry == null) ? 1 : 10);
					break;
				case 1:
					list.Add(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("条目 "), (num2), (string)(" 为空")));
					goto IL_00f4;
				case 6:
					if ((UnityEngine.Object)(((Transform)(characterRoot)).Find((string)(storyFlowMirrorEntry.targetBonePath))) == (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_00f4;
				case 9:
					if (!((StoryFlowMirrorTable)(this)).HasReturnEntry((StoryFlowMirrorEntry)(storyFlowMirrorEntry)))
					{
						num = 14;
						break;
					}
					goto IL_0148;
				case 12:
					if (string.IsNullOrEmpty(storyFlowMirrorEntry.targetBonePath))
					{
						goto IL_010a;
					}
					num = 3;
					break;
				case 0:
					list.Add("镜像表为空");
					return list;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_008b;
				case 11:
					list.Add(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("条目 "), (num2), (string)("：源骨骼 "), (string)(storyFlowMirrorEntry.sourceBonePath), (string)(" 在角色下不存在（路径相对 Animator 根）")));
					goto IL_00ff;
				case 18:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008b;
				default:
					list = new List<string>();
					if (entries != null)
					{
						num = 7;
						break;
					}
					goto IL_02ca;
				case 10:
					if (!string.IsNullOrEmpty(storyFlowMirrorEntry.sourceBonePath))
					{
						num = 12;
						break;
					}
					goto IL_010a;
				case 5:
					list.Add(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("条目 "), (num2), (string)("：源/目标骨骼路径为空")));
					goto IL_00f4;
				case 16:
					{
						list.Add(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("条目 "), (num2), (string)("：目标骨骼 "), (string)(storyFlowMirrorEntry.targetBonePath), (string)(" 在角色下不存在（路径相对 Animator 根）")));
						goto IL_00f4;
					}
					IL_008b:
					num = 17;
					break;
					IL_010a:
					num = 5;
					break;
					IL_02ca:
					num = 0;
					break;
					IL_0148:
					num = 2;
					break;
					IL_00ff:
					num = 6;
					break;
					IL_00f4:
					num = 4;
					break;
				}
			}
		}

		public bool HasReturnEntry(StoryFlowMirrorEntry entry)
		{
			int num;
			if (entry != null)
			{
				num = 10;
				goto IL_000b;
			}
			goto IL_00bf;
			IL_00bf:
			num = 9;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			StoryFlowMirrorEntry storyFlowMirrorEntry = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += 1;
					goto IL_004f;
				case 2:
					num2 = 0;
					goto IL_004f;
				case 6:
					if (storyFlowMirrorEntry.sourceBonePath == entry.targetBonePath)
					{
						num = 1;
						continue;
					}
					goto IL_005f;
				case 7:
					storyFlowMirrorEntry = entries[num2];
					if (storyFlowMirrorEntry != null)
					{
						num = 4;
						continue;
					}
					goto IL_005f;
				case 4:
					if (storyFlowMirrorEntry != entry)
					{
						num = 6;
						continue;
					}
					goto IL_005f;
				case 0:
					num = ((num2 >= entries.Count) ? 8 : 7);
					continue;
				case 1:
					if (storyFlowMirrorEntry.targetBonePath == entry.sourceBonePath)
					{
						num = 5;
						continue;
					}
					goto IL_005f;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 9:
					return (byte)(0) != 0;
				case 8:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_004f:
					num = 0;
					continue;
					IL_005f:
					num = 3;
					continue;
				}
				if (entries == null)
				{
					break;
				}
				num = 2;
			}
			goto IL_00bf;
		}
	}
}
