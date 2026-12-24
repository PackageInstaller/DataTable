namespace ET
{
	public interface IAddComponentSystem : ISystemType
	{
		void Run(Entity o, Entity component);
	}
}
