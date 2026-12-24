namespace StoryFlowSys
{
	[CreateAssetMenu(fileName = "AnimMirrorTable", menuName = "StoryFlowSys/动画镜像表")]
	public class AnimMirrorTable : ScriptableObject
	{
		[Serializable]
		public class MirrorEntry
		{
			[Tooltip("源骨骼路径（pose 来源，角色根相对）")]
			[FormerlySerializedAs("sourceBoneName")]
			public string sourceBonePath;

			[Tooltip("目标骨骼路径（镜像结果写入处）；与 source 相同表示中轴骨自镜像")]
			[FormerlySerializedAs("targetBoneName")]
			public string targetBonePath;
		}

		[Tooltip("骨局部反射轴：角色空间始终关于 YZ 平面镜像，此轴指定旋转右侧的骨局部反射，不能当作角色镜像面。Bip01 骨架使用 Z，不保存逐角色骨长或绑定姿态")]
		public MirrorFlipAxis boneReflectionAxis = (MirrorFlipAxis)2;

		[Tooltip("仅供 RootMotion 镜像按根/世界空间量消费（左右为 X）；与骨局部反射轴独立，不参与骨骼姿态的轴基转换")]
		public MirrorFlipAxis rootMotionFlipAxis;

		[Tooltip("镜像条目列表：左右对逐行单向（L→R 与 R→L 各一条），中轴骨 source == target")]
		public List<MirrorEntry> entries = new List<MirrorEntry>();

		public List<string> Validate(Transform characterRoot)
		{
			int num = 4;
			int num2 = default;
			MirrorEntry mirrorEntry = default;
			List<string> list = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_018c;
				case 13:
					if (!string.IsNullOrEmpty(mirrorEntry.sourceBonePath))
					{
						num = 12;
						break;
					}
					goto IL_02a7;
				case 0:
					if ((UnityEngine.Object)(((Transform)(characterRoot)).Find((string)(mirrorEntry.sourceBonePath))) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_00f8;
				case 14:
					if (mirrorEntry.sourceBonePath != mirrorEntry.targetBonePath)
					{
						num = 6;
						break;
					}
					goto IL_0181;
				default:
					list = new List<string>();
					if (entries != null)
					{
						num = 10;
						break;
					}
					goto IL_00e2;
				case 9:
					if (num2 < entries.Count)
					{
						num = 16;
						break;
					}
					return list;
				case 6:
					if (!((AnimMirrorTable)(this)).HasReturnEntry((AnimMirrorTable.MirrorEntry)(mirrorEntry)))
					{
						num = 2;
						break;
					}
					goto IL_0181;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_018c;
				case 5:
					list.Add("镜像表为空");
					return list;
				case 12:
					if (string.IsNullOrEmpty(mirrorEntry.targetBonePath))
					{
						goto IL_02a7;
					}
					num = 14;
					break;
				case 16:
					mirrorEntry = entries[num2];
					num = ((mirrorEntry == null) ? 8 : 13);
					break;
				case 18:
					list.Add(StoryFlowStringUtility.Format((string)("条目 {0}：source/target 骨骼路径为空"), (num2)));
					goto IL_01be;
				case 1:
					if ((UnityEngine.Object)(((Transform)(characterRoot)).Find((string)(mirrorEntry.targetBonePath))) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_01be;
				case 2:
					list.Add(StoryFlowStringUtility.Format((string)("条目 {0}（{1} → {2}）：缺少回程条目（{3} → {4}）"), (num2), (string)(mirrorEntry.sourceBonePath), (string)(mirrorEntry.targetBonePath), (string)(mirrorEntry.targetBonePath), (string)(mirrorEntry.sourceBonePath)));
					goto IL_0181;
				case 8:
					list.Add(StoryFlowStringUtility.Format((string)("条目 {0} 为空"), (num2)));
					goto IL_01be;
				case 15:
					if ((UnityEngine.Object)(characterRoot) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_01be;
				case 7:
					list.Add(StoryFlowStringUtility.Format((string)("条目 {0}：source 骨骼 {1} 在角色下不存在（路径相对 Animator 根）"), (num2), (string)(mirrorEntry.sourceBonePath)));
					goto IL_00f8;
				case 3:
					list.Add(StoryFlowStringUtility.Format((string)("条目 {0}：target 骨骼 {1} 在角色下不存在（路径相对 Animator 根）"), (num2), (string)(mirrorEntry.targetBonePath)));
					goto IL_01be;
				case 10:
					{
						if (entries.Count != 0)
						{
							num = 17;
							break;
						}
						goto IL_00e2;
					}
					IL_018c:
					num = 9;
					break;
					IL_00e2:
					num = 5;
					break;
					IL_01be:
					num = 11;
					break;
					IL_02a7:
					num = 18;
					break;
					IL_0181:
					num = 15;
					break;
					IL_00f8:
					num = 1;
					break;
				}
			}
		}

		private bool HasReturnEntry(MirrorEntry entry)
		{
			int num = 4;
			MirrorEntry mirrorEntry = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (mirrorEntry != entry)
					{
						num = 8;
						break;
					}
					goto IL_0045;
				case 2:
					mirrorEntry = entries[num2];
					if (mirrorEntry != null)
					{
						num = 5;
						break;
					}
					goto IL_0045;
				case 6:
					num = ((num2 < entries.Count) ? 2 : 7);
					break;
				case 3:
					if (mirrorEntry.targetBonePath == entry.sourceBonePath)
					{
						num = 1;
						break;
					}
					goto IL_0045;
				case 8:
					if (mirrorEntry.sourceBonePath == entry.targetBonePath)
					{
						num = 3;
						break;
					}
					goto IL_0045;
				case 1:
					return (byte)(1) != 0;
				case 0:
					num2 += 1;
					goto IL_00d4;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d4;
				case 7:
					{
						return (byte)(0) != 0;
					}
					IL_00d4:
					num = 6;
					break;
					IL_0045:
					num = 0;
					break;
				}
			}
		}
	}
}
