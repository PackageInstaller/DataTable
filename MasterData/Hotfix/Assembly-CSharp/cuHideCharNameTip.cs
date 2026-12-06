using Framework.Helper;
using Naninovel;

public class cuHideCharNameTip : Command
{
	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogTip>.Valid())
		{
			MonoSingleton<CUDialogTip>.Get().Show();
			MonoSingleton<CUDialogTip>.Get().HideCharNameTip();
		}
		return UniTask.CompletedTask;
	}
}
