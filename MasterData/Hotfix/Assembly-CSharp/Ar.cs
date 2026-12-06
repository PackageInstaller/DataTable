using Framework.Helper;
using GameData.Resources.Naninovel.CustomRes;
using Naninovel;

public class Ar : Command
{
	public IntegerParameter x;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		MonoSingleton<CUDialogCustom>.Valid();
		return UniTask.CompletedTask;
	}
}
