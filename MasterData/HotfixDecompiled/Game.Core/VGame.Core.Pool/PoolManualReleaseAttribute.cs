namespace VGame.Core.Pool
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
	public sealed class PoolManualReleaseAttribute : Attribute
	{
		public string Reason { get; }

		public PoolManualReleaseAttribute(string reason)
		{
			Reason = reason ?? string.Empty;
		}
	}
}
