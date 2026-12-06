using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoSuit : FuncGoto
{
	private long _suitId;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.GrowUP_Suit);
	}

	public GotoSuit(string path)
	{
		long.TryParse(path, out _suitId);
	}

	public void GotoPage()
	{
		long suitId = _suitId;
		Singleton<DataModelManager>.Get().GetModel<SuitUpgradeModel>().UpdateCurrentSuit(suitId);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.Complete,
			null,
			new string[1] { Name_UI.UI_SuitUpgrade }
		});
	}

	public void Dispose()
	{
		_suitId = 0L;
	}
}
