namespace VGame.ModelView
{
	public class StoryPhoneComponent : Entity, IAwake, IDestroy
	{
		public BindableProperty<int> CurDirectoryId { get; set; } = new BindableProperty<int>(-1);

		public Node CurrentPhoneNode { get; set; }
	}
}
