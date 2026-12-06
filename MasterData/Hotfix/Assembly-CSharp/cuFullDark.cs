using Naninovel;
using Naninovel.UI;

public class cuFullDark : Command
{
	public BooleanParameter show;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		IUIManager service = Engine.GetService<IUIManager>();
		if (service != null)
		{
			if (show.HasValue && show.Value)
			{
				service.GetUI<CUFullScreenMaskUI>()?.Show();
			}
			else
			{
				service.GetUI<CUFullScreenMaskUI>()?.Hide();
			}
		}
		return UniTask.CompletedTask;
	}
}
