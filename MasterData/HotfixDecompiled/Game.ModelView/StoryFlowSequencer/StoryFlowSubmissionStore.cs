namespace StoryFlowSequencer
{
	public sealed class StoryFlowSubmissionStore<TSubmission, TStoredSubmission> where TSubmission : IStoryFlowSubmission
	{
		private readonly IStoryFlowSubmissionStorePolicy<TSubmission, TStoredSubmission> _policy;

		private readonly Dictionary<object, TStoredSubmission> _submissions = new Dictionary<object, TStoredSubmission>();

		private readonly List<object> _submitOrderedOwners = new List<object>();

		private int _submitOrder;

		private int _storedRevision;

		private readonly Dictionary<object, int> _ownerStoredRevisions = new Dictionary<object, int>();

		private readonly Dictionary<object, Dictionary<object, int>> _consumedOwnerRevisions = new Dictionary<object, Dictionary<object, int>>();

		private readonly List<StoryFlowDepartmentPendingCommit<TSubmission>> _pendingCommits = new List<StoryFlowDepartmentPendingCommit<TSubmission>>();

		private bool _hasPendingCommit;

		private static readonly object StoreScopeOwnerKey = new object();

		public int submissionCount => _submissions.Count;

		public int storedRevision => _storedRevision;

		public int staleOwnerTicketCount
		{
			get
			{
				int num = 0;
				foreach (object key in _ownerStoredRevisions.Keys)
				{
					if (!_submissions.ContainsKey(key))
					{
						num += ExprUtility.Xor((-2097817526), (-2097817525));
					}
				}
				return num;
			}
		}

		public Dictionary<object, TStoredSubmission>.ValueCollection storedSubmissions => _submissions.Values;

		public Dictionary<object, TStoredSubmission> storedSubmissionPairs => _submissions;

		public bool hasPendingCommits => _hasPendingCommit;

		public StoryFlowSubmissionStore(IStoryFlowSubmissionStorePolicy<TSubmission, TStoredSubmission> policy)
		{
			_policy = policy;
		}

		public void CollectOrdered(List<TStoredSubmission> buffer)
		{
			buffer.Clear();
			for (int num = 0; num < _submitOrderedOwners.Count; num = ExprUtility.Add((num), (1)))
			{
				if (_submissions.TryGetValue(_submitOrderedOwners[num], out var value))
				{
					buffer.Add(value);
				}
			}
		}

		public bool ContainsOwner(object owner)
		{
			if (owner != null)
			{
				return _submissions.ContainsKey(owner);
			}
			return (byte)(0) != 0;
		}

		public StoryFlowDepartmentSubmitResult<TSubmission> Submit(TSubmission submission, object owner)
		{
			bool flag = _submissions.TryGetValue(owner, out var value);
			bool isEquivalent = ((!flag) ? ((byte)(0) != 0) : _policy.AreEquivalent(value, submission));
			bool flag2 = _policy.ShouldStoreSubmission(submission, value, flag, isEquivalent);
			TSubmission submission2 = submission;
			bool stored = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			if (flag2)
			{
				submission2 = _policy.PrepareSubmission(submission);
				_submissions[owner] = _policy.CreateStoredSubmission(owner, submission2, _submitOrder += ExprUtility.Xor((-2097817526), (-2097817525)));
				_submitOrderedOwners.Remove(owner);
				_submitOrderedOwners.Add(owner);
				_storedRevision += 1;
				_ownerStoredRevisions[owner] = _storedRevision;
				stored = (byte)(1) != 0;
			}
			return new StoryFlowDepartmentSubmitResult<TSubmission>(owner, submission2, stored);
		}

		public bool RemoveOwner(object owner)
		{
			if (owner == null)
			{
				return (byte)(0) != 0;
			}
			bool result = _submissions.Remove(owner);
			_submitOrderedOwners.Remove(owner);
			_ownerStoredRevisions.Remove(owner);
			_consumedOwnerRevisions.Remove(owner);
			return result;
		}

		public void MarkChanged()
		{
			_storedRevision += 1;
		}

		public void Clear()
		{
			_submissions.Clear();
			_submitOrderedOwners.Clear();
			_submitOrder = ExprUtility.Multiply((-1691519837), (0));
			_ownerStoredRevisions.Clear();
			_consumedOwnerRevisions.Clear();
			ClearPendingCommits();
		}

		public bool TryConsumeFreshInput(object owner, object consumer)
		{
			int num = ResolveOwnerStoredRevision(owner);
			int consumedOwnerRevision = GetConsumedOwnerRevision(owner, consumer);
			SetConsumedOwnerRevision(owner, consumer, num);
			return num > consumedOwnerRevision;
		}

		public bool HasFreshInputPending(object owner, object consumer)
		{
			return ResolveOwnerStoredRevision(owner) > GetConsumedOwnerRevision(owner, consumer);
		}

		private int ResolveOwnerStoredRevision(object owner)
		{
			if (owner != null)
			{
				return GetOwnerStoredRevision(owner);
			}
			return _storedRevision;
		}

		private static object NormalizeOwnerKey(object owner)
		{
			return owner ?? StoreScopeOwnerKey;
		}

		private int GetOwnerStoredRevision(object owner)
		{
			if (!_ownerStoredRevisions.TryGetValue(owner, out var value))
			{
				return 0;
			}
			return value;
		}

		private int GetConsumedOwnerRevision(object owner, object consumer)
		{
			if (!_consumedOwnerRevisions.TryGetValue(NormalizeOwnerKey(owner), out var value) || !value.TryGetValue(consumer, out var value2))
			{
				return 0;
			}
			return value2;
		}

		private void SetConsumedOwnerRevision(object owner, object consumer, int revision)
		{
			object key = NormalizeOwnerKey(owner);
			if (!_consumedOwnerRevisions.TryGetValue(key, out var value))
			{
				value = new Dictionary<object, int>();
				_consumedOwnerRevisions[key] = value;
			}
			value[consumer] = revision;
		}

		public void EnqueuePendingCommit(object owner, TSubmission submission)
		{
			_hasPendingCommit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_pendingCommits.Add(new StoryFlowDepartmentPendingCommit<TSubmission>(owner, submission));
		}

		public void MarkPendingCommitPresent()
		{
			_hasPendingCommit = (byte)(1) != 0;
		}

		public bool CollectPendingCommits(List<StoryFlowDepartmentPendingCommit<TSubmission>> buffer)
		{
			buffer.Clear();
			if (!_hasPendingCommit)
			{
				return (byte)(0) != 0;
			}
			_hasPendingCommit = (byte)(0) != 0;
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < _pendingCommits.Count; i += 1)
			{
				buffer.Add(_pendingCommits[i]);
			}
			_pendingCommits.Clear();
			return (byte)(1) != 0;
		}

		public void ClearPendingCommits()
		{
			_pendingCommits.Clear();
			_hasPendingCommit = (byte)(0) != 0;
		}
	}
}
