namespace ET
{
	public interface IAwakeSystem<A, B, C, D> : ISystemType
	{
		void Run(Entity o, A a, B b, C c, D d);
	}
}
