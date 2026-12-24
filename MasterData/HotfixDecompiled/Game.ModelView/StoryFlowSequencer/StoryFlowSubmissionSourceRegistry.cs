namespace StoryFlowSequencer
{
	public static class StoryFlowSubmissionSourceRegistry
	{
		private static readonly HashSet<UnityEngine.Object> _registeredCutscenes = new HashSet<UnityEngine.Object>();

		public static void Register(UnityEngine.Object cutscene)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((HashSet<UnityEngine.Object>)(_registeredCutscenes)).Add((UnityEngine.Object)(cutscene));
					return;
				}
				num = 0;
			}
		}

		public static void Unregister(UnityEngine.Object cutscene)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((HashSet<UnityEngine.Object>)(_registeredCutscenes)).Remove((UnityEngine.Object)(cutscene));
					return;
				}
				if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static bool IsSubmissionAllowed(object owner)
		{
			int num = 7;
			StoryFlowSubmissionOwner storyFlowSubmissionOwner = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (((HashSet<UnityEngine.Object>)(_registeredCutscenes)).Contains((UnityEngine.Object)(storyFlowSubmissionOwner.sourceCutscene)) ? 6 : 4);
					break;
				default:
					num = ((!Application.isPlaying) ? 5 : 2);
					break;
				case 3:
					return (byte)(1) != 0;
				case 8:
					num = ((UnityEngine.Object)(storyFlowSubmissionOwner.sourceCutscene) == (UnityEngine.Object)(null) ? 0 : 1);
					break;
				case 2:
					storyFlowSubmissionOwner = StoryFlowSubmissionOwner.Resolve((owner));
					num = ((storyFlowSubmissionOwner == null) ? 3 : 8);
					break;
				case 0:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[SubmissionGate] 提交源缺少 Cutscene root，已拒绝提交。Track="), (string)(StoryFlowSubmissionSourceRegistry.DescribeTrack((StoryFlowSubmissionOwner)(storyFlowSubmissionOwner))))), (UnityEngine.Object)(null));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[SubmissionGate] 提交源 Cutscene 已退役（停止且未注册），已拒绝提交。Cutscene="), (string)(((UnityEngine.Object)(storyFlowSubmissionOwner.sourceCutscene)).name), (string)(", Track="), (string)(StoryFlowSubmissionSourceRegistry.DescribeTrack((StoryFlowSubmissionOwner)(storyFlowSubmissionOwner))))), (UnityEngine.Object)(storyFlowSubmissionOwner.sourceCutscene));
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				}
			}
		}

		private static string DescribeTrack(StoryFlowSubmissionOwner key)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(key.sourceTrack) != (UnityEngine.Object)(null))
					{
						return "<null>";
					}
					break;
				case 1:
					return ((UnityEngine.Object)(key.sourceTrack)).name;
				}
				num = 1;
			}
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetOnLoad()
		{
			_registeredCutscenes.Clear();
		}
	}
}
