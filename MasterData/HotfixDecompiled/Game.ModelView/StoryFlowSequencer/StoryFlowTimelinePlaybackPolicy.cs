namespace StoryFlowSequencer
{
	internal static class StoryFlowTimelinePlaybackPolicy
	{
		internal const float StoppedTimeEpsilon = 0.0001f;

		public static StoryFlowTimelineGuiInteractionKind ResolveTimelineGuiInteractionKind()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!StoryFlowSequencerPreviewInput.IsTimelinePressActive()) ? 2 : 1);
					continue;
				case 1:
					return (StoryFlowTimelineGuiInteractionKind)(1);
				case 2:
					return (StoryFlowTimelineGuiInteractionKind)(0);
				}
				if (!StoryFlowSequencerPreviewInput.IsTimelineScrubActive())
				{
					num = 0;
					continue;
				}
				return (StoryFlowTimelineGuiInteractionKind)2;
			}
		}

		public static bool IsScrubbing(StoryFlowTimelineGuiInteractionKind guiInteractionKind)
		{
			return guiInteractionKind == (StoryFlowTimelineGuiInteractionKind)2;
		}

		public static bool IsTimelinePressing(StoryFlowTimelineGuiInteractionKind guiInteractionKind)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return guiInteractionKind == (StoryFlowTimelineGuiInteractionKind)2;
				case 1:
					return (byte)(1) != 0;
				}
				num = ((guiInteractionKind == (StoryFlowTimelineGuiInteractionKind)(1)) ? 1 : 0);
			}
		}

		public static bool IsTimelineJump(Slate.IDirector root, float currentTime, float previousTime, float timeDelta, StoryFlowTimelineJumpSignals signals)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!signals.isScrubbing) ? 4 : 0);
					break;
				case 2:
					num = ((timeDelta <= 240918158) ? 3 : 5);
					break;
				case 8:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					num = (StoryFlowTimelinePlaybackPolicy.CanStartJumpFromCurrentTimelinePress(((signals.isTimelinePressing ? ((byte)1) : ((byte)0))) != 0, ((signals.jumpStartedForCurrentTimelinePress ? ((byte)1) : ((byte)0))) != 0) ? 1 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 4:
					num = ((!signals.forceJump) ? 2 : 8);
					break;
				case 6:
					return StoryFlowTimelinePlaybackPolicy.IsForwardLoopWrap((Slate.IDirector)(root), (currentTime), (previousTime));
				}
			}
		}

		private static bool IsForwardLoopWrap(Slate.IDirector root, float currentTime, float previousTime)
		{
			int num = 3;
			Cutscene cutscene = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(currentTime >= previousTime) && root != null)
					{
						num = 2;
						break;
					}
					goto IL_005a;
				case 1:
					return ((Cutscene)(cutscene)).playingDirection == (Cutscene.PlayingDirection)ExprUtility.Multiply((-1691519837), (0));
				case 5:
					cutscene = root as Cutscene;
					num = (((object)cutscene != null) ? 1 : 4);
					break;
				case 6:
					if (!((Slate.IDirector)(root)).isPaused)
					{
						num = 5;
						break;
					}
					goto IL_005a;
				case 2:
					if (((Slate.IDirector)(root)).isActive)
					{
						num = 6;
						break;
					}
					goto IL_005a;
				case 0:
					return (byte)(0) != 0;
				case 4:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_005a:
					num = 0;
					break;
				}
			}
		}

		private static bool CanStartJumpFromCurrentTimelinePress(bool isTimelinePressing, bool jumpStartedForCurrentTimelinePress)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
