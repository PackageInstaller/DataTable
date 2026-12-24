namespace Animancer.Editor
{
	[Conditional("UNITY_EDITOR")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = true)]
	public sealed class InternalSerializableTypeAttribute : MovedFromAttribute
	{
		public InternalSerializableTypeAttribute()
			: base(autoUpdateAPI: true, null, "Kybernetik.Animancer.Lite")
		{
		}
	}
}
