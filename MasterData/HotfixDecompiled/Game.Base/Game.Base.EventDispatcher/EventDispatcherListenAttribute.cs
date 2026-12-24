namespace Game.Base.EventDispatcher
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class EventDispatcherListenAttribute : BaseAttribute
	{
		public Type evtType;

		public EventDispatcherListenAttribute(Type type)
		{
			evtType = type;
		}
	}
}
