using Framework.Helper;
using Naninovel;

public class cuShowAreaTip : Command, Command.ILocalizable
{
	public StringParameter area;

	public StringParameter en_area;

	public StringParameter name;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogTip>.Valid())
		{
			MonoSingleton<CUDialogTip>.Get().Show();
			MonoSingleton<CUDialogTip>.Get().ShowAreaTip(area, name, en_area);
		}
		return UniTask.CompletedTask;
	}
}
