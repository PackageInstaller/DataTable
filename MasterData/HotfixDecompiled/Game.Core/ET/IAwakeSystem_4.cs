namespace ET
{
	public interface IAwakeSystem<A, B, C> : ISystemType
	{
		void Run(Entity o, A a, B b, C c);
	}
}
