namespace Game.Base.EventDispatcher
{
	public class EventListenerInfo
	{
		public Delegate listener;

		public int priority;

		public bool invalid;

		public EventListenerInfo(Delegate listener, int priority)
		{
			this.listener = listener;
			this.priority = priority;
			invalid = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
