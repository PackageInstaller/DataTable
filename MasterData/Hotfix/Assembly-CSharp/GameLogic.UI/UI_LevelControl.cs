using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_LevelControl : UIBase
{
	public static readonly int SWITCH_COUNT = 2;

	private static readonly int _SKILL_NUMBERS = 2;

	private static readonly int _TEAMMATE_COUNT_MAX = 2;

	private static readonly int _EXPLORE_MAX = 1;

	public SkillButton[] uiArrScript_skillBtn = new SkillButton[_SKILL_NUMBERS];

	public SwitchButton[] uiArrScript_switchBtn = new SwitchButton[_TEAMMATE_COUNT_MAX];

	public InteractButton[] arrBtn_interact = new InteractButton[_EXPLORE_MAX];

	public ButtonBase[] arrScript_buttons = new ButtonBase[6];

	private Dictionary<int, float> _dictCdStartTime = new Dictionary<int, float>();

	private bool _dramaEnabled = true;

	private bool _systemEnabled = true;

	private ControlMode _controlMode;

	private Ctrl_Combat _ctrl_combat;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SkillCDStart>(CallBack_SkillCdStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SkillCDUpdate>(CallBack_SkillCdUpdate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SkillCDEnd>(CallBack_SkillCdEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__TeamActivate>(CallBack_TeamBuddyActive);
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__Respawn>(CallBack_Respawn);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_SetTeammate>(CallBack_RefreshSwitch);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_UpdateSwitchState>(CallBack_UpdateSwitchCd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Switch_RpChange>(CallBack_SwitchRpChanged);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_RpChange>(CallBack_CombatRpChanged);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Combater_UpdateSlp>(Callback_SlpChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HpChange>(CallBack_CombatHpChanged);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_DramaEnableAllControlUI>(CallBack_EnableUIByDrama);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SystemEnableAllControlUI>(CallBack_EnableUIBySystem);
		Singleton<SignalManager>.Get().Subscribe<Signal_Tutorial__controlChange>(CallBack_TutorialControlChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_FLush_SwitchHandMode>(Callback_SwitchHandMode);
		Singleton<SignalManager>.Get().Subscribe<Signal_FLush_SwitchControlMode>(Callback_SetControlMode);
		_ctrl_combat = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Combat>();
		int handMode = Singleton<GameSettingManager>.Get().HandMode;
		_dramaEnabled = true;
		_systemEnabled = true;
		_controlMode = ControlMode.Combat;
		SetButtonPos((HandMode)handMode);
		for (int i = 0; i < arrScript_buttons.Length; i++)
		{
			if (!(arrScript_buttons[i] == null))
			{
				arrScript_buttons[i].Init();
			}
		}
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		if (_dramaEnabled && _systemEnabled)
		{
			UIWidget uIWidget = uiObj_UIContent.SafeAddComponent<UIWidget>();
			if (uIWidget != null)
			{
				uIWidget.alpha = 0f;
				TweenAlpha.Begin(uiObj_UIContent, 0.5f, 1f);
			}
		}
		else
		{
			TweenAlpha.Begin(uiObj_UIContent, 0.5f, 0f);
		}
	}

	public override void ShowUIContent()
	{
		base.ShowUIContent();
		Callback_SetControlMode(_controlMode);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SkillCDStart>(CallBack_SkillCdStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SkillCDUpdate>(CallBack_SkillCdUpdate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SkillCDEnd>(CallBack_SkillCdEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__TeamActivate>(CallBack_TeamBuddyActive);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__Respawn>(CallBack_Respawn);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_SetTeammate>(CallBack_RefreshSwitch);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_UpdateSwitchState>(CallBack_UpdateSwitchCd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Switch_RpChange>(CallBack_SwitchRpChanged);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_RpChange>(CallBack_CombatRpChanged);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Combater_UpdateSlp>(Callback_SlpChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HpChange>(CallBack_CombatHpChanged);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_DramaEnableAllControlUI>(CallBack_EnableUIByDrama);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SystemEnableAllControlUI>(CallBack_EnableUIBySystem);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Tutorial__controlChange>(CallBack_TutorialControlChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_FLush_SwitchHandMode>(Callback_SwitchHandMode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_FLush_SwitchControlMode>(Callback_SetControlMode);
		GLMisc.ClearUIEffect(transform);
	}

	public static int GetSkillTrueId(uint in_remoteSerial, int in_id)
	{
		return (int)in_remoteSerial + in_id * 100 + in_id;
	}

	private void CallBack_SkillCdStart(DCombater combater, int id, float total)
	{
		if (combater != null && !(combater.BindChar == null))
		{
			int skillTrueId = GetSkillTrueId(combater.BindChar.RemoteSerial, id);
			if (_dictCdStartTime.ContainsKey(skillTrueId))
			{
				_dictCdStartTime.set_Item(skillTrueId, GLMisc.GetFrameTime());
			}
		}
	}

	private void CallBack_SkillCdUpdate(DCombater combater, int id, float total, float current)
	{
		if (combater == null || combater.BindChar == null)
		{
			return;
		}
		int skillTrueId = GetSkillTrueId(combater.BindChar.RemoteSerial, id);
		if (!_dictCdStartTime.ContainsKey(skillTrueId))
		{
			return;
		}
		for (int i = 0; i < uiArrScript_skillBtn.Length; i++)
		{
			if (uiArrScript_skillBtn[i] != null && uiArrScript_skillBtn[i].SkillTrueId == skillTrueId)
			{
				DCombatSkill combatSkill = combater.GetCombatSkill(uiArrScript_skillBtn[i].BindSkill);
				if (uiArrScript_skillBtn[i].UpdateSkillButtonCdStatus(_dictCdStartTime.get_Item(skillTrueId), combatSkill))
				{
					_dictCdStartTime.set_Item(skillTrueId, 0f);
				}
			}
		}
	}

	private void CallBack_SkillCdEnd(DCombater combater, int id)
	{
		if (combater == null || combater.BindChar == null)
		{
			return;
		}
		int skillTrueId = GetSkillTrueId(combater.BindChar.RemoteSerial, id);
		if (!_dictCdStartTime.ContainsKey(skillTrueId))
		{
			return;
		}
		if (_dictCdStartTime.get_Item(skillTrueId) > 0f)
		{
			for (int i = 0; i < uiArrScript_skillBtn.Length; i++)
			{
				if (uiArrScript_skillBtn[i]?.BindSkill != null)
				{
					_ = uiArrScript_skillBtn[i].BindSkill.Data;
					DCombatSkill combatSkill = combater.GetCombatSkill(uiArrScript_skillBtn[i].BindSkill);
					if (uiArrScript_skillBtn[i].SkillTrueId == skillTrueId)
					{
						uiArrScript_skillBtn[i].CdEnd(combatSkill);
					}
				}
			}
		}
		_dictCdStartTime.set_Item(skillTrueId, 0f);
	}

	private void CallBack_Respawn()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, float> item in _dictCdStartTime)
		{
			list.Add(item.Key);
		}
		for (int i = 0; i < list.Count; i++)
		{
			_dictCdStartTime.set_Item(list.get_Item(i), 0f);
		}
	}

	private void CallBack_RefreshTeam(Team team, Buddy current)
	{
		InitTarget(team, current);
	}

	private void CallBack_TeamBuddyActive(Team team, Buddy active, bool respawn)
	{
		InitTarget(team, active);
	}

	private void CallBack_SwitchRpChanged(DCombater dc, int seat)
	{
		if (seat < uiArrScript_switchBtn.Length && !(uiArrScript_switchBtn[seat] == null) && uiArrScript_switchBtn[seat].Active)
		{
			uiArrScript_switchBtn[seat].UpdateRp(dc);
		}
	}

	private void CallBack_CombatRpChanged(DCombater dc, int rp)
	{
		for (int i = 0; i < uiArrScript_skillBtn.Length; i++)
		{
			if (uiArrScript_skillBtn[i] != null)
			{
				uiArrScript_skillBtn[i].RefreshRpState(dc);
			}
		}
	}

	private void CallBack_CombatHpChanged(DCombater combater, long oldHp, long newHp, int damageType)
	{
		for (int i = 0; i < uiArrScript_switchBtn.Length; i++)
		{
			if (uiArrScript_switchBtn[i] != null)
			{
				uiArrScript_switchBtn[i].UpdateHp(combater, newHp, changed: true);
			}
		}
	}

	private void CallBack_RefreshSwitch(Character character, int seat)
	{
		if (seat >= SWITCH_COUNT || uiArrScript_switchBtn[seat] == null || !GLMisc.GetActive(uiArrScript_switchBtn[seat]))
		{
			return;
		}
		if (character == null)
		{
			uiArrScript_switchBtn[seat].gameObject.SetActive(value: false);
			return;
		}
		uiArrScript_switchBtn[seat].gameObject.SetActive(value: true);
		DCombater combater = Singleton<DCombatManager>.Get().GetCombater(character.RemoteSerial);
		if (combater != null)
		{
			uiArrScript_switchBtn[seat].RefreshData(combater);
		}
		else
		{
			uiArrScript_switchBtn[seat].RefreshDeadData(character);
		}
	}

	private void CallBack_UpdateSwitchCd(DCombater dc, int seat)
	{
		if (dc != null)
		{
			uiArrScript_switchBtn[seat].UpdateCD(dc);
		}
	}

	private void CallBack_EnableUIByDrama(bool enabled)
	{
		_dramaEnabled = enabled;
		if (_dramaEnabled && _systemEnabled)
		{
			TweenAlpha.Begin(uiObj_UIContent, 0.5f, 1f);
		}
		else
		{
			TweenAlpha.Begin(uiObj_UIContent, 0.5f, 0f);
		}
	}

	private void CallBack_EnableUIBySystem(bool enabled)
	{
		_systemEnabled = enabled;
		if (_dramaEnabled && _systemEnabled)
		{
			TweenAlpha.Begin(uiObj_UIContent, 0.5f, 1f);
		}
		else
		{
			TweenAlpha.Begin(uiObj_UIContent, 0.5f, 0f);
		}
	}

	private void Callback_SlpChange(DCombater dc, int seat)
	{
		if (uiArrScript_switchBtn[seat] != null)
		{
			uiArrScript_switchBtn[seat].UpdateSlp(dc);
		}
	}

	private void CallBack_TutorialControlChange(int key, bool enable)
	{
		if (_controlMode == ControlMode.Combat)
		{
			switch (key)
			{
			case 2:
				if (uiArrScript_skillBtn[0] != null)
				{
					uiArrScript_skillBtn[0].Show(enable, withAnim: false);
				}
				break;
			case 8:
				if (uiArrScript_skillBtn[1] != null)
				{
					uiArrScript_skillBtn[1].Show(enable, withAnim: false);
				}
				break;
			case 10:
				if (uiArrScript_switchBtn[0] != null)
				{
					uiArrScript_switchBtn[0].Show(enable, withAnim: false);
				}
				break;
			case 11:
				if (uiArrScript_switchBtn[1] != null)
				{
					uiArrScript_switchBtn[1].Show(enable, withAnim: false);
				}
				break;
			}
		}
		else if (_controlMode == ControlMode.Dialog)
		{
			switch (key)
			{
			case 2:
				if (uiArrScript_skillBtn[0] != null)
				{
					uiArrScript_skillBtn[0].Show(enabled: false, withAnim: false);
				}
				break;
			case 8:
				if (uiArrScript_skillBtn[1] != null)
				{
					uiArrScript_skillBtn[1].Show(enabled: false, withAnim: false);
				}
				break;
			case 10:
				if (uiArrScript_switchBtn[0] != null)
				{
					uiArrScript_switchBtn[0].Show(enabled: false, withAnim: false);
				}
				break;
			case 11:
				if (uiArrScript_switchBtn[1] != null)
				{
					uiArrScript_switchBtn[1].Show(enabled: false, withAnim: false);
				}
				break;
			}
		}
		else
		{
			if (_controlMode != ControlMode.Explore)
			{
				return;
			}
			switch (key)
			{
			case 2:
				if (uiArrScript_skillBtn[0] != null)
				{
					uiArrScript_skillBtn[0].Show(enabled: false, withAnim: false);
				}
				break;
			case 8:
				if (uiArrScript_skillBtn[1] != null)
				{
					uiArrScript_skillBtn[1].Show(enabled: false, withAnim: false);
				}
				break;
			case 10:
				if (uiArrScript_switchBtn[0] != null)
				{
					uiArrScript_switchBtn[0].Show(enable, withAnim: false);
				}
				break;
			case 11:
				if (uiArrScript_switchBtn[1] != null)
				{
					uiArrScript_switchBtn[1].Show(enable, withAnim: false);
				}
				break;
			}
		}
	}

	private void Callback_SwitchHandMode(HandMode hand)
	{
		SetButtonPos(hand);
	}

	private void Callback_SetControlMode(ControlMode mode)
	{
		_controlMode = mode;
		if (_controlMode.Equals(ControlMode.Explore))
		{
			for (int i = 0; i < uiArrScript_skillBtn.Length; i++)
			{
				uiArrScript_skillBtn[i].Show(enabled: false, withAnim: false);
			}
			for (int j = 0; j < uiArrScript_switchBtn.Length; j++)
			{
				uiArrScript_switchBtn[j].Show(enabled: true, withAnim: false);
			}
			for (int k = 0; k < arrBtn_interact.Length; k++)
			{
				arrBtn_interact[k].Show(enabled: true, withAnim: false);
			}
		}
		else if (_controlMode.Equals(ControlMode.Combat))
		{
			for (int l = 0; l < uiArrScript_skillBtn.Length; l++)
			{
				uiArrScript_skillBtn[l].Show(enabled: true, withAnim: false);
			}
			for (int m = 0; m < uiArrScript_switchBtn.Length; m++)
			{
				uiArrScript_switchBtn[m].Show(enabled: true, withAnim: false);
			}
			for (int n = 0; n < arrBtn_interact.Length; n++)
			{
				arrBtn_interact[n].Show(enabled: false, withAnim: false);
			}
		}
		else
		{
			for (int num = 0; num < uiArrScript_skillBtn.Length; num++)
			{
				uiArrScript_skillBtn[num].Show(enabled: false, withAnim: false);
			}
			for (int num2 = 0; num2 < uiArrScript_switchBtn.Length; num2++)
			{
				uiArrScript_switchBtn[num2].Show(enabled: false, withAnim: false);
			}
			for (int num3 = 0; num3 < arrBtn_interact.Length; num3++)
			{
				arrBtn_interact[num3].Show(enabled: false, withAnim: false);
			}
		}
	}

	private void InitTarget(Team team, Buddy buddy)
	{
		if (buddy == null || team == null)
		{
			return;
		}
		Character bindChar = buddy.BindChar;
		if (bindChar == null || bindChar.SkillSystem == null)
		{
			return;
		}
		Skill[] selected = bindChar.SkillSystem.Selected;
		if (selected != null)
		{
			for (int i = 0; i < uiArrScript_skillBtn.Length; i++)
			{
				if (uiArrScript_skillBtn[i] == null)
				{
					continue;
				}
				List<Skill> list = new List<Skill>();
				for (int j = 0; j < selected.Length; j++)
				{
					if (selected[j] != null && selected[j].Data != null && selected[j].Data.icon != null && selected[j].Data.type == (int)uiArrScript_skillBtn[i].skillType)
					{
						Skill item = selected[j];
						list.Add(item);
					}
				}
				if (list.Count <= 0)
				{
					continue;
				}
				list.Sort((Skill x, Skill y) => x.Data.ID - y.Data.ID);
				Skill skill = list.get_Item(0);
				uiArrScript_skillBtn[i].Init(skill, buddy);
				int skillTrueId = GetSkillTrueId(bindChar.RemoteSerial, skill.Data.ID);
				if (!_dictCdStartTime.ContainsKey(skillTrueId))
				{
					_dictCdStartTime.Add(skillTrueId, 0f);
				}
				DCombatTeam combatTeam = Singleton<DCombatManager>.Get().GetCombatTeam(team);
				if (combatTeam == null)
				{
					continue;
				}
				DCombater combater = combatTeam.GetCombater(bindChar);
				if (combater != null)
				{
					DCombatSkill combatSkill = combater.GetCombatSkill(selected[i]);
					float curCD = combatSkill.CurCD;
					float num = (float)combatSkill.MaxCD * 0.001f;
					if (Mathf.Abs(curCD) > float.Epsilon && num > 0f)
					{
						_dictCdStartTime.set_Item(skillTrueId, GLMisc.GetFrameTime() - num + curCD);
					}
				}
			}
		}
		CallBack_TutorialControlChange(2, !Singleton<TutorialManager>.Get().IsControlDisable(2));
		CallBack_TutorialControlChange(8, !Singleton<TutorialManager>.Get().IsControlDisable(8));
		CallBack_TutorialControlChange(10, !Singleton<TutorialManager>.Get().IsControlDisable(10));
		CallBack_TutorialControlChange(11, !Singleton<TutorialManager>.Get().IsControlDisable(11));
	}

	private void SetButtonPos(HandMode hand)
	{
		switch (hand)
		{
		case HandMode.Custom:
		{
			Vector2[] array = new Vector2[7];
			List<CSV_keyPos> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_keyPos>();
			HandMode hand2;
			if (list != null && list.Count > 0)
			{
				CSV_keyPos cSV_keyPos = list.get_Item(0);
				hand2 = (HandMode)cSV_keyPos.model;
				string[] array2 = cSV_keyPos.config.Split(';');
				Vector2 vector = default;
				for (int i = 0; i < array.Length; i++)
				{
					if (i < array2.Length / 2)
					{
						float.TryParse(array2[i * 2], out vector.x);
						float.TryParse(array2[i * 2 + 1], out vector.y);
						array[i] = vector;
						continue;
					}
					array[i] = Vector2.zero;
					switch (i)
					{
					case 1:
						array[i] = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH;
						break;
					case 5:
						array[i] = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH2;
						break;
					case 2:
						array[i] = GameSettingManager.RIGHTHAND_KEYPOS_OUGI;
						break;
					case 3:
						array[i] = GameSettingManager.RIGHTHAND_KEYPOS_SKILL;
						break;
					}
				}
			}
			else
			{
				hand2 = HandMode.Right;
				array[1] = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH;
				array[5] = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH2;
				array[2] = GameSettingManager.RIGHTHAND_KEYPOS_OUGI;
				array[3] = GameSettingManager.RIGHTHAND_KEYPOS_SKILL;
			}
			uiArrScript_skillBtn[0].SetKeyPos(hand2, array[3]);
			uiArrScript_skillBtn[1].SetKeyPos(hand2, array[2]);
			uiArrScript_switchBtn[0].SetKeyPos(hand2, array[1]);
			uiArrScript_switchBtn[1].SetKeyPos(hand2, array[5]);
			break;
		}
		case HandMode.Left:
		{
			Vector2 rIGHTHAND_KEYPOS_SKILL = GameSettingManager.RIGHTHAND_KEYPOS_SKILL;
			rIGHTHAND_KEYPOS_SKILL.x *= -1f;
			uiArrScript_skillBtn[0].SetKeyPos(hand, rIGHTHAND_KEYPOS_SKILL);
			rIGHTHAND_KEYPOS_SKILL = GameSettingManager.RIGHTHAND_KEYPOS_OUGI;
			rIGHTHAND_KEYPOS_SKILL.x *= -1f;
			uiArrScript_skillBtn[1].SetKeyPos(hand, rIGHTHAND_KEYPOS_SKILL);
			rIGHTHAND_KEYPOS_SKILL = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH;
			rIGHTHAND_KEYPOS_SKILL.x *= -1f;
			uiArrScript_switchBtn[0].SetKeyPos(hand, rIGHTHAND_KEYPOS_SKILL);
			rIGHTHAND_KEYPOS_SKILL = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH2;
			rIGHTHAND_KEYPOS_SKILL.x *= -1f;
			uiArrScript_switchBtn[1].SetKeyPos(hand, rIGHTHAND_KEYPOS_SKILL);
			break;
		}
		default:
			uiArrScript_skillBtn[0].SetKeyPos(hand, GameSettingManager.RIGHTHAND_KEYPOS_SKILL);
			uiArrScript_skillBtn[1].SetKeyPos(hand, GameSettingManager.RIGHTHAND_KEYPOS_OUGI);
			uiArrScript_switchBtn[0].SetKeyPos(hand, GameSettingManager.RIGHTHAND_KEYPOS_SWITCH);
			uiArrScript_switchBtn[1].SetKeyPos(hand, GameSettingManager.RIGHTHAND_KEYPOS_SWITCH2);
			break;
		}
	}
}
