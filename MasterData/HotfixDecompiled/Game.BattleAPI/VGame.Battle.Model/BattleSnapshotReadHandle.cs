namespace VGame.Battle.Model
{
	public readonly struct BattleSnapshotReadHandle<T> : IDisposable where T : struct
	{
		private readonly BattleSnapshotBuffer<T> owner;

		private readonly int slotIndex;

		private readonly long token;

		public long Version { get; }

		public T Value { get; }

		internal BattleSnapshotReadHandle(BattleSnapshotBuffer<T> owner, int slotIndex, long token, long version, T value)
		{
			this.owner = owner;
			this.slotIndex = slotIndex;
			this.token = token;
			Version = version;
			Value = value;
		}

		public void Dispose()
		{
			owner?.Release(slotIndex, token);
		}
	}
}
