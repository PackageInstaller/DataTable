namespace ET
{
	public interface IDestroySystem : ISystemType
	{
		void BeforeRun(Entity o);

		void Run(Entity o);
	}
}
