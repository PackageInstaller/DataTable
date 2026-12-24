namespace Microsoft.Extensions.Logging
{
	public interface IExternalScopeProvider
	{
		IDisposable Push(object? state);
	}
}
