using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;
using behaviac;

namespace GameLogic.GameModules.StoryModule;

public class DramaSelectorAgent : Agent
{
	public int ChoosedDialogBranchIdx;

	private int ChoosedTelestoryBranchIdx;

	public int RandomNumber;

	public static Dictionary<string, int> DictSelectorParam = new Dictionary<string, int>();

	private bool _end;

	private float _pvEffectEndTime;

	public bool End => _end;

	public void _set_ChoosedTelestoryBranchIdx(int value)
	{
		ChoosedTelestoryBranchIdx = value;
	}

	public int _get_ChoosedTelestoryBranchIdx()
	{
		return ChoosedTelestoryBranchIdx;
	}

	public void Npc_playAnim(int in_modelID, string in_animName)
	{
	}

	public void Portrait_changePose(string in_animName)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Dialog__ChangePortraitAnim>(new object[2] { in_animName, false });
	}

	public void Portrait_show(int in_roleId)
	{
		int num = in_roleId;
		string text = "";
		if (num == 0 && Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Current != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Current.BindChar != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Current.BindChar.ActiveModelData != null)
		{
			num = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Current.BindChar.ActiveModelData.ID;
		}
		text = string.Empty;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Dialog__ShowPortrait>(new object[3] { num, text, true });
	}

	public void Portrait_hide()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Dialog__ShowPortrait>(new object[3] { 0, "", false });
	}

	public void Play_soundEffect(string effect_name, float v_volume, float v_pitch)
	{
		MonoSingleton<WwiseAudioMgr>.Get().PlaySFX(effect_name);
	}

	public EBTStatus play_anim_prefab()
	{
		if (Time.realtimeSinceStartup > _pvEffectEndTime)
		{
			_pvEffectEndTime = 0f;
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_RUNNING;
	}

	public EBTStatus play_anim_prefab_pre(string anim_name, int anim_time)
	{
		if (MonoSingleton<EffectMgr>.Valid())
		{
			MonoSingleton<EffectMgr>.Get().PlayEffect("Prefab/Effect/" + anim_name, null);
			_pvEffectEndTime = Time.realtimeSinceStartup + (float)anim_time / 1000f;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public int Taskstep_state_inquire(int step_id)
	{
		return 0;
	}

	public void UI_open(string in_uiName)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { in_uiName });
	}

	public bool Is_nowTime_passed(int hour_time, int minute_time)
	{
		return DramaAgent.IsNowTimePass(hour_time, minute_time);
	}

	public void Scenario_active(string param0)
	{
		Singleton<ScenarioManager>.Get().PlayScenario(param0);
	}

	public static int Param_get(string param0)
	{
		return 0;
	}

	public EBTStatus Dialog_showText()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_showText_pre(string in_text, string in_name)
	{
		in_text = Localization.Get(in_text);
		in_name = ((!(in_name == "0")) ? Localization.Get(in_name) : Singleton<PlayerManager>.Get().Master.Name);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_Dialog__ShowText>(() =>
		{
		}, new object[3] { in_text, in_name, true });
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_screen()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_screen_pre(List<string> in_branchs)
	{
		if (in_branchs == null || in_branchs.Count == 0)
		{
			Debug.LogError("no branch");
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_portrait()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_portrait_pre(int in_roleId, List<string> in_branchs, string in_NPC_name)
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Dialog_chooseBranch_pre(List<string> in_branchs)
	{
		if (in_branchs == null || in_branchs.Count == 0)
		{
			Debug.LogError("no branch");
			return EBTStatus.BT_SUCCESS;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public void UI_close(string in_uiName)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { in_uiName });
	}

	public int get_now_date()
	{
		return DramaAgent.GetNowDay();
	}

	public int get_now_day_week()
	{
		return DramaAgent.GetNowWeekDay();
	}

	public void DramaAgent_active(string param0)
	{
		MonoSingleton<BehaviacMgr>.Get().CreateDramaAgent(param0);
	}

	public bool Player_Buddy_Condition(int buddy_id)
	{
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
		{
			for (int i = 0; i < Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection.Length; i++)
			{
				if (Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection[i] != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection[i].ID == buddy_id)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void StartGacha()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Gacha });
	}

	public static void Param_clearAll()
	{
	}

	public float Player_faceToPositionAngle(Vector3 param0)
	{
		Vector3 vector = param0;
		float result = 0f;
		if (!MonoSingleton<WorldTargetInput>.Valid())
		{
			return result;
		}
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target == null)
		{
			return result;
		}
		Vector3 vector2 = new Vector3(target.Position.x, 0f, target.Position.z);
		Vector3 to = new Vector3(vector.x, 0f, vector.z) - vector2;
		return Vector3.Angle(target.Rotation * Vector3.forward, to);
	}

	public bool Is_step_condition_clear(int param0)
	{
		if (Singleton<TaskManager>.Get().GetTaskStatus(param0) == 30)
		{
			return true;
		}
		return Singleton<TaskManager>.Get().IsTaskCanComplete(param0);
	}

	public bool Is_specified_condition_get(int param0, int param1)
	{
		return Singleton<TaskManager>.Get().IsTaskConditionComplete(param0, param1);
	}

	public bool Task_isRunning(int param0)
	{
		return true;
	}

	public bool Task_isFinish(int param0)
	{
		return true;
	}

	public static void Param_set(string param0, int param1)
	{
	}

	public void Joystick_SetSprite_A(string param0)
	{
	}

	public void Player_faceToPosition(Vector3 param0)
	{
		if (MonoSingleton<WorldTargetInput>.Valid())
		{
			Singleton<CharacterManager>.Get().Target?.Face(param0, SmoothType.Immediate);
		}
	}

	public int RandomNum()
	{
		return Singleton<DCombatManager>.Get().Random(10000);
	}

	public EBTStatus Show_telestory_list()
	{
		return EBTStatus.BT_SUCCESS;
	}

	public EBTStatus Show_telestory_list_pre(List<string> tele_id)
	{
		return EBTStatus.BT_SUCCESS;
	}

	public void Tutorial_Open_UI(string ui_name)
	{
		HelperGotoUI.Go(ui_name);
	}

	public void UI_changePosition(string in_uiName, Vector3 in_localPosition)
	{
		UIBase uI = MonoSingleton<UIMgr>.Get().GetUI<UIBase>(in_uiName);
		if (uI != null)
		{
			uI.transform.localPosition = in_localPosition;
		}
	}

	public void StopBubble()
	{
	}

	public void Newbie_Guide_Start(int guide_id)
	{
		Singleton<TutorialManager>.Get().Tutorial_start(guide_id);
	}

	public bool Newbie_Guide_Condition(int guide_id)
	{
		return Singleton<TutorialManager>.Get().IsComplete(guide_id);
	}

	private void Awake()
	{
		Init();
	}

	private void Update()
	{
		if (!End && btexec() != EBTStatus.BT_RUNNING)
		{
			_end = true;
			endFunc();
		}
	}

	private void endFunc()
	{
		Singleton<SignalManager>.Get().Find<Signal_BT__AgentEnd>()?.Invoke(this);
	}
}
