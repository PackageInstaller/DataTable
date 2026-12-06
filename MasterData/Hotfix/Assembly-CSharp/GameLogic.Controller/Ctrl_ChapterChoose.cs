using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_ChapterChoose : UIController<ChapterModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chapter_EnterChapter>(CallBack_EnterChapter);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Dungeon_RewardRed>(CallBack_RefreshDungeonRed);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chapter_EnterChapter>(CallBack_EnterChapter);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Dungeon_RewardRed>(CallBack_RefreshDungeonRed);
	}

	public void RP_RequestData()
	{
		FlushData_RefreshChapterList();
		FlushData_CurrentChapterInfo();
		FlushData_CurrentChapterDiff();
		FlushData_FocusCurrentChapter();
		FlushData_RefreshHoldUpTips();
	}

	public void RP_ChooseDiff(int diff)
	{
		Model.Diff = 0;
		Model.RefreshChapterList();
		Model.SetDefaultCurrent();
		FlushData_RefreshChapterList();
		FlushData_CurrentChapterInfo();
		FlushData_CurrentChapterDiff();
		FlushData_FocusCurrentChapter();
	}

	private void CallBack_EnterChapter(CompChapter chapter)
	{
		if (!chapter.Valid())
		{
			return;
		}
		Model.RefreshCurrent(chapter.Chapter);
		if (GLMisc.CheckChapterLock(Model.Current.Chapter, out var listLocked))
		{
			if (Model.Current.Chapter.playerLevel > Singleton<PlayerManager>.Get().Master.Level)
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_ChapterPlayerLimit"), Model.Current.Chapter.playerLevel));
			}
			else if (listLocked.Count > 0)
			{
				GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(listLocked.get_Item(0));
				if (data != null)
				{
					CommonUI.ShowFloatText(GLMisc.StringText("Common_DungeonLock_Tip3", data.name));
				}
			}
		}
		else
		{
			Singleton<DataModelManager>.Get().GetModel<DungeonEntranceModel>().RefreshChapterData(Model.Current);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonEntrance });
		}
	}

	private void CallBack_RefreshDungeonRed()
	{
		FlushData_CurrentChapterInfo();
	}

	private void FlushData_RefreshChapterList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_UpdateChapterList>()?.Invoke(Model.Chapters);
	}

	private void FlushData_CurrentChapterInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_UpdateChapterInfo>()?.Invoke(Model.Current.Chapter, Model.CurrentIndex, Model.Chapters.Count);
	}

	private void FlushData_CurrentChapterDiff()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_UpdateChapterDiff>()?.Invoke(Model.Current.Chapter.diff);
	}

	private void FlushData_FocusCurrentChapter()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_FocusCurrent>()?.Invoke(Model.Current.Chapter);
	}

	private void FlushData_RefreshHoldUpTips()
	{
		if (Singleton<HoldUpManager>.Get().HoldUpTaskList != null && Singleton<HoldUpManager>.Get().HoldUpTaskList.Count > 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_HoldUpShow>()?.Invoke(isShowTips: true);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_HoldUpShow>()?.Invoke(isShowTips: false);
		}
	}
}
