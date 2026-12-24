namespace YIUIFramework
{
	public interface IAsyncCreationGate
	{
		Task<IDisposable> EnterAsync(CancellationToken cancellationToken);
	}
}
