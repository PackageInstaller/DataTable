using Framework.Helper;
using GameData.Resources.Naninovel.CustomRes;
using Naninovel;

public class cuStartGame : Command
{
	public IntegerParameter gameIndex;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogCustom>.Valid())
		{
			MonoSingleton<CUDialogCustom>.Get().EnterGamingMode(gameIndex);
		}
		return UniTask.CompletedTask;
	}
}
