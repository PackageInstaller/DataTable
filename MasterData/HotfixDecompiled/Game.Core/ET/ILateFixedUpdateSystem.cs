namespace ET
{
	public interface ILateFixedUpdateSystem : ISystemType
	{
		void LateRun(Entity o);
	}
}
