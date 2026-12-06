using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Talent : UIController<TalentModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Talent_CheckDetail>(CallBack_CheckTalent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TalentPop_ClosePop>(CallBack_ClosePop);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Talent_CheckDetail>(CallBack_CheckTalent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TalentPop_ClosePop>(CallBack_ClosePop);
	}

	public void RP_RequestData()
	{
		Model.InitAllTalentGraph();
		int buddyId = 0;
		if (Model.CurrentBuddy != null)
		{
			buddyId = ((Model.CurrentBuddy.Data.opposed <= 0) ? Model.CurrentBuddy.ID : Model.CurrentBuddy.Data.opposed);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_InitTalentGraph>()?.Invoke(Model.Graph, buddyId);
		FlushData_RefreshTalentGraph();
		FlushData_RefreshActiveCount(0);
		FlushData_RefreshActiveCount(1);
		FlushData_RefreshActiveCount(2);
		FlushData_RefreshAttr();
		FlushData_RefreshTalentPoint();
	}

	public void RP_ShowOverlay()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("Prefab_Title1", Name_UI.UI_Talent);
	}

	public void RP_ResetTalent()
	{
		if (Model.CurrentBuddy != null)
		{
			Model.CurrentBuddy.Talent.ResetTalent(Model.CurrentBuddy.ID, () =>
			{
				Model.UndoAllTalent();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					"UI_ResetTalentSuccess",
					string.Empty
				});
				FlushData_RefreshActiveCount(0);
				FlushData_RefreshActiveCount(1);
				FlushData_RefreshActiveCount(2);
				FlushData_RefreshAttr();
				Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_DeactiveAllTalents>()?.Invoke();
				RP_RequestPopCheck();
			}, null);
		}
	}

	public void RP_RequestPopCheck()
	{
		FlushData_RefreshCheckPop();
		FlushData_RefreshTalentPoint();
	}

	public void RP_LearnTalent()
	{
		if (Model.CurrentBuddy == null || Model.Select == null || Model.Select.Active)
		{
			return;
		}
		if (!CheckResourceEnough(Model.Select.Cost, out var message))
		{
			CommonUI.ShowFloatText(message);
			return;
		}
		TalentNode upgradeData = Model.Select;
		int stage = Model.Stage;
		Model.LearnTalent();
		Model.CurrentBuddy.Talent.UpdateTalent(new List<int> { Model.Select.Data.ID }, () =>
		{
			FlushData_UpdateTalent();
			FlushData_RefreshCheckPop();
			FlushData_RefreshTalentPoint();
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_TalentActive });
			Singleton<SignalManager>.Get().Find<Signal_Flush_TalentUpgrade_RefreshData>()?.Invoke(upgradeData, stage, stage + 1);
		}, () =>
		{
		});
	}

	public void RP_UndoTalent(Action success, Action fail)
	{
		if (Model.CurrentBuddy != null && Model.Select != null && Model.Select.Active)
		{
			Model.UndoTalent();
			Model.CurrentBuddy.Talent.UpdateTalent(Model.LearnCache, () =>
			{
				FlushData_UpdateTalent();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					"UI_UndoTalentSuccess",
					string.Empty
				});
				success?.Invoke();
			}, () =>
			{
				fail?.Invoke();
			});
		}
	}

	public void RP_CheckCoin()
	{
		CommonUI.ShowItemTips(GlobalConfig.ITEM_CSV_ID_GOLD);
	}

	public void RP_ConfirmTalent(Action success, Action fail)
	{
	}

	private void CallBack_CheckTalent(UIComponent_talent talent)
	{
		if (talent != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_RefreshSelect>()?.Invoke(Model.Select, talent.Current);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_RefreshSelect>()?.Invoke(Model.Select, null);
		}
		Model.Talent = talent;
		if (Model.CurrentBuddy.IsVirtual)
		{
			return;
		}
		if (Model.Select == null)
		{
			if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIPop_CheckTalent))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIPop_CheckTalent });
			}
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CheckTalent });
		}
	}

	private void CallBack_ClosePop()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_RefreshSelect>()?.Invoke(Model.Select, null);
		Model.Talent = null;
	}

	private void FlushData_UpdateTalent()
	{
		FlushData_RefreshActiveCount(0);
		FlushData_RefreshActiveCount(1);
		FlushData_RefreshActiveCount(2);
		FlushData_RefreshAttr();
		FlushData_RefreshTalentPoint();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_UpdateTalent>()?.Invoke();
	}

	private void FlushData_RefreshTalentGraph()
	{
		Dictionary<int, List<TalentNode>> talentNodeData = Model.GetTalentNodeData(0);
		Dictionary<int, List<TalentNode>> talentNodeData2 = Model.GetTalentNodeData(1);
		Dictionary<int, List<TalentNode>> talentNodeData3 = Model.GetTalentNodeData(2);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_RefreshTalentTreeData>()?.Invoke(talentNodeData, talentNodeData2, talentNodeData3);
	}

	private void FlushData_RefreshActiveCount(int group)
	{
		int activeTalentInGroup = Model.GetActiveTalentInGroup(group);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_RefreshTalentUseCount>()?.Invoke(group, activeTalentInGroup);
	}

	private void FlushData_RefreshAttr()
	{
		Buddy currentBuddy = Model.CurrentBuddy;
		if (currentBuddy != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_RefreshTalentAttr>()?.Invoke(currentBuddy.Talent.GetTalentAttrs(), currentBuddy.Talent.GetTalentSkills());
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Talent_RefreshTalentAttr>()?.Invoke(null, null);
		}
	}

	private void FlushData_RefreshTalentPoint()
	{
	}

	private void FlushData_RefreshCheckPop()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_TalentPop_RefreshTalent>()?.Invoke(Model.Stage, Model.Select);
		Singleton<SignalManager>.Get().Find<Signal_Flush_TalentPop_RefreshState>()?.Invoke(Model.Select);
	}

	private bool CheckResourceEnough(List<VecInt2> cost, out string message)
	{
		bool result = true;
		message = string.Empty;
		if (cost != null)
		{
			PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
			for (int i = 0; i < cost.Count; i++)
			{
				if (packageSubSystem.GetItemNumber(cost.get_Item(i).x) < cost.get_Item(i).y)
				{
					result = false;
					if (cost.get_Item(i).x == GlobalConfig.ITEM_CSV_ID_GOLD)
					{
						message = Localization.Get("UI_Talent_GoldNotEnough");
					}
					else
					{
						message = Localization.Get("UI_Talent_ResourceNotEnough");
					}
					break;
				}
			}
		}
		return result;
	}
}
