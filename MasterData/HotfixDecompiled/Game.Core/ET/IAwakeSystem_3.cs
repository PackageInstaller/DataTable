namespace ET
{
	public interface IAwakeSystem<A, B> : ISystemType
	{
		void Run(Entity o, A a, B b);
	}
}
