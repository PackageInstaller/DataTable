using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoFriend : FuncGoto
{
	private int _page;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Friend);
	}

	public GotoFriend(string path)
	{
		int.TryParse(path, out _page);
	}

	public void GotoPage()
	{
		FriendModel model = Singleton<DataModelManager>.Get().GetModel<FriendModel>();
		_page--;
		model.Option = _page;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.NoAnim,
			null,
			new string[1] { Name_UI.UI_Friend }
		});
	}

	public void Dispose()
	{
	}
}
