namespace System.Runtime.ConstrainedExecution
{
	[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Interface, Inherited = false)]
	public sealed class ReliabilityContractAttribute : Attribute
	{
		[CompilerGenerated]
		private readonly Consistency <ConsistencyGuarantee>k__BackingField;

		[CompilerGenerated]
		private readonly Cer <Cer>k__BackingField;

		public ReliabilityContractAttribute(Consistency consistencyGuarantee, Cer cer)
		{
			<ConsistencyGuarantee>k__BackingField = consistencyGuarantee;
			<Cer>k__BackingField = cer;
		}
	}
}
