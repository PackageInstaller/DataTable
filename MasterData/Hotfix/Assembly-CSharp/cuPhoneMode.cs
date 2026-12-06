using Framework.Helper;
using GameData.Resources.Naninovel.CustomRes;
using Naninovel;

public class cuPhoneMode : Command
{
	public IntegerParameter phoneIndex;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogCustom>.Valid())
		{
			MonoSingleton<CUDialogCustom>.Get().EnterPhoneMode(phoneIndex);
		}
		return UniTask.CompletedTask;
	}
}
