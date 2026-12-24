namespace YIUIFramework
{
	public interface IYIUIPanel : IYIUIWindow
	{
		EPanelLayer Layer { get; }

		EPanelOption PanelOption { get; }

		EPanelStackOption StackOption { get; }

		EUICategory Category => EUICategory.Normal;

		int Priority { get; }
	}
}
