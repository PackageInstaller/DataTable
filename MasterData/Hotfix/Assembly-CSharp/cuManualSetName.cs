using Framework.Helper;
using Naninovel;

public class cuManualSetName : Command, Command.ILocalizable
{
	public StringParameter characterNameFrom;

	public StringParameter characterNameTo;

	public static string CharacterNameFrom;

	public static string CharacterNameTo;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		CharacterNameFrom = "";
		CharacterNameTo = "";
		if (!characterNameFrom.Value.IsNullOrEmpty() && !characterNameTo.Value.IsNullOrEmpty())
		{
			CharacterNameFrom = characterNameFrom.Value;
			CharacterNameTo = characterNameTo.Value;
		}
		return UniTask.CompletedTask;
	}
}
