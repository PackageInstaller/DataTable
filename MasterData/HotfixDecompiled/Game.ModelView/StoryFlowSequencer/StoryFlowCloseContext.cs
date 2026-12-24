namespace StoryFlowSequencer
{
	internal sealed class StoryFlowCloseContext : StoryFlowDepartmentContextBase<StoryFlowCloseSubmission, StoryFlowCloseContext.StoredCloseSubmission>
	{
		internal readonly struct StoredCloseSubmission(object owner, StoryFlowCloseSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowCloseSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private StoryFlowCloseWinnerFrame _winnerFrame;

		public StoryFlowCloseWinnerFrame winnerFrame => _winnerFrame;

		internal Dictionary<object, StoredCloseSubmission>.ValueCollection storedCloseSubmissions => ((StoryFlowDepartmentContextBase<StoryFlowCloseSubmission, StoryFlowCloseContext.StoredCloseSubmission>)(this)).storedSubmissions;

		public void SubmitClose(StoryFlowCloseSubmission submission, object owner)
		{
			((StoryFlowDepartmentContextBase<StoryFlowCloseSubmission, StoryFlowCloseContext.StoredCloseSubmission>)(this)).Submit((submission), (owner));
		}

		public unsafe void CommitPendingFrame()
		{
			switch (0)
			{
			}
			StoryFlowCloseWinnerFrame storyFlowCloseWinnerFrame = StoryFlowCloseWinnerFrame.None();
			int num = -2147483648;
			Dictionary<object, StoredCloseSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowCloseSubmission, StoryFlowCloseContext.StoredCloseSubmission>)(this)).storedSubmissions.GetEnumerator();
			try
			{
				StoredCloseSubmission current = default;
				while (true)
				{
					IL_0084:
					int num2 = 3;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = current.submitOrder;
							storyFlowCloseWinnerFrame = StoryFlowCloseWinnerFrame.Win(in *(StoryFlowCloseSubmission*)((UIntPtr)(&current.submission)), (current.owner));
							break;
						default:
							current = enumerator.Current;
							if (!((StoryFlowCloseSubmission*)((nint)(&current.submission)))->isNoneSubmission)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							if (current.submitOrder > num)
							{
								num2 = 2;
								continue;
							}
							break;
						case 3:
							if (enumerator.MoveNext())
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0048;
						}
						goto IL_0084;
						continue;
						end_IL_0048:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			_winnerFrame = storyFlowCloseWinnerFrame;
		}

		public void Destroy()
		{
			((StoryFlowDepartmentContextBase<StoryFlowCloseSubmission, StoryFlowCloseContext.StoredCloseSubmission>)(this)).Clear();
			_winnerFrame = StoryFlowCloseWinnerFrame.None();
		}

		protected override StoryFlowCloseSubmission PrepareSubmission(StoryFlowCloseSubmission submission)
		{
			return submission;
		}

		protected unsafe override bool AreEquivalent(StoredCloseSubmission previousSubmission, StoryFlowCloseSubmission currentSubmission)
		{
			StoryFlowCloseSubmission submission = default;
						goto __obf_state_82_default;
			__obf_state_82_default:
				submission = previousSubmission.submission;
				if (((StoryFlowFrameSourceId*)((nint)(&submission.sourceId)))->Equals((currentSubmission.sourceId)))
				{
					goto __obf_state_82_3;
				}
				goto IL_00f8;
			__obf_state_82_7:
				if (submission.closeKind == currentSubmission.closeKind)
				{
					goto __obf_state_82_9;
				}
				goto IL_00f8;
			__obf_state_82_10:
				return submission.fadeOutTime == currentSubmission.fadeOutTime;
			__obf_state_82_3:
				if (submission.rootTime == currentSubmission.rootTime)
				{
					goto __obf_state_82_2;
				}
				goto IL_00f8;
			__obf_state_82_8:
				if (submission.halfCloseDegree == currentSubmission.halfCloseDegree)
				{
					goto __obf_state_82_5;
				}
				goto IL_00f8;
			__obf_state_82_2:
				if (submission.isNone == currentSubmission.isNone)
				{
					goto __obf_state_82_1;
				}
				goto IL_00f8;
			__obf_state_82_1:
				if (submission.isMuted == currentSubmission.isMuted)
				{
					goto __obf_state_82_7;
				}
				goto IL_00f8;
			__obf_state_82_5:
				if (submission.fadeInTime == currentSubmission.fadeInTime)
				{
					goto __obf_state_82_10;
				}
				goto IL_00f8;
			__obf_state_82_9:
				if ((UnityEngine.Object)(submission.customClip) == (UnityEngine.Object)(currentSubmission.customClip))
				{
					goto __obf_state_82_6;
				}
				goto IL_00f8;
			__obf_state_82_6:
				if (submission.customFrameTime == currentSubmission.customFrameTime)
				{
					goto __obf_state_82_8;
				}
				goto IL_00f8;
			__obf_state_82_4:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_00f8:
				goto __obf_state_82_4;


		}

		protected override StoredCloseSubmission CreateStoredSubmission(object owner, StoryFlowCloseSubmission submission, int submitOrder)
		{
			return new StoredCloseSubmission(owner, submission, submitOrder);
		}
	}
}
