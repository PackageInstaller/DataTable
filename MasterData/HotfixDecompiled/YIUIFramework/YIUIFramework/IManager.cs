namespace YIUIFramework
{
	public interface IManager : ISingleton, IDisposer
	{
		bool InitedSucceed { get; }

		bool Enabled { get; }
	}
}
