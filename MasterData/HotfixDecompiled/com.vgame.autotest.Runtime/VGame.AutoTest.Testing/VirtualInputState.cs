namespace VGame.AutoTest.Testing
{
	public static class VirtualInputState
	{
		public static bool Active;

		public static Vector2 Position;

		public static bool LeftPressed;

		public static Vector2 ScrollDelta;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void DomainReloadReset()
		{
			Active = false;
			Position = Vector2.zero;
			LeftPressed = false;
			ScrollDelta = Vector2.zero;
		}
	}
}
