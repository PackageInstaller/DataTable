namespace VGame.ModelView
{
	[ComponentOf(typeof(ET.Scene))]
	public class UISafeAreaAdpterComponent : Entity, IAwake, IDestroy
	{
		public Action CanvasSizeChangedAction;
	}
}
