namespace VGame.ModelView
{
	public abstract class LobbySlotFlow
	{
		public int TransitionLogicID { get; }

		public abstract bool IsAvatar { get; }

		public abstract bool HasClickStory { get; }

		protected LobbySlotFlow(int transitionLogicID)
		{
			TransitionLogicID = transitionLogicID;
		}
	}
}
