using Framework.Helper;
using GameData.Resources.Naninovel.CustomRes;
using Naninovel;

public class cuSetRawName : Command, Command.ILocalizable
{
	public StringParameter rawName;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogCustom>.Valid())
		{
			MonoSingleton<CUDialogCustom>.Get().SetRawName(rawName);
		}
		return UniTask.CompletedTask;
	}
}
