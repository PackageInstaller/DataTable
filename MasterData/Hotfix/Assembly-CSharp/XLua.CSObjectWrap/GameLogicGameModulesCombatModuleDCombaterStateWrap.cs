using System;
using GameLogic.GameModules.CombatModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameLogicGameModulesCombatModuleDCombaterStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DCombaterState);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 49, 4, 0);
		Utils.RegisterFunc(L, -3, "Bind", _m_Bind);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "ExecuteScript", _m_ExecuteScript);
		Utils.RegisterFunc(L, -3, "ExecuteScriptString", _m_ExecuteScriptString);
		Utils.RegisterFunc(L, -3, "HasAide", _m_HasAide);
		Utils.RegisterFunc(L, -3, "PlayCameraEffect", _m_PlayCameraEffect);
		Utils.RegisterFunc(L, -3, "AddBuffToAides", _m_AddBuffToAides);
		Utils.RegisterFunc(L, -3, "GetCombater", _m_GetCombater);
		Utils.RegisterFunc(L, -3, "ChangeLayer", _m_ChangeLayer);
		Utils.RegisterFunc(L, -3, "ChangeApperanceLayer", _m_ChangeApperanceLayer);
		Utils.RegisterFunc(L, -3, "SetCombaterVisible", _m_SetCombaterVisible);
		Utils.RegisterFunc(L, -3, "GetCharacterID", _m_GetCharacterID);
		Utils.RegisterFunc(L, -3, "ChangeCameraPathLag", _m_ChangeCameraPathLag);
		Utils.RegisterFunc(L, -3, "DisableCameraShake", _m_DisableCameraShake);
		Utils.RegisterFunc(L, -3, "InvokeDaemonSkill", _m_InvokeDaemonSkill);
		Utils.RegisterFunc(L, -3, "StartTutorial", _m_StartTutorial);
		Utils.RegisterFunc(L, -3, "DisableLevelUI", _m_DisableLevelUI);
		Utils.RegisterFunc(L, -3, "CamRouter_lag", _m_CamRouter_lag);
		Utils.RegisterFunc(L, -3, "CamRouter_lagRestore", _m_CamRouter_lagRestore);
		Utils.RegisterFunc(L, -3, "CamRouter_offset", _m_CamRouter_offset);
		Utils.RegisterFunc(L, -3, "CamRouter_offsetRestore", _m_CamRouter_offsetRestore);
		Utils.RegisterFunc(L, -3, "CamRouter_posSmooth", _m_CamRouter_posSmooth);
		Utils.RegisterFunc(L, -3, "CamRouter_posSmoothRestore", _m_CamRouter_posSmoothRestore);
		Utils.RegisterFunc(L, -3, "CamRouter_rotSmooth", _m_CamRouter_rotSmooth);
		Utils.RegisterFunc(L, -3, "CamRouter_rotSmoothRestore", _m_CamRouter_rotSmoothRestore);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_011MaxCharFov", _m_CamRouterSchema_011MaxCharFov);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_011MaxCharFovRestore", _m_CamRouterSchema_011MaxCharFovRestore);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_011PlayerMonsterCenterRatio", _m_CamRouterSchema_011PlayerMonsterCenterRatio);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_011PlayerMonsterCenterRatioRestore", _m_CamRouterSchema_011PlayerMonsterCenterRatioRestore);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_011MaxRotate", _m_CamRouterSchema_011MaxRotate);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_011MaxRotateRestore", _m_CamRouterSchema_011MaxRotateRestore);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_011SetRotate", _m_CamRouterSchema_011SetRotate);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_011Enable", _m_CamRouterSchema_011Enable);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_011NotUse006", _m_CamRouterSchema_011NotUse006);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010MaxRotate", _m_CamRouterSchema_010MaxRotate);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010MaxRotateRestore", _m_CamRouterSchema_010MaxRotateRestore);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010VPERY", _m_CamRouterSchema_010VPERY);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010VPERYRestore", _m_CamRouterSchema_010VPERYRestore);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010VPERX", _m_CamRouterSchema_010VPERX);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010VPERXRestore", _m_CamRouterSchema_010VPERXRestore);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010MPLC", _m_CamRouterSchema_010MPLC);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010MPLCRestore", _m_CamRouterSchema_010MPLCRestore);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010EnableRotate", _m_CamRouterSchema_010EnableRotate);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_010Enable", _m_CamRouterSchema_010Enable);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_012Enable", _m_CamRouterSchema_012Enable);
		Utils.RegisterFunc(L, -3, "CamRouterSchema_getNowCameraScheme", _m_CamRouterSchema_getNowCameraScheme);
		Utils.RegisterFunc(L, -3, "ChangeSceneCameraLayer", _m_ChangeSceneCameraLayer);
		Utils.RegisterFunc(L, -3, "ChangeWatchOnMoveAction", _m_ChangeWatchOnMoveAction);
		Utils.RegisterFunc(L, -2, "Priority", _g_get_Priority);
		Utils.RegisterFunc(L, -2, "Type", _g_get_Type);
		Utils.RegisterFunc(L, -2, "Core", _g_get_Core);
		Utils.RegisterFunc(L, -2, "CanFinish", _g_get_CanFinish);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "GameLogic.GameModules.CombatModule.DCombaterState does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Bind(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterState dCombaterState = (DCombaterState)objectTranslator.FastGetCSObj(L, 1);
			DCombatCore core = (DCombatCore)objectTranslator.GetObject(L, 2, typeof(DCombatCore));
			dCombaterState.Bind(core);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterState dCombaterState = (DCombaterState)objectTranslator.FastGetCSObj(L, 1);
			float deltaTime_ori = (float)Lua.lua_tonumber(L, 2);
			float deltaTime_scaled = (float)Lua.lua_tonumber(L, 3);
			DCombatDefine.State state = dCombaterState.Update(deltaTime_ori, deltaTime_scaled);
			objectTranslator.Push(L, state);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExecuteScript(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string scriptName = Lua.lua_tostring(L, 2);
			string funcName = Lua.lua_tostring(L, 3);
			state.ExecuteScript(scriptName, funcName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExecuteScriptString(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string scriptName = Lua.lua_tostring(L, 2);
			string funcName = Lua.lua_tostring(L, 3);
			string str = state.ExecuteScriptString(scriptName, funcName);
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasAide(IntPtr L)
	{
		try
		{
			bool value = ((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasAide();
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayCameraEffect(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string effectPath = Lua.lua_tostring(L, 2);
			string alias = Lua.lua_tostring(L, 3);
			state.PlayCameraEffect(effectPath, alias);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddBuffToAides(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buffID = Lua.xlua_tointeger(L, 2);
			float life = (float)Lua.lua_tonumber(L, 3);
			state.AddBuffToAides(buffID, life);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCombater(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater combater = ((DCombaterState)objectTranslator.FastGetCSObj(L, 1)).GetCombater();
			objectTranslator.Push(L, combater);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeLayer(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string layer = Lua.lua_tostring(L, 2);
			state.ChangeLayer(layer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeApperanceLayer(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string layer = Lua.lua_tostring(L, 2);
			state.ChangeApperanceLayer(layer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCombaterVisible(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool is_visible = Lua.lua_toboolean(L, 2);
			state.SetCombaterVisible(is_visible);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharacterID(IntPtr L)
	{
		try
		{
			int characterID = ((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCharacterID();
			Lua.xlua_pushinteger(L, characterID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeCameraPathLag(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float lag = (float)Lua.lua_tonumber(L, 2);
			float smooth = (float)Lua.lua_tonumber(L, 3);
			float time = (float)Lua.lua_tonumber(L, 4);
			state.ChangeCameraPathLag(lag, smooth, time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisableCameraShake(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float time = (float)Lua.lua_tonumber(L, 2);
			state.DisableCameraShake(time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeDaemonSkill(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = Lua.xlua_tointeger(L, 2);
			state.InvokeDaemonSkill(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartTutorial(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = Lua.xlua_tointeger(L, 2);
			state.StartTutorial(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisableLevelUI(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool value = Lua.lua_toboolean(L, 2);
			state.DisableLevelUI(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouter_lag(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouter_lag(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouter_lagRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouter_lagRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouter_offset(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float x = (float)Lua.lua_tonumber(L, 2);
			float y = (float)Lua.lua_tonumber(L, 3);
			float z = (float)Lua.lua_tonumber(L, 4);
			state.CamRouter_offset(x, y, z);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouter_offsetRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouter_offsetRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouter_posSmooth(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouter_posSmooth(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouter_posSmoothRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouter_posSmoothRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouter_rotSmooth(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouter_rotSmooth(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouter_rotSmoothRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouter_rotSmoothRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_011MaxCharFov(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouterSchema_011MaxCharFov(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_011MaxCharFovRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouterSchema_011MaxCharFovRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_011PlayerMonsterCenterRatio(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouterSchema_011PlayerMonsterCenterRatio(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_011PlayerMonsterCenterRatioRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouterSchema_011PlayerMonsterCenterRatioRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_011MaxRotate(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouterSchema_011MaxRotate(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_011MaxRotateRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouterSchema_011MaxRotateRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_011SetRotate(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = Lua.lua_toboolean(L, 2);
			state.CamRouterSchema_011SetRotate(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_011Enable(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = Lua.lua_toboolean(L, 2);
			state.CamRouterSchema_011Enable(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_011NotUse006(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool notUse = Lua.lua_toboolean(L, 2);
			state.CamRouterSchema_011NotUse006(notUse);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010MaxRotate(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouterSchema_010MaxRotate(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010MaxRotateRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouterSchema_010MaxRotateRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010VPERY(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouterSchema_010VPERY(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010VPERYRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouterSchema_010VPERYRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010VPERX(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouterSchema_010VPERX(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010VPERXRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouterSchema_010VPERXRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010MPLC(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)Lua.lua_tonumber(L, 2);
			state.CamRouterSchema_010MPLC(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010MPLCRestore(IntPtr L)
	{
		try
		{
			((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouterSchema_010MPLCRestore();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010EnableRotate(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = Lua.lua_toboolean(L, 2);
			state.CamRouterSchema_010EnableRotate(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_010Enable(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = Lua.lua_toboolean(L, 2);
			state.CamRouterSchema_010Enable(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_012Enable(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = Lua.lua_toboolean(L, 2);
			state.CamRouterSchema_012Enable(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CamRouterSchema_getNowCameraScheme(IntPtr L)
	{
		try
		{
			int value = ((DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CamRouterSchema_getNowCameraScheme();
			Lua.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeSceneCameraLayer(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string addLayerStr = Lua.lua_tostring(L, 2);
			string removeLayerStr = Lua.lua_tostring(L, 3);
			state.ChangeSceneCameraLayer(addLayerStr, removeLayerStr);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeWatchOnMoveAction(IntPtr L)
	{
		try
		{
			DCombaterState state = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float minDist = (float)Lua.lua_tonumber(L, 2);
			float maxDist = (float)Lua.lua_tonumber(L, 3);
			int leftOdd = Lua.xlua_tointeger(L, 4);
			int rightOdd = Lua.xlua_tointeger(L, 5);
			int forwardOdd = Lua.xlua_tointeger(L, 6);
			int backOdd = Lua.xlua_tointeger(L, 7);
			state.ChangeWatchOnMoveAction(minDist, maxDist, leftOdd, rightOdd, forwardOdd, backOdd);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Priority(IntPtr L)
	{
		try
		{
			DCombaterState dCombaterState = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombaterState.Priority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Type(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterState dCombaterState = (DCombaterState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombaterState.Type);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Core(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterState dCombaterState = (DCombaterState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombaterState.Core);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanFinish(IntPtr L)
	{
		try
		{
			DCombaterState dCombaterState = (DCombaterState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombaterState.CanFinish);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
