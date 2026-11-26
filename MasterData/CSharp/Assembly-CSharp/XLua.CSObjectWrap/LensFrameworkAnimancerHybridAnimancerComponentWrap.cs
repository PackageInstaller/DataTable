using System;
using System.Collections.Generic;
using Lens.Framework.Animancer;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkAnimancerHybridAnimancerComponentWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HybridAnimancerComponent);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 31, 1, 0);
		Utils.RegisterFunc(L, -3, "GatherAnimationClips", _m_GatherAnimationClips);
		Utils.RegisterFunc(L, -3, "PlayController", _m_PlayController);
		Utils.RegisterFunc(L, -3, "CrossFade", _m_CrossFade);
		Utils.RegisterFunc(L, -3, "CrossFadeInFixedTime", _m_CrossFadeInFixedTime);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "PlayInFixedTime", _m_PlayInFixedTime);
		Utils.RegisterFunc(L, -3, "GetBool", _m_GetBool);
		Utils.RegisterFunc(L, -3, "SetBool", _m_SetBool);
		Utils.RegisterFunc(L, -3, "GetFloat", _m_GetFloat);
		Utils.RegisterFunc(L, -3, "SetFloat", _m_SetFloat);
		Utils.RegisterFunc(L, -3, "GetInteger", _m_GetInteger);
		Utils.RegisterFunc(L, -3, "SetInteger", _m_SetInteger);
		Utils.RegisterFunc(L, -3, "SetTrigger", _m_SetTrigger);
		Utils.RegisterFunc(L, -3, "ResetTrigger", _m_ResetTrigger);
		Utils.RegisterFunc(L, -3, "GetParameter", _m_GetParameter);
		Utils.RegisterFunc(L, -3, "GetParameterCount", _m_GetParameterCount);
		Utils.RegisterFunc(L, -3, "IsParameterControlledByCurve", _m_IsParameterControlledByCurve);
		Utils.RegisterFunc(L, -3, "GetLayerWeight", _m_GetLayerWeight);
		Utils.RegisterFunc(L, -3, "SetLayerWeight", _m_SetLayerWeight);
		Utils.RegisterFunc(L, -3, "GetLayerCount", _m_GetLayerCount);
		Utils.RegisterFunc(L, -3, "GetLayerIndex", _m_GetLayerIndex);
		Utils.RegisterFunc(L, -3, "GetLayerName", _m_GetLayerName);
		Utils.RegisterFunc(L, -3, "GetCurrentAnimatorStateInfo", _m_GetCurrentAnimatorStateInfo);
		Utils.RegisterFunc(L, -3, "GetNextAnimatorStateInfo", _m_GetNextAnimatorStateInfo);
		Utils.RegisterFunc(L, -3, "HasState", _m_HasState);
		Utils.RegisterFunc(L, -3, "IsInTransition", _m_IsInTransition);
		Utils.RegisterFunc(L, -3, "GetAnimatorTransitionInfo", _m_GetAnimatorTransitionInfo);
		Utils.RegisterFunc(L, -3, "GetCurrentAnimatorClipInfo", _m_GetCurrentAnimatorClipInfo);
		Utils.RegisterFunc(L, -3, "GetCurrentAnimatorClipInfoCount", _m_GetCurrentAnimatorClipInfoCount);
		Utils.RegisterFunc(L, -3, "GetNextAnimatorClipInfo", _m_GetNextAnimatorClipInfo);
		Utils.RegisterFunc(L, -3, "GetNextAnimatorClipInfoCount", _m_GetNextAnimatorClipInfoCount);
		Utils.RegisterFunc(L, -2, "Controller", _g_get_Controller);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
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
				HybridAnimancerComponent o = new HybridAnimancerComponent();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GatherAnimationClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			ICollection<AnimationClip> clips = (ICollection<AnimationClip>)objectTranslator.GetObject(L, 2, typeof(ICollection<AnimationClip>));
			hybridAnimancerComponent.GatherAnimationClips(clips);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControllerState o = ((HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1)).PlayController();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CrossFade(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int stateNameHash = LuaRef.xlua_tointeger(L, 2);
				float fadeDuration = (float)LuaRef.lua_tonumber(L, 3);
				int layer = LuaRef.xlua_tointeger(L, 4);
				float normalizedTime = (float)LuaRef.lua_tonumber(L, 5);
				hybridAnimancerComponent.CrossFade(stateNameHash, fadeDuration, layer, normalizedTime);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int stateNameHash2 = LuaRef.xlua_tointeger(L, 2);
				float fadeDuration2 = (float)LuaRef.lua_tonumber(L, 3);
				int layer2 = LuaRef.xlua_tointeger(L, 4);
				hybridAnimancerComponent.CrossFade(stateNameHash2, fadeDuration2, layer2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int stateNameHash3 = LuaRef.xlua_tointeger(L, 2);
				float fadeDuration3 = (float)LuaRef.lua_tonumber(L, 3);
				hybridAnimancerComponent.CrossFade(stateNameHash3, fadeDuration3);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int stateNameHash4 = LuaRef.xlua_tointeger(L, 2);
				hybridAnimancerComponent.CrossFade(stateNameHash4);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName = Lua.lua_tostring(L, 2);
				float fadeDuration4 = (float)LuaRef.lua_tonumber(L, 3);
				int layer3 = LuaRef.xlua_tointeger(L, 4);
				float normalizedTime2 = (float)LuaRef.lua_tonumber(L, 5);
				AnimancerState o = hybridAnimancerComponent.CrossFade(stateName, fadeDuration4, layer3, normalizedTime2);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				float fadeDuration5 = (float)LuaRef.lua_tonumber(L, 3);
				int layer4 = LuaRef.xlua_tointeger(L, 4);
				AnimancerState o2 = hybridAnimancerComponent.CrossFade(stateName2, fadeDuration5, layer4);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				float fadeDuration6 = (float)LuaRef.lua_tonumber(L, 3);
				AnimancerState o3 = hybridAnimancerComponent.CrossFade(stateName3, fadeDuration6);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName4 = Lua.lua_tostring(L, 2);
				AnimancerState o4 = hybridAnimancerComponent.CrossFade(stateName4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.CrossFade!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CrossFadeInFixedTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int stateNameHash = LuaRef.xlua_tointeger(L, 2);
				float fadeDuration = (float)LuaRef.lua_tonumber(L, 3);
				int layer = LuaRef.xlua_tointeger(L, 4);
				float fixedTime = (float)LuaRef.lua_tonumber(L, 5);
				hybridAnimancerComponent.CrossFadeInFixedTime(stateNameHash, fadeDuration, layer, fixedTime);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int stateNameHash2 = LuaRef.xlua_tointeger(L, 2);
				float fadeDuration2 = (float)LuaRef.lua_tonumber(L, 3);
				int layer2 = LuaRef.xlua_tointeger(L, 4);
				hybridAnimancerComponent.CrossFadeInFixedTime(stateNameHash2, fadeDuration2, layer2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int stateNameHash3 = LuaRef.xlua_tointeger(L, 2);
				float fadeDuration3 = (float)LuaRef.lua_tonumber(L, 3);
				hybridAnimancerComponent.CrossFadeInFixedTime(stateNameHash3, fadeDuration3);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int stateNameHash4 = LuaRef.xlua_tointeger(L, 2);
				hybridAnimancerComponent.CrossFadeInFixedTime(stateNameHash4);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				string stateName = Lua.lua_tostring(L, 2);
				float fadeDuration4 = (float)LuaRef.lua_tonumber(L, 3);
				int layer3 = LuaRef.xlua_tointeger(L, 4);
				float fixedTime2 = (float)LuaRef.lua_tonumber(L, 5);
				AnimancerState o = hybridAnimancerComponent.CrossFadeInFixedTime(stateName, fadeDuration4, layer3, fixedTime2);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				float fadeDuration5 = (float)LuaRef.lua_tonumber(L, 3);
				int layer4 = LuaRef.xlua_tointeger(L, 4);
				AnimancerState o2 = hybridAnimancerComponent.CrossFadeInFixedTime(stateName2, fadeDuration5, layer4);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				float fadeDuration6 = (float)LuaRef.lua_tonumber(L, 3);
				AnimancerState o3 = hybridAnimancerComponent.CrossFadeInFixedTime(stateName3, fadeDuration6);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName4 = Lua.lua_tostring(L, 2);
				AnimancerState o4 = hybridAnimancerComponent.CrossFadeInFixedTime(stateName4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.CrossFadeInFixedTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int stateNameHash = LuaRef.xlua_tointeger(L, 2);
				int layer = LuaRef.xlua_tointeger(L, 3);
				float normalizedTime = (float)LuaRef.lua_tonumber(L, 4);
				hybridAnimancerComponent.Play(stateNameHash, layer, normalizedTime);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int stateNameHash2 = LuaRef.xlua_tointeger(L, 2);
				int layer2 = LuaRef.xlua_tointeger(L, 3);
				hybridAnimancerComponent.Play(stateNameHash2, layer2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int stateNameHash3 = LuaRef.xlua_tointeger(L, 2);
				hybridAnimancerComponent.Play(stateNameHash3);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layer3 = LuaRef.xlua_tointeger(L, 3);
				float normalizedTime2 = (float)LuaRef.lua_tonumber(L, 4);
				AnimancerState o = hybridAnimancerComponent.Play(stateName, layer3, normalizedTime2);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layer4 = LuaRef.xlua_tointeger(L, 3);
				AnimancerState o2 = hybridAnimancerComponent.Play(stateName2, layer4);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				AnimancerState o3 = hybridAnimancerComponent.Play(stateName3);
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.Play!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayInFixedTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int stateNameHash = LuaRef.xlua_tointeger(L, 2);
				int layer = LuaRef.xlua_tointeger(L, 3);
				float fixedTime = (float)LuaRef.lua_tonumber(L, 4);
				hybridAnimancerComponent.PlayInFixedTime(stateNameHash, layer, fixedTime);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int stateNameHash2 = LuaRef.xlua_tointeger(L, 2);
				int layer2 = LuaRef.xlua_tointeger(L, 3);
				hybridAnimancerComponent.PlayInFixedTime(stateNameHash2, layer2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int stateNameHash3 = LuaRef.xlua_tointeger(L, 2);
				hybridAnimancerComponent.PlayInFixedTime(stateNameHash3);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int layer3 = LuaRef.xlua_tointeger(L, 3);
				float fixedTime2 = (float)LuaRef.lua_tonumber(L, 4);
				AnimancerState o = hybridAnimancerComponent.PlayInFixedTime(stateName, layer3, fixedTime2);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int layer4 = LuaRef.xlua_tointeger(L, 3);
				AnimancerState o2 = hybridAnimancerComponent.PlayInFixedTime(stateName2, layer4);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName3 = Lua.lua_tostring(L, 2);
				AnimancerState o3 = hybridAnimancerComponent.PlayInFixedTime(stateName3);
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.PlayInFixedTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBool(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				bool value = hybridAnimancerComponent.GetBool(id);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name = Lua.lua_tostring(L, 2);
				bool value2 = hybridAnimancerComponent.GetBool(name);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetBool!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBool(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				bool value = LuaRef.lua_toboolean(L, 3);
				hybridAnimancerComponent.SetBool(id, value);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				bool value2 = LuaRef.lua_toboolean(L, 3);
				hybridAnimancerComponent.SetBool(name, value2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.SetBool!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFloat(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				float num2 = hybridAnimancerComponent.GetFloat(id);
				LuaRef.lua_pushnumber(L, num2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name = Lua.lua_tostring(L, 2);
				float num3 = hybridAnimancerComponent.GetFloat(name);
				LuaRef.lua_pushnumber(L, num3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFloat(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				float value = (float)LuaRef.lua_tonumber(L, 3);
				hybridAnimancerComponent.SetFloat(id, value);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				float value2 = (float)LuaRef.lua_tonumber(L, 3);
				hybridAnimancerComponent.SetFloat(name, value2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.SetFloat!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInteger(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				int integer = hybridAnimancerComponent.GetInteger(id);
				LuaRef.xlua_pushinteger(L, integer);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name = Lua.lua_tostring(L, 2);
				int integer2 = hybridAnimancerComponent.GetInteger(name);
				LuaRef.xlua_pushinteger(L, integer2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetInteger!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInteger(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				int value = LuaRef.xlua_tointeger(L, 3);
				hybridAnimancerComponent.SetInteger(id, value);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				int value2 = LuaRef.xlua_tointeger(L, 3);
				hybridAnimancerComponent.SetInteger(name, value2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.SetInteger!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTrigger(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int trigger = LuaRef.xlua_tointeger(L, 2);
				hybridAnimancerComponent.SetTrigger(trigger);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string trigger2 = Lua.lua_tostring(L, 2);
				hybridAnimancerComponent.SetTrigger(trigger2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.SetTrigger!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetTrigger(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				hybridAnimancerComponent.ResetTrigger(id);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name = Lua.lua_tostring(L, 2);
				hybridAnimancerComponent.ResetTrigger(name);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.ResetTrigger!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetParameter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			AnimatorControllerParameter parameter = hybridAnimancerComponent.GetParameter(index);
			objectTranslator.Push(L, parameter);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetParameterCount(IntPtr L)
	{
		try
		{
			int parameterCount = ((HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetParameterCount();
			LuaRef.xlua_pushinteger(L, parameterCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsParameterControlledByCurve(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int id = LuaRef.xlua_tointeger(L, 2);
				bool value = hybridAnimancerComponent.IsParameterControlledByCurve(id);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name = Lua.lua_tostring(L, 2);
				bool value2 = hybridAnimancerComponent.IsParameterControlledByCurve(name);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.IsParameterControlledByCurve!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLayerWeight(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			float layerWeight = hybridAnimancerComponent.GetLayerWeight(layerIndex);
			LuaRef.lua_pushnumber(L, layerWeight);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLayerWeight(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			float weight = (float)LuaRef.lua_tonumber(L, 3);
			hybridAnimancerComponent.SetLayerWeight(layerIndex, weight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLayerCount(IntPtr L)
	{
		try
		{
			int layerCount = ((HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLayerCount();
			LuaRef.xlua_pushinteger(L, layerCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLayerIndex(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string layerName = Lua.lua_tostring(L, 2);
			int layerIndex = hybridAnimancerComponent.GetLayerIndex(layerName);
			LuaRef.xlua_pushinteger(L, layerIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLayerName(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			string layerName = hybridAnimancerComponent.GetLayerName(layerIndex);
			Lua.lua_pushstring(L, layerName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentAnimatorStateInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int layerIndex = LuaRef.xlua_tointeger(L, 2);
				AnimatorStateInfo currentAnimatorStateInfo = hybridAnimancerComponent.GetCurrentAnimatorStateInfo(layerIndex);
				objectTranslator.Push(L, currentAnimatorStateInfo);
				return 1;
			}
			if (num == 1)
			{
				AnimatorStateInfo currentAnimatorStateInfo2 = hybridAnimancerComponent.GetCurrentAnimatorStateInfo();
				objectTranslator.Push(L, currentAnimatorStateInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetCurrentAnimatorStateInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNextAnimatorStateInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int layerIndex = LuaRef.xlua_tointeger(L, 2);
				AnimatorStateInfo nextAnimatorStateInfo = hybridAnimancerComponent.GetNextAnimatorStateInfo(layerIndex);
				objectTranslator.Push(L, nextAnimatorStateInfo);
				return 1;
			}
			if (num == 1)
			{
				AnimatorStateInfo nextAnimatorStateInfo2 = hybridAnimancerComponent.GetNextAnimatorStateInfo();
				objectTranslator.Push(L, nextAnimatorStateInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetNextAnimatorStateInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasState(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int layerIndex = LuaRef.xlua_tointeger(L, 2);
			int stateID = LuaRef.xlua_tointeger(L, 3);
			bool value = hybridAnimancerComponent.HasState(layerIndex, stateID);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInTransition(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int layerIndex = LuaRef.xlua_tointeger(L, 2);
				bool value = hybridAnimancerComponent.IsInTransition(layerIndex);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = hybridAnimancerComponent.IsInTransition();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.IsInTransition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnimatorTransitionInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int layerIndex = LuaRef.xlua_tointeger(L, 2);
				AnimatorTransitionInfo animatorTransitionInfo = hybridAnimancerComponent.GetAnimatorTransitionInfo(layerIndex);
				objectTranslator.Push(L, animatorTransitionInfo);
				return 1;
			}
			if (num == 1)
			{
				AnimatorTransitionInfo animatorTransitionInfo2 = hybridAnimancerComponent.GetAnimatorTransitionInfo();
				objectTranslator.Push(L, animatorTransitionInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetAnimatorTransitionInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentAnimatorClipInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int layerIndex = LuaRef.xlua_tointeger(L, 2);
				AnimatorClipInfo[] currentAnimatorClipInfo = hybridAnimancerComponent.GetCurrentAnimatorClipInfo(layerIndex);
				objectTranslator.Push(L, currentAnimatorClipInfo);
				return 1;
			}
			switch (num)
			{
			case 1:
			{
				AnimatorClipInfo[] currentAnimatorClipInfo2 = hybridAnimancerComponent.GetCurrentAnimatorClipInfo();
				objectTranslator.Push(L, currentAnimatorClipInfo2);
				return 1;
			}
			case 3:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<AnimatorClipInfo>>(L, 3))
				{
					int layerIndex2 = LuaRef.xlua_tointeger(L, 2);
					List<AnimatorClipInfo> clips = (List<AnimatorClipInfo>)objectTranslator.GetObject(L, 3, typeof(List<AnimatorClipInfo>));
					hybridAnimancerComponent.GetCurrentAnimatorClipInfo(layerIndex2, clips);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetCurrentAnimatorClipInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentAnimatorClipInfoCount(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int layerIndex = LuaRef.xlua_tointeger(L, 2);
				int currentAnimatorClipInfoCount = hybridAnimancerComponent.GetCurrentAnimatorClipInfoCount(layerIndex);
				LuaRef.xlua_pushinteger(L, currentAnimatorClipInfoCount);
				return 1;
			}
			if (num == 1)
			{
				int currentAnimatorClipInfoCount2 = hybridAnimancerComponent.GetCurrentAnimatorClipInfoCount();
				LuaRef.xlua_pushinteger(L, currentAnimatorClipInfoCount2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetCurrentAnimatorClipInfoCount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNextAnimatorClipInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int layerIndex = LuaRef.xlua_tointeger(L, 2);
				AnimatorClipInfo[] nextAnimatorClipInfo = hybridAnimancerComponent.GetNextAnimatorClipInfo(layerIndex);
				objectTranslator.Push(L, nextAnimatorClipInfo);
				return 1;
			}
			switch (num)
			{
			case 1:
			{
				AnimatorClipInfo[] nextAnimatorClipInfo2 = hybridAnimancerComponent.GetNextAnimatorClipInfo();
				objectTranslator.Push(L, nextAnimatorClipInfo2);
				return 1;
			}
			case 3:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<AnimatorClipInfo>>(L, 3))
				{
					int layerIndex2 = LuaRef.xlua_tointeger(L, 2);
					List<AnimatorClipInfo> clips = (List<AnimatorClipInfo>)objectTranslator.GetObject(L, 3, typeof(List<AnimatorClipInfo>));
					hybridAnimancerComponent.GetNextAnimatorClipInfo(layerIndex2, clips);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetNextAnimatorClipInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNextAnimatorClipInfoCount(IntPtr L)
	{
		try
		{
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int layerIndex = LuaRef.xlua_tointeger(L, 2);
				int nextAnimatorClipInfoCount = hybridAnimancerComponent.GetNextAnimatorClipInfoCount(layerIndex);
				LuaRef.xlua_pushinteger(L, nextAnimatorClipInfoCount);
				return 1;
			}
			if (num == 1)
			{
				int nextAnimatorClipInfoCount2 = hybridAnimancerComponent.GetNextAnimatorClipInfoCount();
				LuaRef.xlua_pushinteger(L, nextAnimatorClipInfoCount2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.HybridAnimancerComponent.GetNextAnimatorClipInfoCount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Controller(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HybridAnimancerComponent hybridAnimancerComponent = (HybridAnimancerComponent)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, hybridAnimancerComponent.Controller);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
