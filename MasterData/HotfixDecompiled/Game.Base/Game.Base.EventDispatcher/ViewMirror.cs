namespace Game.Base.EventDispatcher
{
	[LogTrackIgnore]
	public static class ViewMirror
	{
		public static Func<int, EventDispatcher> Resolve;

		public static void Fire<T>(int viewId, T evt)
		{
			Resolve?.Invoke(viewId)?.FireViewEvent(evt);
		}
	}
}
