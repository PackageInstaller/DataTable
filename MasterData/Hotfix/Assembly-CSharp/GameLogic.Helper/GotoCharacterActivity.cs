using System;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoCharacterActivity : FuncGoto
{
	private int _activityId;

	private int _page;

	public bool CheckOpen()
	{
		if (HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.ActivityEntrance))
		{
			return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.CharacterActivity);
		}
		return false;
	}

	public GotoCharacterActivity(string path)
	{
		string[] array = path.Split(';');
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _activityId);
		}
		if (array.Length > 1)
		{
			int.TryParse(array[1], out _page);
		}
	}

	public void GotoPage()
	{
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterModel>().ActivityId = _activityId;
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterShopModel>().SetActivityId(_activityId);
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterTaskModel>().ActivityId = _activityId;
		Singleton<DataModelManager>.Get().GetModel<ActivityBossModel>().InitData(_activityId);
		Action action = null;
		if (_page == 2)
		{
			action = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacter>().RP_Story();
			};
		}
		else if (_page == 3)
		{
			action = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacter>().RP_Task();
			};
		}
		else if (_page == 4)
		{
			action = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacter>().RP_Shop();
			};
		}
		else if (_page == 5)
		{
			action = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacter>().RP_Collection();
			};
		}
		else if (_page == 6)
		{
			action = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacter>().RP_Record();
			};
		}
		else if (_page == 7)
		{
			action = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacter>().RP_Boss();
			};
		}
		if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_ActivityCharacter, ignoreInvisible: true))
		{
			action?.Invoke();
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.NoAnim,
			action,
			new string[1] { Name_UI.UI_ActivityCharacter }
		});
	}

	public void Dispose()
	{
		_activityId = 0;
		_page = 0;
	}
}
