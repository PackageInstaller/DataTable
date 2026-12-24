namespace StoryFlowSequencer
{
	public sealed class StoryFlowSubmissionBufferPool<TState> : IStoryFlowSubmissionBufferPool
	{
		private sealed class OwnerBuffers
		{
			public List<TState> stored = new List<TState>();

			public List<TState> build = new List<TState>();
		}

		private readonly Dictionary<object, OwnerBuffers> _ownerBuffers = new Dictionary<object, OwnerBuffers>();

		public List<TState> BeginBuild(object owner, IList<TState> source)
		{
			if (!_ownerBuffers.TryGetValue(owner, out var value))
			{
				value = new OwnerBuffers();
				_ownerBuffers[owner] = value;
			}
			List<TState> build = value.build;
			build.Clear();
			if (source != null)
			{
				for (int i = 0; i < source.Count; i += 1)
				{
					build.Add(source[i]);
				}
			}
			return build;
		}

		public void CommitStored(object owner)
		{
			if (_ownerBuffers.TryGetValue(owner, out var value))
			{
				List<TState> stored = value.stored;
				value.stored = value.build;
				value.build = stored;
			}
		}

		public bool Owns(IList<TState> list)
		{
			foreach (OwnerBuffers value in _ownerBuffers.Values)
			{
				if (value.build == list || value.stored == list)
				{
					return (byte)(1) != 0;
				}
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void ReleaseOwner(object owner)
		{
			_ownerBuffers.Remove(owner);
		}

		public void ReleaseNormalizedOwner(object normalizedOwner)
		{
			StoryFlowSubmissionOwner storyFlowSubmissionOwner = StoryFlowSubmissionOwner.Resolve((normalizedOwner));
			if (storyFlowSubmissionOwner != null && (UnityEngine.Object)(storyFlowSubmissionOwner.sourceTrack) != (UnityEngine.Object)(null))
			{
				_ownerBuffers.Remove(storyFlowSubmissionOwner.sourceTrack);
			}
		}

		public void Clear()
		{
			_ownerBuffers.Clear();
		}
	}
}
