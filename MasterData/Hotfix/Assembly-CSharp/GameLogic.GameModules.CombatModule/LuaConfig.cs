using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;
using XLua;

namespace GameLogic.GameModules.CombatModule;

[LuaCallCSharp(GenFlag.No)]
public static class LuaConfig
{
	[LuaCallCSharp(GenFlag.No)]
	public static List<Type> combat_luawrap = new List<Type>
	{
		typeof(DCombatManager),
		typeof(DCombater),
		typeof(DCombaterState),
		typeof(DCombaterStateThink),
		typeof(DCombaterStateMove),
		typeof(DCombaterStateAttack),
		typeof(DCombaterStateHit),
		typeof(DCombaterStateStatus),
		typeof(DCombaterStateFail)
	};

	public static DCombatManager DCombatManager => Singleton<DCombatManager>.Get();

	public static void ExecuteScript(this DCombaterState state, string scriptName, string funcName)
	{
		LuaTable table = Singleton<LuaScriptManager>.Get().GetTable(scriptName, encry: false);
		table.Get<string, LuaCustomAction>(funcName, out var value);
		table.Set("self", state);
		value();
	}

	public static string ExecuteScriptString(this DCombaterState state, string scriptName, string funcName)
	{
		LuaTable table = Singleton<LuaScriptManager>.Get().GetTable(scriptName, encry: false);
		table.Get<string, LuaCustomActionString>(funcName, out var value);
		table.Set("self", state);
		return value();
	}

	public static bool HasAide(this DCombaterState state)
	{
		List<DCombater> combaters = new List<DCombater>();
		Singleton<DCombatManager>.Get().GetValidCombatersByOwner(state.Core.Self, ref combaters);
		return combaters.Count != 0;
	}

	public static void PlayCameraEffect(this DCombaterState state, string effectPath, string alias)
	{
		if (MonoSingleton<GameMain>.Valid() && MonoSingleton<EffectMgr>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null)
		{
			MonoSingleton<EffectMgr>.Get().PlayEffect(effectPath, MonoSingleton<GameMain>.Get().MainCamera.transform, alias);
		}
	}

	public static void AddBuffToAides(this DCombaterState state, int buffID, float life)
	{
		List<DCombater> combaters = new List<DCombater>();
		Singleton<DCombatManager>.Get().GetValidCombatersByOwner(state.Core.Self, ref combaters);
		for (int i = 0; i < combaters.Count; i++)
		{
			combaters.get_Item(i).CreateBuff(buffID, life, state.Core.Self.SnapshotCombatContext());
		}
	}

	public static DCombater GetCombater(this DCombaterState state)
	{
		return state.Core.Self;
	}

	public static void ChangeLayer(this DCombaterState state, string layer)
	{
		DCombater combater = state.GetCombater();
		if (combater != null && combater.BindChar != null && combater.BindChar.ActiveModel != null)
		{
			Misc.SetLayer(combater.BindChar.ActiveModel.ListNodeNeedChangelayer, LayerMask.NameToLayer(layer));
		}
	}

	public static void ChangeApperanceLayer(this DCombaterState state, string layer)
	{
		DCombater combater = state.GetCombater();
		if (combater != null && combater.BindChar != null && combater.BindChar.ActiveModel != null)
		{
			Misc.SetLayer(combater.BindChar.ActiveModel.ListNodeRender, LayerMask.NameToLayer(layer));
		}
	}

	public static void SetCombaterVisible(this DCombaterState state, bool is_visible)
	{
		DCombater combater = state.GetCombater();
		if (combater != null && combater.BindChar != null && combater.BindChar.ActiveModel != null)
		{
			combater.BindChar.ActiveModel.Show(is_visible);
		}
	}

	public static int GetCharacterID(this DCombaterState state)
	{
		return state.Core.BindChar.Data.ID;
	}

