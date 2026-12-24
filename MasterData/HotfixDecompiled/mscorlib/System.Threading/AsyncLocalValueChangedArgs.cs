namespace System.Threading
{
	public readonly struct AsyncLocalValueChangedArgs<T>
	{
		[CompilerGenerated]
		private readonly T <PreviousValue>k__BackingField;

		[CompilerGenerated]
		private readonly bool <ThreadContextChanged>k__BackingField;

		public T CurrentValue { get; }

		internal AsyncLocalValueChangedArgs(T previousValue, T currentValue, bool contextChanged)
		{
			this = default;
			<PreviousValue>k__BackingField = previousValue;
			CurrentValue = currentValue;
			<ThreadContextChanged>k__BackingField = contextChanged;
		}
	}
}
