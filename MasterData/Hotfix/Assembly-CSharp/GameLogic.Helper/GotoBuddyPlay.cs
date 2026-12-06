using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoBuddyPlay : FuncGoto
{
	private int _buddyId;

	public GotoBuddyPlay(string path)
	{
		int.TryParse(path, out _buddyId);
	}

	public bool CheckOpen()
	{
		return true;
	}

	public void GotoPage()
	{
		Singleton<DataModelManager>.Get().GetModel<BuddyPlayModel>().SetData(_buddyId);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BuddyPlay });
	}

	public void Dispose()
	{
		_buddyId = 0;
	}
}
