namespace StoryFlowSequencer
{
	internal sealed class StoryFlowFaceDetailContext : StoryFlowDepartmentContextBase<StoryFlowFaceDetailSubmission, StoryFlowFaceDetailContext.StoredFaceDetailSubmission>
	{
		internal readonly struct StoredFaceDetailSubmission(object owner, StoryFlowFaceDetailSubmission submission, int submitOrder)
		{
			public readonly object owner = owner;

			public readonly StoryFlowFaceDetailSubmission submission = submission;

			public readonly int submitOrder = submitOrder;
		}

		private readonly IStoryFlowFaceDetailBackend _backend;

		private readonly StoryFlowFaceDetailFrameResolver _frameResolver;

		private readonly List<StoryFlowDepartmentPendingCommit<StoryFlowFaceDetailSubmission>> _pendingCommitBuffer = new List<StoryFlowDepartmentPendingCommit<StoryFlowFaceDetailSubmission>>();

		private readonly List<StoryFlowFaceDetailSubmission> _resolveBuffer = new List<StoryFlowFaceDetailSubmission>();

		private readonly List<StoredFaceDetailSubmission> _orderedStoredBuffer = new List<StoredFaceDetailSubmission>();

		public StoryFlowFaceDetailContext(IStoryFlowFaceDetailBackend backend)
		{
			_backend = backend;
			_frameResolver = new StoryFlowFaceDetailFrameResolver();
		}

		public StoryFlowFaceDetailDebugSnapshot GetDebugSnapshot()
		{
			return new StoryFlowFaceDetailDebugSnapshot(((IStoryFlowFaceDetailBackend)(_backend)).isInitialized, ((IStoryFlowFaceDetailBackend)(_backend)).hasExpressionConfig, ((IStoryFlowFaceDetailBackend)(_backend)).currentFaceDetailId, ((IStoryFlowFaceDetailBackend)(_backend)).currentAssetKey, ((IStoryFlowFaceDetailBackend)(_backend)).currentWeight, ((IStoryFlowFaceDetailBackend)(_backend)).currentCharacterAssetName, ((StoryFlowDepartmentContextBase<StoryFlowFaceDetailSubmission, StoryFlowFaceDetailContext.StoredFaceDetailSubmission>)(this)).submissionCount);
		}

		public void SubmitFaceDetail(in StoryFlowFaceDetailSubmission submission, object owner)
		{
			((StoryFlowDepartmentContextBase<StoryFlowFaceDetailSubmission, StoryFlowFaceDetailContext.StoredFaceDetailSubmission>)(this)).Submit((submission), (owner));
		}

		public unsafe void CommitPendingFrame()
		{
			int num = 4;
			int num2 = default;
			StoryFlowResolvedFaceDetailFrame storyFlowResolvedFaceDetailFrame = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 < _orderedStoredBuffer.Count) ? 6 : 0);
					continue;
				case 6:
					_resolveBuffer.Add(_orderedStoredBuffer[num2].submission);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0075;
				case 8:
					((IStoryFlowFaceDetailBackend)(_backend)).ResetFaceDetailState();
					return;
				case 0:
					num = ((_resolveBuffer.Count == 0) ? 7 : 5);
					continue;
				case 5:
					storyFlowResolvedFaceDetailFrame = ((StoryFlowFaceDetailFrameResolver)(_frameResolver)).Resolve((IList<StoryFlowFaceDetailSubmission>)(_resolveBuffer));
					_resolveBuffer.Clear();
					num = (storyFlowResolvedFaceDetailFrame.isValid ? 1 : 8);
					continue;
				case 2:
					((StoryFlowDepartmentContextBase<StoryFlowFaceDetailSubmission, StoryFlowFaceDetailContext.StoredFaceDetailSubmission>)(this)).CollectOrderedSubmissions((List<StoryFlowFaceDetailContext.StoredFaceDetailSubmission>)(_orderedStoredBuffer));
					_resolveBuffer.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0075;
				case 7:
					((IStoryFlowFaceDetailBackend)(_backend)).ResetFaceDetailState();
					return;
				case 1:
					{
						((IStoryFlowFaceDetailBackend)(_backend)).ApplyFaceDetailState((storyFlowResolvedFaceDetailFrame.faceDetailId), (string)(storyFlowResolvedFaceDetailFrame.assetKey), in *(StoryFlowFaceDetailParams*)((UIntPtr)(&storyFlowResolvedFaceDetailFrame.faceDetailParams)));
						return;
					}
					IL_0075:
					num = 3;
					continue;
				}
				if (!((StoryFlowDepartmentContextBase<StoryFlowFaceDetailSubmission, StoryFlowFaceDetailContext.StoredFaceDetailSubmission>)(this)).CollectPendingCommits((List<StoryFlowDepartmentPendingCommit<StoryFlowFaceDetailSubmission>>)(_pendingCommitBuffer)))
				{
					return;
				}
				num = 2;
			}
		}

		public void RefreshFaceDetailFrame()
		{
			((StoryFlowFaceDetailContext)(this)).CommitPendingFrame();
		}

		public void Destroy()
		{
			((StoryFlowDepartmentContextBase<StoryFlowFaceDetailSubmission, StoryFlowFaceDetailContext.StoredFaceDetailSubmission>)(this)).Clear();
			_resolveBuffer.Clear();
		}

		protected unsafe override bool AreEquivalent(StoredFaceDetailSubmission previousSubmission, StoryFlowFaceDetailSubmission currentSubmission)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return ((StoryFlowFaceDetailParams*)((nint)(&previousSubmission.submission.faceDetailParams)))->EqualsParams(in *(StoryFlowFaceDetailParams*)((UIntPtr)(&currentSubmission.faceDetailParams)));
				}
				num = ((!(previousSubmission.submission.clipKey) != (currentSubmission.clipKey)) ? 1 : 0);
			}
		}

		protected override StoryFlowFaceDetailSubmission PrepareSubmission(StoryFlowFaceDetailSubmission submission)
		{
			return submission;
		}

		protected override StoredFaceDetailSubmission CreateStoredSubmission(object owner, StoryFlowFaceDetailSubmission submission, int submitOrder)
		{
			return new StoredFaceDetailSubmission(owner, submission, submitOrder);
		}

		protected override void OnSubmitted(StoryFlowDepartmentSubmitResult<StoryFlowFaceDetailSubmission> result)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((StoryFlowDepartmentContextBase<StoryFlowFaceDetailSubmission, StoryFlowFaceDetailContext.StoredFaceDetailSubmission>)(this)).EnqueuePendingCommit((result.owner), (result.submission));
					return;
				}
				if (result.stored)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnVacancyBegan()
		{
			((IStoryFlowFaceDetailBackend)(_backend)).ResetFaceDetailState();
		}

		public override void Clear()
		{
			((StoryFlowDepartmentContextBase<StoryFlowFaceDetailSubmission, StoryFlowFaceDetailContext.StoredFaceDetailSubmission>)(this)).Clear();
			_resolveBuffer.Clear();
		}
	}
}
