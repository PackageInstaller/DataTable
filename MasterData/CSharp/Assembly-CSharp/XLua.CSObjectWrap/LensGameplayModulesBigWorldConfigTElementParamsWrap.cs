using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldConfigTElementParamsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TElementParams);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 31, 28);
		Utils.RegisterFunc(L, -3, "CollectElementEffect", _m_CollectElementEffect);
		Utils.RegisterFunc(L, -3, "RemapToClone", _m_RemapToClone);
		Utils.RegisterFunc(L, -3, "CollectReferencedElements", _m_CollectReferencedElements);
		Utils.RegisterFunc(L, -3, "GetDirectlyUsedElements", _m_GetDirectlyUsedElements);
		Utils.RegisterFunc(L, -3, "CheckValid", _m_CheckValid);
		Utils.RegisterFunc(L, -3, "ConvertSimplePath", _m_ConvertSimplePath);
		Utils.RegisterFunc(L, -3, "ComparePath", _m_ComparePath);
		Utils.RegisterFunc(L, -2, "EElementType", _g_get_EElementType);
		Utils.RegisterFunc(L, -2, "elementType", _g_get_elementType);
		Utils.RegisterFunc(L, -2, "RuntimeType", _g_get_RuntimeType);
		Utils.RegisterFunc(L, -2, "elementConfigId", _g_get_elementConfigId);
		Utils.RegisterFunc(L, -2, "elementName", _g_get_elementName);
		Utils.RegisterFunc(L, -2, "describe", _g_get_describe);
		Utils.RegisterFunc(L, -2, "types", _g_get_types);
		Utils.RegisterFunc(L, -2, "combineType", _g_get_combineType);
		Utils.RegisterFunc(L, -2, "combineNumber", _g_get_combineNumber);
		Utils.RegisterFunc(L, -2, "stateType", _g_get_stateType);
		Utils.RegisterFunc(L, -2, "isLasting", _g_get_isLasting);
		Utils.RegisterFunc(L, -2, "mutuallyExclusiveId", _g_get_mutuallyExclusiveId);
		Utils.RegisterFunc(L, -2, "autoGenerateTags", _g_get_autoGenerateTags);
		Utils.RegisterFunc(L, -2, "exitBattleClear", _g_get_exitBattleClear);
		Utils.RegisterFunc(L, -2, "elementIndex", _g_get_elementIndex);
		Utils.RegisterFunc(L, -2, "clearType", _g_get_clearType);
		Utils.RegisterFunc(L, -2, "executeTargetType", _g_get_executeTargetType);
		Utils.RegisterFunc(L, -2, "cancelWithTags", _g_get_cancelWithTags);
		Utils.RegisterFunc(L, -2, "affectedEntityType", _g_get_affectedEntityType);
		Utils.RegisterFunc(L, -2, "affectedEntityTypeData", _g_get_affectedEntityTypeData);
		Utils.RegisterFunc(L, -2, "customVector3s", _g_get_customVector3s);
		Utils.RegisterFunc(L, -2, "inheritType", _g_get_inheritType);
		Utils.RegisterFunc(L, -2, "baseIntParams", _g_get_baseIntParams);
		Utils.RegisterFunc(L, -2, "functionParams", _g_get_functionParams);
		Utils.RegisterFunc(L, -2, "formulaParams", _g_get_formulaParams);
		Utils.RegisterFunc(L, -2, "baseEffectParams", _g_get_baseEffectParams);
		Utils.RegisterFunc(L, -2, "areaType", _g_get_areaType);
		Utils.RegisterFunc(L, -2, "maxCount", _g_get_maxCount);
		Utils.RegisterFunc(L, -2, "snapshot", _g_get_snapshot);
		Utils.RegisterFunc(L, -2, "kiBoApplyType", _g_get_kiBoApplyType);
		Utils.RegisterFunc(L, -2, "groupGuid", _g_get_groupGuid);
		Utils.RegisterFunc(L, -1, "elementConfigId", _s_set_elementConfigId);
		Utils.RegisterFunc(L, -1, "elementName", _s_set_elementName);
		Utils.RegisterFunc(L, -1, "describe", _s_set_describe);
		Utils.RegisterFunc(L, -1, "types", _s_set_types);
		Utils.RegisterFunc(L, -1, "combineType", _s_set_combineType);
		Utils.RegisterFunc(L, -1, "combineNumber", _s_set_combineNumber);
		Utils.RegisterFunc(L, -1, "stateType", _s_set_stateType);
		Utils.RegisterFunc(L, -1, "isLasting", _s_set_isLasting);
		Utils.RegisterFunc(L, -1, "mutuallyExclusiveId", _s_set_mutuallyExclusiveId);
		Utils.RegisterFunc(L, -1, "autoGenerateTags", _s_set_autoGenerateTags);
		Utils.RegisterFunc(L, -1, "exitBattleClear", _s_set_exitBattleClear);
		Utils.RegisterFunc(L, -1, "elementIndex", _s_set_elementIndex);
		Utils.RegisterFunc(L, -1, "clearType", _s_set_clearType);
		Utils.RegisterFunc(L, -1, "executeTargetType", _s_set_executeTargetType);
		Utils.RegisterFunc(L, -1, "cancelWithTags", _s_set_cancelWithTags);
		Utils.RegisterFunc(L, -1, "affectedEntityType", _s_set_affectedEntityType);
		Utils.RegisterFunc(L, -1, "affectedEntityTypeData", _s_set_affectedEntityTypeData);
		Utils.RegisterFunc(L, -1, "customVector3s", _s_set_customVector3s);
		Utils.RegisterFunc(L, -1, "inheritType", _s_set_inheritType);
		Utils.RegisterFunc(L, -1, "baseIntParams", _s_set_baseIntParams);
		Utils.RegisterFunc(L, -1, "functionParams", _s_set_functionParams);
		Utils.RegisterFunc(L, -1, "formulaParams", _s_set_formulaParams);
		Utils.RegisterFunc(L, -1, "baseEffectParams", _s_set_baseEffectParams);
		Utils.RegisterFunc(L, -1, "areaType", _s_set_areaType);
		Utils.RegisterFunc(L, -1, "maxCount", _s_set_maxCount);
		Utils.RegisterFunc(L, -1, "snapshot", _s_set_snapshot);
		Utils.RegisterFunc(L, -1, "kiBoApplyType", _s_set_kiBoApplyType);
		Utils.RegisterFunc(L, -1, "groupGuid", _s_set_groupGuid);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Modules.BigWorld.Config.TElementParams does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CollectElementEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			HashSet<string> effectList = (HashSet<string>)objectTranslator.GetObject(L, 2, typeof(HashSet<string>));
			int unitId = LuaRef.xlua_tointeger(L, 3);
			tElementParams.CollectElementEffect(effectList, unitId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemapToClone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<TElementParams, TElementParams> original2CloneMap = (Dictionary<TElementParams, TElementParams>)objectTranslator.GetObject(L, 2, typeof(Dictionary<TElementParams, TElementParams>));
			tElementParams.RemapToClone(original2CloneMap);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CollectReferencedElements(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			HashSet<TElementParams> referencedElements = (HashSet<TElementParams>)objectTranslator.GetObject(L, 2, typeof(HashSet<TElementParams>));
			tElementParams.CollectReferencedElements(referencedElements);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDirectlyUsedElements(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TElementParams> directlyUsedElements = ((TElementParams)objectTranslator.FastGetCSObj(L, 1)).GetDirectlyUsedElements();
			objectTranslator.Push(L, directlyUsedElements);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckValid(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckValid();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConvertSimplePath(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ConvertSimplePath();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ComparePath(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string oldPath = Lua.lua_tostring(L, 2);
			string newPath = Lua.lua_tostring(L, 3);
			tElementParams.ComparePath(ref oldPath, ref newPath);
			Lua.lua_pushstring(L, oldPath);
			Lua.lua_pushstring(L, newPath);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EElementType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.EElementType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.elementType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RuntimeType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.RuntimeType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementConfigId(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, tElementParams.elementConfigId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementName(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, tElementParams.elementName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_describe(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, tElementParams.describe);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_types(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.types);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_combineType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.combineType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_combineNumber(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, tElementParams.combineNumber);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateType(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, tElementParams.stateType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLasting(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, tElementParams.isLasting);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mutuallyExclusiveId(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, tElementParams.mutuallyExclusiveId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoGenerateTags(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, tElementParams.autoGenerateTags);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_exitBattleClear(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, tElementParams.exitBattleClear);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementIndex(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, tElementParams.elementIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clearType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.clearType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_executeTargetType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.executeTargetType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cancelWithTags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.cancelWithTags);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_affectedEntityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.affectedEntityType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_affectedEntityTypeData(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, tElementParams.affectedEntityTypeData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_customVector3s(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.customVector3s);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inheritType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.inheritType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseIntParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.baseIntParams);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_functionParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.functionParams);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_formulaParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.formulaParams);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseEffectParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.baseEffectParams);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_areaType(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, tElementParams.areaType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxCount(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, tElementParams.maxCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_snapshot(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, tElementParams.snapshot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiBoApplyType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tElementParams.kiBoApplyType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groupGuid(IntPtr L)
	{
		try
		{
			TElementParams tElementParams = (TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, tElementParams.groupGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementConfigId(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).elementConfigId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementName(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).elementName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_describe(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).describe = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_types(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TElementParams)objectTranslator.FastGetCSObj(L, 1)).types = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_combineType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECombineType v);
			tElementParams.combineType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_combineNumber(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).combineNumber = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stateType(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stateType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isLasting(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isLasting = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mutuallyExclusiveId(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mutuallyExclusiveId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoGenerateTags(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoGenerateTags = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_exitBattleClear(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).exitBattleClear = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementIndex(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).elementIndex = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clearType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementClearType v);
			tElementParams.clearType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_executeTargetType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EExecuteTargetType v);
			tElementParams.executeTargetType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cancelWithTags(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TElementParams)objectTranslator.FastGetCSObj(L, 1)).cancelWithTags = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_affectedEntityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EEntityTypeFilter v);
			tElementParams.affectedEntityType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_affectedEntityTypeData(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).affectedEntityTypeData = LuaRef.lua_toint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_customVector3s(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TElementParams)objectTranslator.FastGetCSObj(L, 1)).customVector3s = (List<MyVector3>)objectTranslator.GetObject(L, 2, typeof(List<MyVector3>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inheritType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementInheritType v);
			tElementParams.inheritType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_baseIntParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TElementParams)objectTranslator.FastGetCSObj(L, 1)).baseIntParams = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_functionParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TElementParams)objectTranslator.FastGetCSObj(L, 1)).functionParams = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_formulaParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TElementParams)objectTranslator.FastGetCSObj(L, 1)).formulaParams = (FormulaParams)objectTranslator.GetObject(L, 2, typeof(FormulaParams));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_baseEffectParams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TElementParams)objectTranslator.FastGetCSObj(L, 1)).baseEffectParams = (List<ElementEffect>)objectTranslator.GetObject(L, 2, typeof(List<ElementEffect>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_areaType(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).areaType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maxCount(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_snapshot(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).snapshot = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_kiBoApplyType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TElementParams tElementParams = (TElementParams)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TElementParams.EKiBoApplyType v);
			tElementParams.kiBoApplyType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_groupGuid(IntPtr L)
	{
		try
		{
			((TElementParams)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).groupGuid = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
