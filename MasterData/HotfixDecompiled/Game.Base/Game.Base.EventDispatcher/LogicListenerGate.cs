namespace Game.Base.EventDispatcher
{
	public static class LogicListenerGate
	{
		private static Func<bool> isOwnedElsewhere;

		private static Func<Entity, Action, bool> postToLogic;

		public static bool IsOwnedElsewhere => ((isOwnedElsewhere == null) ? 1 : 0) switch
		{
			1 => (byte)(0) != 0, 
			_ => isOwnedElsewhere(), 
		};

		public static void Install(Func<bool> isOwnedElsewhere, Func<Entity, Action, bool> postToLogic)
		{
			LogicListenerGate.isOwnedElsewhere = isOwnedElsewhere;
			LogicListenerGate.postToLogic = postToLogic;
		}

		public static bool TryPost(Entity owner, Action action)
		{
			switch ((postToLogic == null) ? 0 : 1)
			{
			default:
				action();
				return (byte)(1) != 0;
			case 1:
				return postToLogic(owner, action);
			}
		}
	}
}
