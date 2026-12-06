using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_Character : UIController<CharacterModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__RefreshBuddy>(CallBack_RefreshBuddyData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__BuddyUpgrade>(CallBack_RefreshBuddyLevel);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__RefreshBuddy>(CallBack_RefreshBuddyData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__BuddyUpgrade>(CallBack_RefreshBuddyLevel);
	}

	public void RP_RequestBuddyData()
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		AnimDir dir = AnimDir.R2L;
		GameData_CharacterPlayer buddyData = growupModel.GetBuddyData(growupModel.Current);
		if (buddyData != null)
		{
			FlushData_RefreshBuddyDetail(buddyData.ID, dir);
		}
	}

	public void RP_GotoTalent()
	{
		TalentModel model = Singleton<DataModelManager>.Get().GetModel<TalentModel>();
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		model.CurrentBuddy = growupModel.CurrentBuddy;
		if (model.CurrentBuddy != null)
		{
			if (model.CurrentBuddy.IsVirtual)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogTalent });
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Talent });
			}
		}
	}

	private void CallBack_RefreshBuddyData(GameData_CharacterPlayer buddyData, AnimDir dir)
	{
		if (buddyData != null)
		{
			FlushData_RefreshBuddyDetail(buddyData.ID, dir);
		}
	}

	private void CallBack_RefreshBuddyLevel(Buddy buddy)
	{
		FlushData_RefreshBuddyDetail(buddy.ID, AnimDir.None);
	}

	private void FlushData_RefreshBuddyDetail(int buddyId, AnimDir dir)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_PageCharacter_RefreshDetail>()?.Invoke(buddyId, dir);
		Singleton<SignalManager>.Get().Find<Signal_Flush_PageGrowUp_RefreshUI>()?.Invoke(buddyId, dir);
	}

	public void RP_SwitchBuddy(int dir)
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		int current = growupModel.Current;
		List<GameData_CharacterPlayer> buddyList = growupModel.GetBuddyList(isHave: true);
		int num = 0;
		for (int i = 0; i < buddyList.Count; i++)
		{
			if (buddyList.get_Item(i).ID == current)
			{
				num = i;
				break;
			}
		}
		num += dir;
		if (num == 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(-1);
		}
		else if (num == buddyList.Count - 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(1);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(0);
		}
		if (num < 0)
		{
			num = buddyList.Count - 1;
		}
		else if (num >= buddyList.Count)
		{
			num = 0;
		}
		growupModel.SwitchBuddy(buddyList.get_Item(num).ID);
		if (growupModel.CurrentBuddy != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_UI__SwitchBuddy>()?.Invoke(growupModel.CurrentBuddy.Data);
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshList>()?.Invoke();
		}
	}

	public void InitArrow(int currentModel)
	{
		List<GameData_CharacterPlayer> buddyList = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>().GetBuddyList(isHave: true);
		int num = 0;
		for (int i = 0; i < buddyList.Count; i++)
		{
			if (buddyList.get_Item(i).ID == currentModel)
			{
				num = i;
				break;
			}
		}
		if (num == 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(-1);
		}
		else if (num == buddyList.Count - 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(1);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshAwakenArrow>()?.Invoke(0);
		}
	}
}
