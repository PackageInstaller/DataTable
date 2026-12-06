using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using UnityEngine;
using XLua;

namespace GameLogic.GameModules.WorldModule;

[LuaCallCSharp(GenFlag.No)]
public static class LuaConfig
{
	[LuaCallCSharp(GenFlag.No)]
	public static List<Type> combat_luawrap = new List<Type> { typeof(WorldTrigger) };

	public static void ExecuteScript(this WorldTrigger trigger, string scriptName, string funcName, Character incomer)
	{
		LuaTable table = Singleton<LuaScriptManager>.Get().GetTable(scriptName, encry: false);
		table.Get<string, LuaCustomActionObj>(funcName, out var value);
		table.Set("self", trigger);
		value(incomer);
	}

	public static void PlayEffectAtCollision(this WorldTrigger trigger, string effName, float x, float y, float z, string alias)
	{
		Transform transform = trigger.transform;
		CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(effName, transform, alias);
		if (commonEffect != null)
		{
			commonEffect.CanRecycle = true;
			Vector3 position = (Vector3)trigger.param.GetObject<object>(0);
			position = transform.InverseTransformPoint(position);
			if (position.x > 0f)
			{
				x = 0f - x;
			}
			if (position.z > 0f)
			{
				z = 0f - z;
			}
			commonEffect.Body.localPosition = position + new Vector3(x, y, z);
		}
	}

	public static void PlayEffectAtCollisionInScene(this WorldTrigger trigger, string effName, float x, float y, float z, string alias)
	{
		_ = trigger.transform;
		CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(effName, null, alias);
		if (commonEffect != null)
		{
			Vector3 position = (Vector3)trigger.param.GetObject<object>(0);
			commonEffect.transform.position = position;
			commonEffect.CanRecycle = true;
		}
	}

	public static void ActivateExtraButton(this WorldTrigger trigger)
	{
	}

	public static void AttackBaseEnterTrigger(this WorldTrigger trigger, object incomer)
	{
		Singleton<SignalManager>.Get().Find<Signal_Play_GroupRisk__AttackBase>()?.Invoke(incomer as Character);
	}

	public static void DeceaseRoundAtTrigger(this WorldTrigger trigger, object incomer)
	{
		Singleton<SignalManager>.Get().Find<Signal_Play_GroupRisk__RoundDecrease>()?.Invoke();
	}

	public static void StartTimerAtTrigger(this WorldTrigger trigger, object incomer, int time)
	{
		Singleton<SignalManager>.Get().Find<Signal_Dungeon__GroupRiskTimer>()?.Invoke(time);
	}

	public static void SetCombatTimeScaleScene(this WorldTrigger state)
	{
		Singleton<SignalManager>.Get().Find<Signal_EnvironmentEffect_timeStop>()?.Invoke(in_on: true);
	}

	public static void ResetCombatTimeScaleScene(this WorldTrigger state)
	{
		Singleton<SignalManager>.Get().Find<Signal_EnvironmentEffect_timeStop>()?.Invoke(in_on: false);
	}

	public static bool IsNowInCombatTimeScaleEffect(this WorldTrigger state)
	{
		return Singleton<DCombatEffectManager>.Get().IsIncombatTimeScaleEffect;
	}

	public static void PlayCameraEffect(this WorldTrigger state, string effectPath, string alias)
	{
		if (MonoSingleton<GameMain>.Valid() && MonoSingleton<EffectMgr>.Valid() && MonoSingleton<GameMain>.Get().MainCamera != null)
		{
			MonoSingleton<EffectMgr>.Get().PlayEffect(effectPath, MonoSingleton<GameMain>.Get().MainCamera.transform, alias);
		}
	}

	public static void SetEffectOfAliasShow(this WorldTrigger state, string alias, bool show)
	{
		if (MonoSingleton<GameMain>.Valid() && MonoSingleton<EffectMgr>.Valid())
		{
			MonoSingleton<EffectMgr>.Get().SetEffectShowOfAlias(alias, show);
		}
	}

	public static void ChangeCameraPathLag(this WorldTrigger state, float lag, float smooth, float time)
	{
		Singleton<SignalManager>.Get().Find<Signal_World__CameraLagChange>()?.Invoke(lag, smooth, time);
	}

	public static void RemoveEffectOfAlias(this WorldTrigger state, string alias)
	{
		if (MonoSingleton<GameMain>.Valid() && MonoSingleton<EffectMgr>.Valid())
		{
			MonoSingleton<EffectMgr>.Get().RemoveEffectShowOfAlias(alias);
		}
	}

	public static bool IsNowInAbyss(this WorldTrigger state)
	{
		return Singleton<DCombatEffectManager>.Get().IsInAbyss;
	}

	public static void SetAbyssOpen(this WorldTrigger state, bool show)
	{
		Singleton<SignalManager>.Get().Find<Signal_EnvironmentEffect_abyss>()?.Invoke(show);
	}
}
