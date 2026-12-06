using Framework.Helper;
using GameData.Resources.Naninovel.CustomRes;
using Naninovel;

public class cuSetDialogueType : Command
{
	public IntegerParameter dialogueType;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogCustom>.Valid())
		{
			MonoSingleton<CUDialogCustom>.Get().SetDialogueType(dialogueType);
		}
		return UniTask.CompletedTask;
	}
}