	public static void ChangeCameraPathLag(this DCombaterState state, float lag, float smooth, float time)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraLagChange>()?.Invoke(lag, smooth, time);
	}

	public static void DisableCameraShake(this DCombaterState state, float time)
	{
		Singleton<DCombatEffectManager>.Get().EnableShake(value: false);
		GameTimer.Create(time, null, () =>
		{
			Singleton<DCombatEffectManager>.Get().EnableShake(value: true);
		});
	}

	public static void InvokeDaemonSkill(this DCombaterState state, int id)
	{
		DCombater dCombater = state.Core.Self.Team?.GetStagedDaemonCombater();
		SkillAction skillAction = (dCombater?.BindChar.SkillSystem.GetSelectSkillByKey(ControlButton.A, dCombater))?.EntryAction;
		if (skillAction != null)
		{
			dCombater.RequestAttack(skillAction, DCombatDefine.SkillInvoke.State);
		}
	}

	public static void StartTutorial(this DCombaterState state, int id)
	{
		Singleton<TutorialManager>.Get().Tutorial_start(id);
	}

	public static void DisableLevelUI(this DCombaterState state, bool value)
	{
		if (!value)
		{
			Dungeon currentDungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
			if (currentDungeon != null && currentDungeon.State == EnumDungeonState.End)
			{
				return;
			}
		}
		Singleton<SignalManager>.Get()?.Find<Signal_UI_EnableCombatUIByDrama>()?.Invoke(!value);
	}

	public static void CamRouter_lag(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_lag>()?.Invoke(value);
	}

	public static void CamRouter_lagRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_lagRestore>()?.Invoke();
	}

	public static void CamRouter_offset(this DCombaterState state, float x, float y, float z)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_offset>()?.Invoke(new Vector3(x, y, z));
	}

	public static void CamRouter_offsetRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_offsetRestore>()?.Invoke();
	}

	public static void CamRouter_posSmooth(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_posSmooth>()?.Invoke(value);
	}

	public static void CamRouter_posSmoothRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_posSmoothRestore>()?.Invoke();
	}

	public static void CamRouter_rotSmooth(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_rotSmooth>()?.Invoke(value);
	}

	public static void CamRouter_rotSmoothRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraRouterChange_rotSmoothRestore>()?.Invoke();
	}

	public static void CamRouterSchema_011MaxCharFov(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011MCF>()?.Invoke(value);
	}

	public static void CamRouterSchema_011MaxCharFovRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011MCFRestore>()?.Invoke();
	}

	public static void CamRouterSchema_011PlayerMonsterCenterRatio(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011PMCR>()?.Invoke(value);
	}

	public static void CamRouterSchema_011PlayerMonsterCenterRatioRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011PMCRRestore>()?.Invoke();
	}

	public static void CamRouterSchema_011MaxRotate(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011MR>()?.Invoke(value);
	}

	public static void CamRouterSchema_011MaxRotateRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011MRRestore>()?.Invoke();
	}

	public static void CamRouterSchema_011SetRotate(this DCombaterState state, bool enable)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011EnableRotate>()?.Invoke(enable);
	}

	public static void CamRouterSchema_011Enable(this DCombaterState state, bool enable)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011Enable>()?.Invoke(enable);
	}

	public static void CamRouterSchema_011NotUse006(this DCombaterState state, bool notUse006)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_011NotUse006>()?.Invoke(notUse006);
	}

	public static void CamRouterSchema_010MaxRotate(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010MR>()?.Invoke(value);
	}

	public static void CamRouterSchema_010MaxRotateRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010MRRestore>()?.Invoke();
	}

	public static void CamRouterSchema_010VPERY(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010VPERY>()?.Invoke(value);
	}

	public static void CamRouterSchema_010VPERYRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010VPERYRestore>()?.Invoke();
	}

	public static void CamRouterSchema_010VPERX(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010VPERX>()?.Invoke(value);
	}

	public static void CamRouterSchema_010VPERXRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010VPERXRestore>()?.Invoke();
	}

	public static void CamRouterSchema_010MPLC(this DCombaterState state, float value)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010MPLC>()?.Invoke(value);
	}

	public static void CamRouterSchema_010MPLCRestore(this DCombaterState state)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010MPLCRestore>()?.Invoke();
	}

	public static void CamRouterSchema_010EnableRotate(this DCombaterState state, bool enable)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010EnableRotate>()?.Invoke(enable);
	}

	public static void CamRouterSchema_010Enable(this DCombaterState state, bool enable)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_010Enable>()?.Invoke(enable);
	}

	public static void CamRouterSchema_012Enable(this DCombaterState state, bool enable)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraSchemaChange_012Enable>()?.Invoke(enable);
	}

	public static int CamRouterSchema_getNowCameraScheme(this DCombaterState state)
	{
		if (MonoSingleton<WorldCameraCradle>.Valid() && MonoSingleton<WorldCameraCradle>.Get().active != null)
		{
			return (int)MonoSingleton<WorldCameraCradle>.Get().active.schema;
		}
		return -1;
	}

	public static void ChangeSceneCameraLayer(this DCombaterState state, string addLayerStr, string removeLayerStr)
	{
		if (!MonoSingleton<GameMain>.Valid() || !(MonoSingleton<GameMain>.Get().MainCamera != null))
		{
			return;
		}
		Camera mainCamera = MonoSingleton<GameMain>.Get().MainCamera;
		int num = mainCamera.cullingMask;
		if (!string.IsNullOrEmpty(addLayerStr))
		{
			string[] array = addLayerStr.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				int num2 = LayerMask.NameToLayer(array[i]);
				if (num2 >= 0)
				{
					num |= 1 << num2;
				}
			}
		}
		if (!string.IsNullOrEmpty(removeLayerStr))
		{
			string[] array2 = removeLayerStr.Split('|');
			for (int j = 0; j < array2.Length; j++)
			{
				int num3 = LayerMask.NameToLayer(array2[j]);
				if (num3 >= 0)
				{
					num &= ~(1 << num3);
				}
			}
		}
		mainCamera.cullingMask = num;
	}

	public static void ChangeWatchOnMoveAction(this DCombaterState state, float minDist, float maxDist, int leftOdd, int rightOdd, int forwardOdd, int backOdd)
	{
		string text = null;
		CommonModel activeModel = state.Core.BindChar.ActiveModel;
		float targetDistance = state.Core.GetTargetDistance(state.Core.SearchTarget, excludeHitRange: false);
		if (targetDistance != -1f)
		{
			if (targetDistance <= minDist)
			{
				text = activeModel.moveBackAction;
			}
			else if (targetDistance >= maxDist)
			{
				text = activeModel.moveForwardAction;
			}
			else
			{
				int num = Singleton<DCombatManager>.Get().Random(100);
				int num2 = leftOdd;
				if (leftOdd > 0 && num < num2)
				{
					text = activeModel.moveLeftAction;
				}
				else if (rightOdd > 0 && num < (num2 += rightOdd))
				{
					text = activeModel.moveRightAction;
				}
				else if (forwardOdd > 0 && num < (num2 += forwardOdd))
				{
					text = activeModel.moveForwardAction;
				}
				else
				{
					text = ((backOdd <= 0 || num >= num2 + backOdd) ? activeModel.DefaultActionNameNow : activeModel.moveBackAction);
				}
			}
		}
		if (!string.IsNullOrEmpty(text) && !activeModel.InAction(text))
		{
			activeModel.PlayAnimation(text, loop: true, 0.3f);
		}
	}
}
