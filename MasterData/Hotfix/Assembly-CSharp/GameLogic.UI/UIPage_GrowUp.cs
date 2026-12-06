using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPage_GrowUp : UIPageBase
{
	[Header("升级")]
	public Transform trans_LevelUp;

	public Transform trans_levelUpMax;

	public Transform trans_levelUpLock;

	public UILabel label_levelUp;

	[Header("觉醒")]
	public Transform trans_awaken;

	public Transform trans_awakenMax;

	public Transform trans_awakenLock;

	[Header("技能")]
	public Transform trans_skill;

	public Transform trans_skillMax;

	public Transform trans_skillLock;

	[Header("天赋")]
	public Transform trans_talent;

	public Transform trans_talentMax;

	public Transform trans_talentLock;

	private Buddy _currBuddy;

	private Ctrl_Character _ctrl_character;

	private Ctrl_Growup _ctrl_growup;

	public override string PageLabel => Localization.Get("CS_AutoExportText121");

	public override byte UniqueID => 1;

	public void RefreshUI(int buddyId, AnimDir dir)
	{
		Buddy item = _ctrl_growup.GetCurrentBuddy().Item2;
		_currBuddy = item;
		if (_currBuddy != null)
		{
			RefreshLevelUpState();
			RefreshTalentState();
			RefreshLevelUpRed();
			RefreshAwakenRed();
			RefreshSkillRed();
			RefreshTalentRed();
		}
	}

	public void RefreshLevelUpState()
	{
		if (_currBuddy == null)
		{
			return;
		}
		int buddyLvEdge = DataMisc.GetBuddyLvEdge(_currBuddy.ID, _currBuddy.LevelBreak);
		int buddyLvMax = DataMisc.GetBuddyLvMax(_currBuddy.ID);
		int level = _currBuddy.Level;
		if (buddyLvMax == level)
		{
			GLMisc.SetText(label_levelUp, GLMisc.StringText("UI_FunctionNameText31"));
			GLMisc.SetActive(trans_levelUpMax, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(trans_levelUpMax, in_enable: false);
			if (buddyLvEdge == _currBuddy.Level)
			{
				GLMisc.SetText(label_levelUp, GLMisc.StringText("UI_FunctionNameText32"));
			}
			else
			{
				GLMisc.SetText(label_levelUp, GLMisc.StringText("UI_FunctionNameText31"));
			}
		}
		GLMisc.SetActive(trans_levelUpLock, _currBuddy.IsVirtual || !Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUp_CharacterLevel));
	}

	public void RefreshAwakenState()
	{
	}

	public void RefreshSkillState()
	{
	}

	public void RefreshTalentState()
	{
		if (_currBuddy != null && (_currBuddy.IsVirtual || (_currBuddy.LevelBreak >= 1 && Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUp_CharacterTalent))))
		{
			GLMisc.SetActive(trans_talentLock, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_talentLock, in_enable: true);
		}
	}

	public void CallBack_ClickLevelUp()
	{
		if (_currBuddy != null && !_currBuddy.IsVirtual)
		{
			int buddyLvMax = DataMisc.GetBuddyLvMax(_currBuddy.ID);
			int level = _currBuddy.Level;
			if (buddyLvMax == level)
			{
				CommonUI.ShowFloatText(Localization.Get("CS_AutoExportText120"));
				return;
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_ShowCharacterMiddle>()?.Invoke(isMiddle: true);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CharacterUpgrade });
		}
	}

	public void CallBack_ClickAwaken()
	{
		if (_currBuddy != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_ShowCharacterMiddle>()?.Invoke(isMiddle: true);
			if (_currBuddy.IsVirtual)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CatalogAwaken });
				Singleton<SignalManager>.Get().Find<Signal_Flush_CatalogAwake_RefreshData>()?.Invoke(_currBuddy);
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CharacterAwaken });
			}
		}
	}

	public void CallBack_ClickSkill()
	{
		if (_currBuddy != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_ShowCharacterMiddle>()?.Invoke(isMiddle: true);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SkillUpgrade });
		}
	}

	public void CallBack_ClickTalent()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUp_CharacterTalent))
		{
			CommonUI.ShowFloatText(Singleton<SystemOpenManager>.Get().GetCloseNotifyText(EnumSystemOpen.GrowUp_CharacterTalent));
		}
		else if (_currBuddy.LevelBreak < 1 && !_currBuddy.IsVirtual)
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Archive_Break_Unlock"), "1"));
		}
		else if (_currBuddy != null)
		{
			_ctrl_character.RP_GotoTalent();
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_TalentLocked"));
		}
	}

	public void CallBack_ClickBreakReward()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUIWithOption>(new object[2]
		{
			Name_UI.UIPop_CharBreakTask,
			new string[1] { _currBuddy.ID.ToString() }
		});
	}

	public void RefreshLevelUpRed()
	{
		if (_currBuddy != null)
		{
			int iD = _currBuddy.ID;
			bool active = Singleton<RedManager>.Get().CheckCharacterCanLevelUp(iD) || Singleton<RedManager>.Get().CheckCharacterCanLevelBreak(iD);
			GLMisc.SetRedPoint(trans_LevelUp, active, 94, 122);
		}
	}

	public void RefreshAwakenRed()
	{
		if (_currBuddy != null)
		{
			int iD = _currBuddy.ID;
			bool active = Singleton<RedManager>.Get().CheckCharacterCanAwaken(iD);
			GLMisc.SetRedPoint(trans_awaken, active, 94, 122);
		}
	}

	public void RefreshSkillRed()
	{
		if (_currBuddy != null)
		{
			int iD = _currBuddy.ID;
			bool active = Singleton<RedManager>.Get().CheckCharacterCanSkillUp(iD);
			GLMisc.SetRedPoint(trans_skill, active, 94, 122);
		}
	}

	public void RefreshTalentRed()
	{
		if (_currBuddy != null)
		{
			int iD = _currBuddy.ID;
			bool active = Singleton<RedManager>.Get().CheckCharacterHaveFreeTalent(iD);
			GLMisc.SetRedPoint(trans_talent, active, 94, 122);
		}
	}

	public override void Init()
	{
		base.Init();
		_ctrl_character = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Character>();
		_ctrl_growup = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Growup>();
	}

	public override void CutIn()
	{
		base.CutIn();
	}

	public override void PageAnimCutInStart()
	{
		base.PageAnimCutInStart();
	}

	public override void PageAnimCutOutStart()
	{
		base.PageAnimCutOutStart();
	}
}
