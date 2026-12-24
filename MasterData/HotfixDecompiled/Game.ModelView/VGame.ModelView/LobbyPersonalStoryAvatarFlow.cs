namespace VGame.ModelView
{
	public sealed class LobbyPersonalStoryAvatarFlow : LobbySlotFlow
	{
		public int StoryID { get; }

		public override bool IsAvatar => (byte)(1) != 0;

		public override bool HasClickStory => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public LobbyPersonalStoryAvatarFlow(int storyID, int transitionLogicID)
			: base(transitionLogicID)
		{
			StoryID = storyID;
		}
	}
}
