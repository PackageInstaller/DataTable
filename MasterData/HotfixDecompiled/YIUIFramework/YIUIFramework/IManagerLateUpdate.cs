namespace YIUIFramework
{
	public interface IManagerLateUpdate : IManager, ISingleton, IDisposer
	{
		void ManagerLateUpdate();
	}
}
