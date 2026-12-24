namespace VGame.ModelView
{
	[ComponentOf(typeof(ET.Scene))]
	public class FakeViewComponent : Entity, IAwake, IDestroy
	{
		public bool bFakeView;
	}
}
