namespace Unity.Jobs.LowLevel.Unsafe
{
	[AttributeUsage(AttributeTargets.Interface)]
	public sealed class JobProducerTypeAttribute : Attribute
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private readonly Type <ProducerType>k__BackingField;

		public JobProducerTypeAttribute(Type producerType)
		{
			<ProducerType>k__BackingField = producerType;
		}
	}
}
