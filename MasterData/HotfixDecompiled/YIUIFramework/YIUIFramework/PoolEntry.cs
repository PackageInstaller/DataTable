namespace YIUIFramework
{
	internal sealed class PoolEntry<T> where T : class
	{
		private AsyncObjectPool<T> _owner;

		internal T Instance { get; private set; }

		internal long RentalId { get; private set; }

		internal PoolEntry(AsyncObjectPool<T> owner, T instance)
		{
			_owner = owner;
			Instance = instance;
		}

		internal void Rent(long rentalId)
		{
			RentalId = rentalId;
		}

		internal bool TryReturn(long rentalId)
		{
			if (RentalId != rentalId)
			{
				return false;
			}
			RentalId = 0L;
			return true;
		}

		internal void Remove()
		{
			RentalId = 0L;
			Instance = null;
			_owner = null;
		}

		internal void Release(long rentalId)
		{
			_owner?.Return(this, rentalId);
		}
	}
}
