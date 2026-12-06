using Framework.Helper;
using GameData.Resources.Naninovel.CustomRes;
using GameLogic.Data;
using GameLogic.Helper;
using Naninovel;
using Naninovel.UI;

public class cuBookMode : Command
{
	public IntegerParameter bookId;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogCustom>.Valid())
		{
			MonoSingleton<CUDialogCustom>.Get().EnterBookMode(bookId);
		}
		GameData_Book bookById = DataMisc.GetBookById(bookId.Value);
		if (bookById != null)
		{
			Engine.GetService<IUIManager>()?.GetUI<IBacklogUI>()?.AddMessage(string.Format(Localization.Get("Code_Nani__Book"), bookById.Name));
		}
		return UniTask.WaitUntil(() => !cuPrint.PlayingBookMode());
	}
}
