using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class CommandTrialCardExpired : CommandBase
{
	private static List<RewardData> _curShowItemList;

	private static List<RewardData> _waitShowItemList;

	public override CommandType GetCommandType()
	{
		return CommandType.CommandTrialCardExpired;
	}

	public void AddExpiredItem(RewardData expiredItem)
	{
		if (_curShowItemList == null)
		{
			_curShowItemList = new List<RewardData>();
		}
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ConfirmPopupCommonPanelController"))
		{
			if (_waitShowItemList == null)
			{
				_waitShowItemList = new List<RewardData>();
			}
			_waitShowItemList.Add(expiredItem);
		}
		else
		{
			_curShowItemList.Add(expiredItem);
		}
	}

	public override void OnStart()
	{
		if (_curShowItemList.Count > 0)
		{
			if (ModelFacade4Lobby.GetModel<ModelRoom>().GetBattleTeam().teamState < E_Battle_Team_State.MatchedBattleWaitingStart && !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ConfirmPopupCommonPanelController"))
			{
				MessageBoxData messageBoxData = new MessageBoxData(2, 711, 557);
				messageBoxData.rewardList = (from data in _curShowItemList
					group data by data.id into data
					select data.First()).ToList();
				MonoSingleton<UIViewManager>.Instance.ShowMessageBox(messageBoxData);
				if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("ConfirmPopupCommonPanelController", out var ctl))
				{
					IUIScreenController iUIScreenController = ctl;
					iUIScreenController.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.OutTransitionBegin, new Action<IUIScreenController>(CloseTrialCardExpiredWindow));
				}
			}
		}
		else
		{
			DoFinish();
		}
	}

	private void CloseTrialCardExpiredWindow(IUIScreenController screen)
	{
		DoFinish();
		screen.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(screen.OutTransitionBegin, new Action<IUIScreenController>(CloseTrialCardExpiredWindow));
		_curShowItemList?.Clear();
		if (_waitShowItemList != null && _waitShowItemList.Count > 0)
		{
			_curShowItemList = _waitShowItemList.ToList();
			_waitShowItemList?.Clear();
		}
	}
}
