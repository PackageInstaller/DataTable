using Framework.Helper;
using GameData.Resources.Naninovel.CustomRes;
using Naninovel;

public class cuSetPlayerEmotion : Command
{
	public BooleanParameter openEmo;

	public StringParameter emoName;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogCustom>.Valid())
		{
			MonoSingleton<CUDialogCustom>.Get().SetPlayerEmotion(openEmo, emoName);
		}
		return UniTask.CompletedTask;
	}
}
