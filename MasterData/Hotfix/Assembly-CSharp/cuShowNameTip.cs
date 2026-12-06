using Framework.Helper;
using Naninovel;

public class cuShowNameTip : Command
{
	public IntegerParameter nameId;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogTip>.Valid())
		{
			MonoSingleton<CUDialogTip>.Get().Show();
			MonoSingleton<CUDialogTip>.Get().ShowNameTip(nameId);
		}
		return UniTask.CompletedTask;
	}
}
