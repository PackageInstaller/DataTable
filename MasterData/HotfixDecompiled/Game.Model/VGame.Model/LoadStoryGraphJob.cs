namespace VGame.Model
{
	public sealed class LoadStoryGraphJob : DeserializeJobBase
	{
		public string path;

		public StoryInfo Result;

		protected override void OnDeserialize()
		{
			try
			{
				switch (0)
				{
				}
				string text = path;
				TraceRt.ViewEnter((0x208C9725 ^ 748192663));
				StoryInfo result = GraphFactory.CreateGraph<StoryInfo>((string)(text));
				TraceRt.ViewExit();
				Result = result;
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((Exception)(ex));
				Result = null;
			}
		}
	}
}
