using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoRogue : FuncGoto
{
	private int _rank;

	private int _diff;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.Rogue);
	}

	public GotoRogue(string path)
	{
		string[] array = path.Split(";");
		for (int i = 0; i < array.Length; i++)
		{
			string s = array[i];
			if (i == 0)
			{
				int.TryParse(s, out _rank);
			}
			if (i == 1)
			{
				int.TryParse(s, out _diff);
			}
		}
	}

	public void GotoPage()
	{
		if (_rank > 0)
		{
			int rank = _rank;
			int diff = _diff;
			Singleton<RogueManager>.Get().InitRogue((bool isSuccess) =>
			{
				if (isSuccess && !MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>().RP_EnterRogueArea(rank, diff))
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Rogue });
				}
			});
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Rogue });
		}
	}

	public void Dispose()
	{
		_rank = 0;
	}
}
