using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_ExploreDialog : UIController<ExploreDialogModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
		FlushData_SetAuto();
	}

	public void RP_Next()
	{
		Singleton<ExploreDialogManager>.Get().Next();
	}

	public void RP_Select(int index)
	{
		Singleton<ExploreDialogManager>.Get().Select(index);
	}

	public void RP_Auto()
	{
		bool auto = Singleton<ExploreDialogManager>.Get().GetAuto();
		Singleton<ExploreDialogManager>.Get().SetAuto(!auto);
		FlushData_SetAuto();
	}

	public void RP_CheckRecord()
	{
		List<GameData_ExploreDialog> record = Singleton<ExploreDialogManager>.Get().GetRecord();
		if (record != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_ExploreDialog_CheckRecord>()?.Invoke(record);
		}
	}

	public void RP_Skip()
	{
		Singleton<ExploreDialogManager>.Get().Skip();
	}

	private void FlushData_SetAuto()
	{
		bool auto = Singleton<ExploreDialogManager>.Get().GetAuto();
		Singleton<SignalManager>.Get().Find<Signal_Flush_ExploreDialog_RefreshAuto>()?.Invoke(auto);
	}
}
