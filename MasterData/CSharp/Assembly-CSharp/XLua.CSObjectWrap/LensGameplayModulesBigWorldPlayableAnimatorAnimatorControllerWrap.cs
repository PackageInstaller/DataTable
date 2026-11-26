using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPlayableAnimatorAnimatorControllerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AnimatorController);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 12, 5, 5);
		Utils.RegisterFunc(L, -3, "AddLayer", _m_AddLayer);
		Utils.RegisterFunc(L, -3, "GetLayer", _m_GetLayer);
		Utils.RegisterFunc(L, -3, "GetNewLayerName", _m_GetNewLayerName);
		Utils.RegisterFunc(L, -3, "GetNewParameterName", _m_GetNewParameterName);
		Utils.RegisterFunc(L, -3, "AddParameter", _m_AddParameter);
		Utils.RegisterFunc(L, -3, "AddTriggerParameter", _m_AddTriggerParameter);
		Utils.RegisterFunc(L, -3, "RemoveParameter", _m_RemoveParameter);
		Utils.RegisterFunc(L, -3, "GetParameter", _m_GetParameter);
		Utils.RegisterFunc(L, -3, "GetStateSpeed", _m_GetStateSpeed);
		Utils.RegisterFunc(L, -3, "HasStateSpeed", _m_HasStateSpeed);
		Utils.RegisterFunc(L, -3, "AddStateSpeed", _m_AddStateSpeed);
		Utils.RegisterFunc(L, -3, "GetOrCreateBakedMotionDataContainer", _m_GetOrCreateBakedMotionDataContainer);
		Utils.RegisterFunc(L, -2, "layers", _g_get_layers);
		Utils.RegisterFunc(L, -2, "parameters", _g_get_parameters);
		Utils.RegisterFunc(L, -2, "referenceClips", _g_get_referenceClips);
		Utils.RegisterFunc(L, -2, "bakedMotionDataContainer", _g_get_bakedMotionDataContainer);
		Utils.RegisterFunc(L, -2, "animationStateDatas", _g_get_animationStateDatas);
		Utils.RegisterFunc(L, -1, "layers", _s_set_layers);
		Utils.RegisterFunc(L, -1, "parameters", _s_set_parameters);
		Utils.RegisterFunc(L, -1, "referenceClips", _s_set_referenceClips);
		Utils.RegisterFunc(L, -1, "bakedMotionDataContainer", _s_set_bakedMotionDataContainer);
		Utils.RegisterFunc(L, -1, "animationStateDatas", _s_set_animationStateDatas);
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
				AnimatorController o = new AnimatorController();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorController constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				AnimatorControllerLayer o2 = animatorController.AddLayer();
				objectTranslator.Push(L, o2);
				return 1;
			}
			case 4:
				if ((Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<AnimatorControllerLayerBlendingType>(L, 4))
				{
					string layerName = Lua.lua_tostring(L, 2);
					float layerWeight = (float)LuaRef.lua_tonumber(L, 3);
					objectTranslator.Get(L, 4, out AnimatorControllerLayerBlendingType v);
					AnimatorControllerLayer o = animatorController.AddLayer(layerName, layerWeight, v);
					objectTranslator.Push(L, o);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorController.AddLayer!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int layerIndex = LuaRef.xlua_tointeger(L, 2);
				AnimatorControllerLayer layer = animatorController.GetLayer(layerIndex);
				objectTranslator.Push(L, layer);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string layerName = Lua.lua_tostring(L, 2);
				AnimatorControllerLayer layer2 = animatorController.GetLayer(layerName);
				objectTranslator.Push(L, layer2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorController.GetLayer!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNewLayerName(IntPtr L)
	{
		try
		{
			AnimatorController animatorController = (AnimatorController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string layerName = Lua.lua_tostring(L, 2);
			string newLayerName = animatorController.GetNewLayerName(layerName);
			Lua.lua_pushstring(L, newLayerName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNewParameterName(IntPtr L)
	{
		try
		{
			AnimatorController animatorController = (AnimatorController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string parameterName = Lua.lua_tostring(L, 2);
			string newParameterName = animatorController.GetNewParameterName(parameterName);
			Lua.lua_pushstring(L, newParameterName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddParameter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string parameterName = Lua.lua_tostring(L, 2);
				float value = (float)LuaRef.lua_tonumber(L, 3);
				BaseParameter o = animatorController.AddParameter(parameterName, value);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string parameterName2 = Lua.lua_tostring(L, 2);
				int value2 = LuaRef.xlua_tointeger(L, 3);
				BaseParameter o2 = animatorController.AddParameter(parameterName2, value2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				string parameterName3 = Lua.lua_tostring(L, 2);
				bool value3 = LuaRef.lua_toboolean(L, 3);
				bool isTrigger = LuaRef.lua_toboolean(L, 4);
				BaseParameter o3 = animatorController.AddParameter(parameterName3, value3, isTrigger);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string parameterName4 = Lua.lua_tostring(L, 2);
				bool value4 = LuaRef.lua_toboolean(L, 3);
				BaseParameter o4 = animatorController.AddParameter(parameterName4, value4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorController.AddParameter!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTriggerParameter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			string parameterName = Lua.lua_tostring(L, 2);
			bool value = LuaRef.lua_toboolean(L, 3);
			BaseParameter o = animatorController.AddTriggerParameter(parameterName, value);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveParameter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			BaseParameter parameter = (BaseParameter)objectTranslator.GetObject(L, 2, typeof(BaseParameter));
			animatorController.RemoveParameter(parameter);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetParameter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			string parameterName = Lua.lua_tostring(L, 2);
			BaseParameter parameter = animatorController.GetParameter(parameterName);
			objectTranslator.Push(L, parameter);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStateSpeed(IntPtr L)
	{
		try
		{
			AnimatorController animatorController = (AnimatorController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int stateNameHash = LuaRef.xlua_tointeger(L, 2);
				int overrideTypeId = LuaRef.xlua_tointeger(L, 3);
				float stateSpeed = animatorController.GetStateSpeed(stateNameHash, overrideTypeId);
				LuaRef.lua_pushnumber(L, stateSpeed);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName = Lua.lua_tostring(L, 2);
				int overrideTypeId2 = LuaRef.xlua_tointeger(L, 3);
				float stateSpeed2 = animatorController.GetStateSpeed(stateName, overrideTypeId2);
				LuaRef.lua_pushnumber(L, stateSpeed2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorController.GetStateSpeed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasStateSpeed(IntPtr L)
	{
		try
		{
			AnimatorController animatorController = (AnimatorController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int stateNameHash = LuaRef.xlua_tointeger(L, 2);
				bool value = animatorController.HasStateSpeed(stateNameHash);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName = Lua.lua_tostring(L, 2);
				bool value2 = animatorController.HasStateSpeed(stateName);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorController.HasStateSpeed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddStateSpeed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			string stateName = Lua.lua_tostring(L, 2);
			float speed = (float)LuaRef.lua_tonumber(L, 3);
			List<AnimatorController.OverrideAnimationStateData> overrideAnimationStateDatas = (List<AnimatorController.OverrideAnimationStateData>)objectTranslator.GetObject(L, 4, typeof(List<AnimatorController.OverrideAnimationStateData>));
			animatorController.AddStateSpeed(stateName, speed, overrideAnimationStateDatas);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOrCreateBakedMotionDataContainer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BakedMotionDataContainer orCreateBakedMotionDataContainer = ((AnimatorController)objectTranslator.FastGetCSObj(L, 1)).GetOrCreateBakedMotionDataContainer();
			objectTranslator.Push(L, orCreateBakedMotionDataContainer);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_layers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, animatorController.layers);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_parameters(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, animatorController.parameters);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_referenceClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, animatorController.referenceClips);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bakedMotionDataContainer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, animatorController.bakedMotionDataContainer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animationStateDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimatorController animatorController = (AnimatorController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, animatorController.animationStateDatas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_layers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnimatorController)objectTranslator.FastGetCSObj(L, 1)).layers = (List<AnimatorControllerLayer>)objectTranslator.GetObject(L, 2, typeof(List<AnimatorControllerLayer>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_parameters(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnimatorController)objectTranslator.FastGetCSObj(L, 1)).parameters = (List<BaseParameter>)objectTranslator.GetObject(L, 2, typeof(List<BaseParameter>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_referenceClips(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnimatorController)objectTranslator.FastGetCSObj(L, 1)).referenceClips = (List<ReferenceClip>)objectTranslator.GetObject(L, 2, typeof(List<ReferenceClip>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bakedMotionDataContainer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnimatorController)objectTranslator.FastGetCSObj(L, 1)).bakedMotionDataContainer = (BakedMotionDataContainer)objectTranslator.GetObject(L, 2, typeof(BakedMotionDataContainer));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animationStateDatas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AnimatorController)objectTranslator.FastGetCSObj(L, 1)).animationStateDatas = (List<AnimatorController.AnimationStateData>)objectTranslator.GetObject(L, 2, typeof(List<AnimatorController.AnimationStateData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
