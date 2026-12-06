using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using UnityEngine;
using behaviac;

public abstract class WorldMgrBase : MonoBehaviour
{
	private float _endSuccessShowStartTime;

	private float _endSuccessShowTimeScaleLength;

	private void Awake()
	{
		MonoSingleton<WorldTargetInput>.Set(gameObject.AddComponent<WorldTargetInput>());
		MonoSingleton<WorldCameraCradle>.Set(gameObject.AddComponent<WorldCameraCradle>());
		gameObject.AddComponent<WorldTargetInput_editorJoyStickSupport>();
		Init();
		gameObject.SetActive(value: false);
	}

	protected virtual void Update()
	{
		if (!(_endSuccessShowStartTime > 0f))
		{
			return;
		}
		bool flag = false;
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null)
		{
			if (validCombater.State == DCombatDefine.State.Think || validCombater.State == DCombatDefine.State.Null)
			{
				flag = true;
			}
			if (validCombater.State == DCombatDefine.State.Attack && validCombater.CurState is DCombaterStateAttack { CanFinish: not false })
			{
				flag = true;
			}
		}
		if (flag && _endSuccessShowTimeScaleLength > 0f && Time.unscaledTime - _endSuccessShowStartTime < (float)GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_END_SLOW_SCALE_LENGTH_MIN))
		{
			flag = false;
		}
		if ((Time.unscaledTime - _endSuccessShowStartTime >= _endSuccessShowTimeScaleLength) | flag)
		{
			_endSuccessShowStartTime = 0f;
			MonoSingleton<WorldCameraCradle>.Get().ChangeManualRotation(Vector2.zero);
			MonoSingleton<DCombatFramePlayer>.Get().ScaleTime(1f);
			MonoSingleton<WwiseAudioMgr>.Get().SetState("GameRate", "Normal");
			MonoSingleton<DCombatFramePlayer>.Get().Stop();
			MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(in_win: true, null);
		}
	}

	private void OnDestroy()
	{
		Term();
	}

	protected abstract void Init();

	protected abstract void Term();

	protected void KillCombatersByCamp(Camp camp)
	{
		List<DCombater> combaters = new List<DCombater>();
		Singleton<DCombatManager>.Get().GetValidCombatersByCamp(camp, ref combaters);
		for (int i = 0; i < combaters.Count; i++)
		{
			DCombater dCombater = combaters.get_Item(i);
			if (dCombater != null && dCombater.Valid && dCombater.Alive)
			{
				dCombater.ClearBuffOfType(DCombatDefine.BuffType.LockHp);
				dCombater.ClearBuffOfType(DCombatDefine.BuffType.LockHpAtRatio);
				dCombater.CreateBuff(DCombatDefine.BuffTerminate, -1f, null);
			}
		}
	}

	protected void RemoveCombatersByCamp(Camp camp)
	{
		List<DCombater> combaters = new List<DCombater>();
		Singleton<DCombatManager>.Get().GetValidCombatersByCamp(camp, ref combaters);
		for (int i = 0; i < combaters.Count; i++)
		{
			DCombater dCombater = combaters.get_Item(i);
			if (dCombater != null && dCombater.Valid && dCombater.Alive)
			{
				Singleton<DCombatManager>.Get().RemoveCombater(dCombater.BindChar);
			}
		}
	}

	protected void StartSuccessProc(float delay)
	{
		_endSuccessShowStartTime = Time.unscaledTime;
		_endSuccessShowTimeScaleLength = delay;
		Singleton<SignalManager>.Get().Find<Signal_UI_EnableCombatUI>()?.Invoke(enable: false);
		Singleton<DCombatEffectManager>.Get().EnableShake(value: false);
		Singleton<DCombatEffectManager>.Get().EnableBlur(value: false);
		Singleton<DCombatEffectManager>.Get().ClearAllEffect();
		Singleton<SignalManager>.Get().Find<Signal_EnvironmentEffect_timeStop>()?.Invoke(in_on: false);
		MonoSingleton<WorldCameraCradle>.Get().ChangeManualRotation(new Vector2
		{
			x = 0f,
			y = 0.5f
		});
		MonoSingleton<EffectMgr>.Get().RemoveEffectShowOfAlias("CutinCamera");
		Singleton<DCombatManager>.Get().CombatOver = true;
		DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
		if (validCombater != null)
		{
			validCombater.Find<Combat_ComboAttack>()?.Invoke(null);
			if (validCombater.State == DCombatDefine.State.Attack && validCombater.CurState is DCombaterStateAttack { AttackType: 10 })
			{
				Skill selectSkillByKey = validCombater.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.B, validCombater);
				validCombater.RequestAttack(selectSkillByKey.EntryAction, DCombatDefine.SkillInvoke.Release);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Input__TargetBindEnable>()?.Invoke(0, enable: false);
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().ResetCombaterScale();
		}
		MonoSingleton<DCombatFramePlayer>.Get().ScaleTime(GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_END_SLOW_SCALE).ToFloat10000());
		MonoSingleton<WwiseAudioMgr>.Get().SetState("GameRate", "Slow");
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play("Sound_Role/Common_SlowMotion");
		}
		int in_intFlag = 0;
		if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null)
		{
			in_intFlag = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().EndConditionFlag;
		}
		if (MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.subType != 3 && !DungeonContext_endConditionMonitor.IsConditionTrue(EnumDungeonEndConditionType.PlayerDieWin, in_intFlag))
		{
			if (validCombater != null && validCombater.BindChar != null && validCombater.BindChar.ActiveModelData != null && !validCombater.BindChar.ActiveModelData.winCloseUp.IsNullOrEmpty())
			{
				validCombater.CreateEffect(ActionEvent_effect.SRC_PATH + validCombater.BindChar.ActiveModelData.winCloseUp, "PlayerRole_winCloseUp", validCombater.BindChar.ActiveModel.transform, followPos: false, followRot: false, DCombatDefine.EffectSource.Scene);
			}
			else
			{
				Debug.LogError("no ActiveModelData.winCloseUp ");
			}
		}
	}

	protected void StartFailProc(bool teamFail)
	{
		MonoSingleton<DCombatFramePlayer>.Get().Stop();
		Singleton<DCombatManager>.Get().ScaleTime(1f);
		MonoSingleton<WorldCameraCradle>.Get().ChangeManualRotation(Vector2.zero);
		Singleton<DCombatManager>.Get().CombatOver = true;
		if (teamFail && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.canRespawn == 1)
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null && !dungeonContext.IsWin)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Respawn });
			}
		}
		else
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(in_win: false, null);
		}
	}

	protected void RespawnFromFail(DCombatTeam ct, bool sync)
	{
		if (ct != null)
		{
			if (!sync)
			{
				MonoSingleton<DCombatFramePlayer>.Get().Play();
				ct.Respawn();
			}
			else
			{
				Singleton<DCombatManager>.Get().CreateRespawnCmd(ct.ID);
			}
			Singleton<SignalManager>.Get().Find<Signal_Play__Respawn>()?.Invoke();
		}
		else
		{
			MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(in_win: false, null);
		}
	}

	protected void ShowDrama(string dramaName, System.Action cb)
	{
		if (!string.IsNullOrEmpty(dramaName))
		{
			MonoSingleton<BehaviacMgr>.Get().CreateDramaAgent(dramaName, (Agent end) =>
			{
				if (end.name == dramaName)
				{
					cb?.Invoke();
				}
			});
		}
		else
		{
			cb?.Invoke();
		}
	}

	protected void ShowSuccessResult(string endDrama, Team team, string markerName, float intervalTime, int skipSuccessPose)
	{
		GameTimer.Create(intervalTime, null, () =>
		{
			float time = 0f;
			if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<WorldSceneMgr>.Valid() && MonoSingleton<WorldSceneMgr>.Get().CurrentWorldID > 0)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_HideNowShownUI>(Array.Empty<object>());
				MonoSingleton<WorldTargetInput>.Get().ShowVirtualInput(value: false);
				int in_intFlag = 0;
				if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null)
				{
					in_intFlag = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().EndConditionFlag;
				}
				if (skipSuccessPose != 1 && !DungeonContext_endConditionMonitor.IsConditionTrue(EnumDungeonEndConditionType.PlayerDieWin, in_intFlag))
				{
					Transform cachedTrans = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[markerName].CachedTrans;
					Buddy buddy = team.Active ?? team[0];
					if (buddy != null && buddy.BindChar != null && cachedTrans != null)
					{
						DCombatTeam combatTeam = Singleton<DCombatManager>.Get().GetCombatTeam(team);
						if (combatTeam != null)
						{
							DCombater combater = combatTeam.GetCombater(buddy.BindChar);
							if (combater != null)
							{
								combater.ShutdownCombat();
								combater.ClearAllBuff();
								combater.SetGoodVisualShow(in_show: true);
							}
						}
						buddy.BindChar.ShowVictoryAnim(cachedTrans);
						time = buddy.BindChar.ActiveModel.GetActionLength(Effect_WinAnim.WIN_ANIM) + 0.3f;
					}
				}
				MonoSingleton<EffectMgr>.Get().ClearManualEffects();
				GameTimer.Create(time, null, () =>
				{
					ShowDrama(endDrama, () =>
					{
						Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonAnimEnd>()?.Invoke();
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_LevelResult__SetResult>(new object[1] { MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().IsWin });
						Singleton<SignalManager>.Get()?.Find<Signal_UI_EnableWorldUI>()?.Invoke(enable: true);
					});
				});
			}
		});
	}

	protected void ShowFailResult(float intervalTime)
	{
		MonoSingleton<VrJoyStick>.Get()?.EnableJoystick(enabled: false);
		GameData_Dungeon dungeonGameData = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData;
		if (dungeonGameData != null && dungeonGameData.subType == 15)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssDungeonResult });
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonResult });
		}
	}
}
