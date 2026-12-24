namespace VGameEventSystem
{
	public static class AutoTestEventHook
	{
		public static Action<Type, object, string> OnEventPublished;

		public static void Notify<T>(T evt, string channel)
		{
			OnEventPublished?.Invoke(typeof(T), evt, channel);
		}
	}
}
