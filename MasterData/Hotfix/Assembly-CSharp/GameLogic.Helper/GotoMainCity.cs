using System;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoMainCity : FuncGoto
{
	private int _page;

	public bool CheckOpen()
	{
		bool result = false;
		switch (_page)
		{
		case 0:
			result = HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Member);
			break;
		case 1:
			result = HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Play);
			break;
		case 2:
			result = HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Club);
			break;
		case 3:
			result = HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Investigate);
			break;
		case 4:
			result = HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Gacha);
			break;
		}
		return result;
	}

	public GotoMainCity(string path)
	{
		int.TryParse(path, out _page);
		_page--;
		if (_page < 0)
		{
			_page = 0;
		}
	}

	public void GotoPage()
	{
		if (!MonoSingleton<UIMgr>.Valid())
		{
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseOtherPop>(new object[1] { "" });
		UI_Main uI = MonoSingleton<UIMgr>.Get().GetUI<UI_Main>(Name_UI.UI_Main);
		if (uI != null && _page != uI.CurrentPage)
		{
			switch (_page)
			{
			case 0:
				uI.CB_GotoGrowupPage();
				break;
			case 1:
				uI.CB_GotoStreetPage();
				break;
			case 2:
				uI.CB_GotoClubPage();
				break;
			case 3:
				uI.CB_GotoPlayPage();
				break;
			case 4:
				uI.CB_GotoGachaPage();
				break;
			}
		}
	}

	public void Dispose()
	{
		_page = 0;
	}
}
