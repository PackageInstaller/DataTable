namespace YIUIFramework
{
	public interface IDisposer
	{
		bool Disposed { get; }

		bool Dispose();
	}
}
