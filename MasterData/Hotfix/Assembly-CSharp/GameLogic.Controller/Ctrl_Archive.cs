using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_Archive : UIController<ArchiveModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Archive_VoiceWordsStart>(CallBack_VoiceWordsStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Archive_VoiceWordsEnd>(CallBack_VoiceWordsEnd);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Archive_VoiceWordsStart>(CallBack_VoiceWordsStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Archive_VoiceWordsEnd>(CallBack_VoiceWordsEnd);
	}

	public void RP_RequestData()
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel != null)
		{
			Model.CurrentBuddy = growupModel.CurrentBuddy;
			Model.Voice = null;
			Model.RefreshVoice(0);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Archive_RefreshCommonInfo>()?.Invoke(Model.CurrentBuddy);
		}
	}

	public void RP_RefreshBase()
	{
		Model.Voice = null;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Archive_RefreshBaseInfo>()?.Invoke(Model.CurrentBuddy);
	}

	public void RP_RefreshFile()
	{
		Model.Voice = null;
		List<TaskData> taskListOfTaskType = Singleton<TaskManager>.Get().GetTaskListOfTaskType(EnumTaskType.CharacterBreak);
		List<CompArchiveReward> list = new List<CompArchiveReward>();
		if (taskListOfTaskType != null)
		{
			for (int i = 0; i < taskListOfTaskType.Count; i++)
			{
				list.Add(new CompArchiveReward(taskListOfTaskType.get_Item(i)));
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Archive_RefreshFile>()?.Invoke(Model.CurrentBuddy, list);
	}

	public void RP_RefreshVoice()
	{
		Model.Voice = null;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Archive_RefreshVoiceList>()?.Invoke();
	}

	public void RP_RefreshEvaluate()
	{
		Model.Voice = null;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Archive_RefreshEvaluation>()?.Invoke(Model.CurrentBuddy);
	}

	public void RP_RefreshRedPoint(Action<int> show)
	{
		if (Model.CurrentBuddy != null)
		{
			int iD = Model.CurrentBuddy.ID;
			show?.Invoke(iD);
		}
	}

	public void RP_RefreshVoice(int type)
	{
		Model.Voice = null;
		Model.RefreshVoice(type);
	}

	private void CallBack_VoiceWordsStart(GameData_CharacterVoice voice)
	{
		if (voice != null && Model.Voice != voice)
		{
			Model.Voice = voice;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Archive_StartVoiceWords>()?.Invoke(voice);
		}
	}

	private void CallBack_VoiceWordsEnd(GameData_CharacterVoice voice)
	{
		if (voice != null && Model.Voice == voice)
		{
			Model.Voice = null;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Archive_EndVoiceWords>()?.Invoke(voice);
		}
	}
}
