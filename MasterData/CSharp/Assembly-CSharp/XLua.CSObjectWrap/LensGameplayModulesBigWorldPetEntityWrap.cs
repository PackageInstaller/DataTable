using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPetEntityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PetEntity);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 35, 5, 3);
		Utils.RegisterFunc(L, -3, "OnDead", _m_OnDead);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "OnBorn", _m_OnBorn);
		Utils.RegisterFunc(L, -3, "OnReborn", _m_OnReborn);
		Utils.RegisterFunc(L, -3, "ResetAttr", _m_ResetAttr);
		Utils.RegisterFunc(L, -3, "CheckWaterToDisappear", _m_CheckWaterToDisappear);
		Utils.RegisterFunc(L, -3, "OnSetShow", _m_OnSetShow);
		Utils.RegisterFunc(L, -3, "SetActiveByPos", _m_SetActiveByPos);
		Utils.RegisterFunc(L, -3, "OpenOutline", _m_OpenOutline);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "RefreshFlashParam", _m_RefreshFlashParam);
		Utils.RegisterFunc(L, -3, "OnUpdate", _m_OnUpdate);
		Utils.RegisterFunc(L, -3, "OnLateUpdate", _m_OnLateUpdate);
		Utils.RegisterFunc(L, -3, "Execute", _m_Execute);
		Utils.RegisterFunc(L, -3, "PetUltimateReleasePos", _m_PetUltimateReleasePos);
		Utils.RegisterFunc(L, -3, "PetUltimateCdTime", _m_PetUltimateCdTime);
		Utils.RegisterFunc(L, -3, "PetHideShowCdTime", _m_PetHideShowCdTime);
		Utils.RegisterFunc(L, -3, "SetActive", _m_SetActive);
		Utils.RegisterFunc(L, -3, "SetObjActive", _m_SetObjActive);
		Utils.RegisterFunc(L, -3, "SetColliderActive", _m_SetColliderActive);
		Utils.RegisterFunc(L, -3, "DispatchEventL2C", _m_DispatchEventL2C);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "SetMovementControlType", _m_SetMovementControlType);
		Utils.RegisterFunc(L, -3, "UpdateStateParameter_RemoteControlled", _m_UpdateStateParameter_RemoteControlled);
		Utils.RegisterFunc(L, -3, "UpdateStateParameter_localControlled", _m_UpdateStateParameter_localControlled);
		Utils.RegisterFunc(L, -3, "DecryptRoulette", _m_DecryptRoulette);
		Utils.RegisterFunc(L, -3, "DecryptRouletteEnd", _m_DecryptRouletteEnd);
		Utils.RegisterFunc(L, -3, "ExitBattle", _m_ExitBattle);
		Utils.RegisterFunc(L, -3, "EnterBattle", _m_EnterBattle);
		Utils.RegisterFunc(L, -3, "OnSyncServerData", _m_OnSyncServerData);
		Utils.RegisterFunc(L, -3, "IsStayType", _m_IsStayType);
		Utils.RegisterFunc(L, -3, "ResetPosToControl", _m_ResetPosToControl);
		Utils.RegisterFunc(L, -3, "SetPetHideShowIcon", _m_SetPetHideShowIcon);
		Utils.RegisterFunc(L, -3, "GetPetHideShowIcon", _m_GetPetHideShowIcon);
		Utils.RegisterFunc(L, -2, "className", _g_get_className);
		Utils.RegisterFunc(L, -2, "m_outLineEffect", _g_get_m_outLineEffect);
		Utils.RegisterFunc(L, -2, "isDecryptSuccess", _g_get_isDecryptSuccess);
		Utils.RegisterFunc(L, -2, "data", _g_get_data);
		Utils.RegisterFunc(L, -2, "handler", _g_get_handler);
		Utils.RegisterFunc(L, -1, "m_outLineEffect", _s_set_m_outLineEffect);
		Utils.RegisterFunc(L, -1, "data", _s_set_data);
		Utils.RegisterFunc(L, -1, "handler", _s_set_handler);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "CalculateEnterPosAndMoveType", _m_CalculateEnterPosAndMoveType_xlua_st_);
		Utils.RegisterFunc(L, -4, "CalculateFloatGunReScPos", _m_CalculateFloatGunReScPos_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindPerfectSkillLocation", _m_FindPerfectSkillLocation_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				PetEntity o = new PetEntity();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetEntity constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDead(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDead();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<BaseData>(L, 2) && objectTranslator.Assignable<BaseHandler>(L, 3))
			{
				BaseData data = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				BaseHandler handler = (BaseHandler)objectTranslator.GetObject(L, 3, typeof(BaseHandler));
				petEntity.Ctor(data, handler);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<BaseData>(L, 2))
			{
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 2, typeof(BaseData));
				petEntity.Ctor(data2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetEntity.Ctor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnBorn(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBorn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReborn(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReborn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetAttr(IntPtr L)
	{
		try
		{
			PetEntity petEntity = (PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool refreshSkillData = LuaRef.lua_toboolean(L, 2);
			petEntity.ResetAttr(refreshSkillData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckWaterToDisappear(IntPtr L)
	{
		try
		{
			bool value = ((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckWaterToDisappear();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetShow(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSetShow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetActiveByPos(IntPtr L)
	{
		try
		{
			PetEntity petEntity = (PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool active = LuaRef.lua_toboolean(L, 2);
			petEntity.SetActiveByPos(active);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenOutline(IntPtr L)
	{
		try
		{
			PetEntity petEntity = (PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isOpen = LuaRef.lua_toboolean(L, 2);
			petEntity.OpenOutline(isOpen);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<CancellationToken?>(L, 3))
			{
				EntityHandle bindHandle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out CancellationToken? v);
				UniTask uniTask = petEntity.Initialize(bindHandle, v);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 2))
			{
				EntityHandle bindHandle2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				UniTask uniTask2 = petEntity.Initialize(bindHandle2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetEntity.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshFlashParam(IntPtr L)
	{
		try
		{
			PetEntity petEntity = (PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool flashParam = LuaRef.lua_toboolean(L, 2);
			petEntity.RefreshFlashParam(flashParam);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnUpdate(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLateUpdate(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnLateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Execute(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			IElement element = (IElement)objectTranslator.GetObject(L, 2, typeof(IElement));
			petEntity.Execute(element);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetUltimateReleasePos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			Vector3 val2 = petEntity.PetUltimateReleasePos(val);
			objectTranslator.PushUnityEngineVector3(L, val2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetUltimateCdTime(IntPtr L)
	{
		try
		{
			float num = ((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetUltimateCdTime(out var totalTime);
			LuaRef.lua_pushnumber(L, num);
			LuaRef.lua_pushnumber(L, totalTime);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetHideShowCdTime(IntPtr L)
	{
		try
		{
			float num = ((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetHideShowCdTime(out var totalTime, out var state);
			LuaRef.lua_pushnumber(L, num);
			LuaRef.lua_pushnumber(L, totalTime);
			LuaRef.xlua_pushinteger(L, state);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && objectTranslator.Assignable<EEffectHiddenType>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				bool active = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v);
				objectTranslator.Get(L, 4, out EEffectHiddenType v2);
				int priority = LuaRef.xlua_tointeger(L, 5);
				petEntity.SetActive(active, v, v2, priority);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && objectTranslator.Assignable<EEffectHiddenType>(L, 4))
			{
				bool active2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v3);
				objectTranslator.Get(L, 4, out EEffectHiddenType v4);
				petEntity.SetActive(active2, v3, v4);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3))
			{
				bool active3 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v5);
				petEntity.SetActive(active3, v5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetEntity.SetActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetObjActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && objectTranslator.Assignable<EEffectHiddenType>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				bool active = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v);
				objectTranslator.Get(L, 4, out EEffectHiddenType v2);
				int priority = LuaRef.xlua_tointeger(L, 5);
				petEntity.SetObjActive(active, v, v2, priority);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && objectTranslator.Assignable<EEffectHiddenType>(L, 4))
			{
				bool active2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v3);
				objectTranslator.Get(L, 4, out EEffectHiddenType v4);
				petEntity.SetObjActive(active2, v3, v4);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3))
			{
				bool active3 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v5);
				petEntity.SetObjActive(active3, v5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetEntity.SetObjActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColliderActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				bool active = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 4);
				petEntity.SetColliderActive(active, v, priority);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3))
			{
				bool active2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v2);
				petEntity.SetColliderActive(active2, v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetEntity.SetColliderActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchEventL2C(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EL2CType val);
			BaseEventArgs args = (BaseEventArgs)objectTranslator.GetObject(L, 3, typeof(BaseEventArgs));
			petEntity.DispatchEventL2C(val, args);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play(IntPtr L)
	{
		try
		{
			PetEntity petEntity = (PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layerIndex = LuaRef.xlua_tointeger(L, 3);
				float normalizedTime = (float)LuaRef.lua_tonumber(L, 4);
				petEntity.Play(stateName, layerIndex, normalizedTime);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layerIndex2 = LuaRef.xlua_tointeger(L, 3);
				petEntity.Play(stateName2, layerIndex2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				petEntity.Play(stateName3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetEntity.Play!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMovementControlType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMovementDirectionType v);
			petEntity.SetMovementControlType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateStateParameter_RemoteControlled(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateStateParameter_RemoteControlled();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateStateParameter_localControlled(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateStateParameter_localControlled();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DecryptRoulette(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DecryptRoulette();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DecryptRouletteEnd(IntPtr L)
	{
		try
		{
			PetEntity petEntity = (PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isSuccess = LuaRef.lua_toboolean(L, 2);
			petEntity.DecryptRouletteEnd(isSuccess);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitBattle(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterBattle(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSyncServerData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ESyncServerDataType v);
			BaseServerData serverData = (BaseServerData)objectTranslator.GetObject(L, 3, typeof(BaseServerData));
			petEntity.OnSyncServerData(v, serverData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsStayType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHeroPetStayType v);
			bool value = petEntity.IsStayType(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetPosToControl(IntPtr L)
	{
		try
		{
			((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetPosToControl();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetHideShowIcon(IntPtr L)
	{
		try
		{
			PetEntity petEntity = (PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool petHideShowIcon = LuaRef.lua_toboolean(L, 2);
			petEntity.SetPetHideShowIcon(petHideShowIcon);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetHideShowIcon(IntPtr L)
	{
		try
		{
			bool petHideShowIcon = ((PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPetHideShowIcon();
			LuaRef.lua_pushboolean(L, petHideShowIcon);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculateEnterPosAndMoveType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<PetEntity>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Action<Vector3>>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
			{
				PetEntity petEntity = (PetEntity)objectTranslator.GetObject(L, 1, typeof(PetEntity));
				objectTranslator.Get(L, 2, out Vector3 val);
				objectTranslator.Get(L, 3, out Vector3 val2);
				PetEntity.CalculateEnterPosAndMoveType(succ: objectTranslator.GetDelegate<Action<Vector3>>(L, 4), fail: objectTranslator.GetDelegate<Action>(L, 5), petEntity: petEntity, enterPosition: val, enterPosOffest: val2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<PetEntity>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Action<Vector3>>(L, 4))
			{
				PetEntity petEntity2 = (PetEntity)objectTranslator.GetObject(L, 1, typeof(PetEntity));
				objectTranslator.Get(L, 2, out Vector3 val3);
				objectTranslator.Get(L, 3, out Vector3 val4);
				PetEntity.CalculateEnterPosAndMoveType(succ: objectTranslator.GetDelegate<Action<Vector3>>(L, 4), petEntity: petEntity2, enterPosition: val3, enterPosOffest: val4);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<PetEntity>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
			{
				PetEntity petEntity3 = (PetEntity)objectTranslator.GetObject(L, 1, typeof(PetEntity));
				objectTranslator.Get(L, 2, out Vector3 val5);
				objectTranslator.Get(L, 3, out Vector3 val6);
				PetEntity.CalculateEnterPosAndMoveType(petEntity3, val5, val6);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PetEntity.CalculateEnterPosAndMoveType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalculateFloatGunReScPos_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Vector3 val);
			Vector3 val2 = PetEntity.CalculateFloatGunReScPos(val);
			objectTranslator.PushUnityEngineVector3(L, val2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindPerfectSkillLocation_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity pet = (PetEntity)objectTranslator.GetObject(L, 1, typeof(PetEntity));
			List<Vector3> points = (List<Vector3>)objectTranslator.GetObject(L, 2, typeof(List<Vector3>));
			bool useTarget = LuaRef.lua_toboolean(L, 3);
			Vector3 val = PetEntity.FindPerfectSkillLocation(pet, points, useTarget, out var disSqr);
			objectTranslator.PushUnityEngineVector3(L, val);
			LuaRef.lua_pushnumber(L, disSqr);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_className(IntPtr L)
	{
		try
		{
			PetEntity petEntity = (PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petEntity.className);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_outLineEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petEntity.m_outLineEffect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isDecryptSuccess(IntPtr L)
	{
		try
		{
			PetEntity petEntity = (PetEntity)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petEntity.isDecryptSuccess);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petEntity.data);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_handler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petEntity.handler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_outLineEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetEntity petEntity = (PetEntity)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EffectPool.EffectHandleRef v);
			petEntity.m_outLineEffect = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetEntity)objectTranslator.FastGetCSObj(L, 1)).data = (PetData)objectTranslator.GetObject(L, 2, typeof(PetData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_handler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PetEntity)objectTranslator.FastGetCSObj(L, 1)).handler = (PetHandler)objectTranslator.GetObject(L, 2, typeof(PetHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
