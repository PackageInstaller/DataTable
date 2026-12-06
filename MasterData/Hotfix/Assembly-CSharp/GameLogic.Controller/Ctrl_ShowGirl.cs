using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_ShowGirl : UIController<ShowGirlModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_ClickShowGirl>(CallBack_ClickShowGirl);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_ClickShowGirl>(CallBack_ClickShowGirl);
	}

	public void RP_RequestData()
	{
		if (MonoSingleton<SceneImageMgr>.Valid() && MonoSingleton<SceneImageMgr>.Get().CurrentSchema != null)
		{
			Model.CacheSchemaId = MonoSingleton<SceneImageMgr>.Get().CurrentSchema.ID;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_ShowContent>()?.Invoke(enabled: false, home: false);
		MonoSingleton<UIMgr>.Get().HideNowShownUI("", ignoreCamera: true);
		Model.UpdateShowGirlsList();
		Model.RefreshShowGirlSeat();
		Model.Seat = 0;
		Model.ResetCache();
		FlushData_RefreshScene();
		FlushData_RefreshList();
		FlushData_RefreshCurrent();
		FlushData_RefreshSeatSelect();
		FlushData_RefreshListSelect();
		FlushData_RefreshOprationState();
	}

	public void RP_SelectSeat(int seat)
	{
		if (Model.Seat != seat)
		{
			Model.Seat = seat;
			FlushData_RefreshScene();
			Singleton<SignalManager>.Get().Find<Signal_World__ResetShowGirl>()?.Invoke(Model.Cache, Model.ShowGirl);
			Model.ResetCache();
			FlushData_RefreshCurrent();
			FlushData_RefreshSeatSelect();
			FlushData_RefreshListSelect();
			FlushData_RefreshOprationState();
		}
	}

	public void RP_SetShowGirl()
	{
		if (Model.Current == Model.Select)
		{
			Buddy[] array = new Buddy[Model.Cache.Length];
			Array.Copy(Model.Cache, array, Model.Cache.Length);
			Model.SelectShowGirl(null);
			Singleton<SignalManager>.Get().Find<Signal_World__ResetShowGirl>()?.Invoke(array, Model.Cache);
		}
		Model.ConfirmCache();
		FlushData_RefreshCurrent();
		FlushData_RefreshSeatSelect();
		FlushData_RefreshListSelect();
		FlushData_RefreshOprationState();
		FlushData_ReplaceSuccess();
	}

	public void RP_Quit()
	{
		if (Model.CheckIsChange())
		{
			CommonUI.ShowCommonTips(Localization.Get("UI_ShowGirl_Save"), string.Empty, () =>
			{
				for (int i = 0; i < Model.ShowGirl.Length; i++)
				{
					int buddyId = ((Model.ShowGirl[i] != null) ? Model.ShowGirl[i].ID : 0);
					if (i < UI_ShowGirl.SHOWGIRL_SEAT_MAP.Length)
					{
						Singleton<PlayerManager>.Get().Master.ShowGirlSystem.SetStaticShowGirl(UI_ShowGirl.SHOWGIRL_SEAT_MAP[i], buddyId);
					}
				}
				Singleton<PlayerManager>.Get().Master.ShowGirlSystem.UploadShowCaseData(null);
				RefreshSetting();
				MonoSingleton<SceneImageMgr>.Get().SwitchSchema(Model.CacheSchemaId, init: true);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_ShowGirl });
				Singleton<SignalManager>.Get().Find<Signal_Flush_Main_ShowContent>()?.Invoke(enabled: true, home: false);
				Singleton<SignalManager>.Get().Find<Signal_Flush_ShowGirl_Edited>()?.Invoke();
				MonoSingleton<UIMgr>.Get().RecoverNowShownUI(ignoreCamera: true);
				CommonUI.ShowFloatText(GLMisc.StringText("UI_ShowGirl_Success"));
				UpdateReport();
			}, () =>
			{
				RefreshSetting();
				MonoSingleton<SceneImageMgr>.Get().SwitchSchema(Model.CacheSchemaId, init: true);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_ShowGirl });
				Singleton<SignalManager>.Get().Find<Signal_Flush_Main_ShowContent>()?.Invoke(enabled: true, home: false);
				MonoSingleton<UIMgr>.Get().RecoverNowShownUI(ignoreCamera: true);
				CommonUI.ShowFloatText(GLMisc.StringText("UI_ShowGirl_Fail"));
			});
		}
		else
		{
			RefreshSetting();
			MonoSingleton<SceneImageMgr>.Get().SwitchSchema(Model.CacheSchemaId, init: true);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_ShowGirl });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_ShowContent>()?.Invoke(enabled: true, home: false);
			MonoSingleton<UIMgr>.Get().RecoverNowShownUI(ignoreCamera: true);
		}
	}

	public void RP_Home(Action action)
	{
		if (Model.CheckIsChange())
		{
			CommonUI.ShowCommonTips(Localization.Get("UI_ShowGirl_Save"), string.Empty, () =>
			{
				for (int i = 0; i < Model.ShowGirl.Length; i++)
				{
					int buddyId = ((Model.ShowGirl[i] != null) ? Model.ShowGirl[i].ID : 0);
					if (i < UI_ShowGirl.SHOWGIRL_SEAT_MAP.Length)
					{
						Singleton<PlayerManager>.Get().Master.ShowGirlSystem.SetStaticShowGirl(UI_ShowGirl.SHOWGIRL_SEAT_MAP[i], buddyId);
					}
				}
				Singleton<PlayerManager>.Get().Master.ShowGirlSystem.UploadShowCaseData(null);
				RefreshSetting();
				action?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Main_ShowContent>()?.Invoke(enabled: true, home: true);
				MonoSingleton<UIMgr>.Get().RecoverNowShownUI(ignoreCamera: true);
				CommonUI.ShowFloatText(GLMisc.StringText("UI_ShowGirl_Success"));
				UpdateReport();
			}, () =>
			{
				RefreshSetting();
				action?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Main_ShowContent>()?.Invoke(enabled: true, home: true);
				MonoSingleton<UIMgr>.Get().RecoverNowShownUI(ignoreCamera: true);
				CommonUI.ShowFloatText(GLMisc.StringText("UI_ShowGirl_Fail"));
			});
		}
		else
		{
			RefreshSetting();
			action?.Invoke();
			Singleton<SignalManager>.Get().Find<Signal_Flush_Main_ShowContent>()?.Invoke(enabled: true, home: true);
			MonoSingleton<UIMgr>.Get().RecoverNowShownUI(ignoreCamera: true);
		}
	}

	private void CallBack_ClickShowGirl(Buddy buddy)
	{
		if (Model.Select != buddy)
		{
			Buddy[] array = new Buddy[Model.Cache.Length];
			Array.Copy(Model.Cache, array, Model.Cache.Length);
			Model.SelectShowGirl(buddy);
			Singleton<SignalManager>.Get().Find<Signal_World__ResetShowGirl>()?.Invoke(array, Model.Cache);
			FlushData_RefreshListSelect();
			FlushData_RefreshOprationState();
		}
	}

	private void FlushData_RefreshScene()
	{
		switch (Model.Seat)
		{
		case 0:
		case 1:
			MonoSingleton<SceneImageMgr>.Get().SwitchSchema(0, init: true);
			break;
		case 2:
			MonoSingleton<SceneImageMgr>.Get().SwitchSchema(1, init: true);
			break;
		case 3:
			MonoSingleton<SceneImageMgr>.Get().SwitchSchema(2, init: true);
			break;
		case 4:
			MonoSingleton<SceneImageMgr>.Get().SwitchSchema(3, init: true);
			break;
		}
	}

	private void FlushData_RefreshCurrent()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ShowGirl_RefreshCurrent>()?.Invoke(Model.Cache);
	}

	private void FlushData_RefreshSeatSelect()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ShowGirl_RefreshSeatSelect>()?.Invoke(Model.Seat);
	}

	private void FlushData_RefreshList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ShowGirl_RefreshList>()?.Invoke(Model.ListShowGirl);
	}

	private void FlushData_RefreshListSelect()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ShowGirl_RefreshListSelect>()?.Invoke(Model.Select);
	}

	private void FlushData_RefreshOprationState()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ShowGirl_RefreshOprationState>()?.Invoke(Model.Select, Model.Current);
	}

	private void FlushData_ReplaceSuccess()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ShowGirl_ReplaceSuccess>()?.Invoke(Model.Seat);
	}

	private void RefreshSetting()
	{
		Buddy[] array = new Buddy[Model.ShowGirl.Length];
		for (int i = 0; i < Model.ShowGirl.Length; i++)
		{
			ShowGirl showGirl = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetShowGirl(i);
			if (showGirl != null)
			{
				array[i] = showGirl.Core.OwnerBuddy;
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_World__ResetShowGirl>()?.Invoke(Model.Cache, array);
	}

	private void UpdateReport()
	{
		for (int i = 0; i < Model.ShowGirl.Length; i++)
		{
			ShowGirl showGirl = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetShowGirl(i);
			if (showGirl != null)
			{
				SSReport.ShowGrilSet(showGirl);
			}
		}
	}
}
