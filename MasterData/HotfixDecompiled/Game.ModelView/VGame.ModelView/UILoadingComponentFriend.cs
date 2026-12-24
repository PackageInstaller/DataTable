namespace VGame.ModelView
{
	[FriendOf(typeof(UILoadingComponent))]
	public static class UILoadingComponentFriend
	{
		public static bool IsLoadingShowing(this UILoadingComponent self)
		{
			return ((self == null) ? 1 : 0) switch
			{
				1 => (byte)(0) != 0, 
				_ => (uint)self.LoadingState > (uint)(0), 
			};
		}
	}
}
