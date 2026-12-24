namespace UnityEngine
{
	[RequiredByNativeCode]
	[AttributeUsage(AttributeTargets.Field)]
	public sealed class SerializeReference : Attribute
	{
		[ExcludeFromDocs]
		public SerializeReference()
		{
		}
	}
}
