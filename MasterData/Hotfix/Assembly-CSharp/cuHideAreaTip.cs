using Framework.Helper;
using Naninovel;

public class cuHideAreaTip : Command
{
	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogTip>.Valid())
		{
			MonoSingleton<CUDialogTip>.Get().Show();
			MonoSingleton<CUDialogTip>.Get().HideAreaTip();
		}
		return UniTask.CompletedTask;
	}
}
