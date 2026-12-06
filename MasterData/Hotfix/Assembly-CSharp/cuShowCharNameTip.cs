using Framework.Helper;
using Naninovel;

public class cuShowCharNameTip : Command, Command.ILocalizable
{
	public StringParameter name;

	public StringParameter en_name;

	public StringParameter description;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogTip>.Valid())
		{
			MonoSingleton<CUDialogTip>.Get().Show();
			MonoSingleton<CUDialogTip>.Get().ShowCharNameTip(name, en_name, description);
		}
		return UniTask.CompletedTask;
	}
}
