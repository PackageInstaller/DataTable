namespace YIUIFramework
{
	public interface IManagerAsyncInit : IManager, ISingleton, IDisposer
	{
		ETTask<bool> ManagerAsyncInit();
	}
}
