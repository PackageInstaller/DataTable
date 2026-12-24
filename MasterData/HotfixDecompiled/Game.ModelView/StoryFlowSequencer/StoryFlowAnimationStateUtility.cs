namespace StoryFlowSequencer
{
	public static class StoryFlowAnimationStateUtility
	{
		public static IList<T> CopyList<T>(IList<T> source)
		{
			if (source == null)
			{
				return null;
			}
			List<T> list = new List<T>(source.Count);
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < source.Count; i += 1)
			{
				list.Add(source[i]);
			}
			return list;
		}

		public static void CopyStates(IList<StoryFlowAnimationClipState> from, List<StoryFlowAnimationClipState> to)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					to.Add(from[num2]);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0061;
				case 2:
					if (num2 < from.Count)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					{
						num2 = 0;
						goto IL_0061;
					}
					IL_0061:
					num = 2;
					continue;
				}
				to.Clear();
				if (from != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static bool AreClipBindingsEquivalent(IList<StoryFlowAnimationPlayableClipBinding> left, IList<StoryFlowAnimationPlayableClipBinding> right)
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((num2 < left.Count) ? 4 : 1);
					break;
				case 3:
					return (byte)(1) != 0;
				case 10:
					if (!(UnityEngine.Object)(left[num2].clip) != (UnityEngine.Object)(right[num2].clip))
					{
						num = 0;
						break;
					}
					goto IL_015f;
				default:
					if (left == right)
					{
						num = 3;
						break;
					}
					if (left != null && right != null)
					{
						num = 8;
						break;
					}
					goto IL_004a;
				case 9:
					num2 = 0;
					goto IL_00cc;
				case 0:
					num2 += 1;
					goto IL_00cc;
				case 4:
					if (!(left[num2].key) != (right[num2].key))
					{
						num = 10;
						break;
					}
					goto IL_015f;
				case 5:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 8:
					if (left.Count == right.Count)
					{
						num = 9;
						break;
					}
					goto IL_004a;
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_004a:
					num = 5;
					break;
					IL_00cc:
					num = 7;
					break;
					IL_015f:
					num = 2;
					break;
				}
			}
		}

		public static void CopyStateRange(IList<StoryFlowAnimationClipState> source, int start, int count, List<StoryFlowAnimationClipState> to)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num3 < num2)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					to.Add(source[num3]);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0089;
				case 2:
					if (start < 0)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					if (count <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					{
						num2 = Mathf.Min((start + count), (source.Count));
						num3 = start;
						goto IL_0089;
					}
					IL_0089:
					num = 5;
					continue;
				}
				to.Clear();
				if (source != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static bool AreStateRangesEquivalent(IList<StoryFlowAnimationClipState> left, int leftStart, int leftCount, IList<StoryFlowAnimationClipState> right, int rightStart, int rightCount, bool ignoreRealtimeResolvedTime)
		{
			int num = 15;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (ExprUtility.Add((rightStart), (rightCount)) > right.Count)
					{
						goto IL_015e;
					}
					num = 7;
					break;
				case 1:
					return (byte)(0) != 0;
				case 2:
					num = ((num2 < leftCount) ? 3 : 4);
					break;
				case 6:
					if (rightStart >= 0)
					{
						num = 0;
						break;
					}
					goto IL_015e;
				case 0:
					if (leftStart + leftCount <= left.Count)
					{
						num = 12;
						break;
					}
					goto IL_015e;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((leftCount == rightCount) ? 13 : 5);
					break;
				case 7:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0127;
				case 9:
					num2 += 1;
					goto IL_0127;
				case 13:
					if (leftCount <= 0)
					{
						num = 10;
					}
					else
					{
						num = ((left != null && right != null) ? 14 : 8);
					}
					break;
				case 14:
					if (leftStart >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_015e;
				case 8:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 10:
					return (byte)(1) != 0;
				case 3:
					num = (StoryFlowAnimationStateUtility.AreStateEquivalentAt((left[leftStart + num2]), (right[ExprUtility.Add((rightStart), (num2))]), ((ignoreRealtimeResolvedTime ? ((byte)1) : ((byte)0))) != 0) ? 9 : 11);
					break;
				case 4:
					{
						return (byte)(1) != 0;
					}
					IL_015e:
					num = 1;
					break;
					IL_0127:
					num = 2;
					break;
				}
			}
		}

		public static bool AreStatesEquivalent(IList<StoryFlowAnimationClipState> left, IList<StoryFlowAnimationClipState> right, bool ignoreRealtimeResolvedTime)
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num2 += 1;
					goto IL_00ea;
				case 3:
					num = ((num2 >= left.Count) ? 0 : 2);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (left != right)
					{
						if (left != null && right != null)
						{
							num = 6;
							break;
						}
						goto IL_00a6;
					}
					num = 4;
					break;
				case 2:
					num = ((!StoryFlowAnimationStateUtility.AreStateEquivalentAt((left[num2]), (right[num2]), ((ignoreRealtimeResolvedTime ? ((byte)1) : ((byte)0))) != 0)) ? 7 : 5);
					break;
				case 1:
					num2 = 0;
					goto IL_00ea;
				case 4:
					return (byte)(1) != 0;
				case 6:
					if (left.Count == right.Count)
					{
						num = 1;
						break;
					}
					goto IL_00a6;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_00a6:
					num = 9;
					break;
					IL_00ea:
					num = 3;
					break;
				}
			}
		}

		private static bool AreStateEquivalentAt(StoryFlowAnimationClipState left, StoryFlowAnimationClipState right, bool ignoreRealtimeResolvedTime)
		{
						goto __obf_state_203_default;
			__obf_state_203_13:
				if (Mathf.Approximately((left.realtimeLoopDuration), (right.realtimeLoopDuration)))
				{
					goto __obf_state_203_1;
				}
				goto IL_0217;
			__obf_state_203_10:
				if (left.sampleClock == right.sampleClock)
				{
					goto __obf_state_203_8;
				}
				goto IL_0217;
			__obf_state_203_12:
				if ((left.realtimeContinuityKey) != (right.realtimeContinuityKey))
				{
					goto IL_0217;
				}
				if (ignoreRealtimeResolvedTime)
				{
					goto __obf_state_203_0;
				}
				goto IL_00e1;
			__obf_state_203_2:
				return (byte)(0) != 0;
			__obf_state_203_6:
				return Mathf.Approximately((left.time), (right.time));
			__obf_state_203_1:
				if (Mathf.Approximately((left.realtimeSourceLength), (right.realtimeSourceLength)))
				{
					goto __obf_state_203_12;
				}
				goto IL_0217;
			__obf_state_203_default:
				if (!(left.key) != (right.key))
				{
					goto __obf_state_203_7;
				}
				goto IL_0217;
			__obf_state_203_11:
				if (left.useBodyBoneMask == right.useBodyBoneMask)
				{
					goto __obf_state_203_4;
				}
				goto IL_0217;
			__obf_state_203_7:
				if (!(UnityEngine.Object)(left.clip) != (UnityEngine.Object)(right.clip))
				{
					goto __obf_state_203_3;
				}
				goto IL_0217;
			__obf_state_203_3:
				if (Mathf.Approximately((left.weight), (right.weight)))
				{
					goto __obf_state_203_10;
				}
				goto IL_0217;
			__obf_state_203_4:
				if (Mathf.Approximately((left.realtimeLoopStartTime), (right.realtimeLoopStartTime)))
				{
					goto __obf_state_203_13;
				}
				goto IL_0217;
			__obf_state_203_8:
				if (left.mirror == right.mirror)
				{
					goto __obf_state_203_11;
				}
				goto IL_0217;
			__obf_state_203_0:
				if (left.sampleClock == (StoryFlowAnimationSampleClock)(1))
				{
					goto __obf_state_203_5;
				}
				goto IL_00e1;
			__obf_state_203_5:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0217:
				goto __obf_state_203_2;
			IL_00e1:
				goto __obf_state_203_6;


		}
	}
}
