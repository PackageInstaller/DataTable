namespace CSnap.UIFramework;

public abstract class AWindowController : AWindowController<WindowProperties>
{
}
public abstract class AWindowController<TProps> : AUIScreenController<TProps>, IWindowController, IUIScreenController where TProps : IWindowProperties
{
	public bool HideOnForegroundLost => Properties.HideOnForegroundLost;

	public bool IsPopup => Properties.IsPopup;

	public WindowPriority WindowPriority => Properties.WindowQueuePriority;

	public bool IsUnique => Properties.IsUnique;

	public bool AlwaysPlayAnim => Properties.AlwaysPlayAnim;

	public bool SkipCloseEnStack => Properties.SkipCloseEnStack;

	public IParameterData Data => Properties.Data;

	public virtual void UI_Close()
	{
		CloseRequest(this);
	}

	protected sealed override void SetProperties(TProps props)
	{
		if (props != null)
		{
			if (!props.SuppressPrefabProperties)
			{
				bool hideOnForegroundLost = Properties.HideOnForegroundLost;
				props.HideOnForegroundLost = hideOnForegroundLost;
				WindowPriority windowQueuePriority = Properties.WindowQueuePriority;
				props.WindowQueuePriority = windowQueuePriority;
				bool isPopup = Properties.IsPopup;
				props.IsPopup = isPopup;
				IParameterData data = Properties.Data;
				props.Data = data;
			}
			Properties = props;
		}
	}
}
