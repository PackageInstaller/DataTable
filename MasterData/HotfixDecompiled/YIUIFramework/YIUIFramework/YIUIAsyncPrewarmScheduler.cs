namespace YIUIFramework
{
	internal sealed class YIUIAsyncPrewarmScheduler
	{
		private sealed class Lane : IAsyncCreationGate
		{
			private readonly YIUIAsyncPrewarmScheduler _owner;

			public int Priority { get; }

			public Queue<Waiter> Waiters { get; } = new Queue<Waiter>();

			public Lane(YIUIAsyncPrewarmScheduler owner, int priority)
			{
				_owner = owner;
				Priority = priority;
			}

			public Task<IDisposable> EnterAsync(CancellationToken cancellationToken)
			{
				if (WrappersManagerImpl.IsPatched(2860))
				{
					return WrappersManagerImpl.GetPatch(2860).__Gen_Wrap_554(this, cancellationToken);
				}
				return _owner.Enter(this, cancellationToken);
			}
		}

		private sealed class Waiter
		{
			private readonly CancellationToken _cancellationToken;

			public TaskCompletionSource<IDisposable> Completion { get; } = new TaskCompletionSource<IDisposable>(TaskCreationOptions.RunContinuationsAsynchronously);

			public CancellationTokenRegistration Registration { get; set; }

			public Waiter(CancellationToken cancellationToken)
			{
				_cancellationToken = cancellationToken;
			}

			public void Cancel()
			{
				if (WrappersManagerImpl.IsPatched(2854))
				{
					WrappersManagerImpl.GetPatch(2854).__Gen_Wrap_11(this);
				}
				else
				{
					Completion.TrySetCanceled(_cancellationToken);
				}
			}
		}

		private sealed class Permit : IDisposable
		{
			private YIUIAsyncPrewarmScheduler _owner;

			public Permit(YIUIAsyncPrewarmScheduler owner)
			{
				_owner = owner;
			}

			public void Dispose()
			{
				if (WrappersManagerImpl.IsPatched(2861))
				{
					WrappersManagerImpl.GetPatch(2861).__Gen_Wrap_11(this);
					return;
				}
				YIUIAsyncPrewarmScheduler owner = _owner;
				if (owner != null)
				{
					_owner = null;
					owner.Release();
				}
			}
		}

		private readonly List<Lane> _lanes = new List<Lane>();

		private readonly int _maxConcurrency;

		private int _activeCount;

		public YIUIAsyncPrewarmScheduler(int maxConcurrency)
		{
			_maxConcurrency = maxConcurrency;
		}

		public IAsyncCreationGate GetGate(int priority)
		{
			if (WrappersManagerImpl.IsPatched(2847))
			{
				return WrappersManagerImpl.GetPatch(2847).__Gen_Wrap_551(this, priority);
			}
			int i;
			for (i = 0; i < _lanes.Count; i++)
			{
				Lane lane = _lanes[i];
				if (lane.Priority == priority)
				{
					return lane;
				}
				if (lane.Priority < priority)
				{
					break;
				}
			}
			Lane lane2 = new Lane(this, priority);
			_lanes.Insert(i, lane2);
			return lane2;
		}

		private Task<IDisposable> Enter(Lane lane, CancellationToken cancellationToken)
		{
			if (WrappersManagerImpl.IsPatched(2849))
			{
				return WrappersManagerImpl.GetPatch(2849).__Gen_Wrap_552(this, lane, cancellationToken);
			}
			if (cancellationToken.IsCancellationRequested)
			{
				return Task.FromCanceled<IDisposable>(cancellationToken);
			}
			if (_activeCount < _maxConcurrency)
			{
				_activeCount++;
				return Task.FromResult((IDisposable)new Permit(this));
			}
			Waiter waiter = new Waiter(cancellationToken);
			lane.Waiters.Enqueue(waiter);
			if (cancellationToken.CanBeCanceled)
			{
				waiter.Registration = cancellationToken.Register((object state) =>
				{
					((Waiter)state).Cancel();
				}, waiter);
			}
			return waiter.Completion.Task;
		}

		private void Release()
		{
			if (WrappersManagerImpl.IsPatched(2857))
			{
				WrappersManagerImpl.GetPatch(2857).__Gen_Wrap_11(this);
				return;
			}
			_activeCount--;
			Waiter waiter;
			while (_activeCount < _maxConcurrency && TryDequeue(out waiter))
			{
				waiter.Registration.Dispose();
				_activeCount++;
				if (!waiter.Completion.TrySetResult(new Permit(this)))
				{
					_activeCount--;
				}
			}
		}

		private bool TryDequeue(out Waiter waiter)
		{
			if (WrappersManagerImpl.IsPatched(2858))
			{
				return WrappersManagerImpl.GetPatch(2858).__Gen_Wrap_553(this, out waiter);
			}
			for (int i = 0; i < _lanes.Count; i++)
			{
				Queue<Waiter> waiters = _lanes[i].Waiters;
				if (waiters.Count != 0)
				{
					waiter = waiters.Dequeue();
					return true;
				}
			}
			waiter = null;
			return false;
		}
	}
}
