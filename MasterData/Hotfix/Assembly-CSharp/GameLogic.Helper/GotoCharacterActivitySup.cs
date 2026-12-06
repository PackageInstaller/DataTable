using System;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoCharacterActivitySup : FuncGoto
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

	public GotoCharacterActivitySup(string path)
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
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterSupModel>().ActivityId = _activityId;
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterShopSupModel>().SetActivityId(_activityId);
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterTaskSupModel>().ActivityId = _activityId;
		Singleton<DataModelManager>.Get().GetModel<ActivityBossSupModel>().InitData(_activityId);
		Singleton<DataModelManager>.Get().GetModel<ActivityExploreSupModel>().InitData(_activityId);
		Singleton<DataModelManager>.Get().GetModel<ActivityGachaModel>().InitData(_activityId);
		Action action = null;
		if (_page == 2)
		{
			action = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>().RP_StoryNormal();
			};
		}
		else if (_page == 3)
		{
			action = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>().RP_Task();
			};
		}
		else if (_page == 4)
		{
			action = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>().RP_Shop();
			};
		}
		else if (_page != 5)
		{
			if (_page == 6)
			{
				action = () =>
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>().RP_Record();
				};
			}
			else if (_page == 7)
			{
				action = () =>
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>().RP_BossFight();
				};
			}
			else if (_page == 8)
			{
				action = () =>
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>().RP_Explore();
				};
			}
			else
			{
				action = ((_page != 9) ? ((Action)(() =>
				{
					MonoSingleton<UIMgr>.Get().CloseUIUntil(Name_UI.UI_ActivityCharacterSup);
				})) : ((Action)(() =>
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>().RP_StoryHard();
				})));
			}
		}
		if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_ActivityCharacterSup, ignoreInvisible: true))
		{
			action?.Invoke();
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
		{
			UIOpenOption.NoAnim,
			action,
			new string[1] { Name_UI.UI_ActivityCharacterSup }
		});
	}

	public void Dispose()
	{
		_activityId = 0;
		_page = 0;
	}
}
