namespace YIUIFramework
{
	internal sealed class AsyncMatchRequest
	{
		private readonly YIUIAsyncMatchState _owner;

		private bool _completed;

		public CancellationToken CancellationToken { get; }

		public CancellationToken CallerCancellationToken { get; }

		public bool IsCurrent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1657))
				{
					return WrappersManagerImpl.GetPatch(1657).__Gen_Wrap_21(this);
				}
				return _owner.IsCurrent(this);
			}
		}

		internal CancellationTokenSource Source { get; }

		internal AsyncMatchRequest(YIUIAsyncMatchState owner, CancellationTokenSource source, CancellationToken cancellationToken, CancellationToken callerCancellationToken)
		{
			_owner = owner;
			Source = source;
			CancellationToken = cancellationToken;
			CallerCancellationToken = callerCancellationToken;
		}

		public YIUIAsyncMatchResult GetInterruptedResult()
		{
			if (WrappersManagerImpl.IsPatched(1661))
			{
				return WrappersManagerImpl.GetPatch(1661).__Gen_Wrap_304(this);
			}
			if (!CallerCancellationToken.IsCancellationRequested)
			{
				return YIUIAsyncMatchResult.Superseded;
			}
			return YIUIAsyncMatchResult.Canceled;
		}

		public void Complete()
		{
			if (WrappersManagerImpl.IsPatched(2841))
			{
				WrappersManagerImpl.GetPatch(2841).__Gen_Wrap_11(this);
			}
			else
			{
				_owner.Complete(this);
			}
		}

		internal bool TryComplete()
		{
			if (WrappersManagerImpl.IsPatched(2840))
			{
				return WrappersManagerImpl.GetPatch(2840).__Gen_Wrap_21(this);
			}
			if (_completed)
			{
				return false;
			}
			_completed = true;
			return true;
		}
	}
}
