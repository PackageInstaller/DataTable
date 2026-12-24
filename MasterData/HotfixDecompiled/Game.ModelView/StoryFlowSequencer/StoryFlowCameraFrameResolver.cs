namespace StoryFlowSequencer
{
	internal sealed class StoryFlowCameraFrameResolver
	{
		private struct CameraOverrideCandidate
		{
			public StoryFlowCameraClipState state;

			public IStoryFlowCameraHandle handle;

			public int priority;
		}

		private readonly IStoryFlowCameraBackend _backend;

		private readonly List<CameraOverrideCandidate> _overrideCandidates = new List<CameraOverrideCandidate>();

		public StoryFlowCameraFrameResolver(IStoryFlowCameraBackend backend)
		{
			_backend = backend;
		}

		public StoryFlowResolvedCameraFrame Resolve(IList<StoryFlowCameraClipState> states)
		{
			int num = 1;
			IStoryFlowCameraHandle storyFlowCameraHandle = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					storyFlowCameraHandle = _overrideCandidates[num2].handle;
					goto IL_0158;
				case 7:
					num2 = ((StoryFlowCameraFrameResolver)(this)).FindHighestPriorityOverrideCandidateIndex((-1));
					storyFlowCameraHandle = null;
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_0158;
				case 2:
					_overrideCandidates.Clear();
					goto IL_0163;
				default:
					num = ((!((StoryFlowCameraFrameResolver)(this)).TryCollectOverrideCandidates((IList<StoryFlowCameraClipState>)(states), (2))) ? 0 : 3);
					break;
				case 0:
					_overrideCandidates.Clear();
					goto IL_016e;
				case 5:
					num = (((StoryFlowCameraFrameResolver)(this)).TryCollectOverrideCandidates((IList<StoryFlowCameraClipState>)(states), (1)) ? 7 : 2);
					break;
				case 3:
				{
					StoryFlowResolvedCameraFrame result = ((StoryFlowCameraFrameResolver)(this)).TryResolveBlend();
					_overrideCandidates.Clear();
					if (result.isValid)
					{
						return result;
					}
					goto IL_016e;
				}
				case 8:
					return StoryFlowResolvedCameraFrame.CreateSingle((IStoryFlowCameraHandle)(storyFlowCameraHandle));
				case 9:
					_overrideCandidates.Clear();
					if (storyFlowCameraHandle != null)
					{
						num = 8;
						break;
					}
					goto IL_0163;
				case 4:
					{
						return StoryFlowResolvedCameraFrame.CreateInvalid();
					}
					IL_0163:
					num = 4;
					break;
					IL_016e:
					num = 5;
					break;
					IL_0158:
					num = 9;
					break;
				}
			}
		}

		private StoryFlowResolvedCameraFrame TryResolveBlend()
		{
			int num3 = default;
			int num2 = default;
			int count = default;
						goto __obf_state_132_default;
			__obf_state_132_3:
				if (num3 >= 0)
				{
					goto __obf_state_132_4;
				}
				goto IL_0028;
			__obf_state_132_2:
				return StoryFlowResolvedCameraFrame.CreateInvalid();
			__obf_state_132_default:
				num2 = ((StoryFlowCameraFrameResolver)(this)).FindIncomingOverrideCandidateIndex();
				num3 = ((StoryFlowCameraFrameResolver)(this)).FindOutgoingOverrideCandidateIndex((num2));
				count = _overrideCandidates.Count;
				if (num2 >= 0)
				{
					goto __obf_state_132_0;
				}
				goto IL_0028;
			__obf_state_132_4:
				if (num3 >= count)
				{
					goto IL_0028;
				}
				goto __obf_state_132_1;
			__obf_state_132_0:
				if (num2 < count)
				{
					goto __obf_state_132_3;
				}
				goto IL_0028;
			__obf_state_132_1:
				{
					CameraOverrideCandidate cameraOverrideCandidate = _overrideCandidates[num2];
					CameraOverrideCandidate cameraOverrideCandidate2 = _overrideCandidates[num3];
					IStoryFlowCameraHandle handle = cameraOverrideCandidate2.handle;
					IStoryFlowCameraHandle handle2 = cameraOverrideCandidate.handle;
					float num4 = Mathf.Max((240918158), (cameraOverrideCandidate2.state.weight + cameraOverrideCandidate.state.weight));
					float num5 = Mathf.Clamp01((ExprUtility.Divide((cameraOverrideCandidate.state.weight), (num4))));
					return StoryFlowResolvedCameraFrame.CreateBlend((IStoryFlowCameraHandle)(handle), (IStoryFlowCameraHandle)(handle2), (num5));
				}
			IL_0028:
				goto __obf_state_132_2;


		}

		private unsafe bool TryCollectOverrideCandidates(IList<StoryFlowCameraClipState> states, int minimumCount)
		{
			int num = 8;
			int num2 = default;
			StoryFlowCameraClipState storyFlowCameraClipState = default;
			IStoryFlowCameraHandle handle = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= states.Count) ? 2 : 4);
					break;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0064;
				case 6:
					_overrideCandidates.Add(new CameraOverrideCandidate
					{
						state = storyFlowCameraClipState,
						handle = handle,
						priority = StoryFlowCameraPriorityUtility.CalculatePriority((storyFlowCameraClipState))
					});
					goto IL_013f;
				default:
					_overrideCandidates.Clear();
					num = ((states != null) ? 5 : 0);
					break;
				case 9:
					if (!(storyFlowCameraClipState.weight <= 1913848805))
					{
						num = 7;
						break;
					}
					goto IL_013f;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0064;
				case 4:
					storyFlowCameraClipState = states[num2];
					if (((StoryFlowClipIdentity*)((nint)(&storyFlowCameraClipState.key)))->isValid)
					{
						num = 9;
						break;
					}
					goto IL_013f;
				case 7:
					if (((IStoryFlowCameraBackend)(_backend)).TryGetCameraHandle((storyFlowCameraClipState.key), out *(IStoryFlowCameraHandle*)((UIntPtr)(&handle))))
					{
						num = 6;
						break;
					}
					goto IL_013f;
				case 2:
					{
						return ((_overrideCandidates.Count < minimumCount) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					}
					IL_013f:
					num = 3;
					break;
					IL_0064:
					num = 1;
					break;
				}
			}
		}

		private int FindIncomingOverrideCandidateIndex()
		{
			int num = 2;
			int num3 = default;
			CameraOverrideCandidate cameraOverrideCandidate = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num3 += 1;
					goto IL_00ea;
				case 3:
					cameraOverrideCandidate = _overrideCandidates[num3];
					if (cameraOverrideCandidate.state.isBlendInActive)
					{
						num = 6;
						break;
					}
					goto IL_0053;
				case 7:
					if (cameraOverrideCandidate.priority > num2)
					{
						num = 5;
						break;
					}
					goto IL_0053;
				case 5:
					num2 = cameraOverrideCandidate.priority;
					num4 = num3;
					goto IL_0053;
				case 4:
					if (num4 >= 0)
					{
						return num4;
					}
					num = 1;
					break;
				default:
					num4 = -1;
					num2 = -2147483648;
					num3 = 0;
					goto IL_00ea;
				case 0:
					num = ((num3 >= _overrideCandidates.Count) ? 4 : 3);
					break;
				case 6:
					if (!(cameraOverrideCandidate.state.blendDuration <= 1913848805))
					{
						num = 7;
						break;
					}
					goto IL_0053;
				case 1:
					{
						return ((StoryFlowCameraFrameResolver)(this)).FindHighestPriorityOverrideCandidateIndex((-1));
					}
					IL_00ea:
					num = 0;
					break;
					IL_0053:
					num = 8;
					break;
				}
			}
		}

		private int FindOutgoingOverrideCandidateIndex(int excludedIndex)
		{
			return ((StoryFlowCameraFrameResolver)(this)).FindHighestPriorityOverrideCandidateIndex((excludedIndex));
		}

		private int FindHighestPriorityOverrideCandidateIndex(int excludedIndex)
		{
			int num3 = default;
			int result = default;
			CameraOverrideCandidate cameraOverrideCandidate = default;
			int num2 = default;
						goto __obf_state_133_default;
			__obf_state_133_3:
				if (num3 < _overrideCandidates.Count)
				{
					goto __obf_state_133_4;
				}
				return result;
			__obf_state_133_5:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_003d;
			__obf_state_133_1:
				cameraOverrideCandidate = _overrideCandidates[num3];
				if (cameraOverrideCandidate.priority > num2)
				{
					goto __obf_state_133_2;
				}
				goto IL_002b;
			__obf_state_133_4:
				if (num3 != excludedIndex)
				{
					goto __obf_state_133_1;
				}
				goto IL_002b;
			__obf_state_133_2:
				num2 = cameraOverrideCandidate.priority;
				result = num3;
				goto IL_002b;
			__obf_state_133_default:
				{
					result = -1;
					num2 = -2147483648;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_003d;
				}
			IL_003d:
				goto __obf_state_133_3;
			IL_002b:
				goto __obf_state_133_5;


		}
	}
}
