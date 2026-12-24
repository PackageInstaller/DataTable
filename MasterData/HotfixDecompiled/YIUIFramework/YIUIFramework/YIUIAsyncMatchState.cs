namespace YIUIFramework
{
	internal sealed class YIUIAsyncMatchState : IDisposable
	{
		private CancellationTokenSource _currentSource;

		private bool _disposed;

		public AsyncMatchRequest Begin(CancellationToken callerCancellationToken)
		{
			if (WrappersManagerImpl.IsPatched(2834))
			{
				return WrappersManagerImpl.GetPatch(2834).__Gen_Wrap_550(this, callerCancellationToken);
			}
			ThrowIfDisposed();
			InvalidateCurrent();
			CancellationTokenSource cancellationTokenSource = (_currentSource = (callerCancellationToken.CanBeCanceled ? CancellationTokenSource.CreateLinkedTokenSource(callerCancellationToken) : new CancellationTokenSource()));
			return new AsyncMatchRequest(this, cancellationTokenSource, cancellationTokenSource.Token, callerCancellationToken);
		}

		public void CancelCurrent()
		{
			if (WrappersManagerImpl.IsPatched(2837))
			{
				WrappersManagerImpl.GetPatch(2837).__Gen_Wrap_11(this);
				return;
			}
			ThrowIfDisposed();
			InvalidateCurrent();
		}

		public void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(2838))
			{
				WrappersManagerImpl.GetPatch(2838).__Gen_Wrap_11(this);
			}
			else if (!_disposed)
			{
				_disposed = true;
				InvalidateCurrent();
			}
		}

		internal bool IsCurrent(AsyncMatchRequest request)
		{
			if (WrappersManagerImpl.IsPatched(1658))
			{
				return WrappersManagerImpl.GetPatch(1658).__Gen_Wrap_226(this, request);
			}
			if (!_disposed && _currentSource == request.Source)
			{
				return !request.CancellationToken.IsCancellationRequested;
			}
			return false;
		}

		internal void Complete(AsyncMatchRequest request)
		{
			if (WrappersManagerImpl.IsPatched(2839))
			{
				WrappersManagerImpl.GetPatch(2839).__Gen_Wrap_12(this, request);
			}
			else if (request.TryComplete())
			{
				if (_currentSource == request.Source)
				{
					_currentSource = null;
				}
				request.Source.Dispose();
			}
		}

		private void InvalidateCurrent()
		{
			if (WrappersManagerImpl.IsPatched(2836))
			{
				WrappersManagerImpl.GetPatch(2836).__Gen_Wrap_11(this);
				return;
			}
			CancellationTokenSource currentSource = _currentSource;
			_currentSource = null;
			if (currentSource != null)
			{
				currentSource.Cancel();
				currentSource.Dispose();
			}
		}

		private void ThrowIfDisposed()
		{
			if (WrappersManagerImpl.IsPatched(2835))
			{
				WrappersManagerImpl.GetPatch(2835).__Gen_Wrap_11(this);
			}
			else if (_disposed)
			{
				throw new ObjectDisposedException(GetType().FullName);
			}
		}
	}
}
