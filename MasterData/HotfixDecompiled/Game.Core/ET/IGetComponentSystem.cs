namespace ET
{
	public interface IGetComponentSystem : ISystemType
	{
		void Run(Entity o, Entity component);
	}
}
