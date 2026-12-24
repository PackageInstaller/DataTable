namespace VGame.ModelView
{
	public class DisplayComponent : Entity, IAwake
	{
		public int ActiveStoryID { get; set; }

		public int PreloadStoryID { get; set; }

		public Dictionary<int, DisplayContext> Contexts { get; set; } = new Dictionary<int, DisplayContext>();
	}
}
