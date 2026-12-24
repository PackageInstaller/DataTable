namespace StoryFlowSequencer
{
	internal sealed class StoryFlowProceduralBlinkContext : StoryFlowDepartmentContextBase<StoryFlowProceduralBlinkSubmission, StoryFlowProceduralBlinkContext.StoredProceduralBlinkSubmission>
	{
		internal readonly struct StoredProceduralBlinkSubmission(object owner, StoryFlowProceduralBlinkSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowProceduralBlinkSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		public StoryFlowProceduralBlinkSwitches activeSwitches { get; private set; }

		public bool isMuted { get; private set; }

		public void SubmitProceduralBlink(StoryFlowProceduralBlinkSubmission submission, object owner)
		{
			((StoryFlowDepartmentContextBase<StoryFlowProceduralBlinkSubmission, StoryFlowProceduralBlinkContext.StoredProceduralBlinkSubmission>)(this)).Submit((submission), (owner));
		}

		public unsafe void CommitPendingFrame()
		{
			switch (0)
			{
			}
			StoryFlowProceduralBlinkSwitches storyFlowProceduralBlinkSwitches = default;
			int num = -2147483648;
			bool flag = (byte)(0) != 0;
			Dictionary<object, StoredProceduralBlinkSubmission>.ValueCollection.Enumerator enumerator = ((StoryFlowDepartmentContextBase<StoryFlowProceduralBlinkSubmission, StoryFlowProceduralBlinkContext.StoredProceduralBlinkSubmission>)(this)).storedSubmissions.GetEnumerator();
			try
			{
				StoredProceduralBlinkSubmission current = default;
				while (true)
				{
					IL_006d:
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (current.submitOrder > num)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							num = current.submitOrder;
							storyFlowProceduralBlinkSwitches = current.submission.switches;
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num2 = 3;
								continue;
							}
							goto end_IL_0054;
						default:
							current = enumerator.Current;
							flag |= current.submission.isMuted;
							if (!((StoryFlowProceduralBlinkSubmission*)((nint)(&current.submission)))->isNoneSubmission)
							{
								num2 = 1;
								continue;
							}
							break;
						}
						goto IL_006d;
						continue;
						end_IL_0054:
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
			((StoryFlowProceduralBlinkContext)(this)).activeSwitches = (storyFlowProceduralBlinkSwitches);
			((StoryFlowProceduralBlinkContext)(this)).isMuted = ((flag ? ((byte)1) : ((byte)0))) != 0;
		}

		public void Destroy()
		{
			((StoryFlowDepartmentContextBase<StoryFlowProceduralBlinkSubmission, StoryFlowProceduralBlinkContext.StoredProceduralBlinkSubmission>)(this)).Clear();
			((StoryFlowProceduralBlinkContext)(this)).activeSwitches = (default);
			((StoryFlowProceduralBlinkContext)(this)).isMuted = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
		}

		protected override StoryFlowProceduralBlinkSubmission PrepareSubmission(StoryFlowProceduralBlinkSubmission submission)
		{
			return submission;
		}

		protected unsafe override bool AreEquivalent(StoredProceduralBlinkSubmission previousSubmission, StoryFlowProceduralBlinkSubmission currentSubmission)
		{
			StoryFlowProceduralBlinkSubmission submission = default;
						goto __obf_state_83_default;
			__obf_state_83_2:
				if (submission.isNone == currentSubmission.isNone)
				{
					goto __obf_state_83_3;
				}
				goto IL_007b;
			__obf_state_83_3:
				if (submission.isMuted == currentSubmission.isMuted)
				{
					goto __obf_state_83_4;
				}
				goto IL_007b;
			__obf_state_83_4:
				return ((StoryFlowProceduralBlinkSwitches*)((nint)(&submission.switches)))->EqualsSwitches(in *(StoryFlowProceduralBlinkSwitches*)((UIntPtr)(&currentSubmission.switches)));
			__obf_state_83_default:
				submission = previousSubmission.submission;
				if (((StoryFlowFrameSourceId*)((nint)(&submission.sourceId)))->Equals((currentSubmission.sourceId)))
				{
					goto __obf_state_83_2;
				}
				goto IL_007b;
			__obf_state_83_1:
				{
					return (byte)(0) != 0;
				}
			IL_007b:
				goto __obf_state_83_1;


		}

		protected override StoredProceduralBlinkSubmission CreateStoredSubmission(object owner, StoryFlowProceduralBlinkSubmission submission, int submitOrder)
		{
			return new StoredProceduralBlinkSubmission(owner, submission, submitOrder);
		}
	}
}
