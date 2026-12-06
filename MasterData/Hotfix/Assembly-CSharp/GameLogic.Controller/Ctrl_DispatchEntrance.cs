using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_DispatchEntrance : UIController<DispatchEntranceModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_CanFinish>(CallBack_CanFinish);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_ApRecover>(CallBack_UpdateApRecover);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_CanFinish>(CallBack_CanFinish);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_ApRecover>(CallBack_UpdateApRecover);
	}

	public void RP_RequestData()
	{
		Model.ResetTeam();
		Model.PrepareTeam();
		FlushData_RefreshState();
		FlushData_RefreshInfo();
		FlushData_RefreshAp();
		FlushData_RefreshTeam();
		FlushData_RefreshCondState();
	}

	public void RP_RequestShardData()
	{
		Model.ResetTeam();
		Model.PrepareTeam();
		FlushData_RefreshState();
		FlushData_RefreshInfo();
		FlushData_RefreshAp();
		FlushData_RefreshTeam();
		FlushData_RefreshConsume();
	}

	public void RP_GotoAdjustTeam()
	{
		Model.PrepareTeam();
		FlushData_RefreshBuddyList();
		FlushData_RefreshTeamSelect();
	}

	public void RP_AdjustTeam(Buddy select)
	{
		if (Model.AdjustTeam(select))
		{
			FlushData_RefreshTeamSelect();
			FlushData_RefreshCondState();
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Dispatch_TeamFull"));
		}
	}

	public void RP_ConfirmTeam(Action success)
	{
		if (Model.CopyTeam != null && Model.CopyTeam.Count > 0)
		{
			Model.ConfirmTeam();
			FlushData_RefreshTeam();
			success?.Invoke();
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Dispatch_CantEmpty"));
		}
	}

	public void RP_AbandonTeam()
	{
		Model.PrepareTeam();
		FlushData_RefreshCondState();
	}

	public void RP_QuickAdjust()
	{
		if (Model.BuddyList.Count > 0)
		{
			Model.QuickAdjustTeam();
			FlushData_RefreshTeam();
			FlushData_RefreshCondState();
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Dispatch_NoBuddy"));
		}
	}

	public void RP_StartDispatch()
	{
		if (!Model.Current.Valid())
		{
			return;
		}
		string iD = Model.Current.ID;
		int num;
		int ap;
		bool flag;
		if (Model.Current.Dispatch != null)
		{
			num = Model.Current.Dispatch.characterNumMin;
			ap = Model.Current.Dispatch.ap;
			flag = true;
		}
		else
		{
			num = 1;
			ap = Model.Current.DispatchCharacter.ap;
			flag = false;
		}
		List<Buddy> team = Model.Team;
		if (team != null && team.Count >= num)
		{
			if (Singleton<DispatchManager>.Get().TeamCount < Singleton<DispatchManager>.Get().MaxTeamCount || !flag)
			{
				if (Singleton<DispatchManager>.Get().AP >= ap)
				{
					Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_StartDispatch>()?.Invoke();
					Singleton<DispatchManager>.Get().Proto_StartDispatch(iD, team, (ProtoData_Dispatch_fullData protoData) =>
					{
						Model.SetCurrent(new CompDispatch(protoData));
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_DispatchEntrance });
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_DispatchEntranceShard });
						CommonUI.ShowFloatText(Localization.Get("UI_Dispatch_Success"));
					});
				}
				else
				{
					CommonUI.ShowFloatText(Localization.Get("UI_Dispatch_ApNotEnough"));
				}
			}
			else
			{
				CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Dispatch_TeamNotEnough"), num));
			}
		}
		else
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Dispatch_BuddyNotEnough"), num));
		}
	}

	public void RP_InterruptDispatch()
	{
		if (!Model.Current.Valid())
		{
			return;
		}
		CommonUI.ShowCommonTips(Localization.Get("UI_Dispatch_InterruptDesc"), Localization.Get("UI_Dispatch_Interrupt"), () =>
		{
			string iD = Model.Current.ID;
			Singleton<DispatchManager>.Get().Proto_InterruptDispatch(iD, (ProtoData_Dispatch_fullData protoData) =>
			{
				Model.SetCurrent(new CompDispatch(protoData));
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_DispatchEntrance });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_DispatchEntranceShard });
			});
		}, null, clickSpace: false, Localization.Get("UI_Dispatch_InterruptConfirm"));
	}

	private void CallBack_CanFinish(string id)
	{
		if (Model.Current.Valid())
		{
			if (Model.Current.Dispatch != null && Model.Current.ID == id)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_DispatchEntrance });
			}
			else if (Model.Current.DispatchCharacter != null && Model.Current.ID == id)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_DispatchEntranceShard });
			}
		}
	}

	private void CallBack_UpdateApRecover(int ap)
	{
		FlushData_RefreshAp();
	}

	private void FlushData_RefreshInfo()
	{
		List<GameData_DispatchCondition> dispatchCond = Model.GetDispatchCond();
		Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshInfo>()?.Invoke(Model.Current, dispatchCond);
	}

	private void FlushData_RefreshAp()
	{
		int aP = Singleton<DispatchManager>.Get().AP;
		int maxAP = Singleton<DispatchManager>.Get().MaxAP;
		Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshAp>()?.Invoke(aP, maxAP);
	}

	private void FlushData_RefreshState()
	{
		int state = 0;
		if (Model.Current.Rest > 0 && Model.Current.Team != null && Model.Current.Team.Count > 0)
		{
			state = 1;
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshState>()?.Invoke(state);
	}

	private void FlushData_RefreshCondState()
	{
		if (!Model.Current.Valid() || Model.Current.Dispatch == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		List<GameData_DispatchCondition> dispatchCond = Model.GetDispatchCond();
		List<bool> list = new List<bool>();
		for (int i = 0; i < dispatchCond.Count; i++)
		{
			GameData_DispatchCondition gameData_DispatchCondition = dispatchCond.get_Item(i);
			if (gameData_DispatchCondition == null)
			{
				continue;
			}
			bool flag = Singleton<DispatchManager>.Get().CheckDispatchCond((DispatchCondType)gameData_DispatchCondition.type, gameData_DispatchCondition.key, gameData_DispatchCondition.value, Model.CopyTeam);
			if (flag && i < Model.Current.ExtRewards.Count)
			{
				(int, int, int) tuple = Model.Current.ExtRewards.get_Item(i);
				if (tuple.Item1 == 2)
				{
					num += tuple.Item3;
				}
				else if (tuple.Item1 == 3)
				{
					num2 += tuple.Item3;
				}
			}
			list.Add(flag);
		}
		int consume = Mathf.Max(0, Model.Current.Dispatch.ap - num2);
		int sec = Mathf.Max(0, (Model.Current.Dispatch.time - num) * 60);
		Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshCondState>()?.Invoke(list);
		Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshConsume>()?.Invoke(consume);
		Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshTime>()?.Invoke(sec);
	}

	private void FlushData_RefreshConsume()
	{
		if (Model.Current.Valid() && Model.Current.DispatchCharacter != null)
		{
			int consume = Mathf.Max(0, Model.Current.DispatchCharacter.ap);
			int sec = Mathf.Max(0, Model.Current.DispatchCharacter.time * 60);
			Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshConsume>()?.Invoke(consume);
			Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshTime>()?.Invoke(sec);
		}
	}

	private void FlushData_RefreshTeam()
	{
		int max;
		if (Model.Current.Dispatch != null)
		{
			max = Model.Current.Dispatch.characterNumMax;
		}
		else
		{
			max = 1;
			int count = 0;
			GameData_Item shard = null;
			if (Model.Team != null && Model.Team.Count > 0)
			{
				Buddy buddy = Model.Team.get_Item(0);
				if (buddy != null)
				{
					shard = DataMisc.GetCharacterItemShard(buddy.ID);
					if (buddy.Stars == 4)
					{
						count = Model.Current.DispatchCharacter.srNum;
					}
					else if (buddy.Stars == 5)
					{
						count = Model.Current.DispatchCharacter.ssrNum;
					}
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshRward>()?.Invoke(shard, count);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshTeam>()?.Invoke(Model.Team, max);
	}

	private void FlushData_RefreshBuddyList()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshTeamList>()?.Invoke(Model.BuddyList);
	}

	private void FlushData_RefreshTeamSelect()
	{
		int max = ((Model.Current.Dispatch == null) ? 1 : Model.Current.Dispatch.characterNumMax);
		Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchEntrance_RefreshTeamSelect>()?.Invoke(Model.CopyTeam, max);
	}
}
