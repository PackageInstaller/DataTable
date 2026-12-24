namespace VGame.Battle.Model
{
	public class LogicComponent : Entity, IAwake, IFixedUpdate, ILateFixedUpdate, IUpdate, ILateUpdate
	{
		public EventDispatcherComponent dispatcherComp;
	}
}
