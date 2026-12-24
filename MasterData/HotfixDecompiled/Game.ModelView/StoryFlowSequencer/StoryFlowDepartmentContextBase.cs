namespace StoryFlowSequencer
{
	public abstract class StoryFlowDepartmentContextBase<TSubmission, TStoredSubmission> : IStoryFlowDepartmentOwnerScope, IStoryFlowSubmissionStorePolicy<TSubmission, TStoredSubmission> where TSubmission : IStoryFlowSubmission
	{
		private readonly StoryFlowSubmissionStore<TSubmission, TStoredSubmission> _store;

		private bool _isVacant = (byte)(1) != 0;

		private bool _hasEverBeenOccupied;

		private readonly List<IStoryFlowSubmissionBufferPool> _bufferPools = new List<IStoryFlowSubmissionBufferPool>();

		protected StoryFlowSubmissionStore<TSubmission, TStoredSubmission> store => _store;

		protected int storedRevision => _store.storedRevision;

		public int submissionCount => _store.submissionCount;

		public int staleOwnerTicketCount => _store.staleOwnerTicketCount;

		protected Dictionary<object, TStoredSubmission>.ValueCollection storedSubmissions => _store.storedSubmissions;

		protected Dictionary<object, TStoredSubmission> storedSubmissionPairs => _store.storedSubmissionPairs;

		protected bool isVacant => _isVacant;

		protected bool hasPendingCommits => _store.hasPendingCommits;

		protected StoryFlowDepartmentContextBase()
		{
			_store = new StoryFlowSubmissionStore<TSubmission, TStoredSubmission>(this);
		}

		protected void MarkStoreChanged()
		{
			_store.MarkChanged();
		}

		protected bool TryConsumeFreshInput(object owner, object consumer)
		{
			return _store.TryConsumeFreshInput(owner, consumer);
		}

		protected bool HasFreshInputPending(object owner, object consumer)
		{
			return _store.HasFreshInputPending(owner, consumer);
		}

		protected void CollectOrderedSubmissions(List<TStoredSubmission> buffer)
		{
			_store.CollectOrdered(buffer);
		}

		public bool HasSubmissionForOwner(object owner)
		{
			return _store.ContainsOwner(StoryFlowSubmissionOwner.Normalize((owner)));
		}

		public StoryFlowDepartmentSubmitResult<TSubmission> Submit(TSubmission submission, object owner)
		{
			owner = StoryFlowSubmissionOwner.Normalize((owner));
			if (owner == null || !StoryFlowSubmissionSourceRegistry.IsSubmissionAllowed((owner)))
			{
				return new StoryFlowDepartmentSubmitResult<TSubmission>(owner, submission, (byte)(0) != 0);
			}
			StoryFlowDepartmentSubmitResult<TSubmission> result = _store.Submit(submission, owner);
			UpdateVacancy();
			OnSubmitted(result);
			return result;
		}

		private void UpdateVacancy()
		{
			bool flag = _store.submissionCount == ExprUtility.Multiply((-1691519837), (0));
			if (flag == _isVacant)
			{
				return;
			}
			_isVacant = flag;
			if (flag)
			{
				if (_hasEverBeenOccupied)
				{
					OnVacancyBegan();
				}
			}
			else
			{
				_hasEverBeenOccupied = (byte)(1) != 0;
				OnVacancyEnded();
			}
		}

		protected virtual void OnVacancyBegan()
		{
		}

		protected virtual void OnVacancyEnded()
		{
		}

		protected void EnqueuePendingCommit(object owner, TSubmission submission)
		{
			_store.EnqueuePendingCommit(owner, submission);
		}

		protected void MarkPendingCommitPresent()
		{
			_store.MarkPendingCommitPresent();
		}

		protected bool CollectPendingCommits(List<StoryFlowDepartmentPendingCommit<TSubmission>> buffer)
		{
			return _store.CollectPendingCommits(buffer);
		}

		protected void ClearPendingCommits()
		{
			_store.ClearPendingCommits();
		}

		public bool RemoveSubmissionsForOwner(object owner)
		{
			return _store.RemoveOwner(StoryFlowSubmissionOwner.Normalize((owner)));
		}

		public bool ReleaseOwner(object owner)
		{
			owner = StoryFlowSubmissionOwner.Normalize((owner));
			if (owner == null)
			{
				return (byte)(0) != 0;
			}
			bool removed = _store.RemoveOwner(owner);
			bool result = OnOwnerReleased(owner, removed);
			for (int i = 0; i < _bufferPools.Count; i += 1)
			{
				((IStoryFlowSubmissionBufferPool)(_bufferPools[i])).ReleaseNormalizedOwner((owner));
			}
			UpdateVacancy();
			return result;
		}

		protected virtual bool OnOwnerReleased(object owner, bool removed)
		{
			return removed;
		}

		public virtual void Clear()
		{
			_store.Clear();
			for (int i = 0; i < _bufferPools.Count; i += 1)
			{
				((IStoryFlowSubmissionBufferPool)(_bufferPools[i])).Clear();
			}
			_isVacant = (byte)(1) != 0;
			_hasEverBeenOccupied = (byte)(0) != 0;
		}

		protected StoryFlowSubmissionBufferPool<TState> CreateBufferPool<TState>()
		{
			StoryFlowSubmissionBufferPool<TState> storyFlowSubmissionBufferPool = new StoryFlowSubmissionBufferPool<TState>();
			_bufferPools.Add(storyFlowSubmissionBufferPool);
			return storyFlowSubmissionBufferPool;
		}

		protected abstract TSubmission PrepareSubmission(TSubmission submission);

		protected abstract TStoredSubmission CreateStoredSubmission(object owner, TSubmission submission, int submitOrder);

		protected abstract bool AreEquivalent(TStoredSubmission previousSubmission, TSubmission currentSubmission);

		protected virtual bool ShouldStoreSubmission(TSubmission submission, TStoredSubmission previousSubmission, bool hasPrevious, bool isEquivalent)
		{
			return (isEquivalent ? 1 : 0) == 0;
		}

		protected virtual void OnSubmitted(StoryFlowDepartmentSubmitResult<TSubmission> result)
		{
		}

		bool IStoryFlowSubmissionStorePolicy<TSubmission, TStoredSubmission>.AreEquivalent(TStoredSubmission previousSubmission, TSubmission currentSubmission)
		{
			return AreEquivalent(previousSubmission, currentSubmission);
		}

		bool IStoryFlowSubmissionStorePolicy<TSubmission, TStoredSubmission>.ShouldStoreSubmission(TSubmission submission, TStoredSubmission previousSubmission, bool hasPrevious, bool isEquivalent)
		{
			return ShouldStoreSubmission(submission, previousSubmission, hasPrevious, isEquivalent);
		}

		TSubmission IStoryFlowSubmissionStorePolicy<TSubmission, TStoredSubmission>.PrepareSubmission(TSubmission submission)
		{
			return PrepareSubmission(submission);
		}

		TStoredSubmission IStoryFlowSubmissionStorePolicy<TSubmission, TStoredSubmission>.CreateStoredSubmission(object owner, TSubmission submission, int submitOrder)
		{
			return CreateStoredSubmission(owner, submission, submitOrder);
		}
	}
}
