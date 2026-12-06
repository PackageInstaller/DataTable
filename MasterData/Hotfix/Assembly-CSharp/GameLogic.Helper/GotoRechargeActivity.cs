using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Helper;

public class GotoRechargeActivity : FuncGoto
{
	private int _activityId;

	public bool CheckOpen()
	{
		return HelperGotoUI.CheckSystemIsOpen(EnumSystemOpen.ActivityEntrance);
	}

	public GotoRechargeActivity(string path)
	{
		string[] array = path.Split(';');
		if (array.Length != 0)
		{
			int.TryParse(array[0], out _activityId);
		}
	}

	public void GotoPage()
	{
		ActivityRechargeModel model = Singleton<DataModelManager>.Get().GetModel<ActivityRechargeModel>();
		model.ActivityId = _activityId;
		CommonActivityData activatedData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedData(model.ActivityId);
		if (activatedData != null)
		{
			if (activatedData.IsOpen)
			{
				if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIPop_ActivityRecharge, ignoreInvisible: true))
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
					{
						UIOpenOption.Complete,
						null,
						new string[1] { Name_UI.UIPop_ActivityRecharge }
					});
				}
			}
			else if (activatedData.IsExpired)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_End"));
			}
			else
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Activity_OpenAt"), Misc.Timestamp2FormattedString(activatedData.StartTimestamp, "yyyy/MM/dd HH:mm")));
			}
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Activity_NoExist"));
		}
	}

	public void Dispose()
	{
		_activityId = 0;
	}
}
