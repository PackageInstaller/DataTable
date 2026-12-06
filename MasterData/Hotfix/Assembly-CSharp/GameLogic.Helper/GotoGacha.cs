using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoGacha : FuncGoto
{
	private int _gachaId;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Gacha);
	}

	public GotoGacha(string path)
	{
		string[] array = path.Split(";");
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _gachaId);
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
		if (uI != null)
		{
			if (uI.CurrentPage == 4)
			{
				return;
			}
			uI.CB_GotoGachaPage();
		}
		if (_gachaId != 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Gacha_JumpPage>()?.Invoke(_gachaId);
		}
	}

	public void Dispose()
	{
	}
}
