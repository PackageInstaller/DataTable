namespace ET
{
	public interface ISingleton : IDisposable
	{
		void Register();

		void Destroy();

		bool IsDisposed();
	}
}
