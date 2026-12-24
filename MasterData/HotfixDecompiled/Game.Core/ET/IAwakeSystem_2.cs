namespace ET
{
	public interface IAwakeSystem<A> : ISystemType
	{
		void Run(Entity o, A a);
	}
}
