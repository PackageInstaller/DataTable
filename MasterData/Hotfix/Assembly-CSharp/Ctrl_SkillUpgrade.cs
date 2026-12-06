using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

public class Ctrl_SkillUpgrade : UIController<EmptyModel>
{
	private int _buddyId;

	private Character _character;

	private int _skillId = -1;

	public int BuddyId => _buddyId;

	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_ClickRoot(int skillId, bool isOut = false)
	{
		FlushData_RefreshSkillTip(skillId, isOut);
	}

	public void RP_InitCharacterInfo()
	{
		FlushData_RefreshBaseInfo();
		InitArrow();
	}

	public void RefreshBuddyShow()
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel.CurrentBuddy != null)
		{
			FlushData_RefreshBaseInfo();
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character__nowBuddy>()?.Invoke(growupModel.CurrentBuddy);
			Singleton<SignalManager>.Get().Find<Signal_UI__SwitchBuddy>()?.Invoke(growupModel.CurrentBuddy.Data);
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshList>()?.Invoke();
		}
	}

	public void RP_Proto_skillLevelUp(Action finishAction)
	{
		string url = Proto_Skill_levelUp.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Skill_levelUp proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto._DATA != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto._DATA);
				}
				int lvBefore = 0;
				int lvAfter = 0;
				Skill skillById = _character.SkillSystem.GetSkillById(_skillId);
				if (skillById != null)
				{
					int rawLevel = skillById.RawLevel;
					lvBefore = rawLevel;
					skillById.SetRawLevel(++rawLevel);
					lvAfter = skillById.RawLevel;
				}
				FlushData_RefreshSkillTip(_skillId);
				FlushData_RefreshBaseInfo();
				finishAction?.Invoke();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SkillResult });
				Singleton<SignalManager>.Get().Find<Signal_UI_SkillResult_RefreshPanel>()?.Invoke(skillById);
				Singleton<RedManager>.Get().UpdataAllCharacterSkillLvUpRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_Character_SkillLvUpRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_RefreshPower>()?.Invoke();
				if (_character != null && _character.Data != null && skillById != null && skillById.Data != null)
				{
					SSReport.SkillUpgrade(_character.Data.ID, _character.Name, skillById.Data.ID, lvBefore, lvAfter, proto.DATA);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, _buddyId, _skillId);
	}

	private void FlushData_RefreshSkillTip(int skillId, bool isOut = false)
	{
		Buddy currentBuddy = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>().CurrentBuddy;
		if (currentBuddy == null)
		{
			return;
		}
		if (currentBuddy.IsVirtual)
		{
			_skillId = skillId;
			GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(skillId);
			if (data != null)
			{
				CommonUI.ShowSkillDetailTips(_character.SkillSystem.GetSkillById(data.ID));
			}
			return;
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SkillDetail });
		_skillId = skillId;
		GameData_Skill data2 = Singleton<DataHub>.Get().GetData<GameData_Skill>(skillId);
		if (data2 != null)
		{
			Skill skillById = _character.SkillSystem.GetSkillById(data2.ID);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Skill_SetBuddyLevel>()?.Invoke((!(_character == null)) ? _character.Level : 0);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SkillUpgrade_UpdateSkillTip>()?.Invoke(data2, skillById, isOut);
		}
	}

	private void FlushData_RefreshBaseInfo()
	{
		Buddy currentBuddy = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>().CurrentBuddy;
		if (currentBuddy != null)
		{
			_character = currentBuddy.BindChar;
			_buddyId = currentBuddy.ID;
			Dictionary<int, Skill> skillDict = _character.SkillSystem.SkillDict;
			List<GameData_Skill> buddySkillIDs = _character.SkillSystem.GetBuddySkillIDs();
			List<Skill> list = new List<Skill>();
			for (int i = 0; i < buddySkillIDs.Count; i++)
			{
				skillDict.TryGetValue(buddySkillIDs.get_Item(i).ID, out var value);
				list.Add(value);
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_SkillUpgrade_UpdateBaseInfo>()?.Invoke(currentBuddy, list);
		}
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
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshSkillArrow>()?.Invoke(-1);
		}
		else if (num == buddyList.Count - 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshSkillArrow>()?.Invoke(1);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshSkillArrow>()?.Invoke(0);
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
			FlushData_RefreshBaseInfo();
		}
	}

	public void InitArrow()
	{
		GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
		if (growupModel.CurrentBuddy == null)
		{
			return;
		}
		List<GameData_CharacterPlayer> buddyList = growupModel.GetBuddyList(isHave: true);
		int num = 0;
		for (int i = 0; i < buddyList.Count; i++)
		{
			if (buddyList.get_Item(i).ID == growupModel.CurrentBuddy.ID)
			{
				num = i;
				break;
			}
		}
		if (num == 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshSkillArrow>()?.Invoke(-1);
		}
		else if (num == buddyList.Count - 1)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshSkillArrow>()?.Invoke(1);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Character_refreshSkillArrow>()?.Invoke(0);
		}
	}
}
