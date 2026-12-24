namespace JetBrains.Annotations
{
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property)]
	public sealed class CollectionAccessAttribute : Attribute
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly CollectionAccessType <CollectionAccessType>k__BackingField;

		public CollectionAccessAttribute(CollectionAccessType collectionAccessType)
		{
			<CollectionAccessType>k__BackingField = collectionAccessType;
		}
	}
}
